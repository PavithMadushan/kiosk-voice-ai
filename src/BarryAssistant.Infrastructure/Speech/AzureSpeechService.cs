using BarryAssistant.Application.Abstractions;
using BarryAssistant.Infrastructure.Settings;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BarryAssistant.Infrastructure.Speech;

/// <summary>Azure Cognitive Services Speech: text-to-speech (speakers) and speech-to-text (microphone).</summary>
public sealed class AzureSpeechService : ISpeechService, IDisposable
{
    private readonly SpeechOptions _options;
    private readonly ILogger<AzureSpeechService> _logger;
    private readonly object _gate = new();
    private SpeechSynthesizer? _synthesizer;

    public AzureSpeechService(IOptions<SpeechOptions> options, ILogger<AzureSpeechService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task WarmUpAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var synthesizer = GetOrCreateSynthesizer();

            // Speaking a 1 ms silent SSML payload opens the HTTPS connection without audible output.
            var ssml =
                $"<speak version='1.0' xmlns='http://www.w3.org/2001/10/synthesis' xml:lang='{_options.SsmlLanguage}'>" +
                $"<voice name='{_options.VoiceName}'><break time='1ms'/></voice></speak>";

            var warmupTask = synthesizer.SpeakSsmlAsync(ssml);
            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(_options.WarmUpTimeoutSeconds), cancellationToken);
            var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            using (cancellationToken.Register(() => cancelled.TrySetResult(true)))
            {
                var winner = await Task.WhenAny(warmupTask, timeoutTask, cancelled.Task);

                if (winner == warmupTask)
                {
                    _logger.LogInformation("TTS warm-up complete.");
                }
                else if (winner == timeoutTask)
                {
                    _logger.LogWarning("TTS warm-up timed out after {Seconds}s; continuing.", _options.WarmUpTimeoutSeconds);
                }
                else
                {
                    _logger.LogInformation("TTS warm-up cancelled.");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "TTS warm-up failed (non-fatal). The first greeting may be delayed.");
        }
    }

    public async Task SpeakAsync(string text, Task? interruptTask = null)
    {
        try
        {
            var synthesizer = GetOrCreateSynthesizer();
            var speakTask = synthesizer.SpeakTextAsync(text);

            if (interruptTask is not null)
            {
                var winner = await Task.WhenAny(speakTask, interruptTask);
                if (winner == interruptTask)
                {
                    _logger.LogDebug("Speech interrupted by user input.");
                    await synthesizer.StopSpeakingAsync();
                    return;
                }
            }

            await speakTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during Azure text-to-speech.");
        }
    }

    public async Task<string> ListenAsync(Action<string>? onPartialResult = null)
    {
        try
        {
            var config = SpeechConfig.FromSubscription(_options.Key, _options.Region);
            config.SpeechRecognitionLanguage = _options.RecognitionLanguage;
            config.EnableDictation();
            config.SetProperty(
                PropertyId.SpeechServiceConnection_EndSilenceTimeoutMs,
                _options.EndSilenceTimeoutMs.ToString());

            using var audioConfig = AudioConfig.FromDefaultMicrophoneInput();
            using var recognizer = new SpeechRecognizer(config, audioConfig);

            if (onPartialResult is not null)
            {
                recognizer.Recognizing += (_, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Result.Text))
                    {
                        onPartialResult(e.Result.Text);
                    }
                };
            }

            var result = await recognizer.RecognizeOnceAsync();

            if (result.Reason == ResultReason.RecognizedSpeech)
            {
                var text = (result.Text ?? string.Empty).Trim();
                return text.Length < _options.MinimumUtteranceLength ? string.Empty : text;
            }

            _logger.LogDebug("Speech recognition returned {Reason}.", result.Reason);
            return string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during Azure speech-to-text.");
            return string.Empty;
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            _synthesizer?.Dispose();
            _synthesizer = null;
        }
    }

    // One shared synthesizer keeps the warmed-up connection alive for reuse.
    private SpeechSynthesizer GetOrCreateSynthesizer()
    {
        lock (_gate)
        {
            if (_synthesizer is null)
            {
                var config = SpeechConfig.FromSubscription(_options.Key, _options.Region);
                config.SpeechSynthesisVoiceName = _options.VoiceName;
                _synthesizer = new SpeechSynthesizer(config);
            }

            return _synthesizer;
        }
    }
}

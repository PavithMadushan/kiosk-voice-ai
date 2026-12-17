using BarryAssistant.Application.Abstractions;
using BarryAssistant.Domain.Conversation;
using BarryAssistant.Domain.Intents;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BarryAssistant.Application.Conversation;

/// <summary>
/// Runs the voice conversation: speak the bot message, wait for speech, a button or a timeout,
/// classify the intent, then advance the state machine. Contains no UI code.
/// </summary>
public sealed class ConversationService
{
    private readonly ISpeechService _speech;
    private readonly IIntentRecognizer _recognizer;
    private readonly IScenarioRepository _scenarios;
    private readonly ConversationOptions _options;
    private readonly ILogger<ConversationService> _logger;

    private TaskCompletionSource<string>? _pendingOption;

    public ConversationService(
        ISpeechService speech,
        IIntentRecognizer recognizer,
        IScenarioRepository scenarios,
        IOptions<ConversationOptions> options,
        ILogger<ConversationService> logger)
    {
        _speech = speech;
        _recognizer = recognizer;
        _scenarios = scenarios;
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>Called when the user taps an on-screen option. Interrupts speech and answers the current turn.</summary>
    public void SelectOption(string option)
    {
        Volatile.Read(ref _pendingOption)?.TrySetResult(option);
    }

    public async Task RunAsync(IConversationObserver observer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(observer);

        try
        {
            await RunCoreAsync(observer, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Conversation cancelled.");
        }
        finally
        {
            observer.OnSpeakingChanged(false);
            observer.OnPartialTranscriptionCleared();
        }
    }

    private async Task RunCoreAsync(IConversationObserver observer, CancellationToken ct)
    {
        observer.OnStatusChanged(ConversationStatus.Initializing);
        var flow = new ConversationFlow(_scenarios.Scenario);

        // Warm up text-to-speech so the first greeting is instant.
        await _speech.WarmUpAsync(ct);
        observer.OnStatusChanged(ConversationStatus.Ready);

        var talkToAgentAnnounced = false;

        while (!ct.IsCancellationRequested)
        {
            var state = flow.CurrentState;

            // Create the option task BEFORE speaking so taps during speech are not lost.
            var pendingOption = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            Volatile.Write(ref _pendingOption, pendingOption);

            observer.OnBotMessage(state.BotMessage, state.Buttons);
            observer.OnStatusChanged(ConversationStatus.Speaking);
            observer.OnSpeakingChanged(true);
            await _speech.SpeakAsync(state.BotMessage, pendingOption.Task);
            observer.OnSpeakingChanged(false);

            if (!talkToAgentAnnounced)
            {
                talkToAgentAnnounced = true;
                observer.OnTalkToAgentAvailable();
            }

            if (state.Action == ConversationActions.TransferToCallCenter)
            {
                _logger.LogInformation("Escalated to operator.");
                observer.OnStatusChanged(ConversationStatus.Transferring);
                await Task.Delay(_options.TransferDelayMilliseconds, ct);
                break;
            }

            if (state.Action == ConversationActions.EndCallAndLogRedirect)
            {
                _logger.LogInformation("Conversation ended.");
                observer.OnStatusChanged(ConversationStatus.Ending);
                await Task.Delay(_options.EndDelayMilliseconds, ct);
                break;
            }

            if (state.TimeoutSeconds <= 0)
            {
                break;
            }

            var intent = await ReadIntentAsync(state, pendingOption, observer, ct);

            observer.OnStatusChanged(ConversationStatus.Processing);
            flow.Advance(intent);
        }
    }

    private async Task<string> ReadIntentAsync(
        ChatState state,
        TaskCompletionSource<string> pendingOption,
        IConversationObserver observer,
        CancellationToken ct)
    {
        observer.OnStatusChanged(ConversationStatus.Listening);

        var listenTask = ListenAsync(observer);
        var timeoutTask = Task.Delay(TimeSpan.FromSeconds(state.TimeoutSeconds), ct);

        // First thing wins: the user speaks, taps a button, or the timer expires.
        var completed = await Task.WhenAny(listenTask, pendingOption.Task, timeoutTask);

        if (completed == pendingOption.Task)
        {
            return await RecognizeAsync(await pendingOption.Task, observer, ct);
        }

        if (completed == listenTask)
        {
            var spoken = await listenTask;
            return string.IsNullOrWhiteSpace(spoken)
                ? IntentLabels.Unclear
                : await RecognizeAsync(spoken, observer, ct);
        }

        return IntentLabels.Unclear; // silence / timeout
    }

    private async Task<string> RecognizeAsync(string userText, IConversationObserver observer, CancellationToken ct)
    {
        observer.OnUserMessage(userText);
        return await _recognizer.RecognizeAsync(userText, ct);
    }

    private async Task<string> ListenAsync(IConversationObserver observer)
    {
        try
        {
            return await _speech.ListenAsync(observer.OnPartialTranscription);
        }
        finally
        {
            observer.OnPartialTranscriptionCleared();
        }
    }
}

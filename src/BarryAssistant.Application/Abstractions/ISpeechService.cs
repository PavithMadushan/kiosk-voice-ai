namespace BarryAssistant.Application.Abstractions;

/// <summary>Text-to-speech and speech-to-text.</summary>
public interface ISpeechService
{
    /// <summary>Opens the speech connection silently so the first spoken line is not delayed.</summary>
    Task WarmUpAsync(CancellationToken cancellationToken = default);

    /// <summary>Speaks <paramref name="text"/>; stops early if <paramref name="interruptTask"/> completes first.</summary>
    Task SpeakAsync(string text, Task? interruptTask = null);

    /// <summary>Listens for one utterance. Partial text is reported through <paramref name="onPartialResult"/>.</summary>
    Task<string> ListenAsync(Action<string>? onPartialResult = null);
}

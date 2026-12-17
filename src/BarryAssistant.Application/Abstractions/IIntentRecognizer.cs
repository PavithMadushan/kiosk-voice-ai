namespace BarryAssistant.Application.Abstractions;

/// <summary>Turns what the user said into one of the known intent labels.</summary>
public interface IIntentRecognizer
{
    Task<string> RecognizeAsync(string userSpeech, CancellationToken cancellationToken = default);
}

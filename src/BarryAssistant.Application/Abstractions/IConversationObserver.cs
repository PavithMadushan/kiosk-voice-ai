namespace BarryAssistant.Application.Abstractions;

/// <summary>Receives conversation progress; implemented by the presentation layer.</summary>
public interface IConversationObserver
{
    void OnStatusChanged(string status);
    void OnBotMessage(string text, IReadOnlyList<string> options);
    void OnUserMessage(string text);
    void OnSpeakingChanged(bool isSpeaking);
    void OnTalkToAgentAvailable();
    void OnPartialTranscription(string text);
    void OnPartialTranscriptionCleared();
}

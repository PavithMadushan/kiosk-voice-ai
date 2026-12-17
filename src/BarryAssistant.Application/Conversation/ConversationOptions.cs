namespace BarryAssistant.Application.Conversation;

public sealed class ConversationOptions
{
    public const string SectionName = "Conversation";

    /// <summary>Pause before closing after a transfer-to-call-centre state.</summary>
    public int TransferDelayMilliseconds { get; set; } = 1500;

    /// <summary>Pause before closing after an end-of-call state.</summary>
    public int EndDelayMilliseconds { get; set; } = 2000;
}

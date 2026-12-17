namespace BarryAssistant.Domain.Conversation;

/// <summary>Terminal actions a conversation state can request.</summary>
public static class ConversationActions
{
    public const string TransferToCallCenter = "TransferToCallCenter";
    public const string EndCallAndLogRedirect = "EndCallAndLogRedirect";
}

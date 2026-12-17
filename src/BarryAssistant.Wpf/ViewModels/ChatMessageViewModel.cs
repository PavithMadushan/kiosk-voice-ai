namespace BarryAssistant.Wpf.ViewModels;

/// <summary>One chat bubble.</summary>
public sealed class ChatMessageViewModel
{
    public ChatMessageViewModel(string text, bool isUser)
    {
        Text = text;
        IsUser = isUser;
    }

    public string Text { get; }

    public bool IsUser { get; }
}

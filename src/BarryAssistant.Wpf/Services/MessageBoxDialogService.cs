using System.Windows;

namespace BarryAssistant.Wpf.Services;

public sealed class MessageBoxDialogService : IDialogService
{
    public void ShowInformation(string title, string message) =>
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
}

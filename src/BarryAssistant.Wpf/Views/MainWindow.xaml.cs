using System.Windows;
using System.Windows.Threading;
using BarryAssistant.Wpf.ViewModels;

namespace BarryAssistant.Wpf.Views;

/// <summary>View-only code-behind: wires the view model to window lifetime events and keeps the chat scrolled.</summary>
public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        viewModel.CloseRequested += (_, _) => Close();
        viewModel.Messages.CollectionChanged += (_, _) =>
            Dispatcher.BeginInvoke(new Action(ChatScroll.ScrollToEnd), DispatcherPriority.Background);

        Loaded += async (_, _) => await viewModel.StartAsync();
        Closing += (_, _) => viewModel.Dispose();
    }
}

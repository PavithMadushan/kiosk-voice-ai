namespace BarryAssistant.Wpf.Services;

/// <summary>Runs work on the UI thread so view models stay free of WPF threading code.</summary>
public interface IUiDispatcher
{
    void Invoke(Action action);
}

using System.Collections.ObjectModel;
using BarryAssistant.Application.Abstractions;
using BarryAssistant.Application.Conversation;
using BarryAssistant.Wpf.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace BarryAssistant.Wpf.ViewModels;

/// <summary>State and commands behind the Barry window. All conversation logic lives in <see cref="ConversationService"/>.</summary>
public sealed class MainViewModel : ObservableObject, IConversationObserver, IDisposable
{
    private const int AgentTransferDelayMilliseconds = 800;

    private readonly ConversationService _conversation;
    private readonly IUiDispatcher _ui;
    private readonly IDialogService _dialogs;
    private readonly ILogger<MainViewModel> _logger;
    private readonly CancellationTokenSource _cts = new();

    private string _statusText = ConversationStatus.Initializing;
    private string _liveTranscription = string.Empty;
    private bool _isBarrySpeaking;
    private bool _isTalkToAgentEnabled;
    private bool _disposed;

    public MainViewModel(
        ConversationService conversation,
        IUiDispatcher ui,
        IDialogService dialogs,
        ILogger<MainViewModel> logger)
    {
        _conversation = conversation;
        _ui = ui;
        _dialogs = dialogs;
        _logger = logger;

        SelectOptionCommand = new RelayCommand<string>(SelectOption);
        TalkToAgentCommand = new AsyncRelayCommand(TalkToAgentAsync);
        CancelCommand = new RelayCommand(Cancel);
    }

    public ObservableCollection<ChatMessageViewModel> Messages { get; } = new();

    public ObservableCollection<string> Options { get; } = new();

    public IRelayCommand<string> SelectOptionCommand { get; }

    public IAsyncRelayCommand TalkToAgentCommand { get; }

    public IRelayCommand CancelCommand { get; }

    /// <summary>Raised when the window should close.</summary>
    public event EventHandler? CloseRequested;

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public string LiveTranscription
    {
        get => _liveTranscription;
        private set
        {
            if (SetProperty(ref _liveTranscription, value))
            {
                OnPropertyChanged(nameof(HasLiveTranscription));
            }
        }
    }

    public bool HasLiveTranscription => !string.IsNullOrEmpty(_liveTranscription);

    public bool IsBarrySpeaking
    {
        get => _isBarrySpeaking;
        private set => SetProperty(ref _isBarrySpeaking, value);
    }

    public bool IsTalkToAgentEnabled
    {
        get => _isTalkToAgentEnabled;
        private set => SetProperty(ref _isTalkToAgentEnabled, value);
    }

    public async Task StartAsync()
    {
        try
        {
            await _conversation.RunAsync(this, _cts.Token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "The conversation stopped unexpectedly.");
            Post(() => StatusText = "Something went wrong. Please close and try again.");
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _cts.Cancel();
        _cts.Dispose();
    }

    // ---- Commands ----

    private void SelectOption(string? option)
    {
        if (!string.IsNullOrEmpty(option))
        {
            _conversation.SelectOption(option);
        }
    }

    private async Task TalkToAgentAsync()
    {
        _cts.Cancel();
        StatusText = ConversationStatus.Transferring;
        await Task.Delay(AgentTransferDelayMilliseconds);

        _dialogs.ShowInformation(
            "Talk to agent",
            "In the kiosk this starts the Azure Communication Services human-support call.");

        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    private void Cancel()
    {
        _cts.Cancel();
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    // ---- IConversationObserver (may be called from any thread) ----

    public void OnStatusChanged(string status) => Post(() => StatusText = status);

    public void OnBotMessage(string text, IReadOnlyList<string> options) => Post(() =>
    {
        Messages.Add(new ChatMessageViewModel(text, isUser: false));
        Options.Clear();
        foreach (var option in options)
        {
            Options.Add(option);
        }
    });

    public void OnUserMessage(string text) => Post(() => Messages.Add(new ChatMessageViewModel(text, isUser: true)));

    public void OnSpeakingChanged(bool isSpeaking) => Post(() => IsBarrySpeaking = isSpeaking);

    public void OnTalkToAgentAvailable() => Post(() => IsTalkToAgentEnabled = true);

    public void OnPartialTranscription(string text) => Post(() => LiveTranscription = text);

    public void OnPartialTranscriptionCleared() => Post(() => LiveTranscription = string.Empty);

    private void Post(Action action)
    {
        if (!_disposed)
        {
            _ui.Invoke(action);
        }
    }
}

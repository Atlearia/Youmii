using System.Windows.Threading;
using Youmii.Core.Interfaces;
using Youmii.Core.Models;
using Youmii.Core.Services;
using Youmii.Features.Chat.Services;
using Youmii.Features.Games.Services;
using Youmii.Features.IdleMessages.Services;
using Youmii.Features.Settings.Services;
using Youmii.Infrastructure;
using Youmii.Infrastructure.Brain;

namespace Youmii.ViewModels;



public sealed class MainViewModel : ViewModelBase, IDisposable
{
    private readonly AppServices _appServices;
    private readonly SettingsCoordinator _settingsCoordinator;
    private readonly ChatCoordinator _chatCoordinator;
    private readonly IdleMessageCoordinator _idleMessageCoordinator;
    private readonly GamesCoordinator _gamesCoordinator;
    private readonly DispatcherTimer _autoHideTimer;
    private readonly IBrainClient _brainClient;

    private string _userInput = string.Empty;
    private string _bubbleText = string.Empty;
    private bool _isBubbleVisible;
    private bool _isInputVisible;
    private bool _isLoading;
    private bool _isOverlayVisible = true;
    
    // backing fields for INotifyPropertyChanged. so tedious
    private bool _isCharacterDimmed;
    private double _characterOpacity = 1.0;
    private double _characterScale = 1.0;
    private bool _alwaysOnTop = true;

    public MainViewModel()
    {
        
        _appServices = new AppServices();

        _brainClient = _appServices.BrainClient;

        _settingsCoordinator = new SettingsCoordinator();
        _chatCoordinator = new ChatCoordinator(
            _appServices.CreateConversationService(),
            _brainClient
        );
        _idleMessageCoordinator = new IdleMessageCoordinator();
        _gamesCoordinator = new GamesCoordinator();

        _settingsCoordinator.SettingsApplied += OnSettingsApplied;
        _chatCoordinator.MessageSending += OnMessageSending;
        _chatCoordinator.MessageReceived += OnMessageReceived;
        _chatCoordinator.MessageFailed += OnMessageFailed;
        _idleMessageCoordinator.IdleMessageTriggered += OnIdleMessageTriggered;

        _autoHideTimer = new DispatcherTimer();
        _autoHideTimer.Tick += OnAutoHideTimerTick;

        var radialMenuService = new RadialMenuService();
        RadialMenu = new RadialMenuViewModel(radialMenuService);

        SendCommand = new AsyncRelayCommand(SendMessageAsync, () => CanSend);
        ToggleInputCommand = new RelayCommand(ToggleInput);
        ToggleOverlayCommand = new RelayCommand(ToggleOverlay);
        ClearHistoryCommand = new AsyncRelayCommand(ClearHistoryAsync);

        _ = InitializeAsync();
    }

    #region Properties

    
    
    public RadialMenuViewModel RadialMenu { get; }

    
    
    public ISettingsService SettingsService => _settingsCoordinator.SettingsService;

    
    
    public bool IsCharacterDimmed
    {
        get => _isCharacterDimmed;
        set => SetProperty(ref _isCharacterDimmed, value);
    }

    
    
    public double CharacterOpacity
    {
        get => _characterOpacity;
        set => SetProperty(ref _characterOpacity, value);
    }

    
    
    public double CharacterScale
    {
        get => _characterScale;
        set => SetProperty(ref _characterScale, value);
    }

    
    
    public bool AlwaysOnTop
    {
        get => _alwaysOnTop;
        set => SetProperty(ref _alwaysOnTop, value);
    }

    public string UserInput
    {
        get => _userInput;
        set
        {
            if (SetProperty(ref _userInput, value))
            {
                ((AsyncRelayCommand)SendCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public string BubbleText
    {
        get => _bubbleText;
        set => SetProperty(ref _bubbleText, value);
    }

    public bool IsBubbleVisible
    {
        get => _isBubbleVisible;
        set => SetProperty(ref _isBubbleVisible, value);
    }

    public bool IsInputVisible
    {
        get => _isInputVisible;
        set
        {
            if (SetProperty(ref _isInputVisible, value))
            {
                
                _idleMessageCoordinator.IsPaused = value || IsLoading;
            }
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (SetProperty(ref _isLoading, value))
            {
                ((AsyncRelayCommand)SendCommand).RaiseCanExecuteChanged();
                
                _idleMessageCoordinator.IsPaused = value || IsInputVisible;
            }
        }
    }

    public bool IsOverlayVisible
    {
        get => _isOverlayVisible;
        set => SetProperty(ref _isOverlayVisible, value);
    }

    public bool CanSend => !string.IsNullOrWhiteSpace(UserInput) && !IsLoading;

    #endregion

    #region Commands

    public AsyncRelayCommand SendCommand { get; }
    public RelayCommand ToggleInputCommand { get; }
    public RelayCommand ToggleOverlayCommand { get; }
    public AsyncRelayCommand ClearHistoryCommand { get; }

    #endregion

    #region Public Methods

    
    
    public event EventHandler? SetBoundsRequested;

    
    
    public void HandleRadialMenuItemSelected(RadialMenuItem item)
    {
        ResetIdleTimer();
        
        switch (item.Id)
        {
            case "chat":
                IsInputVisible = true;
                break;
            case "settings":
                OpenSettings();
                break;
            case "games":
                OpenGames();
                break;
            case "bounds":
                OpenSetBounds();
                break;
            default:
                ShowBubble($"{item.Icon} {item.Label} - Coming soon!");
                break;
        }
    }

    
    
    public void ResetIdleTimer()
    {
        _idleMessageCoordinator.ResetTimer();
    }

    
    
    public void ShowOuchMessage()
    {
        ShowBubble("Ouch! \U0001F4A5");
    }

    
    
    public (bool Enabled, double Left, double Top, double Right, double Bottom) GetScreenBoundsSettings()
    {
        var settings = _settingsCoordinator.CurrentSettings;
        return (
            settings.CustomScreenBoundsEnabled,
            settings.ScreenBoundsLeft,
            settings.ScreenBoundsTop,
            settings.ScreenBoundsRight,
            settings.ScreenBoundsBottom
        );
    }

    
    
    public async Task SaveScreenBoundsAsync(double left, double top, double right, double bottom)
    {
        var settings = _settingsCoordinator.CurrentSettings;
        settings.CustomScreenBoundsEnabled = true;
        settings.ScreenBoundsLeft = left;
        settings.ScreenBoundsTop = top;
        settings.ScreenBoundsRight = right;
        settings.ScreenBoundsBottom = bottom;
        
        await _settingsCoordinator.SettingsService.SaveAsync();
        
        ShowBubble("Screen bounds saved! \U0001F389");
    }

    #endregion

    #region Private Methods - Initialization

    private async Task InitializeAsync()
    {
        try
        {
            
            await _settingsCoordinator.LoadSettingsAsync();
            _settingsCoordinator.ApplySettings();

            // TODO: what if this hangs? we need a timeout here
            await _appServices.InitializeAsync();

            if (_brainClient is SmartBrainClient smartClient)
            {
                await smartClient.InitializeAsync();
            }

            _idleMessageCoordinator.Start();

            var name = _settingsCoordinator.CurrentSettings.CharacterName;
            ShowBubble($"Hello! I'm {name}! Using: {_brainClient.ClientName}");
        }
        catch (Exception ex)
        {
            ShowBubble($"Error initializing: {ex.Message}");
        }
    }

    #endregion

    #region Private Methods - Settings

    private void OpenSettings()
    {
        
        var previousBrainType = _settingsCoordinator.CurrentSettings.BrainClientType;
        var previousModel = _settingsCoordinator.CurrentSettings.OllamaModel;
        
        // really hate handling modals in MVVM but whatever, this works for now
        var saved = _settingsCoordinator.OpenSettingsDialog();
        
        if (saved)
        {
            var settings = _settingsCoordinator.CurrentSettings;

            if (settings.BrainClientType != previousBrainType || 
                settings.OllamaModel != previousModel)
            {
                
                var aiDescription = GetAiBackendDescription(settings.BrainClientType, settings.OllamaModel);
                ShowBubble($"Now using: {aiDescription}! \u2728 Restart app to apply changes~");
            }
            else
            {
                ShowBubble("Settings saved! \u2713");
            }
        }
        else
        {
            ShowBubble("Settings unchanged~");
        }
    }

    private static string GetAiBackendDescription(string brainClientType, string ollamaModel)
    {
        return brainClientType switch
        {
            "Auto" => $"Auto-detect (Ollama {ollamaModel})",
            "Ollama" => $"Ollama ({ollamaModel})",
            "Stub" => "Offline Mode",
            _ => brainClientType
        };
    }

    private void OnSettingsApplied(object? sender, SettingsAppliedEventArgs e)
    {
        var settings = e.Settings;

        _idleMessageCoordinator.Configure(
            settings.IdleMinIntervalSeconds,
            settings.IdleMaxIntervalSeconds,
            settings.IdleMessagesEnabled
        );

        _autoHideTimer.Interval = TimeSpan.FromSeconds(settings.BubbleDisplaySeconds);

        CharacterOpacity = settings.CharacterOpacity;
        CharacterScale = settings.CharacterScale;
        AlwaysOnTop = settings.AlwaysOnTop;
    }

    #endregion

    #region Private Methods - Chat

    private async Task SendMessageAsync()
    {
        if (!CanSend) return;

        ResetIdleTimer();
        
        var input = UserInput.Trim();
        UserInput = string.Empty;

        await _chatCoordinator.SendMessageAsync(input);
    }

    private void OnMessageSending(object? sender, EventArgs e)
    {
        IsLoading = true;
        ShowBubble("...");
    }

    private void OnMessageReceived(object? sender, ChatResponseEventArgs e)
    {
        IsLoading = false;
        ShowBubble(e.Response);
    }

    private void OnMessageFailed(object? sender, ChatErrorEventArgs e)
    {
        IsLoading = false;
        ShowBubble($"Error: {e.ErrorMessage}");
    }

    private async Task ClearHistoryAsync()
    {
        ResetIdleTimer();
        await _chatCoordinator.ClearHistoryAsync();
        ShowBubble("Conversation cleared!");
    }

    #endregion

    #region Private Methods - Games

    private void OpenGames()
    {
        
        RadialMenu.Hide();

        System.Windows.Application.Current.Dispatcher.BeginInvoke(
            System.Windows.Threading.DispatcherPriority.Background,
            new Action(() =>
            {
                var selectedGame = _gamesCoordinator.OpenGamesDialog();
                if (!string.IsNullOrEmpty(selectedGame))
                {
                    ShowBubble("Let's play! Good luck!");
                }
                else
                {
                    ShowBubble("Come back when you want to play~");
                }
            }));
    }

    #endregion

    #region Private Methods - Screen Bounds

    private void OpenSetBounds()
    {
        
        RadialMenu.Hide();

        System.Windows.Application.Current.Dispatcher.BeginInvoke(
            System.Windows.Threading.DispatcherPriority.Background,
            new Action(() =>
            {
                ShowBubble("Drag to select your play area! \u2728");
                SetBoundsRequested?.Invoke(this, EventArgs.Empty);
            }));
    }

    #endregion

    #region Private Methods - UI

    private void ToggleInput()
    {
        ResetIdleTimer();
        IsInputVisible = !IsInputVisible;
        
        if (IsInputVisible)
        {
            _autoHideTimer.Stop();
        }
        else if (IsBubbleVisible)
        {
            ResetAutoHideTimer();
        }
    }

    private void ToggleOverlay()
    {
        IsOverlayVisible = !IsOverlayVisible;
    }

    private void ShowBubble(string text)
    {
        BubbleText = text;
        IsBubbleVisible = true;
        ResetAutoHideTimer();
    }

    private void ResetAutoHideTimer()
    {
        _autoHideTimer.Stop();
        if (!IsInputVisible)
        {
            _autoHideTimer.Start();
        }
    }

    private void OnAutoHideTimerTick(object? sender, EventArgs e)
    {
        IsBubbleVisible = false;
        _autoHideTimer.Stop();
    }

    private void OnIdleMessageTriggered(object? sender, IdleMessageEventArgs e)
    {
        ShowBubble(e.Message);
    }

    #endregion

    #region IDisposable

    public void Dispose()
    {
        
        _settingsCoordinator.SettingsApplied -= OnSettingsApplied;
        _chatCoordinator.MessageSending -= OnMessageSending;
        _chatCoordinator.MessageReceived -= OnMessageReceived;
        _chatCoordinator.MessageFailed -= OnMessageFailed;
        _idleMessageCoordinator.IdleMessageTriggered -= OnIdleMessageTriggered;

        _autoHideTimer.Stop();

        _settingsCoordinator.Dispose();
        _idleMessageCoordinator.Dispose();
        _appServices.Dispose();
    }

    #endregion
}

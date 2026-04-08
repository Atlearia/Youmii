using Youmii.Core.Interfaces;
using Youmii.Infrastructure.Services;
using Youmii.Features.Settings.ViewModels;
using Youmii.Features.Settings.Views;

namespace Youmii.Features.Settings.Services;



public sealed class SettingsCoordinator : IDisposable
{
    private readonly SettingsService _settingsService;
    private readonly StartupService _startupService;
    private bool _disposed;

    private string _previousBrainClientType = string.Empty;
    private string _previousOllamaModel = string.Empty;

    
    
    public SettingsCoordinator()
    {
        _settingsService = new SettingsService();
        _startupService = new StartupService();
    }

    
    
    public ISettingsService SettingsService => _settingsService;

    
    
    public IUserSettings CurrentSettings => _settingsService.CurrentSettings;

    
    
    public event EventHandler<SettingsAppliedEventArgs>? SettingsApplied;

    
    
    public async Task LoadSettingsAsync()
    {
        await _settingsService.LoadAsync();

        _previousBrainClientType = _settingsService.CurrentSettings.BrainClientType;
        _previousOllamaModel = _settingsService.CurrentSettings.OllamaModel;
    }

    
    
    public void ApplySettings()
    {
        var settings = _settingsService.CurrentSettings;

        bool aiSettingsChanged = settings.BrainClientType != _previousBrainClientType ||
                                  settings.OllamaModel != _previousOllamaModel;

        _startupService.SyncWithSettings(settings.StartWithWindows);

        SettingsApplied?.Invoke(this, new SettingsAppliedEventArgs(settings, aiSettingsChanged));

        _previousBrainClientType = settings.BrainClientType;
        _previousOllamaModel = settings.OllamaModel;
    }

    

    public bool OpenSettingsDialog()
    {
        var settingsVm = new SettingsViewModel(_settingsService);
        var settingsWindow = new SettingsWindow();
        settingsWindow.SetViewModel(settingsVm);

        var result = settingsWindow.ShowDialog();

        if (result == true)
        {
            ApplySettings();
            return true;
        }

        return false;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _startupService.Dispose();
    }
}



public sealed class SettingsAppliedEventArgs : EventArgs
{
    public SettingsAppliedEventArgs(IUserSettings settings, bool aiSettingsChanged = false)
    {
        Settings = settings;
        AiSettingsChanged = aiSettingsChanged;
    }

    
    
    public IUserSettings Settings { get; }

    
    
    public bool AiSettingsChanged { get; }
}

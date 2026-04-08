using System.Text.Json;
using Youmii.Core.Interfaces;
using Youmii.Core.Models;

namespace Youmii.Infrastructure.Services;



public sealed class SettingsService : ISettingsService
{
    private readonly string _settingsPath;
    private readonly UserSettings _settings;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    

    public SettingsService(string? settingsPath = null)
    {
        if (string.IsNullOrEmpty(settingsPath))
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var youmiiPath = Path.Combine(appDataPath, "Youmii");
            Directory.CreateDirectory(youmiiPath);
            _settingsPath = Path.Combine(youmiiPath, "usersettings.json");
        }
        else
        {
            _settingsPath = settingsPath;
        }

        _settings = new UserSettings();
    }

    public IUserSettings CurrentSettings => _settings;

    public event EventHandler? SettingsChanged;

    public async Task LoadAsync()
    {
        try
        {
            if (File.Exists(_settingsPath))
            {
                var json = await File.ReadAllTextAsync(_settingsPath);
                var loaded = JsonSerializer.Deserialize<UserSettings>(json, JsonOptions);
                if (loaded != null)
                {
                    _settings.CopyFrom(loaded);
                }
            }
        }
        catch
        {
            
            _settings.ResetToDefaults();
        }
    }

    public async Task SaveAsync()
    {
        try
        {
            var json = JsonSerializer.Serialize(_settings, JsonOptions);
            await File.WriteAllTextAsync(_settingsPath, json);
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }
        catch
        {
            
        }
    }

    public void ResetToDefaults()
    {
        _settings.ResetToDefaults();
        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }

    

    public void NotifySettingsChanged()
    {
        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }
}

using Microsoft.Win32;

namespace Youmii.Features.Settings.Services;



public sealed class StartupService : IDisposable
{
    private const string RegistryKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "Youmii";
    private readonly string _executablePath;
    private bool _disposed;

    
    
    public StartupService()
    {
        
        _executablePath = Environment.ProcessPath ?? 
            System.Reflection.Assembly.GetExecutingAssembly().Location;
    }

    
    
    public bool IsStartupEnabled
    {
        get
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, false);
                if (key == null) return false;
                
                var value = key.GetValue(AppName) as string;
                return !string.IsNullOrEmpty(value) && 
                       value.Equals(_executablePath, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
    }

    

    
    public bool SetStartupEnabled(bool enable)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, true);
            if (key == null) return false;

            if (enable)
            {
                key.SetValue(AppName, _executablePath);
            }
            else
            {
                key.DeleteValue(AppName, false);
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    

    public void SyncWithSettings(bool shouldStartWithWindows)
    {
        var currentState = IsStartupEnabled;
        if (currentState != shouldStartWithWindows)
        {
            SetStartupEnabled(shouldStartWithWindows);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        
    }
}

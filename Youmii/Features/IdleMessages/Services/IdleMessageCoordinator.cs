using System.Windows.Threading;
using Youmii.Core.Services;

namespace Youmii.Features.IdleMessages.Services;



public sealed class IdleMessageCoordinator : IDisposable
{
    private readonly IdleMessageService _idleMessageService;
    private readonly DispatcherTimer _idleTimer;
    private bool _isPaused;
    private bool _disposed;

    
    
    public IdleMessageCoordinator()
    {
        _idleMessageService = new IdleMessageService();
        _idleTimer = new DispatcherTimer();
        _idleTimer.Tick += OnIdleTimerTick;
    }

    
    
    public event EventHandler<IdleMessageEventArgs>? IdleMessageTriggered;

    
    
    public bool IsEnabled => _idleMessageService.IsEnabled;

    

    public bool IsPaused
    {
        get => _isPaused;
        set
        {
            _isPaused = value;
            if (_isPaused)
            {
                _idleTimer.Stop();
            }
            else if (_idleMessageService.IsEnabled)
            {
                ResetTimer();
            }
        }
    }

    

    
    
    public void Configure(int minSeconds, int maxSeconds, bool enabled)
    {
        _idleMessageService.Configure(minSeconds, maxSeconds, enabled);

        if (!enabled)
        {
            _idleTimer.Stop();
        }
        else if (!_isPaused)
        {
            ResetTimer();
        }
    }

    
    
    public void ResetTimer()
    {
        _idleTimer.Stop();

        if (_idleMessageService.IsEnabled && !_isPaused)
        {
            _idleTimer.Interval = _idleMessageService.GetRandomInterval();
            _idleTimer.Start();
        }
    }

    
    
    public void Start()
    {
        if (_idleMessageService.IsEnabled && !_isPaused)
        {
            ResetTimer();
        }
    }

    
    
    public void Stop()
    {
        _idleTimer.Stop();
    }

    private void OnIdleTimerTick(object? sender, EventArgs e)
    {
        
        if (_isPaused || !_idleMessageService.IsEnabled)
        {
            ResetTimer();
            return;
        }

        var message = _idleMessageService.GetRandomMessage();
        IdleMessageTriggered?.Invoke(this, new IdleMessageEventArgs(message));

        ResetTimer();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _idleTimer.Stop();
    }
}



public sealed class IdleMessageEventArgs : EventArgs
{
    public IdleMessageEventArgs(string message)
    {
        Message = message;
    }

    
    
    public string Message { get; }
}

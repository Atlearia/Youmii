using Youmii.Core.Data;
using Youmii.Core.Interfaces;

namespace Youmii.Core.Services;



public sealed class IdleMessageService : IIdleMessageService
{
    private readonly Random _random;
    private int _lastMessageIndex = -1;
    private int _minIntervalSeconds = 30;
    private int _maxIntervalSeconds = 60;
    private bool _isEnabled = true;

    
    
    public IdleMessageService()
    {
        _random = new Random();
    }

    public int MinIntervalSeconds
    {
        get => _minIntervalSeconds;
        set => _minIntervalSeconds = Math.Max(10, value);
    }

    public int MaxIntervalSeconds
    {
        get => _maxIntervalSeconds;
        set => _maxIntervalSeconds = Math.Max(MinIntervalSeconds, value);
    }

    
    
    public bool IsEnabled
    {
        get => _isEnabled;
        set => _isEnabled = value;
    }

    public string GetRandomMessage()
    {
        var messages = IdleMessageTexts.Messages;

        int index;
        do
        {
            index = _random.Next(messages.Count);
        } while (index == _lastMessageIndex && messages.Count > 1);

        _lastMessageIndex = index;
        return messages[index];
    }

    public TimeSpan GetRandomInterval()
    {
        var seconds = _random.Next(MinIntervalSeconds, MaxIntervalSeconds + 1);
        return TimeSpan.FromSeconds(seconds);
    }

    

    
    
    public void Configure(int minSeconds, int maxSeconds, bool enabled)
    {
        MinIntervalSeconds = minSeconds;
        MaxIntervalSeconds = maxSeconds;
        IsEnabled = enabled;
    }
}

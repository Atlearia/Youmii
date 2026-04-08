namespace Youmii.Core.Interfaces;



public interface IIdleMessageService
{

    
    string GetRandomMessage();

    
    
    int MinIntervalSeconds { get; }

    
    
    int MaxIntervalSeconds { get; }

    
    
    TimeSpan GetRandomInterval();
}

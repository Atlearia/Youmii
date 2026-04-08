namespace Youmii.Core.Models;



public sealed class AppSettings
{

    
    
    public string BrainClientType { get; set; } = "Auto";

    
    
    public string OllamaUrl { get; set; } = "http://localhost:11434";

    
    
    public string OllamaModel { get; set; } = "llama3.2";

    
    
    public int MaxHistoryMessages { get; set; } = 20;

    
    
    public string DbPath { get; set; } = string.Empty;

    
    
    public int BubbleAutoHideSeconds { get; set; } = 8;
}



public static class BrainClientTypes
{
    
    public const string Auto = "Auto";
    public const string Stub = "Stub";
    public const string Ollama = "Ollama";
}

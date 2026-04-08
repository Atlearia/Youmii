namespace Youmii.Core.Models;



public sealed class BrainRequest
{
    public string Message { get; set; } = string.Empty;
    public List<BrainHistoryItem> History { get; set; } = [];
    public Dictionary<string, string> Facts { get; set; } = [];
}



public sealed class BrainHistoryItem
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    public static BrainHistoryItem FromChatMessage(ChatMessage msg) => new()
    {
        Role = msg.Role,
        Content = msg.Content
    };
}



public sealed class BrainResponse
{
    public string Reply { get; set; } = string.Empty;
}

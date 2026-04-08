namespace Youmii.Core.Models;



public sealed class GameInfo
{

    
    public required string Id { get; init; }

    
    
    public required string Name { get; init; }

    
    
    public required string Description { get; init; }

    
    
    public required string Icon { get; init; }

    
    
    public required string Category { get; init; }

    
    
    public bool IsAvailable { get; init; } = true;

    
    
    public int Difficulty { get; init; } = 3;

    
    
    public string AccentColor { get; init; } = "#FFE91E63";
}

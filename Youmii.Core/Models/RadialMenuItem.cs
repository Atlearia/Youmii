namespace Youmii.Core.Models;



public class RadialMenuItem
{

    
    public required string Id { get; init; }

    
    
    public required string Icon { get; init; }

    
    
    public required string Label { get; init; }

    
    
    public double Angle { get; set; }

    
    
    public bool IsEnabled { get; set; } = true;
}

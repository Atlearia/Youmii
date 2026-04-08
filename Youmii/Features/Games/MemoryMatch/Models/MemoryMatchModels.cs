namespace Youmii.Features.Games.MemoryMatch.Models;



public sealed class MemoryCard
{
    public int Id { get; init; }
    public int PairId { get; init; }
    public string Symbol { get; init; } = string.Empty;
    public string Color { get; init; } = "#FF9C27B0";
    public bool IsFlipped { get; set; }
    public bool IsMatched { get; set; }
}



public static class CardSymbols
{
    public static readonly (string Symbol, string Color)[] Pairs =
    [
        ("??", "#FFFFC107"), 
        ("??", "#FFE91E63"), 
        ("??", "#FF9C27B0"), 
        ("??", "#FFFF5722"), 
        ("??", "#FF00BCD4"), 
        ("??", "#FF4CAF50"), 
        ("?", "#FFFF9800"), 
        ("??", "#FF2196F3"), 
    ];
}

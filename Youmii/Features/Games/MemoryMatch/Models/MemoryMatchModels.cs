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
        ("\U0001F31F", "#FFFFC107"),
        ("\U0001F496", "#FFE91E63"),
        ("\U0001F525", "#FF9C27B0"),
        ("\U0001F381", "#FFFF5722"),
        ("\U0001F319", "#FF00BCD4"),
        ("\U0001F340", "#FF4CAF50"),
        ("\U000026BD", "#FFFF9800"),
        ("\U0001F3B5", "#FF2196F3"),
    ];
}

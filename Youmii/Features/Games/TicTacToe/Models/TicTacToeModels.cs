namespace Youmii.Features.Games.TicTacToe.Models;



public enum TicTacToePlayer
{
    None,
    X,
    O
}



public enum TicTacToeGameState
{
    Playing,
    XWins,
    OWins,
    Draw
}



public sealed class TicTacToeCell
{
    public int Row { get; init; }
    public int Column { get; init; }
    public TicTacToePlayer Player { get; set; } = TicTacToePlayer.None;
    public bool IsWinningCell { get; set; }

    public string Symbol => Player switch
    {
        TicTacToePlayer.X => "X",
        TicTacToePlayer.O => "O",
        _ => string.Empty
    };
}

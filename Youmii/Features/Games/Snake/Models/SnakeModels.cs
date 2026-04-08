namespace Youmii.Features.Games.Snake.Models;



public enum SnakeDirection
{
    Up,
    Down,
    Left,
    Right
}



public readonly struct Position(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public static bool operator ==(Position a, Position b) => a.X == b.X && a.Y == b.Y;
    public static bool operator !=(Position a, Position b) => !(a == b);
    
    public override bool Equals(object? obj) => obj is Position p && this == p;
    public override int GetHashCode() => HashCode.Combine(X, Y);
}



public enum SnakeGameState
{
    Ready,
    Playing,
    GameOver
}

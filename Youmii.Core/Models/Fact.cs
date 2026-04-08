namespace Youmii.Core.Models;



public sealed class Fact
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}



public static class FactKeys
{
    public const string Name = "name";
    public const string Nickname = "nickname";
    public const string FavoriteColor = "favorite_color";
}

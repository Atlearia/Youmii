using Youmii.Core.Models;

namespace Youmii.Core.Interfaces;



public interface IGameService
{

    
    IReadOnlyList<GameInfo> GetAllGames();

    
    
    IReadOnlyList<GameInfo> GetGamesByCategory(string category);

    
    
    GameInfo? GetGameById(string gameId);

    
    
    Task<bool> LaunchGameAsync(string gameId);

    
    
    IReadOnlyList<string> GetCategories();
}

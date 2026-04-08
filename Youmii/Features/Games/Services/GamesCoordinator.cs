using System.Windows;
using Youmii.Core.Interfaces;
using Youmii.Core.Models;
using Youmii.Features.Games.Chess.ViewModels;
using Youmii.Features.Games.Chess.Views;
using Youmii.Features.Games.MemoryMatch.ViewModels;
using Youmii.Features.Games.MemoryMatch.Views;
using Youmii.Features.Games.Snake.ViewModels;
using Youmii.Features.Games.Snake.Views;
using Youmii.Features.Games.TicTacToe.ViewModels;
using Youmii.Features.Games.TicTacToe.Views;
using Youmii.Features.Games.ViewModels;
using Youmii.Features.Games.Views;

namespace Youmii.Features.Games.Services;



public sealed class GamesCoordinator
{
    private readonly GameService _gameService;

    public GamesCoordinator()
    {
        _gameService = new GameService();
    }

    

    public string? OpenGamesDialog()
    {
        var gamesVm = new GamesViewModel(_gameService);
        var gamesWindow = new GamesWindow();

        gamesWindow.Owner = Application.Current.MainWindow;
        
        gamesWindow.SetViewModel(gamesVm);

        string? selectedGameId = null;
        gamesVm.GameLaunched += (_, id) => selectedGameId = id;

        var result = gamesWindow.ShowDialog();

        if (result == true && !string.IsNullOrEmpty(selectedGameId))
        {
            LaunchGame(selectedGameId);
            return selectedGameId;
        }

        return null;
    }

    
    
    public void LaunchGame(string gameId)
    {
        switch (gameId)
        {
            case "chess":
                LaunchChess();
                break;
            case "tictactoe":
                LaunchTicTacToe();
                break;
            case "memory":
                LaunchMemoryMatch();
                break;
            case "snake":
                LaunchSnake();
                break;
            
            default:
                
                break;
        }
    }

    private static void LaunchChess()
    {
        var chessVm = new ChessGameViewModel();
        var chessWindow = new ChessGameWindow();
        chessWindow.SetViewModel(chessVm);
        chessWindow.Show();
    }

    private static void LaunchTicTacToe()
    {
        var vm = new TicTacToeViewModel();
        var window = new TicTacToeWindow();
        window.SetViewModel(vm);
        window.Show();
    }

    private static void LaunchMemoryMatch()
    {
        var vm = new MemoryMatchViewModel();
        var window = new MemoryMatchWindow();
        window.SetViewModel(vm);
        window.Show();
    }

    private static void LaunchSnake()
    {
        var vm = new SnakeViewModel();
        var window = new SnakeWindow();
        window.SetViewModel(vm);
        window.Show();
    }
}



public sealed class GameService : IGameService
{
    private readonly List<GameInfo> _games;

    public GameService()
    {
        _games = CreateDefaultGames();
    }

    public IReadOnlyList<GameInfo> GetAllGames() => _games;

    public IReadOnlyList<GameInfo> GetGamesByCategory(string category)
    {
        return _games.Where(g => g.Category == category).ToList();
    }

    public GameInfo? GetGameById(string gameId)
    {
        return _games.FirstOrDefault(g => g.Id == gameId);
    }

    public async Task<bool> LaunchGameAsync(string gameId)
    {
        var game = GetGameById(gameId);
        if (game?.IsAvailable != true) return false;

        await Task.CompletedTask;
        return true;
    }

    public IReadOnlyList<string> GetCategories()
    {
        return _games.Select(g => g.Category).Distinct().ToList();
    }

    private static List<GameInfo> CreateDefaultGames()
    {
        return new List<GameInfo>
        {
            
            new()
            {
                Id = "chess",
                Name = "Chess",
                Description = "Classic strategy board game",
                Icon = "\u265E", 
                Category = "Board",
                IsAvailable = true,
                Difficulty = 4,
                AccentColor = "#FF9C27B0"
            },
            new()
            {
                Id = "tictactoe",
                Name = "Tic Tac Toe",
                Description = "Quick and easy classic",
                Icon = "#",
                Category = "Board",
                IsAvailable = true,
                Difficulty = 1,
                AccentColor = "#FF2196F3"
            },
            new()
            {
                Id = "memory",
                Name = "Memory Match",
                Description = "Test your memory!",
                Icon = "\u2665", 
                Category = "Puzzle",
                IsAvailable = true,
                Difficulty = 2,
                AccentColor = "#FFFF5722"
            },
            new()
            {
                Id = "snake",
                Name = "Snake",
                Description = "Classic arcade game",
                Icon = "~",
                Category = "Arcade",
                IsAvailable = true,
                Difficulty = 2,
                AccentColor = "#FF8BC34A"
            },

            new()
            {
                Id = "checkers",
                Name = "Checkers",
                Description = "Simple and fun board game",
                Icon = "\u25CF", 
                Category = "Board",
                IsAvailable = false,
                Difficulty = 2,
                AccentColor = "#FFE91E63"
            },
            new()
            {
                Id = "sudoku",
                Name = "Sudoku",
                Description = "Number puzzle challenge",
                Icon = "9",
                Category = "Puzzle",
                IsAvailable = false,
                Difficulty = 3,
                AccentColor = "#FF4CAF50"
            },
            new()
            {
                Id = "solitaire",
                Name = "Solitaire",
                Description = "Classic card game",
                Icon = "\u2660", 
                Category = "Card",
                IsAvailable = false,
                Difficulty = 2,
                AccentColor = "#FF00BCD4"
            },
            new()
            {
                Id = "breakout",
                Name = "Breakout",
                Description = "Brick breaking fun",
                Icon = "\u25A0", 
                Category = "Arcade",
                IsAvailable = false,
                Difficulty = 3,
                AccentColor = "#FFFFC107"
            }
        };
    }
}

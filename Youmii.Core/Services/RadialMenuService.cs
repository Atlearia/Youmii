using Youmii.Core.Interfaces;
using Youmii.Core.Models;

namespace Youmii.Core.Services;



public sealed class RadialMenuService : IRadialMenuService
{
    private readonly List<RadialMenuItem> _menuItems;
    private readonly Dictionary<string, Func<Task<bool>>> _actions;

    public RadialMenuService()
    {
        _actions = new Dictionary<string, Func<Task<bool>>>();
        _menuItems = CreateDefaultMenuItems();
    }

    public IReadOnlyList<RadialMenuItem> GetMenuItems() => _menuItems;

    public async Task<bool> ExecuteMenuItemAsync(string itemId)
    {
        if (_actions.TryGetValue(itemId, out var action))
        {
            return await action();
        }

        return await Task.FromResult(true);
    }

    
    
    public void RegisterAction(string itemId, Func<Task<bool>> action)
    {
        _actions[itemId] = action;
    }

    private static List<RadialMenuItem> CreateDefaultMenuItems()
    {
        var items = new List<RadialMenuItem>
        {
            new() { Id = "chat", Icon = "\U0001F4AC", Label = "Chat" },
            new() { Id = "settings", Icon = "\u2699\uFE0F", Label = "Settings" },
            new() { Id = "bounds", Icon = "\U0001F4D0", Label = "Bounds" },
            new() { Id = "music", Icon = "\U0001F3B5", Label = "Music" },
            new() { Id = "games", Icon = "\U0001F3AE", Label = "Games" },
            new() { Id = "sleep", Icon = "\U0001F4A4", Label = "Sleep" },
        };

        var angleStep = 360.0 / items.Count;
        for (int i = 0; i < items.Count; i++)
        {
            
            items[i].Angle = -90 + (i * angleStep);
        }

        return items;
    }
}

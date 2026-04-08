using Youmii.Core.Models;

namespace Youmii.Core.Interfaces;



public interface IRadialMenuService
{

    
    IReadOnlyList<RadialMenuItem> GetMenuItems();

    

    
    Task<bool> ExecuteMenuItemAsync(string itemId);
}

using System.Collections.ObjectModel;
using System.Windows.Input;
using Youmii.Core.Interfaces;
using Youmii.Core.Models;

namespace Youmii.ViewModels;



public sealed class RadialMenuViewModel : ViewModelBase
{
    private readonly IRadialMenuService _menuService;
    private bool _isVisible;
    private RadialMenuItem? _selectedItem;
    private double _positionX;
    private double _positionY;

    public RadialMenuViewModel(IRadialMenuService menuService)
    {
        _menuService = menuService ?? throw new ArgumentNullException(nameof(menuService));
        
        MenuItems = new ObservableCollection<RadialMenuItemViewModel>();
        LoadMenuItems();

        SelectItemCommand = new RelayCommand<string>(SelectItem);
        CloseMenuCommand = new RelayCommand(CloseMenu);
    }

    
    
    public bool IsVisible
    {
        get => _isVisible;
        set => SetProperty(ref _isVisible, value);
    }

    
    
    public double PositionX
    {
        get => _positionX;
        set => SetProperty(ref _positionX, value);
    }

    
    
    public double PositionY
    {
        get => _positionY;
        set => SetProperty(ref _positionY, value);
    }

    
    
    public RadialMenuItem? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value);
    }

    
    
    public ObservableCollection<RadialMenuItemViewModel> MenuItems { get; }

    
    
    public double Radius => 80;

    
    
    public ICommand SelectItemCommand { get; }

    
    
    public ICommand CloseMenuCommand { get; }

    
    
    public event EventHandler<RadialMenuItem>? ItemSelected;

    
    
    public event EventHandler? MenuClosed;

    
    
    public void ShowAt(double x, double y)
    {
        PositionX = x;
        PositionY = y;
        IsVisible = true;
    }

    
    
    public void Hide()
    {
        if (IsVisible)
        {
            IsVisible = false;
            MenuClosed?.Invoke(this, EventArgs.Empty);
        }
    }

    
    
    public void ToggleAt(double x, double y)
    {
        if (IsVisible)
        {
            Hide();
        }
        else
        {
            ShowAt(x, y);
        }
    }

    private void LoadMenuItems()
    {
        MenuItems.Clear();
        var items = _menuService.GetMenuItems();
        
        foreach (var item in items)
        {
            MenuItems.Add(new RadialMenuItemViewModel(item, Radius));
        }
    }

    private void SelectItem(string? itemId)
    {
        if (string.IsNullOrEmpty(itemId)) return;

        var itemVm = MenuItems.FirstOrDefault(m => m.Item.Id == itemId);
        if (itemVm != null)
        {
            SelectedItem = itemVm.Item;
            ItemSelected?.Invoke(this, itemVm.Item);

            _ = _menuService.ExecuteMenuItemAsync(itemId);
        }

        IsVisible = false;
    }

    private void CloseMenu()
    {
        Hide();
    }
}



public sealed class RadialMenuItemViewModel : ViewModelBase
{
    public RadialMenuItemViewModel(RadialMenuItem item, double radius)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));

        var angleRad = item.Angle * Math.PI / 180.0;
        X = Math.Cos(angleRad) * radius;
        Y = Math.Sin(angleRad) * radius;
    }

    
    
    public RadialMenuItem Item { get; }

    
    
    public double X { get; }

    
    
    public double Y { get; }
}

using System.Windows;
using System.Windows.Input;
using Youmii.Features.Games.ViewModels;

namespace Youmii.Features.Games.Views;



public partial class GamesWindow : Window
{
    public GamesWindow()
    {
        InitializeComponent();
    }

    
    
    public void SetViewModel(GamesViewModel viewModel)
    {
        DataContext = viewModel;
        viewModel.GameLaunched += OnGameLaunched;
    }

    private void OnGameLaunched(object? sender, string gameId)
    {
        DialogResult = true;
        Close();
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        if (DataContext is GamesViewModel viewModel)
        {
            viewModel.GameLaunched -= OnGameLaunched;
        }
        base.OnClosed(e);
    }
}

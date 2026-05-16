using System.Windows;
using System.Windows.Input;
using Youmii.Features.Games.Chess.ViewModels;

namespace Youmii.Features.Games.Chess.Views;



public partial class ChessGameWindow : Window
{
    public ChessGameWindow()
    {
        InitializeComponent();
    }

    
    
    public void SetViewModel(ChessGameViewModel viewModel)
    {
        DataContext = viewModel;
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
        Close();
    }
}

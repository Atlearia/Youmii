using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using Youmii.Behaviors;
using Youmii.Features.ScreenBounds.Views;
using Youmii.ViewModels;

namespace Youmii
{

    
    public partial class MainWindow : Window
    {
        private Storyboard? _characterDimIn;
        private Storyboard? _characterDimOut;
        private bool _isRadialMenuHeld;
        private WindowInertiaBehavior? _inertiaBehavior;
        private bool _isDragging;

        public MainWindow()
        {
            InitializeComponent();

            Loaded += OnWindowLoaded;
        }

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            Left = (screenWidth - Width) / 2;
            Top = 50;

            _characterDimIn = (Storyboard)FindResource("CharacterDimIn");
            _characterDimOut = (Storyboard)FindResource("CharacterDimOut");

            _inertiaBehavior = new WindowInertiaBehavior(this);
            _inertiaBehavior.BoundaryCollision += OnBoundaryCollision;

            if (DataContext is MainViewModel vm)
            {
                
                _inertiaBehavior.SetCharacterScale(vm.CharacterScale);

                ApplyScreenBoundsFromSettings(vm);
                
                if (vm.IsInputVisible)
                {
                    InputTextBox.Focus();
                }

                vm.PropertyChanged += OnViewModelPropertyChanged;

                vm.RadialMenu.ItemSelected += OnRadialMenuItemSelected;
                vm.RadialMenu.MenuClosed += OnRadialMenuClosed;

                vm.SetBoundsRequested += OnSetBoundsRequested;
            }
        }

        private void ApplyScreenBoundsFromSettings(MainViewModel vm)
        {
            var (enabled, left, top, right, bottom) = vm.GetScreenBoundsSettings();
            _inertiaBehavior?.SetCustomBounds(enabled, left, top, right, bottom);
        }

        private void OnSetBoundsRequested(object? sender, EventArgs e)
        {
            
            var wasVisible = Visibility;
            Visibility = Visibility.Hidden;

            var overlay = new ScreenBoundsOverlay();
            var result = overlay.ShowDialog();

            Visibility = wasVisible;

            if (result == true && overlay.IsConfirmed && DataContext is MainViewModel vm)
            {
                var bounds = overlay.SelectedBounds;

                
                var left = bounds.Left;
                var top = bounds.Top;
                var right = bounds.Left + bounds.Width;
                var bottom = bounds.Top + bounds.Height;

                System.Diagnostics.Debug.WriteLine($"Captured bounds: L={left}, T={top}, R={right}, B={bottom}");

                _ = vm.SaveScreenBoundsAsync(left, top, right, bottom);

                _inertiaBehavior?.SetCustomBounds(true, left, top, right, bottom);

                if (DataContext is MainViewModel vm2)
                {
                    
                }
            }
            
        }

        private void OnBoundaryCollision(object? sender, EventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.ShowOuchMessage();
            }
        }

        private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (sender is not MainViewModel vm) return;
            
            if (e.PropertyName == nameof(MainViewModel.IsCharacterDimmed))
            {
                AnimateCharacterDim(vm.IsCharacterDimmed);
            }
            else if (e.PropertyName == nameof(MainViewModel.CharacterScale))
            {
                
                _inertiaBehavior?.SetCharacterScale(vm.CharacterScale);
            }
        }

        private void OnRadialMenuItemSelected(object? sender, Core.Models.RadialMenuItem item)
        {
            
            if (DataContext is MainViewModel vm)
            {
                vm.IsCharacterDimmed = false;
                vm.HandleRadialMenuItemSelected(item);
            }
            _isRadialMenuHeld = false;
            RadialMenuCanvas.IsHitTestVisible = false;
        }

        private void OnRadialMenuClosed(object? sender, EventArgs e)
        {
            
            if (DataContext is MainViewModel vm)
            {
                vm.IsCharacterDimmed = false;
            }
            _isRadialMenuHeld = false;
            RadialMenuCanvas.IsHitTestVisible = false;
        }

        private void AnimateCharacterDim(bool isDimmed)
        {
            if (DataContext is not MainViewModel vm)
                return;
                
            if (isDimmed)
            {
                _characterDimIn?.Begin(CharacterImage);
            }
            else
            {
                
                var targetOpacity = vm.CharacterOpacity;

                if (_characterDimOut != null)
                {
                    var animation = _characterDimOut.Children[0] as DoubleAnimation;
                    if (animation != null)
                    {
                        animation.To = targetOpacity;
                    }
                    _characterDimOut.Begin(CharacterImage);
                }
            }
        }

        #region Left-Click Drag

        private double _dragDpiScale = 1.0;

        private void Character_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.ResetIdleTimer();
            }

            int screenPixels = GetSystemMetrics(0); 
            _dragDpiScale = screenPixels / SystemParameters.PrimaryScreenWidth;

            _isDragging = true;
            CharacterBorder.CaptureMouse();

            var mouseInWindow = e.GetPosition(this);
            var screenPos = new Point(
                (Left + mouseInWindow.X) * _dragDpiScale, 
                (Top + mouseInWindow.Y) * _dragDpiScale);
            _inertiaBehavior?.StartDrag(screenPos);
            
            e.Handled = true;
        }

        private void Character_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging || _inertiaBehavior == null) return;

            var mouseInWindow = e.GetPosition(this);
            var screenPos = new Point(
                (Left + mouseInWindow.X) * _dragDpiScale, 
                (Top + mouseInWindow.Y) * _dragDpiScale);
            _inertiaBehavior.UpdateDrag(screenPos);
        }

        private void Character_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDragging) return;
            
            _isDragging = false;
            CharacterBorder.ReleaseMouseCapture();

            _inertiaBehavior?.EndDrag();
            
            e.Handled = true;
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);

        #endregion

        #region Right-Click Radial Menu

        private void Character_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                
                vm.ResetIdleTimer();

                var cursorPosition = e.GetPosition(this);

                Canvas.SetLeft(RadialMenu, cursorPosition.X);
                Canvas.SetTop(RadialMenu, cursorPosition.Y);

                vm.RadialMenu.ShowAt(cursorPosition.X, cursorPosition.Y);
                vm.IsCharacterDimmed = true;
                _isRadialMenuHeld = true;

                RadialMenuCanvas.IsHitTestVisible = true;

                CharacterBorder.CaptureMouse();
                
                e.Handled = true;
            }
        }

        private void Character_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm && _isRadialMenuHeld)
            {
                
                CharacterBorder.ReleaseMouseCapture();

                var cursorPosition = e.GetPosition(RadialMenu);
                var hitElement = RadialMenu.InputHitTest(cursorPosition) as DependencyObject;

                Button? menuButton = null;
                while (hitElement != null)
                {
                    if (hitElement is Button btn)
                    {
                        menuButton = btn;
                        break;
                    }
                    hitElement = System.Windows.Media.VisualTreeHelper.GetParent(hitElement);
                }

                if (menuButton != null && menuButton.Command != null && menuButton.Command.CanExecute(menuButton.CommandParameter))
                {
                    
                    menuButton.Command.Execute(menuButton.CommandParameter);
                }
                else
                {
                    
                    vm.RadialMenu.Hide();
                }

                e.Handled = true;
            }
        }

        #endregion

        private void InputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is MainViewModel vm)
            {
                if (vm.SendCommand.CanExecute(null))
                {
                    vm.SendCommand.Execute(null);
                }
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                if (DataContext is MainViewModel vm2)
                {
                    vm2.IsInputVisible = false;
                }
                e.Handled = true;
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            
            if (e.Key == Key.Y && 
                Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
            {
                if (DataContext is MainViewModel vm)
                {
                    vm.ToggleOverlayCommand.Execute(null);
                }
                e.Handled = true;
            }
            
            else if (e.Key == Key.Escape && DataContext is MainViewModel vm2 && vm2.RadialMenu.IsVisible)
            {
                vm2.RadialMenu.Hide();
                e.Handled = true;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.PropertyChanged -= OnViewModelPropertyChanged;
                vm.RadialMenu.ItemSelected -= OnRadialMenuItemSelected;
                vm.RadialMenu.MenuClosed -= OnRadialMenuClosed;
                vm.SetBoundsRequested -= OnSetBoundsRequested;
                vm.Dispose();
            }

            if (_inertiaBehavior != null)
            {
                _inertiaBehavior.BoundaryCollision -= OnBoundaryCollision;
                _inertiaBehavior.Dispose();
                _inertiaBehavior = null;
            }
            
            base.OnClosed(e);
        }
    }
}
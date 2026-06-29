using System.Diagnostics;
using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;

using Microsoft.Extensions.DependencyInjection;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using Wazhechin.Desktop.Views.Dialogs;
using Wazhechin.ViewModel.Service;
using  Wazhechin.ViewModel.ViewModels.Account;

namespace Wazhechin.Desktop.Views.Account
{
    public partial class AuthenticationWindow : MetroWindow
    {
        private readonly AuthenticationViewModel _viewModel;
        private readonly IServiceProvider _serviceProvider;

        public AuthenticationWindow(AuthenticationViewModel  viewModel,IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _serviceProvider = serviceProvider;
            DataContext = _viewModel;

            Loaded+= Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is AuthenticationViewModel vm)
            {
                LoginPasswordBox.PasswordChanged += (s, args) => vm.Password = LoginPasswordBox.Password;
                RegisterPasswordBox.PasswordChanged += (s, args) => vm.Password = RegisterPasswordBox.Password;
                RegisterConfirmPasswordBox.PasswordChanged += (s, args) => vm.ConfirmPassword = RegisterConfirmPasswordBox.Password;
                vm.OnAuthenticationResult += Vm_OnAuthenticationResult;
            }
        }

        private void Vm_OnAuthenticationResult(bool obj)
        {
            if (obj is bool t and true)
            {
                var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
                mainWindow.Show();
                this.Close();
            }
        }
        private void SwitchToLoginStateInViewModel()
        {
            _viewModel.IsRegisterMode = !_viewModel.IsRegisterMode;
        }
        #region Ui


        private void SwitchToRegister(object sender, RoutedEventArgs e)
        {
            SwitchToLoginStateInViewModel();
            FadePanels(LoginPanel, RegisterPanel, LoginScale, RegisterScale, LoginBlur, RegisterBlur);
        }

        

        private void SwitchToLogin(object sender, RoutedEventArgs e)
        {
            FadePanels(RegisterPanel, LoginPanel, RegisterScale, LoginScale, RegisterBlur, LoginBlur);
            SwitchToLoginStateInViewModel();
        }
        private void FadePanels(Grid from, Grid to, ScaleTransform scaleOut, ScaleTransform scaleIn, BlurEffect blurOut, BlurEffect blurIn)
        {
            // Fade out
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(300));
            var scaleAnimOut = new DoubleAnimation(1, 0.9, TimeSpan.FromMilliseconds(300));
            var blurAnimOut = new DoubleAnimation(0, 10, TimeSpan.FromMilliseconds(300));

            fadeOut.Completed += (s, _) =>
            {
                from.Visibility = Visibility.Collapsed;

                to.Visibility = Visibility.Visible;

                // Fade in
                var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
                var scaleAnimIn = new DoubleAnimation(0.9, 1, TimeSpan.FromMilliseconds(300));
                var blurAnimIn = new DoubleAnimation(10, 0, TimeSpan.FromMilliseconds(300));

                to.BeginAnimation(OpacityProperty, fadeIn);
                scaleIn.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimIn);
                scaleIn.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimIn);
                blurIn.BeginAnimation(BlurEffect.RadiusProperty, blurAnimIn);
            };

            from.BeginAnimation(OpacityProperty, fadeOut);
            scaleOut.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimOut);
            scaleOut.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimOut);
            blurOut.BeginAnimation(BlurEffect.RadiusProperty, blurAnimOut);
        }

        #endregion

        private void UIElement_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e) 
	        => DragMove();
    }
}

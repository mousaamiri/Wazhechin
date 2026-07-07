using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using System.Windows;
using Wazhechin.Desktop.Vm;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Interfaces;

namespace Wazhechin.Desktop.Views
{
    public partial class MainWindow : MetroWindow
    {
        private bool _shutdown = false;
        private MainWindowViewModel _viewModel;

        public MainWindow(
            IMainViewModel mainViewModel,
            IDashboardService dashboardService,
            IAuthService authService)
        {
            InitializeComponent();
            _viewModel = new MainWindowViewModel(mainViewModel, dashboardService, authService);
            DataContext = _viewModel;
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _viewModel.IsLoading = true;
                // Keep loading on the UI (Dispatcher) thread. The service calls are already
                // async (EF Core), so they don't block the UI, and any ObservableCollection
                // bound to the UI (e.g. the dashboard DataGrid) must only be mutated here.
                // Wrapping this in Task.Run pushed the collection updates onto a background
                // thread and caused the "CollectionView does not support changes ... from a
                // different thread" crash.
                await Task.Delay(1000);
                await _viewModel.MainViewModel.LoadAsync();
                await _viewModel.LoadEntityStatsAsync();
            }
            catch (Exception ex)
            {
                await ShowErrorDialog("خطای بحرانی", $"در برنامه یک خطای بحرانی رخ داده است . متن خطا : {ex.Message}");
            }
            finally
            {
                _viewModel.IsLoading = false;
            }
        }

        private void LaunchGitHubSite(object sender, RoutedEventArgs e)
        {
            // Launch the GitHub site...
        }

        private void DeployCupCakes(object sender, RoutedEventArgs e)
        {
            // deploy some CupCakes...
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            //_viewModel.MainViewModel.JustDebug();
        }

        private void MetroWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (e.Cancel)
            {
                return;
            }

            if (this._viewModel.QuitConfirmationEnabled
                && this._shutdown == false)
            {
                e.Cancel = true;

                // We have to delay the execution through BeginInvoke to prevent potential re-entrancy
                this.Dispatcher.BeginInvoke(new Action(async () => await this.ConfirmShutdown()));
            }
            else
            {
                //this.flyoutDemo?.Dispose();

                //this._viewModel.Dispose();
                //this.Close();
            }
        }
        private async Task ConfirmShutdown()
        {
            var mySettings = new MetroDialogSettings
            {
                NegativeButtonText = "بله ، خارج شو",
                AffirmativeButtonText = "خیر، لغو",

                AnimateShow = true,
                AnimateHide = false,
            };

            var result = await this.ShowMessageAsync("بستن برنامه؟ ",
                "آیا مطمئن هستید که میخواهید از برنامه خارج شوید؟ ",
                MessageDialogStyle.AffirmativeAndNegative,
                mySettings);

            this._shutdown = result == MessageDialogResult.Negative;

            if (this._shutdown)
            {
                Application.Current.Shutdown();
            }
        }
        private async Task ShowErrorDialog(string title, string message)
        {
            var mySettings = new MetroDialogSettings
            {
                NegativeButtonText = "باشه",
                AnimateShow = true,
                AnimateHide = false,
            };
            await this.ShowMessageAsync(title, message, MessageDialogStyle.Affirmative, mySettings);
        }
    }
}

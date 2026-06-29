using MahApps.Metro.Controls.Dialogs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using System.Windows.Threading;
using Wazhechin.Desktop.Services;
using Wazhechin.Desktop.Views;
using Wazhechin.Desktop.Views.Account;
using Wazhechin.Infra.DependencyInjection;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.DI;
using Wazhechin.ViewModel.Service;

namespace Wazhechin.Desktop
{
    public partial class App
    {
        private IHost _host;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            //try
            //{
            var builder = new HostApplicationBuilder(e.Args);
            builder.Configuration.AddJsonFile("appsettings.json");
            
            builder.Services.DefaultDependencyConfig(builder.Configuration);
            builder.Services.AddViewModelLayerServices();
            builder.Services.AddSingleton<MainWindow>();
            builder.Services.AddSingleton<AuthenticationWindow>();
            // Dialog service
            builder.Services.AddTransient<IDialogCoordinator, DialogCoordinator>();
            builder.Services.AddTransient<IAppDialogService, AppDialogService>();
            builder.Services.AddTransient<IWindowDialogService, WindowDialogService>();
            builder.Services.AddTransient<IMessageService, MessageService>();

            _host = builder.Build();

            await Initialize(_host);

            var mainWindow = _host.Services.GetRequiredService<AuthenticationWindow>();
            mainWindow.Show();
            await _host.StartAsync();

            //}
            //catch (Exception ex)
            //{
            //	MessageBox.Show($"خطا در راه‌اندازی برنامه: {ex.Message}", "خطا", MessageBoxButton.OK, MessageBoxImage.Error);
            //	//Environment.Exit(1);
            //}
        }

        private async Task Initialize(IHost app)
        {
            using var scope = app.Services.CreateScope();
            var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
            await authService.EnsureAdminUserAsync();
        }
        // /// <summary>
        // /// Gets services.
        // /// </summary>
        // public static IServiceProvider Services => _host.Services;

        /// <summary>
        /// Occurs when the application is loading.
        /// </summary>
        private async void OnStartup(object sender, StartupEventArgs e)
        {
            await _host.StartAsync();
        }

        /// <summary>
        /// Occurs when the application is closing.
        /// </summary>
        private async void OnExit(object sender, ExitEventArgs e)
        {
            await _host.StopAsync();

            _host.Dispose();
        }

        /// <summary>
        /// Occurs when an exception is thrown by an application but not handled.
        /// </summary>
        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            // For more info see https://docs.microsoft.com/en-us/dotnet/api/system.windows.application.dispatcherunhandledexception?view=windowsdesktop-6.0
        }
    }


}
//public static class ServiceCollectionExtensions
//{
//    /// <summary>
//    /// Adds the services necessary for page navigation within a WPF UI NavigationView.
//    /// </summary>
//    /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
//    /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
//    public static IServiceCollection AddNavigationViewPageProvider(this IServiceCollection services)
//    {
//        _ = services.AddSingleton<INavigationViewPageProvider, DependencyInjectionNavigationViewPageProvider>();

//        return services;
//    }
//}

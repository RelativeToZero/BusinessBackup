
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using System;
using System.Threading.Tasks;
using VaultBridge.Client.Services;
using VaultBridge.Client.ViewModels;
using VaultBridge.Client.Views;

namespace VaultBridge.Client;

public partial class App : Application
{
    private readonly LoginService loginService = new LoginService();

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override async void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var splashScreenVM = new MainViewModel();

            var splashScreen = new MainWindow
            {
                DataContext = splashScreenVM,
            };

            desktop.MainWindow = splashScreen;
            splashScreen.Show();

            bool serverFound = false;

            try
            {
                // Initialize SambaScan

                splashScreenVM.StartupMessage =
                    "Connecting to Backup Server...";

                var sambaScanService = new SambaScanService();

                // Run SambaScan

                splashScreenVM.StartupMessage =
                    "Searching for Samba Server...";

                string scanResults =
                    await sambaScanService.RunScanAsync();

                // Samba server successfully discovered

                serverFound = true;

                splashScreenVM.StartupMessage =
                    "Samba Server Found!";
            }

            catch (Exception ex)
            {
                splashScreenVM.StartupMessage =
                    $"Error: {ex.Message}";

                await Task.Delay(10000);

                desktop.Shutdown(1);
                return;
            }


            if (serverFound)
            {
                await Task.Delay(1000);

                splashScreenVM.StartupMessage =
                    "Loading Login...";

                var loginViewModel = new LoginViewModel(loginService);

                var loginWindow = new LoginView
                {
                    DataContext = loginViewModel,
                };

                // Listen for successful login.
                loginViewModel.LoginSucceeded += role =>
                {
                    Window? dashboardWindow = role.ToLowerInvariant() switch
                    {
                        //"admin" => new AdminDashboardView(),
                        //"user" => new UserDashboardView(),
                        _ => null
                    };

                    if (dashboardWindow == null)
                    {
                        loginViewModel.ErrorMessage = "Invalid user role.";
                        return;
                    }

                    desktop.MainWindow = dashboardWindow;
                    dashboardWindow.Show();

                    loginWindow.Close();
                };

                desktop.MainWindow = loginWindow;
                loginWindow.Show();

                splashScreen.Close();
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}

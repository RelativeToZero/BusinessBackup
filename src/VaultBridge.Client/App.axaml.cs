using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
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

            try {

                // Code to check for server (SIMULATED)

                splashScreenVM.StartupMessage = "Searching for Server...";
                await Task.Delay(1000); // Simulate some work being done
                splashScreenVM.StartupMessage = "Connecting to Server...";
                await Task.Delay(1000); // Simulate some work being done

            }
            catch (TaskCanceledException)
            {
                splashScreen.Close();
                return;
            }

            var loginWindow = new LoginView
            {
               DataContext = new LoginViewModel(loginService),
            };
            desktop.MainWindow = loginWindow;
            loginWindow.Show();

            splashScreen.Close();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
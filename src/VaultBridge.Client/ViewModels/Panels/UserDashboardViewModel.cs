using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.ViewModels.Panels;

public partial class UserDashboardViewModel : ViewModelBase
{
    public AuthenticatedUser CurrentUser { get; }

    public string UserName => CurrentUser.Username;

    [ObservableProperty]
    private string _statusMessage = "Welcome to VaultBridge.";

    public UserDashboardViewModel(AuthenticatedUser user)
    {
        CurrentUser = user;
    }

    [RelayCommand]
    private void ViewBackups()
    {
        StatusMessage = "Opening backup management...";
    }

    [RelayCommand]
    private void RestoreFiles()
    {
        StatusMessage = "Opening file restoration...";
    }

    [RelayCommand]
    private void ViewStorage()
    {
        StatusMessage = "Viewing storage information...";
    }

    [RelayCommand]
    private void Settings()
    {
        StatusMessage = "Opening user settings...";
    }
}
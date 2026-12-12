using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.ViewModels.Panels;

public partial class AdminDashboardViewModel : ViewModelBase
{
    public AuthenticatedUser CurrentUser { get; }

    public string UserName => CurrentUser.Username;

    [ObservableProperty]
    private string _statusMessage = "Administrator dashboard ready.";

    public AdminDashboardViewModel(AuthenticatedUser user)
    {
        CurrentUser = user;
    }

    [RelayCommand]
    private void ManageUsers()
    {
        StatusMessage = "Opening user management...";
    }

    [RelayCommand]
    private void ManageBackups()
    {
        StatusMessage = "Opening backup administration...";
    }

    [RelayCommand]
    private void SambaScan()
    {
        StatusMessage = "Samba scanning requested...";
    }

    [RelayCommand]
    private void SystemSettings()
    {
        StatusMessage = "Opening system settings...";
    }
}
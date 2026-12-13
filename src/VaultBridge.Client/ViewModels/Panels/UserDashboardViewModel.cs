using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VaultBridge.Client.Models;
using System.Threading.Tasks;

namespace VaultBridge.Client.ViewModels.Panels;

public partial class UserDashboardViewModel : ViewModelBase
{
    public AuthenticatedUser CurrentUser { get; }

    public string UserName => CurrentUser.Username;

    [ObservableProperty]
    private string _statusMessage = "Welcome to VaultBridge.";

    [ObservableProperty]
    private ServiceScheduleViewModel? _schedulePanel;

    [ObservableProperty]
    private bool _isScheduleVisible;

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
    private async Task Settings()
    {
        await OpenSchedule(false);
    }

    [RelayCommand]
    private async Task ViewStorage()
    {
        await OpenSchedule(true);
    }

    private async Task OpenSchedule(bool focusFiles)
    {
        SchedulePanel = new ServiceScheduleViewModel(CurrentUser);

        await SchedulePanel.InitializeAsync();

        SchedulePanel.FocusFilesRequested = focusFiles;

        IsScheduleVisible = true;

        StatusMessage = focusFiles
            ? "Managing additional backup files."
            : "Editing backup configuration.";
    }

    [RelayCommand]
    private void ReturnToDashboard()
    {
        IsScheduleVisible = false;
        StatusMessage = "Welcome to VaultBridge.";
    }
}

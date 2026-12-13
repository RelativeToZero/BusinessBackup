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

    private void OpenSchedule(bool focusFiles)
    {
        // Reuse the existing editor to preserve selections.
        SchedulePanel ??= new ServiceScheduleViewModel(CurrentUser);

        IsScheduleVisible = true;

        SchedulePanel.FocusFilesRequested = focusFiles;

        StatusMessage = focusFiles
            ? "Managing additional backup files."
            : "Editing backup configuration.";
    }

    [RelayCommand]
    private void ViewStorage()
    {
        OpenSchedule(true);
    }

    [RelayCommand]
    private void Settings()
    {
        OpenSchedule(false);
    }

    [RelayCommand]
    private void ReturnToDashboard()
    {
        IsScheduleVisible = false;
        StatusMessage = "Welcome to VaultBridge.";
    }
}

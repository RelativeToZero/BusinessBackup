using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.ViewModels.Panels;

public partial class UserDashboardViewModel : ViewModelBase
{
    private const string BackupSchedulerScriptName = "backupscheduler.bat";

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
    private async Task ManualBackup()
    {
        if (!OperatingSystem.IsWindows())
        {
            StatusMessage = $"Running {BackupSchedulerScriptName} is only supported on Windows.";
            return;
        }

        string? scriptPath = ResolveBackupSchedulerPath();
        if (scriptPath is null)
        {
            StatusMessage =
                $"Could not find {BackupSchedulerScriptName} in {AppContext.BaseDirectory}.";
            return;
        }

        StatusMessage = $"Running {BackupSchedulerScriptName}...";

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                WorkingDirectory = Path.GetDirectoryName(scriptPath) ?? AppContext.BaseDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            startInfo.ArgumentList.Add("/c");
            startInfo.ArgumentList.Add(scriptPath);

            using var process = Process.Start(startInfo);
            if (process is null)
            {
                StatusMessage = $"Failed to start {BackupSchedulerScriptName}.";
                return;
            }

            Task<string> outputTask = process.StandardOutput.ReadToEndAsync();
            Task<string> errorTask = process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            string output = (await outputTask).Trim();
            string error = (await errorTask).Trim();

            if (process.ExitCode == 0)
            {
                StatusMessage = string.IsNullOrWhiteSpace(output)
                    ? $"{BackupSchedulerScriptName} completed successfully."
                    : $"{BackupSchedulerScriptName} completed: {output}";
            }
            else
            {
                string details = !string.IsNullOrWhiteSpace(error) ? error : output;
                StatusMessage = string.IsNullOrWhiteSpace(details)
                    ? $"{BackupSchedulerScriptName} exited with code {process.ExitCode}."
                    : $"{BackupSchedulerScriptName} failed (exit code {process.ExitCode}): {details}";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Failed to run {BackupSchedulerScriptName}: {ex.Message}";
        }
    }

    private static string? ResolveBackupSchedulerPath()
    {
        string[] candidatePaths =
        [
            Path.Combine(AppContext.BaseDirectory, BackupSchedulerScriptName),
            Path.Combine(AppContext.BaseDirectory, "Scripts", BackupSchedulerScriptName),
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "VaultBridge",
                BackupSchedulerScriptName)
        ];

        foreach (string path in candidatePaths)
        {
            if (File.Exists(path))
                return path;
        }

        return null;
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

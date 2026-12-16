
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using VaultBridge.Client.Models;
using VaultBridge.Client.Services;

namespace VaultBridge.Client.ViewModels.Panels;

public partial class ServiceScheduleViewModel : ViewModelBase
{
    public AuthenticatedUser CurrentUser { get; }

    private readonly ServiceScheduleService _scheduleService;

    public ObservableCollection<string> IncludedFiles { get; } = new();

    public ObservableCollection<DayOfWeek> Days { get; } =
        new(Enum.GetValues<DayOfWeek>());

    public ObservableCollection<ScheduleFrequency> Frequencies { get; } =
        new(Enum.GetValues<ScheduleFrequency>());

    [ObservableProperty]
    private string _timeOfDayText = "02:00";

    [ObservableProperty]
    private DayOfWeek _selectedDay = DayOfWeek.Monday;

    [ObservableProperty]
    private ScheduleFrequency _selectedFrequency =
        ScheduleFrequency.Daily;

    [ObservableProperty]
    private string _statusMessage =
        "Configure when VaultBridge should execute its scheduled service.";

    [ObservableProperty]
    private bool _isBusy;

    public bool CanEdit => !IsBusy;

    public bool IsDaySelectionEnabled =>
        SelectedFrequency != ScheduleFrequency.Daily;

    public bool FocusFilesRequested { get; set; }

    public ServiceScheduleViewModel(AuthenticatedUser user)
    {
        CurrentUser = user ??
            throw new ArgumentNullException(nameof(user));

        _scheduleService = new ServiceScheduleService();
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;

        try
        {
            var config =
                await _scheduleService.LoadConfigurationAsync();

            ApplyConfiguration(config);

            StatusMessage = "Configuration loaded.";
        }
        catch (Exception ex)
        {
            StatusMessage =
                $"Unable to load configuration: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyConfiguration(ScheduledBackupConfig config)
    {
        if (Enum.TryParse<ScheduleFrequency>(
            config.Frequency, true, out var frequency))
        {
            SelectedFrequency = frequency;
        }

        if (TimeOnly.TryParseExact(
            config.Time,
            "HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var time))
        {
            TimeOfDayText = time.ToString("HH:mm");
        }

        if (Enum.TryParse<DayOfWeek>(
            config.Day, true, out var day))
        {
            SelectedDay = day;
        }

        IncludedFiles.Clear();

        if (config.IncludedFiles != null)
        {
            foreach (var file in config.IncludedFiles)
                IncludedFiles.Add(file);
        }
    }

    partial void OnSelectedFrequencyChanged(
        ScheduleFrequency value)
    {
        OnPropertyChanged(nameof(IsDaySelectionEnabled));
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEdit));
    }

    [RelayCommand]
    private async Task SaveSchedule()
    {
        if (!CanEdit)
            return;

        if (!TimeOnly.TryParseExact(
            TimeOfDayText?.Trim(),
            "HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _))
        {
            StatusMessage =
                "Invalid execution time. Enter HH:mm (24-hour format).";

            return;
        }

        IsBusy = true;

        try
        {
            var config = new ScheduledBackupConfig
            {
                Frequency = SelectedFrequency.ToString(),
                Time = TimeOfDayText.Trim(),
                Day = SelectedDay.ToString(),
                IncludedFiles = IncludedFiles.ToList()
            };

            await _scheduleService.SaveConfigurationAsync(config);

            StatusMessage = "Configuration saved successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Save failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddFiles()
    {
        if (IsBusy)
            return;
            
        var topLevel = TopLevel.GetTopLevel(
            Avalonia.Application.Current?.ApplicationLifetime
                is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
                    ? desktop.MainWindow
                    : null
        );

        if (topLevel?.StorageProvider is null)
        {
            StatusMessage = "Unable to open file picker.";
            return;
        }

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Select files to include in backup",
                AllowMultiple = true
            });

        foreach (var file in files)
        {
            string path = file.TryGetLocalPath() ?? "";

            if (!string.IsNullOrWhiteSpace(path) &&
                !IncludedFiles.Contains(path))
            {
                IncludedFiles.Add(path);
            }
        }

        StatusMessage =
            $"Selected {IncludedFiles.Count} backup files.";
    }

    [RelayCommand]
    private void RemoveFile(string path)
    {
        if (IncludedFiles.Remove(path))
            StatusMessage = "File removed.";
    }

    [RelayCommand]
    private void ResetFields()
    {
        TimeOfDayText = "02:00";
        SelectedDay = DayOfWeek.Monday;
        SelectedFrequency = ScheduleFrequency.Daily;

        IncludedFiles.Clear();

        StatusMessage = "Configuration reset to defaults.";
    }
}

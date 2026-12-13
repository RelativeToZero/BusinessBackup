using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.ViewModels.Panels;

public partial class ServiceScheduleViewModel : ViewModelBase
{
    private ServiceScheduleDto? _schedule;
    public ObservableCollection<string> IncludedFiles { get; } = new();

    [ObservableProperty]
    private string _timeOfDayText = "02:00";

    [ObservableProperty]
    private DayOfWeek _selectedDay = DayOfWeek.Monday;

    [ObservableProperty]
    private ScheduleFrequency _selectedFrequency =
        ScheduleFrequency.Daily;

    [ObservableProperty]
    private bool _hasSchedule;

    [ObservableProperty]
    private string _statusMessage = "Configure when VaultBridge should execute its scheduled service.";

    public AuthenticatedUser CurrentUser { get; }

    public ObservableCollection<DayOfWeek> Days { get; } =
        new(Enum.GetValues<DayOfWeek>());

    public ObservableCollection<ScheduleFrequency> Frequencies { get; } =
        new(Enum.GetValues<ScheduleFrequency>());

    public bool IsDaySelectionEnabled =>
        SelectedFrequency != ScheduleFrequency.Daily;

    [ObservableProperty]
    private bool _isBusy;

    public bool CanEdit => !IsBusy;


    public ServiceScheduleViewModel(AuthenticatedUser user)
    {
        CurrentUser = user ?? throw new ArgumentNullException(nameof(user));

    }

    partial void OnSelectedFrequencyChanged(ScheduleFrequency value)
    {
        OnPropertyChanged(nameof(IsDaySelectionEnabled));
    }

    public bool FocusFilesRequested { get; set; }

    [RelayCommand]
    private void NewSchedule()
    {
        ResetFields();

        StatusMessage = "A schedule already exists.";
    }
    
    [RelayCommand]
    private void SaveSchedule()
    {
        if (!TryBuildSchedule(out var schedule))
            return;

        _schedule = schedule;

        StatusMessage = "Schedule updated in memory.";
    }

    [RelayCommand]
    private void LoadSchedule()
    {
        if (_schedule == null)
        {
            StatusMessage = "No schedule exists.";
            return;
        }

        TimeOfDayText = _schedule.TimeOfDay.ToString(
            "HH:mm",
            CultureInfo.InvariantCulture
        );

        SelectedDay = _schedule.DayOfWeek;
        SelectedFrequency = _schedule.Frequency;

        StatusMessage = "Schedule loaded.";
    }

    [RelayCommand]
    private void DeleteSchedule()
    {
        if (_schedule == null)
        {
            StatusMessage = "No schedule exists.";
            return;
        }

        _schedule = null;
        HasSchedule = false;

        ResetFields();

        StatusMessage = "Schedule deleted from memory.";
    }

    private bool TryBuildSchedule(out ServiceScheduleDto schedule)
    {
        schedule = new ServiceScheduleDto();

         if (!TimeOnly.TryParseExact(
            TimeOfDayText?.Trim(),
            "HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out TimeOnly time))
        {
            StatusMessage =
                "Invalid execution time. Enter a valid 24-hour time (HH:mm).";

            return false;
        }

        schedule = new ServiceScheduleDto
        {
            TimeOfDay = time,
            DayOfWeek = SelectedDay,
            Frequency = SelectedFrequency
        };

        return true;
    }

        [RelayCommand]
    private async Task AddFiles()
    {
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

        StatusMessage = $"Selected {IncludedFiles.Count} backup files.";
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEdit));
    }

    [RelayCommand]
    private void RemoveFile(string path)
    {
        if (IncludedFiles.Remove(path))
        StatusMessage = "File removed.";
    }

    private void ResetFields()
    {
        TimeOfDayText = "02:00";
        SelectedDay = DayOfWeek.Monday;
        SelectedFrequency = ScheduleFrequency.Daily;
    }
}
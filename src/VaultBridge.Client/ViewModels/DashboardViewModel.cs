using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VaultBridge.Client.Services;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.ViewModels;
public partial class DashboardViewModel : ViewModelBase
{

    public AuthenticatedUser CurrentUser { get; }
    [ObservableProperty] private double _drivePercentUsed = 42;
    [ObservableProperty] private string _driveSpaceLabel = "420 GB / 1000 GB (42%)";
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private string _userRole = string.Empty;
    [ObservableProperty] private string _userName = string.Empty;

    public DashboardViewModel(AuthenticatedUser? user)
    {
        CurrentUser = user ?? new AuthenticatedUser();
        UserRole = CurrentUser.Role;
        UserName = CurrentUser.Username;
    }

    [RelayCommand]
    private void ActionOne()
    {
        ErrorMessage = "Button 1 clicked.";
    }

    [RelayCommand]
    private void ActionTwo()
    {
        ErrorMessage = "Button 2 clicked.";
    }

    [RelayCommand]
    private void ActionThree()
    {
        ErrorMessage = "Button 3 clicked.";
    }

    [RelayCommand]
    private void ActionFour()
    {
        ErrorMessage = "Button 4 clicked.";
    }
}
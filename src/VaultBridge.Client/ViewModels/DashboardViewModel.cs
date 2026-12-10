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

namespace VaultBridge.Client.ViewModels;
public partial class DashboardViewModel : ViewModelBase
{
    [ObservableProperty] private double _drivePercentUsed = 42;
    [ObservableProperty] private string _driveSpaceLabel = "420 GB / 1000 GB (42%)";
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private string _userRole = "";

 public DashboardViewModel(string role)
    {
        UserRole = role;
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
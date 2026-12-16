using System;
using CommunityToolkit.Mvvm.ComponentModel;
using VaultBridge.Client.Models;
using VaultBridge.Client.ViewModels.Panels;

namespace VaultBridge.Client.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    public AuthenticatedUser CurrentUser { get; }

    public object CurrentPanel { get; }

    [ObservableProperty]
    private double _drivePercentUsed = 42;

    [ObservableProperty]
    private string _driveSpaceLabel = "420 GB / 1000 GB (42%)";

    public DashboardViewModel(AuthenticatedUser user)
    {
        CurrentUser = user
            ?? throw new ArgumentNullException(nameof(user));

        CurrentPanel = user.Role.ToLowerInvariant() switch
        {
            "admin" => new AdminDashboardViewModel(user),
            "user" => new UserDashboardViewModel(user),

            _ => throw new InvalidOperationException(
                $"Unsupported user role: {user.Role}")
        };
    }
}
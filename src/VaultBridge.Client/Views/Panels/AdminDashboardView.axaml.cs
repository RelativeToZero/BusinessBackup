
using Avalonia.Controls;
using Avalonia.Interactivity;
using VaultBridge.Client.Services;
using VaultBridge.Client.ViewModels;

namespace VaultBridge.Client.Views.Panels;

public partial class AdminDashboardView : UserControl
{
    public AdminDashboardView()
    {
        InitializeComponent();
    }

    private async void ManageUsers_Click(
        object? sender,
        RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner)
            return;

        var userManagementWindow = new UserManagementView
        {
            DataContext = new UserManagementViewModel(
                new UserAccountService()
            )
        };

        await userManagementWindow.ShowDialog(owner);
    }
}

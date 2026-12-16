using Avalonia.Controls;
using VaultBridge.Client.ViewModels;

namespace VaultBridge.Client.Views;

public partial class UserManagementView : Window
{
    public UserManagementView()
    {
        InitializeComponent();

        Opened += (_, _) =>
        {
            if (DataContext is UserManagementViewModel viewModel)
            {
                viewModel.LoadUsersCommand.Execute(null);
            }
        };
    }
}

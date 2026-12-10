
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VaultBridge.Client.Services;
using System;
using System.Threading.Tasks;

namespace VaultBridge.Client.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly LoginService _loginService;

    [ObservableProperty]
    private string _errorMessage = "";

    [ObservableProperty]
    private string _username = "";

    [ObservableProperty]
    private string _password = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanLogin))]
    private bool _isBusy;

    public bool CanLogin => !IsBusy;

    [ObservableProperty]
    private string _authenticatedRole = "";

    public LoginViewModel(LoginService loginService)
    {
        _loginService = loginService;
    }

    [RelayCommand]
    private async Task Login()
    {
        ErrorMessage = "";
        AuthenticatedRole = "";

        if (string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Please enter your username and password.";
            return;
        }

        try
        {
            IsBusy = true;

            var result = await _loginService.AuthenticateAsync(
                Username.Trim(),
                Password
            );

            if (!result.Success)
            {
                ErrorMessage = result.Message;
                return;
            }

            if (!string.Equals(
                result.Role,
                "Admin",
                StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(
                result.Role,
                "User",
                StringComparison.OrdinalIgnoreCase))
            {
                ErrorMessage = "Invalid account role.";
                return;
            }

            AuthenticatedRole = result.Role;
        }
        catch (Exception)
        {
            ErrorMessage =
                "An unexpected error occurred while logging in.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

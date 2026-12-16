
using System;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VaultBridge.Client.Services;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly LoginService _loginService;
    private readonly UserAccountService _userAccountService;

    [ObservableProperty]
    private string _accountTestResult = "";

    [ObservableProperty]
    private bool _isTestingAccounts;

    [ObservableProperty]
    private string _errorMessage = "";

    [ObservableProperty]
    private string _username = "";

    [ObservableProperty]
    private string _password = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanLogin))]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private bool _isBusy;

    public bool CanLogin => !IsBusy;

    public event Action<AuthenticatedUser?>? LoginSuccessful;

    public LoginViewModel(LoginService loginService)
    {
        _loginService = loginService;
        _userAccountService = new UserAccountService();
    }

    [RelayCommand(CanExecute = nameof(CanLogin))]
    private async Task Login()
    {
        ErrorMessage = "";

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

            if (!string.Equals(result.User?.Role, "Admin", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(result.User?.Role, "User", StringComparison.OrdinalIgnoreCase))
            {
                ErrorMessage = "Invalid account role.";
                return;
            }

            LoginSuccessful?.Invoke(result.User);
        }
        catch (Exception)
        {
            ErrorMessage = "An unexpected error occurred while logging in.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task TestUserConnection()
    {
        AccountTestResult = "Connecting to user account server...";
        IsTestingAccounts = true;

        try
        {
            var users = await _userAccountService.GetAllUsersAsync();

            AccountTestResult =
                $"Connection successful!\nFound {users.Count} user accounts:\n" +
                string.Join("\n", users.Select(u =>
                    $"{u.Username} ({u.Role})"));
        }
        catch (Exception ex)
        {
            AccountTestResult =
                $"Connection failed:\n{ex.Message}";
        }
        finally
        {
            IsTestingAccounts = false;
        }
    }
}

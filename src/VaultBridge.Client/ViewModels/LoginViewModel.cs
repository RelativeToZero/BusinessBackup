
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VaultBridge.Client.Services;
using System;
using System.Threading.Tasks;

namespace VaultBridge.Client.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly LoginService _loginService;

    public event Action<string>? LoginSucceeded;

    [ObservableProperty]
    private string _errorMessage = "";

    [ObservableProperty]
    private string _username = "";

    [ObservableProperty]
    private string _password = "";

    public LoginViewModel(LoginService loginService)
    {
        _loginService = loginService;
    }

    [RelayCommand]
    private async Task Login()
    {
        ErrorMessage = "";

        if (string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Please enter your username and password.";
            return;
        }

        var result = await _loginService.AuthenticateAsync(
            Username,
            Password
        );

        if (!result.Success)
        {
            ErrorMessage = result.Message;
            return;
        }

        LoginSucceeded?.Invoke(result.Role);
    }
}


using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VaultBridge.Client.Services;

namespace VaultBridge.Client.ViewModels
{
    public partial class LoginViewModel:ViewModelBase
    {
        [ObservableProperty] private string _errorMessage = "";
        [ObservableProperty] private string _username = "";
        [ObservableProperty] private string _password = "";

        public LoginViewModel(LoginService loginService)
        {
            LoginService _loginService = loginService;
        }

        [RelayCommand]
        private async Task Login()
        {
            var authResult = false;
            if (authResult == false)
            {
                ErrorMessage = "Invalid username or password";
                return;
            }
            ErrorMessage = "";
        }
    }
}

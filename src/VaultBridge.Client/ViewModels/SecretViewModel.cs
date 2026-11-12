using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace VaultBridge.Client.ViewModels
{
    public partial class SecretViewModel:ViewModelBase
    {
        [ObservableProperty] private string _token;

        public SecretViewModel(String AuthResult)
        {
            _token = AuthResult;
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;

namespace VaultBridge.Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to VaultBridge!";
}

using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Avalonia; 
using Avalonia.Controls.ApplicationLifetimes; 

namespace VaultBridge.Client.ViewModels
{
    public partial class SecretViewModel:ViewModelBase
    {

        public ObservableCollection<string> Directories { get; }
       = new();

        private string? _selectedDirectory;

        public string? SelectedDirectory
        {
            get => _selectedDirectory;
            set => _selectedDirectory = value;
        }
        [ObservableProperty] private string _token;

        public SecretViewModel(String AuthResult)
        {
            _token = AuthResult;
        }


        private async void AddDirectory_Click(
            object? sender,
            Avalonia.Interactivity.RoutedEventArgs e)
        {
            var storage = TopLevel.GetTopLevel(
                (Avalonia.Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow
            )?.StorageProvider;

            if (storage == null)
                return;

            var folders = await storage.OpenFolderPickerAsync(
                new FolderPickerOpenOptions
                {
                    Title = "Select a directory",
                    AllowMultiple = false
                });

            if (folders.Count == 0)
                return;

            string path = folders[0].Path.LocalPath;

            // Avoid duplicates
            if (!Directories.Contains(path))
            {
                Directories.Add(path);
            }
        }

        private void RemoveDirectory_Click(
            object? sender,
            Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (SelectedDirectory == null)
                return;

            Directories.Remove(SelectedDirectory);
            SelectedDirectory = null;
        }


    }
}

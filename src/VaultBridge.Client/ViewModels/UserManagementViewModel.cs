
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VaultBridge.Client.Models;
using VaultBridge.Client.Services;

namespace VaultBridge.Client.ViewModels;

public partial class UserManagementViewModel : ViewModelBase
{
    private readonly UserAccountService _userAccountService;

    // Stores the username before editing.
    private string _editingOriginalUsername = "";

    public ObservableCollection<UserAccount> Users { get; } = new();

    public string[] AvailableRoles { get; } =
    {
        "User",
        "Admin"
    };

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private bool _isCreatingUser;

    [ObservableProperty]
    private bool _isEditingUser;

    [ObservableProperty]
    private string _errorMessage = "";

    [ObservableProperty]
    private string _statusMessage = "Loading user accounts...";

    // Add User fields
    [ObservableProperty]
    private string _newUsername = "";

    [ObservableProperty]
    private string _newPassword = "";

    [ObservableProperty]
    private string _newRole = "User";

    // Selected account
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanEditUser))]
    [NotifyPropertyChangedFor(nameof(CanToggleUserStatus))]
    [NotifyPropertyChangedFor(nameof(StatusActionLabel))]
    [NotifyCanExecuteChangedFor(nameof(ShowEditUserFormCommand))]
    [NotifyCanExecuteChangedFor(nameof(ToggleUserStatusCommand))]
    [NotifyPropertyChangedFor(nameof(CanDeleteUser))]
    [NotifyCanExecuteChangedFor(nameof(ShowDeleteConfirmationCommand))]
    private UserAccount? _selectedUser;

    public bool CanEditUser => SelectedUser != null;

    public bool CanDeleteUser => SelectedUser != null;

    public bool CanToggleUserStatus => SelectedUser != null;

    public string StatusActionLabel =>
        SelectedUser?.IsActive == true
            ? "Disable User"
            : "Enable User";


    // Edit User fields
    [ObservableProperty]
    private string _editUsername = "";

    [ObservableProperty]
    private string _editPassword = "";

    [ObservableProperty]
    private string _editRole = "User";


    // Delete User fields
    [ObservableProperty]
    private bool _isDeleteConfirmationVisible;

    [ObservableProperty]
    private string _deleteConfirmationMessage = "";

    public UserManagementViewModel(UserAccountService userAccountService)
    {
        _userAccountService = userAccountService;
    }

    // LOAD USERS
    [RelayCommand]
    private async Task LoadUsers()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = "";
            StatusMessage = "Connecting to user account server...";

            var users = await _userAccountService.GetAllUsersAsync();

            SelectedUser = null;
            Users.Clear();

            foreach (var user in users)
                Users.Add(user);

            StatusMessage = $"Successfully loaded {Users.Count} user accounts.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load user accounts: {ex.Message}";
            StatusMessage = "Failed to load accounts.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // SHOW ADD USER FORM
    [RelayCommand]
    private void ShowAddUserForm()
    {
        ErrorMessage = "";

        IsEditingUser = false;

        NewUsername = "";
        NewPassword = "";
        NewRole = "User";

        IsCreatingUser = true;
    }

    // CANCEL ADD USER
    [RelayCommand]
    private void CancelAddUser()
    {
        IsCreatingUser = false;
        ErrorMessage = "";
    }

    // CREATE USER
    [RelayCommand]
    private async Task CreateUser()
    {
        if (IsBusy)
            return;

        string username = NewUsername.Trim();
        string password = NewPassword.Trim();

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            ErrorMessage = "Username and password are required.";
            return;
        }

        if (username.Contains('|') ||
            password.Contains('|') ||
            username.Contains('\n') ||
            username.Contains('\r') ||
            password.Contains('\n') ||
            password.Contains('\r'))
        {
            ErrorMessage = "Username and password cannot contain '|', or line breaks.";
            return;
        }

        if (NewRole != "Admin" && NewRole != "User")
        {
            ErrorMessage = "Please select a valid account role.";
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = "";
            StatusMessage = "Creating user account...";

            var users = await _userAccountService.GetAllUsersAsync();

            bool usernameExists = users.Any(user =>
                string.Equals(
                    user.Username,
                    username,
                    StringComparison.OrdinalIgnoreCase
                ));

            if (usernameExists)
            {
                ErrorMessage = "This username already exists.";
                StatusMessage = "Account was not created.";
                return;
            }

            var newUser = new UserAccount
            {
                Username = username,
                Password = password,
                Role = NewRole,
                IsActive = true
            };

            users.Add(newUser);

            await _userAccountService.SaveAllUsersAsync(users);

            Users.Clear();

            foreach (var user in users)
                Users.Add(user);

            StatusMessage = $"User '{username}' created successfully.";

            IsCreatingUser = false;
            NewUsername = "";
            NewPassword = "";
            NewRole = "User";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to create user: {ex.Message}";
            StatusMessage = "Account creation failed.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // SHOW DELETE CONFIRMATION
    [RelayCommand(CanExecute = nameof(CanDeleteUser))]
    private void ShowDeleteConfirmation()
    {
        if (SelectedUser == null || IsBusy)
            return;

        IsCreatingUser = false;
        IsEditingUser = false;

        DeleteConfirmationMessage =
            $"Are you sure you want to delete the user '{SelectedUser.Username}'?";

        IsDeleteConfirmationVisible = true;
    }

    // CANCEL DELETE USER
    [RelayCommand]
    private void CancelDeleteUser()
    {
        IsDeleteConfirmationVisible = false;
        DeleteConfirmationMessage = "";
    }

    // DELETE USER
    [RelayCommand]
    private async Task ConfirmDeleteUser()
    {
        if (IsBusy || SelectedUser == null)
            return;

        string selectedUsername = SelectedUser.Username;

        try
        {
            IsBusy = true;
            ErrorMessage = "";
            StatusMessage = "Deleting user...";

            var users = await _userAccountService.GetAllUsersAsync();

            var account = users.FirstOrDefault(user =>
                string.Equals(
                    user.Username,
                    selectedUsername,
                    StringComparison.OrdinalIgnoreCase));

            if (account == null)
            {
                ErrorMessage = "The selected account could not be found.";
                StatusMessage = "User deletion failed.";
                return;
            }

            // Prevent deleting the last active administrator.
            if (account.IsActive &&
                string.Equals(
                    account.Role,
                    "Admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                int activeAdmins = users.Count(user =>
                    user.IsActive &&
                    string.Equals(
                        user.Role,
                        "Admin",
                        StringComparison.OrdinalIgnoreCase));

                if (activeAdmins <= 1)
                {
                    ErrorMessage =
                        "You cannot delete the last active administrator.";

                    StatusMessage = "User was not deleted.";
                    return;
                }
            }

            users.Remove(account);

            await _userAccountService.SaveAllUsersAsync(users);

            Users.Clear();

            foreach (var user in users)
                Users.Add(user);

            SelectedUser = null;

            IsDeleteConfirmationVisible = false;
            DeleteConfirmationMessage = "";

            StatusMessage =
                $"User '{selectedUsername}' was deleted successfully.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to delete user: {ex.Message}";
            StatusMessage = "User deletion failed.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // SHOW EDIT USER FORM
    [RelayCommand(CanExecute = nameof(CanEditUser))]
    private void ShowEditUserForm()
    {
        if (SelectedUser == null)
            return;

        ErrorMessage = "";

        IsCreatingUser = false;

        // Remember the original username.
        _editingOriginalUsername = SelectedUser.Username;

        // Load current account information.
        EditUsername = SelectedUser.Username;

        // Leave password empty to keep the current one.
        EditPassword = "";

        EditRole = SelectedUser.Role;

        IsEditingUser = true;
    }

    // CANCEL EDIT USER
    [RelayCommand]
    private void CancelEditUser()
    {
        IsEditingUser = false;
        ErrorMessage = "";
        EditPassword = "";
    }

    // SAVE EDITED USER
    [RelayCommand]
    private async Task SaveEditUser()
    {
        if (IsBusy)
            return;

        string username = EditUsername.Trim();

        if (string.IsNullOrWhiteSpace(username))
        {
            ErrorMessage = "Username is required.";
            return;
        }

        if (username.Contains('|') ||
            username.Contains('\n') ||
            username.Contains('\r'))
        {
            ErrorMessage = "Username cannot contain '|', or line breaks.";
            return;
        }

        if (EditPassword.Contains('|') ||
            EditPassword.Contains('\n') ||
            EditPassword.Contains('\r'))
        {
            ErrorMessage = "Password cannot contain '|', or line breaks.";
            return;
        }

        if (EditRole != "Admin" && EditRole != "User")
        {
            ErrorMessage = "Please select a valid account role.";
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = "";
            StatusMessage = "Updating user account...";

            // Get the latest version from the server.
            var users = await _userAccountService.GetAllUsersAsync();

            // Find the account using its original username.
            var account = users.FirstOrDefault(user =>
                string.Equals(
                    user.Username,
                    _editingOriginalUsername,
                    StringComparison.OrdinalIgnoreCase
                ));

            if (account == null)
            {
                ErrorMessage = "The account could not be found on the server.";
                StatusMessage = "Account was not updated.";
                return;
            }

            // Check if another account already uses the new username.
            bool usernameExists = users.Any(user =>
                !ReferenceEquals(user, account) &&
                string.Equals(
                    user.Username,
                    username,
                    StringComparison.OrdinalIgnoreCase
                ));

            if (usernameExists)
            {
                ErrorMessage = "Another account already uses this username.";
                StatusMessage = "Account was not updated.";
                return;
            }

            // Update account information.
            account.Username = username;

            // Empty password means keep the existing password.
            if (!string.IsNullOrEmpty(EditPassword))
            {
                account.Password = EditPassword;
            }

            account.Role = EditRole;

            // Save changes to the remote file.
            await _userAccountService.SaveAllUsersAsync(users);

            // Refresh the visible list.
            Users.Clear();

            foreach (var user in users)
                Users.Add(user);

            SelectedUser = Users.FirstOrDefault(user =>
                string.Equals(
                    user.Username,
                    username,
                    StringComparison.OrdinalIgnoreCase
                ));

            StatusMessage = $"User '{username}' updated successfully.";

            IsEditingUser = false;
            EditPassword = "";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to update user: {ex.Message}";
            StatusMessage = "Account update failed.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // ENABLE / DISABLE USER
    [RelayCommand(CanExecute = nameof(CanToggleUserStatus))]
    private async Task ToggleUserStatus()
    {
        if (IsBusy || SelectedUser == null)
            return;

        string selectedUsername = SelectedUser.Username;

        try
        {
            IsBusy = true;
            ErrorMessage = "";
            StatusMessage = "Updating account status...";

            // Retrieve the latest accounts from the server.
            var users = await _userAccountService.GetAllUsersAsync();

            // Find the selected account.
            var account = users.FirstOrDefault(user =>
                string.Equals(
                    user.Username,
                    selectedUsername,
                    StringComparison.OrdinalIgnoreCase
                ));

            if (account == null)
            {
                ErrorMessage = "The selected account could not be found.";
                StatusMessage = "Account status was not changed.";
                return;
            }

            // Prevent disabling the last active administrator.
            if (account.IsActive &&
                string.Equals(
                    account.Role,
                    "Admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                int activeAdmins = users.Count(user =>
                    user.IsActive &&
                    string.Equals(
                        user.Role,
                        "Admin",
                        StringComparison.OrdinalIgnoreCase
                    ));

                if (activeAdmins <= 1)
                {
                    ErrorMessage =
                        "You cannot disable the last active administrator.";

                    StatusMessage = "Account status was not changed.";
                    return;
                }
            }

            // Toggle account status.
            account.IsActive = !account.IsActive;

            // Save the updated accounts to Ubuntu.
            await _userAccountService.SaveAllUsersAsync(users);

            // Refresh the visible list.
            Users.Clear();

            foreach (var user in users)
                Users.Add(user);

            // Restore selection.
            SelectedUser = Users.FirstOrDefault(user =>
                string.Equals(
                    user.Username,
                    selectedUsername,
                    StringComparison.OrdinalIgnoreCase
                ));

            string newStatus = account.IsActive ? "enabled" : "disabled";

            StatusMessage =
                $"User '{selectedUsername}' has been {newStatus} successfully.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to update account status: {ex.Message}";
            StatusMessage = "Account status update failed.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

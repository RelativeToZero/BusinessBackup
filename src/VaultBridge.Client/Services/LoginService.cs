

using System;
using System.Threading.Tasks;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.Services;

public class LoginService
{
    private readonly UserAccountService _userAccountService;

    public LoginService()
    {
        _userAccountService = new UserAccountService();
    }

    public async Task<LoginResult> AuthenticateAsync(
        string username,
        string password)
    {
        try
        {
            // Retrieve accounts from the Ubuntu server.
            var users = await _userAccountService.GetAllUsersAsync();

            foreach (var user in users)
            {
                if (user.Username == username &&
                    user.Password == password)
                {
                    // Check whether the account is enabled.
                    if (!user.IsActive)
                    {
                        return new LoginResult
                        {
                            Success = false,
                            Message = "This account is disabled."
                        };
                    }

                    // Authentication successful.
                    return new LoginResult
                    {
                        Success = true,
                        User = new AuthenticatedUser
                        {
                            Username = user.Username,
                            Role = user.Role
                        },
                        Message = "Login successful."
                    };
                }
            }

            return new LoginResult
            {
                Success = false,
                Message = "Invalid username or password."
            };
        }
        catch (Exception ex)
        {
            return new LoginResult
            {
                Success = false,
                Message = $"Unable to access the user account server: {ex.Message}"
            };
        }
    }
}


namespace VaultBridge.Client.Services;
using VaultBridge.Client.Models;

public class LoginResult
{
    public bool Success { get; set; }
    public AuthenticatedUser? User { get; set; } // Rich object containing user details if login is successful like username and role
    public string Message { get; set; } = "";
}
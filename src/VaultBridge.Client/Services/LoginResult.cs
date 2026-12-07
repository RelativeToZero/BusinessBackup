namespace VaultBridge.Client.Services;

public class LoginResult
{
    public bool Success { get; set; }
    public string Role { get; set; } = "";
    public string Message { get; set; } = "";
}
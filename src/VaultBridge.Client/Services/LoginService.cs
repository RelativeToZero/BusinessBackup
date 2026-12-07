using System.Threading.Tasks;

namespace VaultBridge.Client.Services;

public class LoginService
{
    public async Task<LoginResult> AuthenticateAsync(
        string username,
        string password)
    {
        // TODO:
        // Send credentials to the authentication server.
        // Receive authentication result and user role.

        await Task.CompletedTask;

        return new LoginResult
        {
            Success = false,
            Message = "Authentication service not implemented."
        };
    }
}
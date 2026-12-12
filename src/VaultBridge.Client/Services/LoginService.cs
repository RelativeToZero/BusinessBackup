
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.Services;

public class LoginService
{
    private readonly string _usersFilePath;

    public LoginService()
    {
        _usersFilePath = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "users.txt"
        );
    }

    public async Task<LoginResult> AuthenticateAsync(
        string username,
        string password)
    {
        if (!File.Exists(_usersFilePath))
        {
            return new LoginResult
            {
                Success = false,
                Message = "User database not found."
            };
        }

        var users = await File.ReadAllLinesAsync(_usersFilePath);

        foreach (var line in users)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var fields = line.Split('|');

            if (fields.Length != 4)
                continue;

            string storedUsername = fields[0].Trim();
            string storedPassword = fields[1].Trim();
            string role = fields[2].Trim();
            string isActive = fields[3].Trim();

            if (storedUsername == username &&
                storedPassword == password)
            {
                if (!bool.TryParse(isActive, out bool active) || !active)
                {
                    return new LoginResult
                    {
                        Success = false,
                        Message = "This account is disabled."
                    };
                }

                return new LoginResult
                {
                    Success = true,
                    User = new AuthenticatedUser
                    {
                        Username = storedUsername,
                        Role = role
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
}


using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Renci.SshNet;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.Services;

public class UserAccountService
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _filePath;

    private readonly CredentialService _credentialService;

    public UserAccountService()
    {
        _credentialService = new CredentialService();

        string settingsPath = Path.Combine(
            AppContext.BaseDirectory,
            "appsettings.json"
        );

        if (!File.Exists(settingsPath))
            throw new FileNotFoundException(
                "appsettings.json was not found."
            );

        using var document = JsonDocument.Parse(
            File.ReadAllText(settingsPath)
        );

        var root = document.RootElement;

        var sambaConfig = root.GetProperty("SambaScan");
        var userConfig = root.GetProperty("UserAccounts");

        _host = sambaConfig.GetProperty("SshHost").GetString()
            ?? throw new InvalidOperationException("SSH host is missing.");

        _port = sambaConfig.GetProperty("SshPort").GetInt32();

        _filePath = userConfig.GetProperty("FilePath").GetString()
            ?? throw new InvalidOperationException("Users file path is missing.");
    }

    private SftpClient CreateSftpClient()
    {
        var credentials = _credentialService.GetSshCredential();

        if (credentials == null)
        {
            throw new InvalidOperationException(
                "SSH credentials were not found in Windows Credential Manager."
            );
        }

        return new SftpClient(
            _host,
            _port,
            credentials.Username,
            credentials.Password
        );
    }

    public async Task<List<UserAccount>> GetAllUsersAsync()
    {
        return await Task.Run(() =>
        {
            using var client = CreateSftpClient();

            client.Connect();

            using var memoryStream = new MemoryStream();

            client.DownloadFile(_filePath, memoryStream);

            string content = Encoding.UTF8.GetString(
                memoryStream.ToArray()
            );

            client.Disconnect();

            var users = new List<UserAccount>();

            foreach (string line in content.Split(
                new[] { "\r\n", "\n" },
                StringSplitOptions.RemoveEmptyEntries))
            {
                string[] fields = line.Split('|');

                if (fields.Length != 4)
                    continue;

                if (!bool.TryParse(fields[3].Trim(), out bool active))
                    continue;

                users.Add(new UserAccount
                {
                    Username = fields[0].Trim(),
                    Password = fields[1].Trim(),
                    Role = fields[2].Trim(),
                    IsActive = active
                });
            }

            return users;
        });
    }

    public async Task SaveAllUsersAsync(List<UserAccount> users)
    {
        if (users == null)
            throw new ArgumentNullException(nameof(users));

        foreach (var user in users)
        {
            if (string.IsNullOrWhiteSpace(user.Username) ||
                string.IsNullOrWhiteSpace(user.Password) ||
                (user.Role != "Admin" && user.Role != "User") ||
                user.Username.Contains('|') ||
                user.Password.Contains('|') ||
                user.Username.Contains('\n') ||
                user.Password.Contains('\n'))
            {
                throw new InvalidOperationException(
                    "One or more user accounts contain invalid data."
                );
            }
        }

        await Task.Run(() =>
        {
            var lines = users.Select(user =>
                $"{user.Username}|{user.Password}|{user.Role}|{user.IsActive.ToString().ToLowerInvariant()}"
            );

            string content = string.Join(
                Environment.NewLine,
                lines
            ) + Environment.NewLine;

            byte[] data = new UTF8Encoding(false).GetBytes(content);

            using var memoryStream = new MemoryStream(data);
            using var client = CreateSftpClient();

            client.Connect();

            client.UploadFile(
                memoryStream,
                _filePath,
                true
            );

            client.Disconnect();
        });
    }
}

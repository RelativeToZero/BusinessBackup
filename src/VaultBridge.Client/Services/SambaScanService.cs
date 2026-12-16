
using Renci.SshNet;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace VaultBridge.Client.Services;

public class SambaScanService
{
    private readonly SambaScanConfig config;
    private readonly CredentialService credentialService;

    public SambaScanService()
    {
        credentialService = new CredentialService();

        string configPath = Path.Combine(
            AppContext.BaseDirectory,
            "appsettings.json"
        );

        if (!File.Exists(configPath))
            throw new FileNotFoundException(
                "Configuration file not found.",
                configPath
            );

        string json = File.ReadAllText(configPath);

        config = JsonSerializer.Deserialize<AppSettings>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        )?.SambaScan
          ?? throw new Exception("Invalid SambaScan configuration.");
    }

    public async Task<string> RunScanAsync()
    {
        if (!OperatingSystem.IsWindows()) {
            return"SambaScan is only supported on Windows."; // credential retrieval is using ssh and test environment has no ssh server to connect to.
        }

        ValidateConfiguration();

        // Retrieve SSH credentials from Windows Credential Manager.
        StoredCredential? credentials = credentialService.GetSshCredential();

        if (credentials == null)
        {
            throw new InvalidOperationException(
                "SSH credentials were not found in Windows Credential Manager. " +
                "Please register the VaultBridge.SambaScan credential."
            );
        }

        // Temporary credential validation.
        if (string.IsNullOrWhiteSpace(credentials.Username))
        {
            throw new InvalidOperationException(
                "The retrieved SSH username is empty."
            );
        }

        return await Task.Run(() =>
        {
            using var client = new SshClient(
                config.SshHost,
                config.SshPort,
                credentials.Username,
                credentials.Password
            );

            client.ConnectionInfo.Timeout =
                TimeSpan.FromSeconds(15);

            try
            {
                client.Connect();
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"SSH connection failed: {ex.Message}", ex
                );
            }

            try
            {
                if (!client.IsConnected)
                    throw new Exception(
                        "SSH connection was not established."
                    );

                string commandText =
                    $"bash {QuoteForBash(config.RemoteScriptPath)} " +
                    QuoteForBash(config.Subnet);

                using var command = client.CreateCommand(commandText);

                command.CommandTimeout = TimeSpan.FromMinutes(3);

                string output = command.Execute();
                string error = command.Error;

                if (command.ExitStatus != 0)
                {
                    throw new Exception(
                        $"SambaScan execution failed.\n{error}\n{output}"
                    );
                }

                if (output.Contains(
                    "No SMB servers were discovered.",
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception(
                        "No SMB servers were discovered."
                    );
                }

                string expectedServer =
                    $"Server IP: {config.ExpectedSmbServerIp}";

                if (!output.Contains(
                    expectedServer,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception(
                        "The expected Samba server was not found."
                    );
                }

                return output;
            }
            finally
            {
                if (client.IsConnected)
                    client.Disconnect();
            }
        });
    }

    private void ValidateConfiguration()
    {
        if (string.IsNullOrWhiteSpace(config.SshHost) ||
            string.IsNullOrWhiteSpace(config.RemoteScriptPath) ||
            string.IsNullOrWhiteSpace(config.ExpectedSmbServerIp) ||
            string.IsNullOrWhiteSpace(config.Subnet))
        {
            throw new Exception(
                "Missing required SambaScan configuration."
            );
        }

        string[] subnetParts = config.Subnet.Split('/');

        if (subnetParts.Length != 2 ||
            !IPAddress.TryParse(subnetParts[0], out IPAddress? address) ||
            address.AddressFamily != AddressFamily.InterNetwork ||
            !int.TryParse(subnetParts[1], out int prefix) ||
            prefix < 0 || prefix > 32)
        {
            throw new Exception("Invalid network subnet.");
        }

        if (!IPAddress.TryParse(
            config.ExpectedSmbServerIp,
            out IPAddress? expectedAddress) ||
            expectedAddress.AddressFamily != AddressFamily.InterNetwork)
        {
            throw new Exception("Invalid expected server IP.");
        }

        if (!Regex.IsMatch(
            config.RemoteScriptPath,
            @"^/[a-zA-Z0-9_./-]+$"))
        {
            throw new Exception("Invalid remote script path.");
        }
    }

    private static string QuoteForBash(string value)
    {
        return "'" + value.Replace("'", "'\\''") + "'";
    }
}

public class AppSettings
{
    public SambaScanConfig SambaScan { get; set; } = new();
}

public class SambaScanConfig
{
    public string SshHost { get; set; } = "";
    public int SshPort { get; set; } = 22;
    public string Subnet { get; set; } = "";
    public string ExpectedSmbServerIp { get; set; } = "";
    public string RemoteScriptPath { get; set; } = "";
}

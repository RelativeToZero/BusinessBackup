
using System;
using System.IO;
using System.Threading.Tasks;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.Services;

public class ServiceScheduleService
{
    private readonly PowerShellScriptGenerator generator;
    private readonly CredentialService credentialService;

    private readonly string scriptPath;

    // Configure when the server-side path is finalized.
    private const string RemoteTemplatePath = "";

private readonly string templatePath;

    public ServiceScheduleService()
    {
        generator = new PowerShellScriptGenerator();
        credentialService = new CredentialService();

        string appData = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData
            ),
            "VaultBridge"
        );

        scriptPath = Path.Combine(
            appData,
            "BackupService.ps1"
        );

        templatePath = Path.Combine(
    AppContext.BaseDirectory,
    "Templates",
    "BackupSchedule.template.ps1"
);
    }

    public async Task<ScheduledBackupConfig> LoadConfigurationAsync()
    {
        await EnsureLocalScriptExistsAsync();

        string script = await File.ReadAllTextAsync(scriptPath);

        return generator.ExtractConfiguration(script);
    }

    public async Task SaveConfigurationAsync(
        ScheduledBackupConfig config)
    {
        await EnsureLocalScriptExistsAsync();

        string script = await File.ReadAllTextAsync(scriptPath);

        string updatedScript = generator.UpdateConfiguration(
            script,
            config
        );

        await File.WriteAllTextAsync(
            scriptPath,
            updatedScript
        );
    }
private async Task EnsureLocalScriptExistsAsync()
{
    // never replace an existing working script, even if the template is updated.
    if (File.Exists(scriptPath))
        return;

    if (!File.Exists(templatePath))
        await DownloadRemoteTemplateAsync();

    string template = await File.ReadAllTextAsync(templatePath);

    // Validate before creating the working script.
    generator.ExtractConfiguration(template);

    Directory.CreateDirectory(
        Path.GetDirectoryName(scriptPath)!
    );

    await File.WriteAllTextAsync(scriptPath, template);
}

    private async Task DownloadRemoteTemplateAsync()
{
    string testTemplatePath = Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "BackupService.template.ps1"
    );

    if (!File.Exists(testTemplatePath))
    {
        throw new FileNotFoundException(
            "Local test template was not found.",
            testTemplatePath
        );
    }

    Directory.CreateDirectory(
        Path.GetDirectoryName(scriptPath)!
    );

    string temporaryPath =
        scriptPath + "." + Guid.NewGuid().ToString("N") + ".tmp";

    try
    {
        string template =
            await File.ReadAllTextAsync(testTemplatePath);

        generator.ExtractConfiguration(template);

        await File.WriteAllTextAsync(temporaryPath, template);

        if (File.Exists(scriptPath))
            return;

        File.Move(temporaryPath, scriptPath);
    }
    finally
    {
        if (File.Exists(temporaryPath))
            File.Delete(temporaryPath);
    }
}

    // private async Task DownloadRemoteTemplateAsync()
    // {
    //     if (string.IsNullOrWhiteSpace(RemoteTemplatePath))
    //     {
    //         throw new InvalidOperationException(
    //             "The remote backup script path has not been configured."
    //         );
    //     }

    //     string directory = Path.GetDirectoryName(scriptPath)!;

    //     Directory.CreateDirectory(directory);

    //     string temporaryPath =
    //         scriptPath + "." + Guid.NewGuid().ToString("N") + ".tmp";

    //     try
    //     {
    //         await Task.Run(() =>
    //         {
    //             using var sftp = credentialService.ConnectToSftp();

    //             if (!sftp.Exists(RemoteTemplatePath))
    //             {
    //                 throw new FileNotFoundException(
    //                     "The server backup script was not found.",
    //                     RemoteTemplatePath
    //                 );
    //             }

    //             using var output = File.Create(temporaryPath);

    //             sftp.DownloadFile(RemoteTemplatePath, output);
    //         });

    //         // Validate the downloaded script before installing it.
    //         string downloadedScript =
    //             await File.ReadAllTextAsync(temporaryPath);

    //         generator.ExtractConfiguration(downloadedScript);

    //         // Preserve an existing working script if one appeared meanwhile.
    //         if (File.Exists(scriptPath))
    //             return;

    //         File.Move(temporaryPath, scriptPath);
    //     }
    //     catch (Exception ex)
    //     {
    //         throw new InvalidOperationException(
    //             $"Unable to initialize the local backup script from the server: {ex.Message}",
    //             ex
    //         );
    //     }
    //     finally
    //     {
    //         if (File.Exists(temporaryPath))
    //         {
    //             File.Delete(temporaryPath);
    //         }
    //     }
    // }
}

using System;
using System.IO;
using System.Threading.Tasks;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.Services;

public class ServiceScheduleService
{
    private readonly PowerShellScriptGenerator generator;

    private readonly string scriptPath;
    private readonly string templatePath;

    public ServiceScheduleService()
    {
        generator = new PowerShellScriptGenerator();

        string appData = Path.Combine(
            System.Environment.GetFolderPath(
                System.Environment.SpecialFolder.LocalApplicationData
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
            "BackupService.template.ps1"
        );
    }

    public async Task<ScheduledBackupConfig> LoadConfigurationAsync()
    {
        if (!File.Exists(scriptPath))
            return new ScheduledBackupConfig();

        string script = await File.ReadAllTextAsync(scriptPath);

        return generator.ExtractConfiguration(script);
    }

    public async Task SaveConfigurationAsync(
        ScheduledBackupConfig config)
    {
        string script;

        if (File.Exists(scriptPath))
        {
            script = await File.ReadAllTextAsync(scriptPath);
        }
        else
        {
            if (!File.Exists(templatePath))
                throw new FileNotFoundException(
                    "PowerShell template was not found.",
                    templatePath
                );

            script = await File.ReadAllTextAsync(templatePath);
        }

        string updatedScript = generator.UpdateConfiguration(
            script,
            config
        );

        Directory.CreateDirectory(
            Path.GetDirectoryName(scriptPath)!
        );

        await File.WriteAllTextAsync(
            scriptPath,
            updatedScript
        );
    }
}

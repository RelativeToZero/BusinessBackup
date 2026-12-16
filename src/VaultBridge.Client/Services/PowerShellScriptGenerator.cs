
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using VaultBridge.Client.Models;

namespace VaultBridge.Client.Services;

public class PowerShellScriptGenerator
{
    private const string StartMarker =
        "# VaultBridge Configuration - BEGIN";

    private const string EndMarker =
        "# VaultBridge Configuration - END";

    public ScheduledBackupConfig ExtractConfiguration(string script)
    {
        string section = GetConfigurationSection(script);

        var config = new ScheduledBackupConfig();

        var frequency = ExtractString(section, "ScheduleFrequency");
        var time = ExtractString(section, "ScheduleTime");
        var day = ExtractString(section, "ScheduleDay");

        if (frequency != null)
            config.Frequency = frequency;

        if (time != null)
            config.Time = time;

        if (day != null)
            config.Day = day;

        var filesMatch = Regex.Match(
            section,
            @"\$AdditionalBackupFiles\s*=\s*@\(([\s\S]*?)\)"
        );

        if (filesMatch.Success)
        {
            config.IncludedFiles = Regex.Matches(
                filesMatch.Groups[1].Value,
                @"'((?:[^']|'')*)'"
            )
            .Select(m => m.Groups[1].Value.Replace("''", "'"))
            .ToList();
        }

        return config;
    }

    public string UpdateConfiguration(
        string script,
        ScheduledBackupConfig config)
    {
        string replacement = BuildConfigurationSection(config);

        int start = script.IndexOf(StartMarker, StringComparison.Ordinal);
        int end = script.IndexOf(EndMarker, StringComparison.Ordinal);

        if (start < 0 || end < 0 || end < start)
            throw new InvalidOperationException(
                "PowerShell configuration markers are missing or invalid."
            );

        end += EndMarker.Length;

        return script.Substring(0, start)
             + replacement
             + script.Substring(end);
    }

    private static string GetConfigurationSection(string script)
    {
        int start = script.IndexOf(StartMarker, StringComparison.Ordinal);
        int end = script.IndexOf(EndMarker, StringComparison.Ordinal);

        if (start < 0 || end < start)
            throw new InvalidOperationException(
                "PowerShell configuration section was not found."
            );

        return script.Substring(start, end - start);
    }

    private static string? ExtractString(
        string section,
        string variable)
    {
        var match = Regex.Match(
            section,
            @"\$" + Regex.Escape(variable) +
            @"\s*=\s*""([^""]*)"""
        );

        return match.Success ? match.Groups[1].Value : null;
    }

    private static string BuildConfigurationSection(
        ScheduledBackupConfig config)
    {
        string files = string.Join(
            Environment.NewLine,
            config.IncludedFiles.Select(
                file => "    '" + file.Replace("'", "''") + "'"
            )
        );

        return $@"{StartMarker}

$ScheduleFrequency = ""{config.Frequency}""
$ScheduleTime = ""{config.Time}""
$ScheduleDay = ""{config.Day}""

$AdditionalBackupFiles = @(
{files}
)

{EndMarker}";
    }
}

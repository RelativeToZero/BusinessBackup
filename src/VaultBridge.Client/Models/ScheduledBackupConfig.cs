using System.Collections.Generic;

namespace VaultBridge.Client.Models;


public sealed class ScheduledBackupConfig
{
  public string Frequency { get; set; } = "Daily";

    public string Time { get; set; } = "02:00";

    public string Day { get; set; } = "Monday";

    public List<string> IncludedFiles { get; set; } = new();
}

namespace VaultBridge.Client.Models;

public enum ScheduleFrequency
{
    Daily,
    Weekly,
    BiWeekly,
    Monthly
}

public sealed class ServiceScheduleDto
{
    public System.TimeOnly TimeOfDay { get; set; } = new(2, 0);

    public System.DayOfWeek DayOfWeek { get; set; } = System.DayOfWeek.Monday;

    public ScheduleFrequency Frequency { get; set; }
        = ScheduleFrequency.Weekly;
}
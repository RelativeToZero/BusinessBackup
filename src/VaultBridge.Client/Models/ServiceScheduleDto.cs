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

    public System.DayOfWeek DayOfWeek { get; set; } = System.DayOfWeek.Monday; // TODO: Consider making this nullable or optional for daily schedules.

    public ScheduleFrequency Frequency { get; set; } // TODO: Consider making this nullable or optional, defaulting to Daily if not set.And address monthly schedules, which may require a specific day of the month rather than a day of the week. For now, defaulting to Weekly for simplicity.
        = ScheduleFrequency.Weekly;
}
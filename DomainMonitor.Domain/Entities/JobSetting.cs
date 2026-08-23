namespace DomainMonitor.Domain.Entities;

public class JobSetting
{
    public int Id { get; set; }

    public string Schedule { get; set; } = "Hourly";

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
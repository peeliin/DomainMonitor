namespace DomainMonitor.Domain.Entities;

public class CheckLog
{
    public int Id { get; set; }

    public int MonitoredDomainId { get; set; }

    public string CheckType { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime? ExpirationDate { get; set; }

    public string? Message { get; set; }

    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;

    public MonitoredDomain? MonitoredDomain { get; set; }
}
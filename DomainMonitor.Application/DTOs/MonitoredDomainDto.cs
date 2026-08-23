namespace DomainMonitor.Application.DTOs;

public class MonitoredDomainDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime? DomainRegistrationDate { get; set; }

    public DateTime? DomainExpirationDate { get; set; }

    public DateTime? SslStartDate { get; set; }

    public DateTime? SslExpirationDate { get; set; }

    public DateTime? LastCheckedAt { get; set; }
}
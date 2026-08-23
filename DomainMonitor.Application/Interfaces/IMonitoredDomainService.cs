using DomainMonitor.Application.DTOs;

namespace DomainMonitor.Application.Interfaces;

public interface IMonitoredDomainService
{
    Task<List<MonitoredDomainDto>> GetAllAsync();

    Task CreateAsync(CreateMonitoredDomainDto dto);

    Task DeleteAsync(int id);
}
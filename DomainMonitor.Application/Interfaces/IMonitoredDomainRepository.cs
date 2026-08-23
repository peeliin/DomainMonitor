using DomainMonitor.Domain.Entities;

namespace DomainMonitor.Application.Interfaces;

public interface IMonitoredDomainRepository
{
    Task<List<MonitoredDomain>> GetAllAsync();

    Task<MonitoredDomain?> GetByIdAsync(int id);

    Task AddAsync(MonitoredDomain monitoredDomain);

    Task DeleteAsync(MonitoredDomain monitoredDomain);

    Task<bool> ExistsAsync(string name);
}
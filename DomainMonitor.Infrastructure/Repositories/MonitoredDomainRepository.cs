using DomainMonitor.Application.Interfaces;
using DomainMonitor.Domain.Entities;
using DomainMonitor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DomainMonitor.Infrastructure.Repositories;

public class MonitoredDomainRepository : IMonitoredDomainRepository
{
    private readonly DomainMonitorDbContext _context;

    public MonitoredDomainRepository(DomainMonitorDbContext context)
    {
        _context = context;
    }

    public async Task<List<MonitoredDomain>> GetAllAsync()
    {
        return await _context.MonitoredDomains
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<MonitoredDomain?> GetByIdAsync(int id)
    {
        return await _context.MonitoredDomains
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(MonitoredDomain monitoredDomain)
    {
        await _context.MonitoredDomains.AddAsync(monitoredDomain);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(MonitoredDomain monitoredDomain)
    {
        _context.MonitoredDomains.Remove(monitoredDomain);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string name)
    {
        return await _context.MonitoredDomains
            .AnyAsync(x => x.Name == name);
    }
}
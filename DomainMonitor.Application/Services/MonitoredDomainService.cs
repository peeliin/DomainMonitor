using DomainMonitor.Application.DTOs;
using DomainMonitor.Application.Interfaces;
using DomainMonitor.Domain.Entities;

namespace DomainMonitor.Application.Services;

public class MonitoredDomainService : IMonitoredDomainService
{
    private readonly IMonitoredDomainRepository _repository;

    public MonitoredDomainService(IMonitoredDomainRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<MonitoredDomainDto>> GetAllAsync()
    {
        var domains = await _repository.GetAllAsync();

        return domains.Select(x => new MonitoredDomainDto
        {
            Id = x.Id,
            Name = x.Name,
            DomainRegistrationDate = x.DomainRegistrationDate,
            DomainExpirationDate = x.DomainExpirationDate,
            SslStartDate = x.SslStartDate,
            SslExpirationDate = x.SslExpirationDate,
            LastCheckedAt = x.LastCheckedAt
        }).ToList();
    }

    public async Task CreateAsync(CreateMonitoredDomainDto dto)
    {
        var name = dto.Name
            .Trim()
            .Replace("https://", "", StringComparison.OrdinalIgnoreCase)
            .Replace("http://", "", StringComparison.OrdinalIgnoreCase)
            .TrimEnd('/');

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Domain adı boş bırakılamaz.");
        }

        if (await _repository.ExistsAsync(name))
        {
            throw new ArgumentException("Bu domain zaten ekli.");
        }

        await _repository.AddAsync(new MonitoredDomain
        {
            Name = name
        });
    }

    public async Task DeleteAsync(int id)
    {
        var domain = await _repository.GetByIdAsync(id);

        if (domain is null)
        {
            throw new ArgumentException("Domain bulunamadı.");
        }

        await _repository.DeleteAsync(domain);
    }
}
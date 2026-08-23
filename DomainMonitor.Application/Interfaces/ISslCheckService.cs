namespace DomainMonitor.Application.Interfaces;

public interface ISslCheckService
{
    Task CheckAllAsync();
}
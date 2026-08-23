namespace DomainMonitor.Application.Interfaces;

public interface IJobSettingService
{
    Task<string> GetScheduleAsync();

    Task UpdateScheduleAsync(string schedule);
}
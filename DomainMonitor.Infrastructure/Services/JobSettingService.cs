using DomainMonitor.Application.Interfaces;
using DomainMonitor.Domain.Entities;
using DomainMonitor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DomainMonitor.Infrastructure.Services;

public class JobSettingService : IJobSettingService
{
    private readonly DomainMonitorDbContext _context;

    public JobSettingService(DomainMonitorDbContext context)
    {
        _context = context;
    }

    public async Task<string> GetScheduleAsync()
    {
        var setting = await _context.JobSettings.FirstOrDefaultAsync();

        if (setting is not null)
        {
            return setting.Schedule;
        }

        setting = new JobSetting();

        await _context.JobSettings.AddAsync(setting);
        await _context.SaveChangesAsync();

        return setting.Schedule;
    }

    public async Task UpdateScheduleAsync(string schedule)
    {
        var setting = await _context.JobSettings.FirstOrDefaultAsync();

        if (setting is null)
        {
            setting = new JobSetting();
            await _context.JobSettings.AddAsync(setting);
        }

        setting.Schedule = schedule;
        setting.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }
}
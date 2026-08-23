using DomainMonitor.Application.DTOs;
using DomainMonitor.Application.Interfaces;
using Hangfire;
using Microsoft.AspNetCore.Mvc;

namespace DomainMonitor.Web.Controllers;

public class DomainsController : Controller
{
    private readonly IMonitoredDomainService _service;
    private readonly IJobSettingService _jobSettingService;
    private readonly IBackgroundJobClient _backgroundJobClient;

    public DomainsController(
        IMonitoredDomainService service,
        IJobSettingService jobSettingService,
        IBackgroundJobClient backgroundJobClient)
    {
        _service = service;
        _jobSettingService = jobSettingService;
        _backgroundJobClient = backgroundJobClient;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Schedule = await _jobSettingService.GetScheduleAsync();

        return View(await _service.GetAllAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMonitoredDomainDto dto)
    {
        try
        {
            await _service.CreateAsync(dto);
            TempData["Success"] = "Domain eklendi.";
        }
        catch (ArgumentException exception)
        {
            TempData["Error"] = exception.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult RunNow()
    {
        _backgroundJobClient.Enqueue<ISslCheckService>(
            service => service.CheckAllAsync());

        TempData["Success"] = "Kontrol arka plana eklendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSchedule(string schedule)
    {
        if (schedule != "Hourly" && schedule != "Daily")
        {
            TempData["Error"] = "Geçersiz zaman aralığı.";

            return RedirectToAction(nameof(Index));
        }

        await _jobSettingService.UpdateScheduleAsync(schedule);

        var cron = schedule == "Daily"
    ? Cron.Daily()
    : Cron.Hourly();

        RecurringJob.AddOrUpdate<ISslCheckService>(
            "ssl-check-job",
            service => service.CheckAllAsync(),
            cron);

        TempData["Success"] = schedule == "Daily"
            ? "Kontrol günlük olarak ayarlandı."
            : "Kontrol saatlik olarak ayarlandı.";

        return RedirectToAction(nameof(Index));
    }
}
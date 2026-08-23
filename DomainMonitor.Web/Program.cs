using DomainMonitor.Application.Interfaces;
using DomainMonitor.Application.Services;
using DomainMonitor.Infrastructure.Data;
using DomainMonitor.Infrastructure.Repositories;
using DomainMonitor.Infrastructure.Services;
using Hangfire;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<DomainMonitorDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IMonitoredDomainRepository, MonitoredDomainRepository>();
builder.Services.AddScoped<IMonitoredDomainService, MonitoredDomainService>();
builder.Services.AddHttpClient("RdapClient", client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("DomainMonitor/1.0");
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddScoped<ISslCheckService, SslCheckService>();
builder.Services.AddScoped<IJobSettingService, JobSettingService>();

builder.Services.AddHangfire(configuration =>
    configuration.UseSqlServerStorage(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHangfireServer();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.UseHangfireDashboard("/hangfire");

using (var scope = app.Services.CreateScope())
{
    var jobSettingService =
        scope.ServiceProvider.GetRequiredService<IJobSettingService>();

    var schedule = await jobSettingService.GetScheduleAsync();

    var cron = schedule == "Daily"
    ? Cron.Daily()
    : Cron.Hourly();

    RecurringJob.AddOrUpdate<ISslCheckService>(
        "ssl-check-job",
        service => service.CheckAllAsync(),
        cron);
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Domains}/{action=Index}/{id?}");

app.Run();
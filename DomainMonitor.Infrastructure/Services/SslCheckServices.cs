using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using DomainMonitor.Application.Interfaces;
using DomainMonitor.Domain.Entities;
using DomainMonitor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DomainMonitor.Infrastructure.Services;

public class SslCheckService : ISslCheckService
{
    private readonly DomainMonitorDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private static readonly TimeSpan ConnectionTimeout = TimeSpan.FromSeconds(10);

    public SslCheckService(DomainMonitorDbContext context, IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
    }

    public async Task CheckAllAsync()
    {
        var domains = await _context.MonitoredDomains
            .Where(x => x.IsActive)
            .ToListAsync();

        foreach (var domain in domains)
        {
            try
            {
                var domainDates = await GetDomainDatesAsync(domain.Name);

                if (domainDates.RegistrationDate.HasValue)
                {
                    domain.DomainRegistrationDate = domainDates.RegistrationDate;
                }

                if (domainDates.ExpirationDate.HasValue)
                {
                    domain.DomainExpirationDate = domainDates.ExpirationDate;
                }

                try
                {
                    using var cts = new CancellationTokenSource(ConnectionTimeout);

                    using var tcpClient = new TcpClient();
                    await tcpClient.ConnectAsync(domain.Name, 443, cts.Token);

                    using var sslStream = new SslStream(
                        tcpClient.GetStream(),
                        false,
                        (_, _, _, _) => true);

                    await sslStream.AuthenticateAsClientAsync(
                        new SslClientAuthenticationOptions
                        {
                            TargetHost = domain.Name
                        }, cts.Token);

                    using var certificate =
                        new X509Certificate2(sslStream.RemoteCertificate!);

                    domain.SslStartDate = certificate.NotBefore.ToUniversalTime();
                    domain.SslExpirationDate = certificate.NotAfter.ToUniversalTime();
                    domain.LastCheckedAt = DateTime.UtcNow;

                    _context.CheckLogs.Add(new CheckLog
                    {
                        MonitoredDomainId = domain.Id,
                        CheckType = "SSL",
                        Status = GetStatus(domain.SslExpirationDate.Value),
                        ExpirationDate = domain.SslExpirationDate,
                        Message = "SSL sertifikası kontrol edildi."
                    });
                }
                catch (Exception exception)
                {
                    domain.LastCheckedAt = DateTime.UtcNow;

                    _context.CheckLogs.Add(new CheckLog
                    {
                        MonitoredDomainId = domain.Id,
                        CheckType = "SSL",
                        Status = "Failed",
                        Message = exception.Message.Length > 400
                            ? exception.Message[..400]
                            : exception.Message
                    });
                }

                if (domain.DomainExpirationDate.HasValue)
                {
                    _context.CheckLogs.Add(new CheckLog
                    {
                        MonitoredDomainId = domain.Id,
                        CheckType = "Domain",
                        Status = GetStatus(domain.DomainExpirationDate.Value),
                        ExpirationDate = domain.DomainExpirationDate,
                        Message = "Domain kayıt bilgileri kontrol edildi."
                    });
                }

                await _context.SaveChangesAsync();
            }
            catch
            {
            }
        }
    }

    private async Task<(DateTime? RegistrationDate, DateTime? ExpirationDate)>
        GetDomainDatesAsync(string domain)
    {
        try
        {
            var endpoint = domain.EndsWith(".com", StringComparison.OrdinalIgnoreCase)
                ? $"https://rdap.verisign.com/com/v1/domain/{domain}"
                : $"https://rdap.org/domain/{domain}";

            using var client = _httpClientFactory.CreateClient("RdapClient");

            using var response = await client.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
            {
                return (null, null);
            }

            using var document = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync());

            if (!document.RootElement.TryGetProperty("events", out var events))
            {
                return (null, null);
            }

            DateTime? registrationDate = null;
            DateTime? expirationDate = null;

            foreach (var item in events.EnumerateArray())
            {
                if (!item.TryGetProperty("eventAction", out var actionElement) ||
                    !item.TryGetProperty("eventDate", out var dateElement))
                {
                    continue;
                }

                var action = actionElement.GetString();
                var dateText = dateElement.GetString();

                if (!DateTimeOffset.TryParse(dateText, out var date))
                {
                    continue;
                }

                if (action?.Contains("registration",
                        StringComparison.OrdinalIgnoreCase) == true)
                {
                    registrationDate = date.UtcDateTime;
                }

                if (action?.Contains("expiration",
                        StringComparison.OrdinalIgnoreCase) == true)
                {
                    expirationDate = date.UtcDateTime;
                }
            }

            return (registrationDate, expirationDate);
        }
        catch
        {
            return (null, null);
        }
    }

    private static string GetStatus(DateTime expirationDate)
    {
        if (expirationDate < DateTime.UtcNow)
        {
            return "Expired";
        }

        if (expirationDate <= DateTime.UtcNow.AddDays(30))
        {
            return "ExpiringSoon";
        }

        return "Valid";
    }
}
using Core.Application.Dtos;
using Core.Application.Interfaces.ServiceAbstractions;
using Core.Application.Requests;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Net.Security;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace Infrastructure.Services
{
    public class HealthCheckService(IHttpClientFactory httpFactory,
     AppMonitorDbContext context, IDbConnectionFactory dbConnectionFactory,
     ILogger<HealthCheckService> logger,
     INotificationService notificationService) : IHealthCheckService
    {
        private readonly IHttpClientFactory _httpFactory = httpFactory;
        private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;
        private readonly AppMonitorDbContext _context = context;
        private readonly INotificationService _notificationService = notificationService;
        private readonly ILogger<HealthCheckService> _logger = logger;
        public async Task<DatabaseCheck> CheckDatabaseAsync(DatabaseConnection db, CancellationToken ct)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                using var conn = _dbConnectionFactory.Create(db.Provider, db.ConnectionString);
                await conn.OpenAsync();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT 1";
                await cmd.ExecuteReaderAsync();
                sw.Stop();

                return new DatabaseCheck
                {
                    DatabaseConnectionId = db.Id,
                    Status = CheckStatus.Healthy,
                    ResponseTimeMs = (int)sw.ElapsedMilliseconds,
                    CheckedAt = DateTime.UtcNow,
                };
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new DatabaseCheck
                {
                    DatabaseConnectionId = db.Id,
                    Status = CheckStatus.Critical,
                    ErrorMessage = ex.Message,
                    ResponseTimeMs = (int)sw.ElapsedMilliseconds,
                    CheckedAt = DateTime.UtcNow,
                };
            }
        }

        public async Task<SoftDatabaseCheck> SoftCheckDatabaseAsync(App app, CancellationToken ct)
        {
            var client = _httpFactory.CreateClient("monitor");
            var sw = Stopwatch.StartNew();

            try
            {
                var response = new HttpResponseMessage();
                if (app.HttpMethod == HttpMethods.Post)
                {
                    response = await client.PostAsync(app.DatabaseHealthUrl, null);
                }
                else
                {
                    response = await client.GetAsync(app.DatabaseHealthUrl);
                }
                sw.Stop();
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                var objectResponse = JsonSerializer.Deserialize<DatabaseCheckResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                });
                return new SoftDatabaseCheck
                {
                    ApplicationId = app.Id,
                    Status = objectResponse?.Status == "healthy" ? CheckStatus.Healthy : CheckStatus.Critical,
                    ResponseTimeMs = (int)sw.ElapsedMilliseconds,
                    CheckedAt = DateTime.UtcNow,
                };
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new SoftDatabaseCheck
                {
                    ApplicationId = app.Id,
                    Status = CheckStatus.Critical,
                    ErrorMessage = ex.Message,
                    ResponseTimeMs = (int)sw.ElapsedMilliseconds,
                    CheckedAt = DateTime.UtcNow,
                };
            }
        }


        public async Task<ApplicationCheck> CheckHttpAsync(App app, CancellationToken ct)
        {
            var client = _httpFactory.CreateClient("monitor");
            var sw = Stopwatch.StartNew();
            ApplicationCheck check;

            try
            {
                var response = app.HttpMethod == HttpMethods.Post
                    ? await client.PostAsync(app.HealthCheckUrl, null, ct)
                    : await client.GetAsync(app.HealthCheckUrl, ct);
                sw.Stop();

                var status = response.IsSuccessStatusCode
                    ? (sw.ElapsedMilliseconds > 10000 ? CheckStatus.Degraded : CheckStatus.Healthy)
                    : CheckStatus.Critical;

                check = new ApplicationCheck
                {
                    Id = Guid.NewGuid(),
                    ApplicationId = app.Id,
                    Type = CheckType.Http,
                    StatusCode = (int)response.StatusCode,
                    ResponseTimeMs = (int)sw.ElapsedMilliseconds,
                    Status = status,
                    CheckedAt = DateTime.UtcNow,
                };
            }
            catch (Exception ex)
            {
                sw.Stop();
                check = new ApplicationCheck
                {
                    Id = Guid.NewGuid(),
                    ApplicationId = app.Id,
                    Type = CheckType.Http,
                    Status = CheckStatus.Critical,
                    ErrorMessage = ex.Message,
                    ResponseTimeMs = (int)sw.ElapsedMilliseconds,
                    CheckedAt = DateTime.UtcNow
                };
            }

            await CheckAndNotifyCriticalStreakAsync(app, ct);
            return check;
        }



        public async Task<Metric> CheckMetricsAsync(App app, CancellationToken ct)
        {
            var client = _httpFactory.CreateClient("monitor");

            try
            {
                var response = await client.GetAsync(app.MetricsUrl);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var payload = JsonSerializer.Deserialize<Metric>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                var metric = new Metric
                {
                    ApplicationId = app.Id,
                    CheckedAt = DateTime.UtcNow,
                    ChildMetrics = payload?.ChildMetrics?.Select(s => new ChildMetric
                    {
                        Name = s.Name,
                        GrandChildMetrics = s.GrandChildMetrics
                    }).ToList() ?? []
                };

                return metric;
            }
            catch (Exception ex)
            {
                // log it
                return new Metric
                {
                    ApplicationId = app.Id,
                    CheckedAt = DateTime.Now
                };
            }
        }

        public async Task<SslCertificate> CheckSslAsync(App app, CancellationToken ct)
        {
            var uri = new Uri(app.HealthCheckUrl);
            using var tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(uri.Host, 443);
            using var sslStream = new SslStream(tcpClient.GetStream());
            await sslStream.AuthenticateAsClientAsync(uri.Host);

            var cert = sslStream.RemoteCertificate as X509Certificate2;
            var expiry = cert!.NotAfter.ToUniversalTime();
            var daysLeft = (expiry - DateTime.UtcNow).Days;

            return new SslCertificate
            {
                Id = Guid.NewGuid(),
                ApplicationId = app.Id,
                Domain = uri.Host,
                //Issuer = uri.,
                ExpiresAt = expiry,
                Status = daysLeft < 0 ? SslStatus.Expired
                    : daysLeft < 30 ? SslStatus.ExpiringSoon
                    : SslStatus.Valid,
                LastCheckedAt = DateTime.UtcNow,
            };
        }


        private async Task CheckAndNotifyCriticalStreakAsync(App app, CancellationToken ct)
        {
            var lastFourStatus = await _context.ApplicationChecks
                .Where(x => x.ApplicationId == app.Id)
                .OrderByDescending(x => x.CheckedAt)
                .Select(x => x.Status)
                .Take(4).ToListAsync(ct);

            bool isNewCriticalStreak = lastFourStatus.Count >= 3
                && lastFourStatus.Take(3).All(x => x == CheckStatus.Critical)
                && (
                    lastFourStatus.Count < 4 ||
                    lastFourStatus[3] != CheckStatus.Critical
                   );

            if (!isNewCriticalStreak) return;

            try
            {
                var emails = await _context.Users.Select(x => x.Email).ToListAsync(ct);
                await _notificationService.SendNotification(new SendNotificationRequest
                {
                    From = "IBAM monitoring client",
                    To = emails,
                    Subject = $"Application Failure - {app.Name}",
                    MessageBody = $"🔴 {app.Name} ({app.Environment}) is reporting Critical status — 3 consecutive failed checks as of {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC. Please investigate immediately.",
                    UseTemplate = false,
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send critical-streak notification for {AppName}", app.Name);
            }
        }
    }
}

using Core.Application.Interfaces.ServiceAbstractions;
using Core.Domain.Entities;
using Core.Domain.Entities.Tenancy;
using Finbuckle.MultiTenant.Abstractions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public class MonitoringWorker(IServiceScopeFactory scopeFactory,
ILogger<MonitoringWorker> logger) : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
        private readonly ILogger<MonitoringWorker> _logger = logger;
        private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(30);
        private const int MaxDegreeOfParallelism = 5; 

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            while (!stoppingToken.IsCancellationRequested)
            {
                var shouldStop = false;

                try
                {
                    await RunMonitoringCycleAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    shouldStop = true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Monitoring cycle failed unexpectedly");
                }
                finally
                {
                    if (!shouldStop)
                    {
                        try
                        {
                            await Task.Delay(PollInterval, stoppingToken);
                        }
                        catch (OperationCanceledException)
                        {
                            shouldStop = true;
                        }
                    }
                }

                if (shouldStop)
                {
                    break;
                }
            }
        }

        private async Task RunMonitoringCycleAsync(CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var tenantStore = scope.ServiceProvider.GetRequiredService<IMultiTenantStore<AppTenantInfo>>();
            var tenants = await tenantStore.GetAllAsync();

            foreach(var tenant in tenants)
            {
                using var tenantScope = _scopeFactory.CreateScope();
                var accessorSetter = tenantScope.ServiceProvider
                   .GetRequiredService<IMultiTenantContextSetter>();
                accessorSetter.MultiTenantContext = new MultiTenantContext<AppTenantInfo>(tenant);

                var db = scope.ServiceProvider.GetRequiredService<AppMonitorDbContext>();

                var apps = await db.Applications
                    .Where(a => a.IsActive)
                    .Include(a => a.DatabaseConnections)
                    .Include(a => a.AlertRules).ThenInclude(r => r.Channels)
                    .Include(a => a.MaintenanceWindows)
                    .AsNoTracking()
                    .ToListAsync(stoppingToken);


                var now = DateTime.UtcNow;

                var options = new ParallelOptions
                {
                    MaxDegreeOfParallelism = MaxDegreeOfParallelism,
                    CancellationToken = stoppingToken
                };


                await Parallel.ForEachAsync(apps, options, async (app, ct) =>
                {
                    try
                    {
                        await CheckSingleAppAsync(app, now, ct);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Health check failed for app {AppId} ({AppName})", app.Id, app.Name);
                    }
                });

            }
        }



        private async Task CheckSingleAppAsync(App app, DateTime now, CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppMonitorDbContext>();
            var checker = scope.ServiceProvider.GetRequiredService<IHealthCheckService>();
            var metricChecker = scope.ServiceProvider.GetRequiredService<IMetricsService>();
            var incidentService = scope.ServiceProvider.GetRequiredService<IIncidentService>();

            var inMaintenance = app.MaintenanceWindows.Any(w => w.StartsAt <= now && w.EndsAt >= now);
            if (inMaintenance)
            {
                _logger.LogInformation("Skipping checks for {AppName} — in maintenance window", app.Name);
                return;
            }


            var httpCheck = await checker.CheckHttpAsync(app, ct);
            db.ApplicationChecks.Add(httpCheck);
            await db.SaveChangesAsync(ct);


            if (app.DatabaseConnections.Any())
            {
                foreach (var dbConn in app.DatabaseConnections.Where(d => d.IsActive))
                {
                    try
                    {
                        var dbCheck = await checker.CheckDatabaseAsync(dbConn, ct);
                        db.DatabaseChecks.Add(dbCheck);
                        await db.SaveChangesAsync(ct);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "DB check failed for {AppName} / {Connection}", app.Name, dbConn.Id);
                    }
                }
            }

            //if (!string.IsNullOrEmpty(app.DatabaseHealthUrl))
            //{
            //    try
            //    {
            //        var dbHealth = await checker.SoftCheckDatabaseAsync(app, ct);
            //        db.SoftDatabaseChecks.Add(dbHealth);
            //        await db.SaveChangesAsync(ct);
            //    }
            //    catch (Exception ex)
            //    {
            //        _logger.LogError(ex, "Soft DB check failed for {AppName}", app.Name);
            //    }
            //}

            if (!string.IsNullOrEmpty(app.MetricsUrl))
            {
                try
                {
                    var metrics = await metricChecker.LogMetricsAsync(app);
                    db.Metrics.Add(metrics);
                    await db.SaveChangesAsync(ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Metrics check failed for {AppName}", app.Name);
                }
            }

            var lastSsl = await db.SslCertificates
                .Where(s => s.ApplicationId == app.Id)
                .OrderByDescending(s => s.LastCheckedAt)
                .FirstOrDefaultAsync(ct);

            if (lastSsl == null || (now - lastSsl.LastCheckedAt).TotalHours > 24)
            {
                try
                {
                    var sslResult = await checker.CheckSslAsync(app, ct);
                    db.SslCertificates.Add(sslResult);
                    await db.SaveChangesAsync(ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SSL check failed for {AppName}", app.Name);
                }
            }

            try
            {
                await incidentService.EvaluateAsync(app, httpCheck, ct);
                await db.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Incident evaluation failed for {AppName}", app.Name);
            }
        }
    }
}

using Core.Domain.Entities.Tenancy;
using Finbuckle.MultiTenant.Abstractions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public class DbCleanupWorker(IServiceScopeFactory scopeFactory, ILogger<DbCleanupWorker> logger)
    : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
        private readonly ILogger<DbCleanupWorker> _logger = logger;
        private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(30);
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var shouldStop = false;

                try
                {
                    await RunDbCleanupAsync(stoppingToken);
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


        private async Task RunDbCleanupAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var tenantStore = scope.ServiceProvider.GetRequiredService<IMultiTenantStore<AppTenantInfo>>();
            var tenants = await tenantStore.GetAllAsync();

            var cutoff = DateTime.UtcNow.AddMonths(-1);

            foreach (var tenant in tenants)
            {
                using var tenantScope = _scopeFactory.CreateScope();

                var accessorSetter = tenantScope.ServiceProvider
                    .GetRequiredService<IMultiTenantContextSetter>();
                accessorSetter.MultiTenantContext = new MultiTenantContext<AppTenantInfo>(tenant);


                var context = tenantScope.ServiceProvider.GetRequiredService<AppMonitorDbContext>();

                await context.Metrics
                    .Where(x => x.CheckedAt < cutoff)
                    .ExecuteDeleteAsync(cancellationToken);

                await context.ApplicationChecks
                    .Where(a => a.CheckedAt < cutoff)
                    .ExecuteDeleteAsync(cancellationToken);
            }
        }
    }
}

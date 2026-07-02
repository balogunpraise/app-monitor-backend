using Core.Domain.Entities;

namespace Core.Application.Interfaces.ServiceAbstractions
{
    public interface IHealthCheckService
    {
        Task<ApplicationCheck> CheckHttpAsync(App app, CancellationToken ct);
        Task<DatabaseCheck> CheckDatabaseAsync(DatabaseConnection db, CancellationToken ct);
        Task<SslCertificate> CheckSslAsync(App app, CancellationToken ct);
        Task<SoftDatabaseCheck> SoftCheckDatabaseAsync(App app, CancellationToken ct);
        Task<Metric> CheckMetricsAsync(App app, CancellationToken ct);
    }
}

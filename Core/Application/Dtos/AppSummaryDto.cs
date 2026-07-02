 using Core.Domain.Enums;

namespace Core.Application.Dtos
{
    public class AppSummaryDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string Environment { get; init; }
        public string HealthCheckUrl { get; init; }
        public string OverallStatus { get; init; }
        public string MetricsUrl { get; set; }
        public double UptimePercent { get; init; }
        public int LatestResponseTimeMs { get; init; }
        public int CheckIntervalSeconds { get; init; }
        public bool IsActive { get; init; }
        public int OpenIncidentCount { get; init; }
        public SslSummaryDto? Ssl { get; init; }
        public DateTime CreatedAt { get; init; }
    }

    public record AppDetailDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string MetricsUrl { get; set; }
        public string Description { get; init; }
        public string Environment { get; init; }
        public string HealthCheckUrl { get; init; }
        public string OverallStatus { get; init; }
        public double UptimePercent { get; init; }
        public int CheckIntervalSeconds { get; init; }
        public bool IsActive { get; init; }
        public Guid CreatedByUserId { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
        public IReadOnlyList<AppMetricResponse> Metrics { get; init; } = [];
        public IReadOnlyList<ApplicationCheckDto> RecentChecks { get; init; } = [];
        public IReadOnlyList<DatabaseConnectionDto> DatabaseConnections { get; init; } = [];
        public IReadOnlyList<IncidentSummaryDto> OpenIncidents { get; init; } = [];
        public IReadOnlyList<SslCertificateDto> SslCertificates { get; init; } = [];
        public IReadOnlyList<AlertRuleDto> AlertRules { get; init; } = [];
        public IReadOnlyList<MaintenanceWindowDto> MaintenanceWindows { get; init; } = [];

    }
}

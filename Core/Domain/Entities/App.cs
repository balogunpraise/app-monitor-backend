using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class App : AuditableEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public EnvironmentType Environment { get; set; }
        public string HealthCheckUrl { get; set; }
        public string DatabaseHealthUrl { get; set; }
        public HttpMethods HttpMethod { get; set; } = HttpMethods.Get;
        public string MetricsUrl { get; set; }
        public int CheckIntervalSeconds { get; set; }
        public bool IsActive { get; set; }
        public ICollection<DatabaseConnection> DatabaseConnections { get; set; } = [];
        public ICollection<ApplicationCheck> Checks { get; set; } = [];
        public ICollection<Incident> Incidents { get; set; } = [];
        public ICollection<SslCertificate> SslCertificates { get; set; } = [];
        public ICollection<AlertRule> AlertRules { get; set; } = [];
        public ICollection<MaintenanceWindow> MaintenanceWindows { get; set; } = [];
        public ICollection<ApplicationPermission> Permissions { get; set; } = [];
        public ICollection<Metric> Metrics { get; set; } = [];
    }
}

using Core.Domain.Enums;

namespace Core.Application.Requests
{
    public record CreateAppRequest
    {
        public string Name { get; init; }
        public string Description { get; init; }
        public EnvironmentType Environment { get; init; }
        public string HealthCheckUrl { get; init; }
        public HttpMethods HttpMethod { get; init; }
        public string DatabaseHealthUrl { get; init; }
        public string MetricsUrl { get; set; }
    }

    public record UpdateAppRequest
    {
        public string Name { get; init; }
        public string Description { get; init; }
        public string HealthCheckUrl { get; init; }
        public int CheckIntervalSeconds { get; init; }
        public bool IsActive { get; init; }
    }
}

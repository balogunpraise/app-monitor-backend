using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class Incident : BaseEntity
    {
        public Guid ApplicationId { get; set; }
        public string Title { get; set; } = string.Empty;
        public CheckType AffectedCheckType { get; set; }
        public IncidentSeverity Severity { get; set; }  // Critical, High, Medium, Low
        public IncidentStatus Status { get; set; }       // Open, Investigating, Resolved
        public string? RootCause { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public int? DurationMinutes { get; set; }

        public App Application { get; set; } = null!;
        public ICollection<IncidentEvent> Events { get; set; } = [];
    }
}

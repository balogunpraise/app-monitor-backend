using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class IncidentEvent : BaseEntity
    {
        public Guid IncidentId { get; set; }
        public string Message { get; set; } = string.Empty;
        public Guid? CreatedByUserId { get; set; }      // null = system generated
        public DateTime CreatedAt { get; set; }

        public Incident Incident { get; set; } = null!;
    }
}

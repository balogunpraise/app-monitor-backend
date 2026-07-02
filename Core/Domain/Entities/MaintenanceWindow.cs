using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class MaintenanceWindow : BaseEntity
    {
        public Guid ApplicationId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }
        public bool SuppressAlerts { get; set; } = true;
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }

        public App Application { get; set; } = null!;
    }
}

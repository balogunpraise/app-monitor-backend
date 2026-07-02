using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class AlertNotification
    {
        public Guid Id { get; set; }
        public Guid AlertRuleId { get; set; }
        public Guid? IncidentId { get; set; }
        public string Message { get; set; } = string.Empty;
        public NotificationStatus Status { get; set; }  // Sent, Failed, Suppressed
        public string? FailureReason { get; set; }
        public DateTime SentAt { get; set; }

        public AlertRule AlertRule { get; set; } = null!;
    }
}

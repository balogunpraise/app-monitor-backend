using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class AlertChannel : BaseEntity
    {
        public Guid AlertRuleId { get; set; }
        public ChannelType Type { get; set; }           
        public string Destination { get; set; } = string.Empty;  
        public bool IsActive { get; set; } = true;

        public AlertRule AlertRule { get; set; } = null!;
    }
}

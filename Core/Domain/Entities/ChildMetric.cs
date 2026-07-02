using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class ChildMetric : BaseEntity
    {
        public string Name { get; set; }
        public string GrandChildMetrics { get; set; }
    }
}

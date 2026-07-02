using Finbuckle.MultiTenant.Abstractions;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class Metric : BaseEntity
    {
        public Guid ApplicationId { get; set; }
        [ForeignKey(nameof(ApplicationId))]
        public App Application { get; set; }
        public DateTime CheckedAt { get; set; }
        public List<ChildMetric> ChildMetrics { get; set; } = [];
    }
}

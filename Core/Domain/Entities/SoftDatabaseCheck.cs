using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class SoftDatabaseCheck : BaseEntity
    {
        public Guid ApplicationId { get; set; }
        public CheckStatus Status { get; set; }
        public int ResponseTimeMs { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime CheckedAt { get; set; }
        [ForeignKey(nameof(ApplicationId))]
        public App Application { get; set; }
    }
}

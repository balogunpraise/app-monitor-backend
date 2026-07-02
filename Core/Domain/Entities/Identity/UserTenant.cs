using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities.Identity
{
    public class UserTenant : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public string TenantId { get; set; } = string.Empty; 
        public TenantInfo Tenant { get; set; }
        public SystemRole Role { get; set; } = SystemRole.Member;
        public bool IsActive { get; set; } = true;
        public DateTime JoinedAt { get; set; }
    }
}

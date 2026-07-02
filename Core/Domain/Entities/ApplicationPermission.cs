using Core.Domain.Entities.Identity;
using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class ApplicationPermission : BaseEntity
    {
        public Guid ApplicationId { get; set; }
        public Guid UserId { get; set; }
        public AppRole Role { get; set; }               
        public Guid GrantedByUserId { get; set; }
        public DateTime GrantedAt { get; set; }

        public App Application { get; set; } = null!;
        public User User { get; set; } = null!;
    }

}

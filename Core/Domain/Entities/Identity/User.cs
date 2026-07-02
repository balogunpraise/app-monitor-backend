using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace Core.Domain.Entities.Identity
{
    [MultiTenant]
    public class User : IdentityUser<Guid>
    {
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public bool PasswordChanged { get; set; }
        public ICollection<ApplicationPermission> AppPermissions { get; set; } = [];
    }
}

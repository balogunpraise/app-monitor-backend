using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities.Tenancy
{
    [MultiTenant]
    public class TenantSetting : BaseEntity
    {
        public string LogoUrl { get; set; }
    }
}

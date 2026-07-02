using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities.Tenancy
{
    public class AppTenantInfo : ITenantInfo
    {
        public required string Id { get; set; }
        public required string Identifier { get; set; }
        public string ConnectionString { get; set; }
        public string Name { get; set; }
    }
}

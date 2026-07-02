using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class DatabaseConnection : AuditableEntity
    {
        public Guid ApplicationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DatabaseProvider Provider { get; set; }  // PostgreSQL, SqlServer, MySQL, etc.
        public string ConnectionString { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public App Application { get; set; } = null!;
        public ICollection<DatabaseCheck> Checks { get; set; } = [];
    }
}

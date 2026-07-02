using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class DatabaseCheck : BaseEntity
    {
        public Guid DatabaseConnectionId { get; set; }
        public CheckStatus Status { get; set; }
        public int ResponseTimeMs { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CheckedAt { get; set; }

        public DatabaseConnection DatabaseConnection { get; set; } = null!;
    }
}

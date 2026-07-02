using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class SslCertificate : BaseEntity
    {
        public Guid ApplicationId { get; set; }
        public string Domain { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public DateTime IssuedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public int DaysUntilExpiry => (ExpiresAt - DateTime.UtcNow).Days;
        public SslStatus Status { get; set; }           // Valid, ExpiringSoon, Expired, Invalid
        public DateTime LastCheckedAt { get; set; }

        public App Application { get; set; } = null!;
    }

}

using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class ApplicationCheck : BaseEntity
    {
        public Guid ApplicationId { get; set; }
        public CheckType Type { get; set; }          
        public CheckStatus Status { get; set; }      
        public int ResponseTimeMs { get; set; }
        public int StatusCode { get; set; }          
        public string ErrorMessage { get; set; }
        public DateTime CheckedAt { get; set; }
        public App Application { get; set; } = null!;
    }
}

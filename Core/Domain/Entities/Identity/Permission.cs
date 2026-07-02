using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domain.Entities.Identity
{
    public class Permission : BaseEntity
    {
        public Guid UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }
        public Guid AppId { get; set; }
        [ForeignKey(nameof(AppId))]
        public App Application { get; set; }
        public string PermissionString { get; set; }
    }
}

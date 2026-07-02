namespace Core.Domain.Entities
{
    public class AuditableEntity : BaseEntity
    {
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

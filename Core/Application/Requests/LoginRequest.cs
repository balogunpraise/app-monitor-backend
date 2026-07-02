using System.ComponentModel.DataAnnotations;

namespace Core.Application.Requests
{
    public class LoginRequest
    {
        [Required]
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class SelectTenantRequest
    {
        public Guid UserId { get; set; }
        public string TenantId { get; set; }
    }
}

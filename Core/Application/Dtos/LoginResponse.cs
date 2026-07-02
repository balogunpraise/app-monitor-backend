using Core.Domain.Enums;

namespace Core.Application.Dtos
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public bool PasswordChanged { get; set; }
    }

    public class GlobalLoginResponse
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public string? RefreshToken { get; set; }
        public bool PasswordChanged { get; set; }
        public List<TenantMembershipDto> Tenants { get; set; } = [];
    }

    public class TenantMembershipDto
    {
        public string TenantId { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public SystemRole Role { get; set; }
        public bool IsActive { get; set; }
    }

    public class SelectTenantResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public TenantMembershipDto Tenant { get; set; } = null!;
    }
}

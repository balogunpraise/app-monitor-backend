using System.Security.Claims;

namespace Core.Application.ExtensionMethods
{
    public static class ClaimsPrincipalExtensions
    {
        public static string? GetTenantId(this ClaimsPrincipal user)
            => user.FindFirstValue("tenant_id");

        public static string? GetTenantRole(this ClaimsPrincipal user)
            => user.FindFirstValue("tenant_role");

        public static Guid GetUserId(this ClaimsPrincipal user)
            => Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}

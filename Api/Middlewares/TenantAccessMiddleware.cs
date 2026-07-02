using Core.Application.ExtensionMethods;
using Core.Domain.Entities.Tenancy;
using Finbuckle.MultiTenant.AspNetCore.Extensions;

namespace Api.Middlewares
{
    public class TenantAccessMiddleware
    {
        private readonly RequestDelegate _next;
        public TenantAccessMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var tenantInfo = context.GetMultiTenantContext<AppTenantInfo>()?.TenantInfo;
            var isAuthenticated = context.User.Identity?.IsAuthenticated == true;
            var claimedTenantId = context.User.GetTenantId();

            if (isAuthenticated && claimedTenantId is not null)
            {
                // User has a tenant-scoped token — every request from here on must resolve to that tenant
                if (tenantInfo is null || tenantInfo.Id != claimedTenantId)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsJsonAsync(new { reason = "tenant_access_denied" });
                    return;
                }
            }

            await _next(context);
        }
    }
}

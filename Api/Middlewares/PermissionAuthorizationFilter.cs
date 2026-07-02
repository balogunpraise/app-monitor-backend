using Core.Application.Dtos;
using Core.Application.Interfaces.ServiceAbstractions;
using Core.Domain.Entities.Tenancy;
using Finbuckle.MultiTenant.Abstractions;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Api.Middlewares
{
    public class PermissionAuthorizationFilter : IAsyncAuthorizationFilter
    {
        private readonly string _permission;
        private readonly string _role;
        private readonly AppMonitorDbContext _context;
        private readonly IPermissionCacheService _cache;
        private readonly IMultiTenantContextAccessor<AppTenantInfo> _tenantAccessor;

        public PermissionAuthorizationFilter(
            string permission,
            string role,
            AppMonitorDbContext context,
            IPermissionCacheService cache,
            IMultiTenantContextAccessor<AppTenantInfo> tenantAccessor)
        {
            _permission = permission;
            _role = role;
            _context = context;
            _cache = cache;
            _tenantAccessor = tenantAccessor;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            if (user.Identity is null || !user.Identity.IsAuthenticated)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
            {
                context.Result = new ForbidResult();
                return;
            }

            var tenantId = Guid.Parse(_tenantAccessor.MultiTenantContext!.TenantInfo!.Id);

            var auth = await _cache.GetUserAuthAsync(userId, tenantId, async () =>
            {
                var roles = await _context.UserRoles
                    .Where(ur => ur.UserId == userId)
                    .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
                    .ToListAsync();

                var permissions = await _context.Permissions
                    .Where(p => p.UserId == userId)
                    .Select(p => p.PermissionString)
                    .ToListAsync();

                return new UserAuthSnapShot(roles, permissions);
            });

            var hasPermission =
                (!string.IsNullOrEmpty(_role) && auth.Roles.Contains(_role)) ||
                auth.permissions.Contains(_permission);

            if (!hasPermission)
            {
                context.Result = new ForbidResult();
            }
        }
    }
}

using Core.Application.ExtensionMethods;
using Core.Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Api.Middlewares
{
    public class AppPermissionHandler : AuthorizationHandler<AppRoleRequirement, Guid>
    {
        private readonly AppMonitorDbContext _db;

        public AppPermissionHandler(AppMonitorDbContext dn) => _db = dn;

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            AppRoleRequirement requirement,
            Guid applicationId
         )
        {
            var userId = Guid.Parse(context.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var systemRole = context.User.FindFirstValue("system_role");
            if(systemRole == nameof(SystemRole.Admin) || systemRole == nameof(SystemRole.Owner))
            {
                context.Succeed(requirement);
                return;
            }

            var permission = await _db.ApplicationPermissions
                .FirstOrDefaultAsync(p => p.ApplicationId == applicationId && p.UserId == userId);

            if (permission != null && permission.Role >= requirement.MinimumRole)
            {
                context.Succeed(requirement);
            }
        }
    }
}

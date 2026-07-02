using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Core.Application.ExtensionMethods
{
    public class AppRoleRequirement : IAuthorizationRequirement
    {
        public AppRole MinimumRole { get; }
        public AppRoleRequirement(AppRole minimumRole) => MinimumRole = minimumRole;
    }
}

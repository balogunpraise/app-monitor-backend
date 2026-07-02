using Core.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace Core.Application.ExtensionMethods
{
    public static class IdentityExtensions
    {
        public static async Task<User> FindUserById(this UserManager<User> userManager, Guid userId)
        {
            return await userManager.FindByIdAsync(userId.ToString());
        }


        public static async Task<Role> FindRoleById(this RoleManager<Role> roleManager, Guid roleId)
        {
            return await roleManager.FindByIdAsync(roleId.ToString());
        }
    }
}

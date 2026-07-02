using Core.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class DatabaseSeeder
    {
        public async Task SeedDatabase(AppMonitorDbContext context, UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            await ApplyMigrations(context);
            await SeedAdminUser(userManager, roleManager);
        }

        private static async Task ApplyMigrations(AppMonitorDbContext context)
        {
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            if (pendingMigrations?.Any() == true)
            {
                await context.Database.MigrateAsync();
            }
        }


        private static async Task SeedAdminUser(UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            await SeedRoles(roleManager);
            //var users = new List<User>
            //{
            //    new()
            //    {
            //        Name = "Admin User",
            //        PhoneNumber = string.Empty,
            //        Email = "admin@example.com",
            //        UserName = "admin@example.com"
            //    },

            //    new()
            //    {
            //        Name = "Praise Test",
            //        PhoneNumber = string.Empty,
            //        Email = "praise@yopmail.com",
            //        UserName = "praise@yopmail.com"
            //    }
            //};
            //if (!userManager.Users.Any())
            //{

            //    foreach (var user in users)
            //    {
            //        var result = await userManager.CreateAsync(user, "Password123!");
            //        if (!result.Succeeded)
            //        {
            //            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            //            throw new Exception($"Failed to seed admin user: {errors}");
            //        }
            //        await userManager.AddToRoleAsync(user, "Admin");
            //    }
            //}
        }



        private static async Task SeedRoles(RoleManager<Role> roleManager)
        {
            if (!roleManager.Roles.Any())
            {
                var roles = new[] { "Admin", "Viewer", "Member" };
                foreach (var role in roles)
                {
                    var result = await roleManager.CreateAsync(new Role { Name = role });
                    if (!result.Succeeded)
                    {
                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        throw new Exception($"Failed to seed role '{role}': {errors}");
                    }
                }
            }
        }
    }
}

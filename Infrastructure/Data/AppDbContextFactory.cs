using Core.Domain.Entities.Tenancy;
using Finbuckle.MultiTenant.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppMonitorDbContext>
    {
        public AppMonitorDbContext CreateDbContext(string[] args)
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
            var config = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
               .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: false)
               .AddUserSecrets<AppDbContextFactory>(optional: true) 
               .AddEnvironmentVariables()
               .Build();

            var connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found for design-time context creation.");
            var options = new DbContextOptionsBuilder<AppMonitorDbContext>()
                .UseNpgsql(connectionString).Options;

            var dummyTenant = new AppTenantInfo { Id = "design-time", Identifier = "design-time" };
            return MultiTenantDbContext.Create<AppMonitorDbContext, AppTenantInfo>(dummyTenant, options);
        }
    }
}

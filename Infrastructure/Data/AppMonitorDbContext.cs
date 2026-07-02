using Core.Domain.Entities;
using Core.Domain.Entities.Identity;
using Core.Domain.Entities.Tenancy;
using Finbuckle.MultiTenant.Abstractions;
using Finbuckle.MultiTenant.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class AppMonitorDbContext : MultiTenantIdentityDbContext<User, Role, Guid>
    {
        public AppMonitorDbContext(IMultiTenantContextAccessor<AppTenantInfo> accessor) : base(accessor) { }

        public AppMonitorDbContext(IMultiTenantContextAccessor<AppTenantInfo> accessor, DbContextOptions<AppMonitorDbContext> options) : base(accessor, options)
        {

        } 
        public DbSet<App> Applications { get; set; }
        public DbSet<ApplicationCheck> ApplicationChecks { get; set; }
        public DbSet<DatabaseConnection> DatabaseConnections { get; set; }
        public DbSet<DatabaseCheck> DatabaseChecks { get; set; }
        public DbSet<SoftDatabaseCheck> SoftDatabaseChecks { get; set; }
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<IncidentEvent> IncidentEvents { get; set; }
        public DbSet<SslCertificate> SslCertificates { get; set; }
        public DbSet<AlertRule> AlertRules { get; set; }
        public DbSet<AlertChannel> AlertChannels { get; set; }
        public DbSet<AlertNotification> AlertNotifications { get; set; }
        public DbSet<MaintenanceWindow> MaintenanceWindows { get; set; }
        public DbSet<ApplicationPermission> ApplicationPermissions { get; set; }
        public DbSet<Metric> Metrics { get; set; }
        public DbSet<ChildMetric> ChildMetrics { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserTenant> UserTenants { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            mb.Ignore<AppTenantInfo>();

            mb.Entity<App>(e =>
            {
                e.HasKey(e => e.Id);
                e.Property(x => x.Name).HasMaxLength(200).IsRequired();
                e.Property(x => x.HealthCheckUrl).HasMaxLength(2000).IsRequired();
                e.HasMany(x => x.DatabaseConnections).WithOne(x => x.Application).HasForeignKey(x => x.ApplicationId).OnDelete(DeleteBehavior.Cascade);
                e.HasMany(x => x.Checks).WithOne(x => x.Application).HasForeignKey(x => x.ApplicationId).OnDelete(DeleteBehavior.Cascade);
                e.HasMany(x => x.Incidents).WithOne(x => x.Application).HasForeignKey(x => x.ApplicationId).OnDelete(DeleteBehavior.Cascade);
            });


            mb.Entity<DatabaseConnection>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.ConnectionString).HasMaxLength(4000).IsRequired();
                e.HasMany(x => x.Checks).WithOne(x => x.DatabaseConnection)
                    .HasForeignKey(x => x.DatabaseConnectionId).OnDelete(DeleteBehavior.Cascade);
            });

            mb.Entity<ApplicationPermission>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => new { x.ApplicationId, x.UserId }).IsUnique();
                e.HasOne(x => x.Application).WithMany(x => x.Permissions).HasForeignKey(x => x.ApplicationId);
                e.HasOne(x => x.User).WithMany(x => x.AppPermissions).HasForeignKey(x => x.UserId);
            });

            mb.Entity<SslCertificate>(e =>
            {
                e.HasKey(x => x.Id);
                e.Ignore(x => x.DaysUntilExpiry);
            });


            mb.Entity<AlertRule>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasMany(x => x.Channels).WithOne(x => x.AlertRule).HasForeignKey(x => x.AlertRuleId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasMany(x => x.Notifications).WithOne(x => x.AlertRule).HasForeignKey(x => x.AlertRuleId).OnDelete(DeleteBehavior.Cascade);
            });

            mb.Entity<Metric>(e =>
            {
                e.HasIndex(i => i.ApplicationId);
            });
        }
    }
}

using Core.Application.Interfaces.RepositoryAbstractions;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class AppRepository : Repository<App>, IAppRepository
    {
        public AppRepository(AppMonitorDbContext db) : base(db)
        {
        }

        public async Task<List<App>> GetActiveApplicationsAsync()
        {
            return await _db.Applications
                .Where(a => a.IsActive)
                .Include(a => a.DatabaseConnections)
                .Include(a => a.AlertRules).ThenInclude(r => r.Channels)
                .Include(a => a.Checks.OrderByDescending(x => x.CheckedAt).Take(10))
                .ToListAsync();
        }

        public async Task<List<App>> GetByEnvironmentAsync(EnvironmentType env)
        {
            return await _db.Applications
                .Where(a => a.Environment == env && a.IsActive)
                .Include(a => a.DatabaseConnections)
                .Include(a => a.Checks.OrderByDescending(x => x.CheckedAt).Take(10))
                .ToListAsync();
        }

        public async Task<List<App>> GetAssignedAppsByEnvironmentAsync(Guid userId, EnvironmentType env)
        {
            var apps = new List<App>();
            var permissions = await _db.ApplicationPermissions.Where(x => x.UserId == userId).ToListAsync();
            foreach (var permission in permissions)
            {
                var app = await _db.Applications
                .Where(a => a.Environment == env && a.IsActive && a.Id == permission.ApplicationId)
                .Include(a => a.DatabaseConnections)
                .Include(a => a.Checks.OrderByDescending(x => x.CheckedAt).Take(10))
                .FirstOrDefaultAsync();

                if (app != null)
                    apps.Add(app);
            }
            return apps;
        }

        public async Task<List<App>> GetAssignedActiveAppsAsync(Guid userId)
        {
            var apps = new List<App>();
            var permissions = await _db.ApplicationPermissions.Where(x => x.UserId == userId).ToListAsync();
            foreach (var permission in permissions)
            {
                var app = await _db.Applications
                .Where(a => a.IsActive && a.Id == permission.ApplicationId)
                .Include(a => a.DatabaseConnections)
                .Include(a => a.Checks.OrderByDescending(x => x.CheckedAt).Take(10))
                .FirstOrDefaultAsync();

                if (app != null)
                    apps.Add(app);
            }
            return apps;
        }



        public async Task<App> GetWithCheckAsync(Guid id)
        {
            return await _db.Applications
                .Include(a => a.Checks.OrderByDescending(c => c.CheckedAt).Take(20))
                .Include(a => a.DatabaseConnections)
                    .ThenInclude(d => d.Checks.OrderByDescending(c => c.CheckedAt).Take(10))
                .Include(a => a.SslCertificates)
                .Include(a => a.Incidents.Where(i => i.Status != IncidentStatus.Resolved).Take(5))
                .Include(a => a.Metrics.OrderByDescending(x => x.CheckedAt).Take(1))
                    .ThenInclude(x => x.ChildMetrics)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}

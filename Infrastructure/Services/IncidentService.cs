using Core.Application.Interfaces.ServiceAbstractions;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class IncidentService(AppMonitorDbContext db) : IIncidentService
    {
        private readonly AppMonitorDbContext _db = db;
        public async Task EvaluateAsync(App app, ApplicationCheck latestCheck, CancellationToken ct)
        {
            var openIncident = await _db.Incidents
                .FirstOrDefaultAsync(i => i.ApplicationId == app.Id && i.Status != IncidentStatus.Resolved);

            if(latestCheck.Status == CheckStatus.Critical && openIncident == null)
            {
                var incedent = new Incident
                {
                    Id = Guid.NewGuid(),
                    ApplicationId = app.Id,
                    Title = $"{app.Name} is unreachable",
                    AffectedCheckType = CheckType.Http,
                    Severity = app.Environment == EnvironmentType.Production ? IncidentSeverity.Critical : IncidentSeverity.High,
                    Status = IncidentStatus.Open,
                    StartedAt = DateTime.UtcNow,
                    Events = [new IncidentEvent { Id = Guid.NewGuid(), Message = $"Healt check failed: {latestCheck.ErrorMessage}", CreatedAt = DateTime.UtcNow }]
                };
                _db.Incidents.Add( incedent );
            }
            else if (latestCheck.Status == CheckStatus.Healthy && openIncident != null)
            {
                openIncident.Status = IncidentStatus.Resolved;
                openIncident.ResolvedAt = DateTime.UtcNow;
                openIncident.DurationMinutes = (int)(DateTime.UtcNow - openIncident.StartedAt).TotalMinutes;
                openIncident.Events.Add(new IncidentEvent { Id = Guid.NewGuid(), Message = "Service recovered. Incident auto-resolved", CreatedAt = DateTime.UtcNow });
            }
            await _db.SaveChangesAsync(ct);
        }
    }
}

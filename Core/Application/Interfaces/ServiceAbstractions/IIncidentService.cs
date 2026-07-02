using Core.Domain.Entities;

namespace Core.Application.Interfaces.ServiceAbstractions
{
    public interface IIncidentService
    {
        Task EvaluateAsync(App app, ApplicationCheck latestCheck, CancellationToken ct);
    }
}

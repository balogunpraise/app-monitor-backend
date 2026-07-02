using Core.Domain.Entities;
using Core.Domain.Enums;

namespace Core.Application.Interfaces.RepositoryAbstractions
{
    public interface IAppRepository : IRepository<App>
    {
        Task<List<App>> GetByEnvironmentAsync(EnvironmentType env);
        Task<App> GetWithCheckAsync(Guid id);
        Task<List<App>> GetActiveApplicationsAsync();
        Task<List<App>> GetAssignedAppsByEnvironmentAsync(Guid userId, EnvironmentType env);
        Task<List<App>> GetAssignedActiveAppsAsync(Guid userId);
    }
}

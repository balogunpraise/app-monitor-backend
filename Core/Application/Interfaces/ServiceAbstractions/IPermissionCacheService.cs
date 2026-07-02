using Core.Application.Dtos;

namespace Core.Application.Interfaces.ServiceAbstractions
{
    public interface IPermissionCacheService
    {
        Task<UserAuthSnapShot> GetUserAuthAsync(Guid userId, Guid tenantId, Func<Task<UserAuthSnapShot>> factory);
        Task InvalidateAsync(Guid userId, Guid tenantId);
    }
}

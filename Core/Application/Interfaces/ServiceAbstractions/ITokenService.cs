using Core.Application.Dtos;
using Core.Domain.Entities.Identity;

namespace Core.Application.Interfaces.ServiceAbstractions
{
    public interface ITokenService
    {
        Task<string> GetJwtTokenAsync(User user);
        Task<string> GetJwtTokenAsync(User user, TenantMembershipDto membership);
    }
}

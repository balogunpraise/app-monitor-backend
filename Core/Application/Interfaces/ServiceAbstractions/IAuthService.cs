using Core.Application.Dtos;
using Core.Application.Requests;

namespace Core.Application.Interfaces.ServiceAbstractions
{
    public interface IAuthService
    {
        Task<ApiResponse<CreateUserResponse>> AddUser(AddUserRequest request);
        Task<ApiResponse<GlobalLoginResponse>> LoginAsync(LoginRequest request);
        Task<ApiResponse<IEnumerable<AssignPermissionResponse>>> AssignPermissions(AssignPermissionsRequest request, Guid loggedInUserId);
        Task<ApiResponse<IEnumerable<AssignPermissionResponse>>> GetUserAppPermissions(Guid userId);
        Task<ApiResponse<PagedList<GetUsersResponse>>> GetUsersAsync(GetUsersRequest request);
        Task<ApiResponse<bool>> ChangePasswordAsync(ChangePasswordRequest request, Guid userId);
        Task<ApiResponse<bool>> ChangeRoleAsync(AddUserToRoleRequest request);
        Task<string> GetUserRole(Guid userId);
        Task<ApiResponse<SelectTenantResponse>> SelectTenantAsync(Guid userId, string tenantId);
    }
}

using Core.Application.Dtos;
using Core.Application.Interfaces.ServiceAbstractions;
using Core.Application.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{
    public class AuthController(IAuthService authService) : BaseApiController
    {
        private readonly IAuthService _authService = authService;


        [HttpPost("add-user")]
        [ProducesResponseType(typeof(ApiResponse<CreateUserResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<CreateUserResponse>), StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> AddUser(AddUserRequest request)
        {
            var res = await _authService.AddUser(request);
            return Ok(res);
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<GlobalLoginResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<GlobalLoginResponse>), StatusCodes.Status400BadRequest)]

        public async Task<ActionResult> Login(LoginRequest request)
        {
            var res = await _authService.LoginAsync(request);
            return Ok(res);
        }


        [HttpPost("assign-permissions")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AssignPermissionResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AssignPermissionResponse>>), StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]

        public async Task<ActionResult> GrantPermissions(AssignPermissionsRequest request)
        {
            var loggedInUserId = GetUserId();
            var res = await _authService.AssignPermissions(request, loggedInUserId);
            return Ok(res);
        }

        [Authorize]
        [HttpPost("select-tenant")]
        [ProducesResponseType(typeof(ApiResponse<SelectTenantResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<SelectTenantResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SelectTenant([FromBody] SelectTenantRequest request)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _authService.SelectTenantAsync(userId, request.TenantId);
            return Ok(result);
        }


        [HttpGet("permissions/{userId}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AssignPermissionResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AssignPermissionResponse>>), StatusCodes.Status400BadRequest)]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult> GetPermissionsByUserId(Guid userId)
        {
            var res = await _authService.GetUserAppPermissions(userId);
            return Ok(res);
        }

        [HttpGet("users")]
        [ProducesResponseType(typeof(ApiResponse<PagedList<GetUsersResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PagedList<GetUsersResponse>>), StatusCodes.Status400BadRequest)]
        [Authorize]
        public async Task<ActionResult> GetUsers([FromQuery] GetUsersRequest req)
        {
            var res = await _authService.GetUsersAsync(req);
            return Ok(res);
        }

        [HttpGet("permissions")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AssignPermissionResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AssignPermissionResponse>>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> LoggedInUserPermissions()
        {
            var userId = GetUserId();
            var res = await _authService.GetUserAppPermissions(userId);
            return Ok(res);
        }

        [HttpPost("change-password")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        [Authorize]
        public async Task<ActionResult> ChangePassword(ChangePasswordRequest request)
        {
            var userId = GetUserId();
            var res = await _authService.ChangePasswordAsync(request, userId);
            return Ok(res);
        }

        [HttpPost("change-user-role")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> ChangeUserRole(AddUserToRoleRequest request)
        {
            var res = await _authService.ChangeRoleAsync(request);
            return Ok(res);
        }
    }
}

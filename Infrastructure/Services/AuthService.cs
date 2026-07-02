using Core.Application.Dtos;
using Core.Application.Interfaces.ServiceAbstractions;
using Core.Application.Requests;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Application.ExtensionMethods;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Core.Domain.Entities.Identity;

namespace Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly AppMonitorDbContext _context;
        private readonly INotificationService _notificationService;
        private readonly ITokenService _tokenService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(UserManager<User> userManager,
            RoleManager<Role> roleManager,
            AppMonitorDbContext context,
            ITokenService tokenService,
            ILogger<AuthService> logger,
            INotificationService notificationService)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _context = context;
            _tokenService = tokenService;
            _logger = logger;
            _notificationService = notificationService;
        }


        public async Task<ApiResponse<CreateUserResponse>> AddUser(AddUserRequest request)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
                return ApiResponse<CreateUserResponse>.Failure("User already exists");
            var user = new User
            {
                Email = request.Email,
                UserName = request.Email,
                IsActive = true,
            };
            //var password = GeneratePassword();
            var password = "Random@123";
            var res = await _userManager.CreateAsync(user, password);

            if (res.Succeeded)
            {
                var notification = new SendNotificationRequest
                {
                    From = "IBAM Service Monitoring dashboard",
                    To = [request.Email],
                    Subject = "Account Created",
                    MessageBody = $"An account has been created for you on IBAM Service Monitoring dashboard. Login with the following credentions. Email: {request.Email}, Password: {password}",
                    IsHtml = false
                };
                await _notificationService.SendNotification(notification);
                return ApiResponse<CreateUserResponse>.Success(new CreateUserResponse
                {
                    Email = request.Email,
                    Id = user.Id
                });
            }
            return ApiResponse<CreateUserResponse>.Failure();
        }

       
        public async Task<ApiResponse<GlobalLoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null) return ApiResponse<GlobalLoginResponse>.Failure("Unauthorized", 401);

            var isValidPassword = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isValidPassword) return ApiResponse<GlobalLoginResponse>.Failure("Unauthorized", 401);

            if (!user.IsActive) return ApiResponse<GlobalLoginResponse>.Failure("Account is deactivated", 403);

            var memberships = await _context.UserTenants
                .IgnoreQueryFilters() // cross-tenant lookup — this table isn't scoped to a single tenant
                .Where(ut => ut.UserId == user.Id && ut.IsActive)
                .Include(ut => ut.Tenant)
                .ToListAsync();

            if (memberships.Count == 0)
                return ApiResponse<GlobalLoginResponse>.Failure("No active organization membership found", 403);

            var token = await _tokenService.GetJwtTokenAsync(user);

            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            var response = new GlobalLoginResponse
            {
                UserId = user.Id,
                Email = user.Email!,
                Name = user.Name,
                AccessToken = token,
                PasswordChanged = user.PasswordChanged,
                Tenants = memberships.Select(ut => new TenantMembershipDto
                {
                    TenantId = ut.TenantId,
                    TenantName = ut.Tenant.Name,
                    Role = ut.Role,
                    IsActive = ut.IsActive
                }).ToList()
            };

            return ApiResponse<GlobalLoginResponse>.Success(response);
        }


        public async Task<ApiResponse<SelectTenantResponse>> SelectTenantAsync(Guid userId, string tenantId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null) return ApiResponse<SelectTenantResponse>.Failure("Unauthorized", 401);

            var membership = await _context.UserTenants
                .IgnoreQueryFilters()
                .Include(ut => ut.Tenant)
                .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TenantId == tenantId && ut.IsActive);

            if (membership is null)
                return ApiResponse<SelectTenantResponse>.Failure("You do not have access to this organization", 403);

            var membershipDto = new TenantMembershipDto
            {
                TenantId = membership.TenantId,
                TenantName = membership.Tenant.Name,
                Role = membership.Role,
                IsActive = membership.IsActive
            };

            var token = await _tokenService.GetJwtTokenAsync(user, membershipDto);

            return ApiResponse<SelectTenantResponse>.Success(new SelectTenantResponse
            {
                AccessToken = token,
                Tenant = membershipDto
            });
        }

        public async Task<ApiResponse<IEnumerable<AssignPermissionResponse>>> AssignPermissions(AssignPermissionsRequest request, Guid loggedInUserId)
        {
            var user = await _userManager.FindUserById(request.UserId);
            if (user is null) return ApiResponse<IEnumerable<AssignPermissionResponse>>.Failure("User not found");
            var permissions = new List<ApplicationPermission>();
            foreach (var id in request.ApplicationIds)
            {
                if (await _context.Applications.AnyAsync(x => x.Id == id))
                {
                    var appPermission = new ApplicationPermission
                    {
                        UserId = user.Id,
                        Role = AppRole.Viewer,
                        GrantedAt = DateTime.UtcNow,
                        ApplicationId = id,
                        GrantedByUserId = loggedInUserId
                    };
                    permissions.Add(appPermission);
                }
            }
            await _context.AddRangeAsync(permissions);
            await _context.SaveChangesAsync();
            var assignPermissions = permissions?.Select(x => new AssignPermissionResponse
            {
                PermissionId = x.Id
            }).ToList() ?? [];
            return ApiResponse<IEnumerable<AssignPermissionResponse>>.Success(assignPermissions);
        }

        public async Task<ApiResponse<IEnumerable<AssignPermissionResponse>>> GetUserAppPermissions(Guid userId)
        {
            var user = await _userManager.FindUserById(userId);
            if (user is null) return ApiResponse<IEnumerable<AssignPermissionResponse>>.Failure("User not found");
            var permissions = await _context.ApplicationPermissions.Where(x => x.UserId == userId).ToListAsync();
            var permissionsResponse = permissions?.Select(x => new AssignPermissionResponse
            {
                PermissionId = x.Id
            }).ToList() ?? [];
            return ApiResponse<IEnumerable<AssignPermissionResponse>>.Success(permissionsResponse);
        }

        public async Task<ApiResponse<PagedList<GetUsersResponse>>> GetUsersAsync(GetUsersRequest request)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(request.Email))
            {
                query = query.Where(x => x.Email.ToLower().Contains(request.Email.ToLower()));
            }

            var count = await query.CountAsync();
            var pagedList = await PagedList<User>.ToPagedListAsync(query, request.PageSize, request.CurrentPage, count);

            var mappedItems = pagedList.Items.Select(x => new GetUsersResponse
            {
                Email = x.Email,
                Id = x.Id,
            });

            var response = PagedList<GetUsersResponse>.ToPagedList(mappedItems, request.PageSize, request.CurrentPage, count);

            return ApiResponse<PagedList<GetUsersResponse>>.Success(response);
        }

        public async Task<ApiResponse<bool>> ChangePasswordAsync(ChangePasswordRequest request, Guid userId)
        {
            try
            {
                var user = await _userManager.FindUserById(userId);
                if (user is null)
                {
                    return ApiResponse<bool>.Failure();
                }
                var result = await _userManager.ChangePasswordAsync(user, request.OldPassword, request.NewPassword);
                if (!result.Succeeded)
                {
                    return ApiResponse<bool>.Failure("Failed to change password");
                }
                user.PasswordChanged = true;
                await _userManager.UpdateAsync(user);
                return ApiResponse<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to change password");
                return ApiResponse<bool>.Failure();
            }
        }

        public async Task<string> GetUserRole(Guid userId)
        {
            var user = await _userManager.FindUserById(userId);
            return (await _userManager.GetRolesAsync(user))[0];
        }

        public async Task<ApiResponse<bool>> ChangeRoleAsync(AddUserToRoleRequest request)
        {
            try
            {
                var user = await _userManager.FindUserById(request.UserId);
                if (user is null)
                {
                    return ApiResponse<bool>.Failure();
                }
                var userRoles = await _userManager.GetRolesAsync(user);
                if (userRoles.Contains(request.Role))
                {
                    return ApiResponse<bool>.Failure($"User already has {request.Role} role");
                }
                if (!(await _roleManager.RoleExistsAsync(request.Role)))
                {
                    return ApiResponse<bool>.Failure("Selected role does not exist");
                }
                await _userManager.RemoveFromRolesAsync(user, userRoles);
                await _userManager.AddToRoleAsync(user, request.Role);
                return ApiResponse<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to add to role: {request.Role}");
                return ApiResponse<bool>.Failure();
            }

        }

        private string GeneratePassword()
        {
            List<char> uppercase = Enumerable.Range('A', 26).Select(c => (char)c).ToList();
            List<char> lowercase = Enumerable.Range('a', 26).Select(c => (char)c).ToList();
            List<char> numbers = Enumerable.Range(0, 10).Select(c => (char)(c + '0')).ToList();
            List<char> symbols = "!@#$%".ToList();

            List<char> allChars = uppercase
                .Concat(lowercase)
                .Concat(numbers)
                .Concat(symbols)
                .ToList();

            var rand = new Random();
            var passwordChars = new List<char>
        {
            uppercase[rand.Next(uppercase.Count)],
            lowercase[rand.Next(lowercase.Count)],
            numbers[rand.Next(numbers.Count)],
            symbols[rand.Next(symbols.Count)]
        };

            const int passwordLength = 8;
            while (passwordChars.Count < passwordLength)
            {
                passwordChars.Add(allChars[rand.Next(allChars.Count)]);
            }


            passwordChars = passwordChars.OrderBy(c => rand.Next()).ToList();

            return new string(passwordChars.ToArray());
        }
    }
}

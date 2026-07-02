using Core.Application;
using Core.Application.Dtos;
using Core.Application.ExtensionMethods;
using Core.Application.Interfaces.RepositoryAbstractions;
using Core.Application.Interfaces.ServiceAbstractions;
using Core.Application.Requests;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class ApplicationsController : BaseApiController
    {
        private readonly IAppRepository _repo;
        private readonly IAuthorizationService _authz;
        private readonly IMetricsService _metricsService;
        private readonly IAuthService _authService;
        private readonly IApplicationService _applicationService;

        public ApplicationsController(IAppRepository repo,
            IAuthorizationService authz,
            IMetricsService metricsService,
            IApplicationService applicationService,
            IAuthService authService)
        {
            _repo = repo;
            _authz = authz;
            _metricsService = metricsService;
            _applicationService = applicationService;
            _authService = authService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AppSummaryDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AppSummaryDto>>), StatusCodes.Status500InternalServerError)]
        [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] EnvironmentType? env)
        {
            var userId = GetUserId();
            var userRole = await _authService.GetUserRole(userId);
            var apps = new List<App>();
            if (userRole == RoleConstant.Admin)
            {
                apps = env.HasValue
                ? await _repo.GetByEnvironmentAsync(env.Value)
                : await _repo.GetActiveApplicationsAsync();
            }
            else
            {
                apps = env.HasValue
                    ? await _repo.GetAssignedAppsByEnvironmentAsync(userId, env.Value)
                    : await _repo.GetAssignedActiveAppsAsync(userId);
            }
            return Ok(ApiResponse<IEnumerable<AppSummaryDto>>.Success(apps.Select(x => x.ToSummaryDto())));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<AppDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        public async Task<IActionResult> GetById(Guid id)
        {
            var app = await _repo.GetWithCheckAsync(id);
            if (app is null) return NotFound();
            return Ok(ApiResponse<AppDetailDto>.Success(app.ToDetailDto()));
        }


        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<AppSummaryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AppSummaryDto>), StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateAppRequest request)
        {
            var app = new App
            {
                Name = request.Name,
                Environment = request.Environment,
                HealthCheckUrl = request.HealthCheckUrl,
                CheckIntervalSeconds = 60,
                HttpMethod = request.HttpMethod,
                MetricsUrl = request.MetricsUrl,
                DatabaseHealthUrl = request.DatabaseHealthUrl,
                CreatedByUserId = GetUserId(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                UpdatedAt = DateTime.UtcNow
            };
            await _repo.AddAsync(app);
            await _repo.SaveChangesAsync();
            return Ok(ApiResponse<AppSummaryDto>.Success(app.ToSummaryDto()));
        }

        [HttpPost("add-database-connection")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status500InternalServerError)]
        [Authorize]
        public async Task<ActionResult> AddDatabaseConnection(AddDatabaseConnectionRequest request)
        {
            var result = await _applicationService.AddDatabaseConnection(request);
            return result.IsSuccess ? Ok(result) : BadRequest();
        }

        [HttpGet("get-database-connection")]
        [ProducesResponseType(typeof(ApiResponse<List<DatabaseConnectionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<DatabaseConnectionDto>>), StatusCodes.Status500InternalServerError)]
        [Authorize]
        public async Task<ActionResult> GetDatabaseConnections(Guid applicationId)
        {
            var result = await _applicationService.GetDatabaseConnections(applicationId);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            //var authResult = await _authz.AuthorizeAsync(User, id, new AppRoleRequirement(AppRole.Admin));
            //if (!authResult.Succeeded) return Forbid();

            var app = await _repo.GetByIdAsync(id);
            if (app is null) return NotFound();
            _repo.Delete(app);
            await _repo.SaveChangesAsync();
            return NoContent();
        }


        [HttpGet("metrics")]
        [ProducesResponseType(typeof(ApiResponse<PagedList<MetricResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PagedList<MetricResponse>>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> GetMetrics([FromQuery] GetMetricsRequest request)
        {
            var metrics = await _metricsService.GetAppMetricsAsync(request);
            return
                Ok(metrics);
        }
    }
}

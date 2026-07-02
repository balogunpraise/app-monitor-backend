using Core.Application.Dtos;
using Core.Application.Interfaces.ServiceAbstractions;
using Core.Application.Requests;
using Core.Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Core.Application.ExtensionMethods;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public class ApplicationService(AppMonitorDbContext context,
    ILogger<ApplicationService> logger) : IApplicationService
    {
        private readonly AppMonitorDbContext _context = context;
        private readonly ILogger<ApplicationService> _logger = logger;


        public async Task<ApiResponse<bool>> AddDatabaseConnection(AddDatabaseConnectionRequest request)
        {
            try
            {
                var application = await _context.Applications
                .Include(x => x.DatabaseConnections).FirstOrDefaultAsync(x => x.Id == request.ApplicationId);
                if (application is null) return ApiResponse<bool>.Failure("Application not found", 404);
                if (application.DatabaseConnections.Any(x => x.Name == request.Name))
                {
                    return ApiResponse<bool>.Failure("Database connection names must be unique for this application");
                }

                var dbConnection = new DatabaseConnection
                {
                    ApplicationId = request.ApplicationId,
                    Name = request.Name,
                    Provider = request.Provider,
                    IsActive = request.IsActive,
                    ConnectionString = request.ConnectionString,
                };
                await _context.DatabaseConnections.AddAsync(dbConnection);
                await _context.SaveChangesAsync();
                return ApiResponse<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create a datbase connection");
                return ApiResponse<bool>.Failure("Failed to create a datbase connection", 500);
            }
        }

        public async Task<ApiResponse<List<DatabaseConnectionDto>>> GetDatabaseConnections(Guid applicationId)
        {
            var connections = await _context.DatabaseConnections.Where(x => x.ApplicationId == applicationId).ToListAsync();
            var response = connections.Select(x => x.ToDto()).ToList();
            return ApiResponse<List<DatabaseConnectionDto>>.Success(response);
        }

        //public async Task<ApiResponse<bool>> UpdateDatabaseConnection(Guid applicationId, DatabaseConnectionDto connection)
        //{

        //}
    }
}

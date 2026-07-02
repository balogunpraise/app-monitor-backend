using Core.Application.Dtos;
using Core.Application.Requests;

namespace Core.Application.Interfaces.ServiceAbstractions
{
    public interface IApplicationService
    {
        Task<ApiResponse<bool>> AddDatabaseConnection(AddDatabaseConnectionRequest request);
        Task<ApiResponse<List<DatabaseConnectionDto>>> GetDatabaseConnections(Guid applicationId);
    }
}

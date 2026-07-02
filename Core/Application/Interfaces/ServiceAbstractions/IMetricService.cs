using Core.Application.Dtos;
using Core.Application.Requests;
using Core.Domain.Entities;

namespace Core.Application.Interfaces.ServiceAbstractions
{
    public interface IMetricsService
    {
        Task<ApiResponse<List<AppMetricResponse>>> GetMetricsAsync(GetMetricsRequest request);
        Task<ApiResponse<PagedList<MetricResponse>>> GetAppMetricsAsync(GetMetricsRequest request);
        Task<Metric> LogMetricsAsync(App app);
    }
}

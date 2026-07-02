using Core.Application.Dtos;
using Core.Application.Interfaces.ServiceAbstractions;
using Core.Application.Requests;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Application.ExtensionMethods;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Infrastructure.Services
{
    public class MetricsService(
    AppMonitorDbContext context,
    ILogger<MetricsService> logger, IHealthCheckService healtCheckService, IHttpClientFactory httpFactory) : IMetricsService

    {
        private readonly AppMonitorDbContext _context = context;
        private readonly ILogger<MetricsService> _logger = logger;
        private readonly IHealthCheckService _healthCheckService = healtCheckService;
        private readonly IHttpClientFactory _httpFactory = httpFactory;


        public async Task<ApiResponse<List<AppMetricResponse>>> GetMetricsAsync(GetMetricsRequest request)
        {
            try
            {
                var query = _context.Metrics.AsQueryable();

                query = query
                    .Include(x => x.ChildMetrics)
                    .ThenInclude(x => x.GrandChildMetrics)
                    .Where(x => x.ApplicationId == request.ApplicationId);

                if (request.StartDate.HasValue && request.EndDate.HasValue)
                {
                    query = query.Where(x => x.CheckedAt >= request.StartDate && x.CheckedAt <= request.EndDate);
                }
                else
                {
                    query = query.Where(x => x.CheckedAt >= DateTime.UtcNow.AddDays(-1) && x.CheckedAt < DateTime.UtcNow);
                }
                var response = await query.ToListAsync();

                var result = response.Select(x => x.ToDto()).ToList();
                return ApiResponse<List<AppMetricResponse>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return ApiResponse<List<AppMetricResponse>>.Failure();
            }
        }


        public async Task<ApiResponse<PagedList<MetricResponse>>> GetAppMetricsAsync(GetMetricsRequest request)
        {
            var app = await _context.Applications.FirstOrDefaultAsync(x => x.Id == request.ApplicationId);
            if (app == null || string.IsNullOrEmpty(app.MetricsUrl))
            {
                return ApiResponse<PagedList<MetricResponse>>.Failure();
            }
            try
            {
                var query = _context.Metrics.Include(x => x.ChildMetrics)
                    .Where(x => x.ApplicationId == app.Id)
                    .AsQueryable();
                if (request.StartDate != null && request.EndDate != null)
                {
                    query = query.Where(x => x.CheckedAt >= request.StartDate && x.CheckedAt <= request.EndDate);
                }
                else if (request.StartDate != null)
                {
                    query = query.Where(x => x.CheckedAt >= request.StartDate);
                }
                else if (request.EndDate != null)
                {
                    query = query.Where(x => x.CheckedAt <= request.EndDate);
                }

                query = query.OrderByDescending(x => x.CheckedAt);
                var count = await query.CountAsync();


                var pagedList = await PagedList<Metric>.ToPagedListAsync(query, request.PageSize, request.CurrentPage, count);

                var mappedItems = pagedList.Items.Select(x => new MetricResponse
                {
                    ApplicationId = request.ApplicationId,
                    ChildMetrics = x.ChildMetrics.Select(y => new ChildMetricResponse
                    {
                        Name = y.Name,
                        GrandChildMetrics = JsonSerializer.Deserialize<List<object>>(y.GrandChildMetrics)
                    }).ToList()
                });

                var response = PagedList<MetricResponse>.ToPagedList(mappedItems, request.PageSize, request.CurrentPage, count);

                return ApiResponse<PagedList<MetricResponse>>.Success(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get metrics");
                return ApiResponse<PagedList<MetricResponse>>.Failure();
            }
        }



        public async Task<Metric> LogMetricsAsync(App app)
        {

            var client = _httpFactory.CreateClient("monitor");
            try
            {
                var response = new HttpResponseMessage();
                if (app.HttpMethod == HttpMethods.Get)
                {
                    response = await client.GetAsync(app.MetricsUrl);
                }
                else
                {
                    response = await client.PostAsync(app.MetricsUrl, null);
                }
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                var objectResponse = JsonSerializer.Deserialize<ApiResponse<MetricResponse>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                });

                var metric = new Metric
                {
                    ApplicationId = app.Id,
                    CheckedAt = DateTime.UtcNow,
                    ChildMetrics = objectResponse?.Data?.ChildMetrics.Select(s => new ChildMetric
                    {
                        Name = s.Name,
                        GrandChildMetrics = JsonSerializer.Serialize(s.GrandChildMetrics)

                    }).ToList() ?? []
                };
                return metric;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get metrics");
                return null;
            }
        }
    }
}

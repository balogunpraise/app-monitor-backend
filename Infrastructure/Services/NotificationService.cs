using Core.Application;
using Core.Application.Interfaces.ServiceAbstractions;
using Core.Application.Requests;
using Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Services
{
    public class NotificationService(AppMonitorDbContext context,
    ILogger<INotificationService> logger,
    IHttpClientFactory httpClient,
    IConfiguration config) : INotificationService
    {
        private readonly AppMonitorDbContext _context = context;
        private readonly ILogger<INotificationService> _logger = logger;
        private readonly IHttpClientFactory _httpClient = httpClient;
        private readonly IConfiguration _config = config;


        public async Task SendNotification(SendNotificationRequest request)
        {
            try
            {
                using (var client = _httpClient.CreateClient("monitor"))
                {
                    var baseUrl = _config["AppSettings:NotificationBaseUrl"]!;
                    client.BaseAddress = new Uri(baseUrl.EndsWith("/") ? baseUrl : baseUrl + "/");
                    var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                    });
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(AppConstants.SendBulkNotification, content);

                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogError($"Failed to send notifaction. Returned with status code: {response.StatusCode}");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending notification");
                return;
            }
        }
    }
}

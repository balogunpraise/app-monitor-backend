using Core.Application.Dtos;
using Core.Domain.Entities;
using Core.Domain.Entities.Identity;
using Core.Domain.Enums;

namespace Core.Application.ExtensionMethods
{
    public static class DtoExtensions
    {
        public static AppSummaryDto ToSummaryDto(this App app)
        {
            var latestCheck = app.Checks
                .OrderByDescending(c => c.CheckedAt)
                .FirstOrDefault();

            var latestSsl = app.SslCertificates
                .OrderByDescending(s => s.LastCheckedAt)
                .FirstOrDefault();

            return new AppSummaryDto
            {
                Id = app.Id,
                Name = app.Name,
                Environment = app.Environment.ToDisplayString(),
                HealthCheckUrl = app.HealthCheckUrl,
                MetricsUrl = app.MetricsUrl,
                OverallStatus = app.ResolveOverallStatus(),
                UptimePercent = app.CalculateUptimePercent(),
                LatestResponseTimeMs = latestCheck?.ResponseTimeMs ?? 0,
                CheckIntervalSeconds = app.CheckIntervalSeconds,
                IsActive = app.IsActive,
                OpenIncidentCount = app.Incidents.Count(i => i.Status != IncidentStatus.Resolved),
                Ssl = latestSsl?.ToSummaryDto(),
                CreatedAt = app.CreatedAt,
            };
        }

        public static AppDetailDto ToDetailDto(this App app) =>
            new()
            {
                Id = app.Id,
                Name = app.Name,
                Description = app.Description,
                Environment = app.Environment.ToDisplayString(),
                HealthCheckUrl = app.HealthCheckUrl,
                MetricsUrl = app.MetricsUrl,
                OverallStatus = app.ResolveOverallStatus(),
                UptimePercent = app.CalculateUptimePercent(),
                CheckIntervalSeconds = app.CheckIntervalSeconds,
                IsActive = app.IsActive,
                CreatedByUserId = app.CreatedByUserId,
                CreatedAt = app.CreatedAt,
                UpdatedAt = app.UpdatedAt,
                Metrics = app.Metrics
                                    .OrderByDescending(c => c.CheckedAt)
                                    .Take(1)
                                    .Select(c => c.ToDto())
                                    .ToList(),
                RecentChecks = app.Checks
                                         .OrderByDescending(c => c.CheckedAt)
                                         .Take(50)
                                         .Select(c => c.ToDto())
                                         .ToList(),
                DatabaseConnections = app.DatabaseConnections
                                         .Select(d => d.ToDto())
                                         .ToList(),
                OpenIncidents = app.Incidents
                                         .Where(i => i.Status != IncidentStatus.Resolved)
                                         .OrderByDescending(i => i.StartedAt)
                                         .Select(i => i.ToSummaryDto(app.Name))
                                         .ToList(),
                SslCertificates = app.SslCertificates
                                         .OrderByDescending(s => s.LastCheckedAt)
                                         .Select(s => s.ToDto())
                                         .ToList(),
                AlertRules = app.AlertRules
                                         .Select(r => r.ToDto())
                                         .ToList(),
                MaintenanceWindows = app.MaintenanceWindows
                                         .Where(w => w.EndsAt >= DateTime.UtcNow)
                                         .OrderBy(w => w.StartsAt)
                                         .Select(w => w.ToDto())
                                         .ToList(),
            };


        private static string ResolveOverallStatus(this App app)
        {
            if (app.Incidents.Any(i => i.Status == IncidentStatus.Open &&
                                       i.Severity == IncidentSeverity.Critical))
                return CheckStatus.Critical.ToDisplayString();

            var latestCheck = app.Checks
                .OrderByDescending(c => c.CheckedAt)
                .FirstOrDefault();

            var status = latestCheck?.Status.ToDisplayString()
                   ?? CheckStatus.Unknown.ToDisplayString();
            return status;
        }


        private static double CalculateUptimePercent(this App app)
        {
            var since = DateTime.UtcNow.AddDays(-30);
            var checks = app.Checks
                .Where(c => c.Type == CheckType.Http && c.CheckedAt >= since)
                .ToList();

            if (checks.Count == 0) return 100.0;

            var healthy = checks.Count(c => c.Status == CheckStatus.Healthy);
            return Math.Round((double)healthy / checks.Count * 100, 2);
        }
    }



    public static class ApplicationCheckExtensions
    {
        public static ApplicationCheckDto ToDto(this ApplicationCheck check) =>
            new()
            {
                Id = check.Id,
                ApplicationId = check.ApplicationId,
                Type = check.Type.ToDisplayString(),
                Status = check.Status.ToDisplayString(),
                ResponseTimeMs = check.ResponseTimeMs,
                StatusCode = check.StatusCode,
                ErrorMessage = check.ErrorMessage,
                CheckedAt = check.CheckedAt,
            };
    }

    public static class MetricExtensions
    {
        public static AppMetricResponse ToDto(this Metric check) =>
            new()
            {
                ApplicationId = check.ApplicationId,
                ChildMetrics = check.ChildMetrics?.Select(x => new ChildMetricRespose
                {
                    Name = x.Name,
                    GrandChildMetrics = x.GrandChildMetrics
                }).ToList()
            };
    }



    public static class DatabaseConnectionExtensions
    {
        public static DatabaseConnectionDto ToDto(this DatabaseConnection db)
        {
            var latestCheck = db.Checks
                .OrderByDescending(c => c.CheckedAt)
                .FirstOrDefault();

            return new DatabaseConnectionDto
            {
                Id = db.Id,
                ApplicationId = db.ApplicationId,
                Name = db.Name,
                Provider = db.Provider.ToDisplayString(),
                IsActive = db.IsActive,
                CreatedAt = db.CreatedAt,
                LatestCheck = latestCheck?.ToDto(),

            };
        }
    }

    public static class DatabaseCheckExtensions
    {
        public static DatabaseCheckDto ToDto(this DatabaseCheck check) =>
            new()
            {
                Id = check.Id,
                DatabaseConnectionId = check.DatabaseConnectionId,
                Status = check.Status.ToDisplayString(),
                ResponseTimeMs = check.ResponseTimeMs,
                ErrorMessage = check.ErrorMessage,
                CheckedAt = check.CheckedAt,
            };
    }



    public static class SslCertificateExtensions
    {
        public static SslSummaryDto ToSummaryDto(this SslCertificate ssl) =>
            new()
            {
                Domain = ssl.Domain,
                Status = ssl.Status.ToDisplayString(),
                DaysUntilExpiry = ssl.DaysUntilExpiry,
                ExpiresAt = ssl.ExpiresAt,
            };

        public static SslCertificateDto ToDto(this SslCertificate ssl) =>
            new()
            {
                Id = ssl.Id,
                ApplicationId = ssl.ApplicationId,
                Domain = ssl.Domain,
                Issuer = ssl.Issuer,
                Status = ssl.Status.ToDisplayString(),
                DaysUntilExpiry = ssl.DaysUntilExpiry,
                IssuedAt = ssl.IssuedAt,
                ExpiresAt = ssl.ExpiresAt,
                LastCheckedAt = ssl.LastCheckedAt,
            };
    }



    public static class IncidentExtensions
    {
        public static IncidentSummaryDto ToSummaryDto(this Incident incident, string appName) =>
            new()
            {
                Id = incident.Id,
                ApplicationId = incident.ApplicationId,
                AppName = appName,
                Title = incident.Title,
                Severity = incident.Severity.ToDisplayString(),
                Status = incident.Status.ToDisplayString(),
                AffectedCheckType = incident.AffectedCheckType.ToDisplayString(),
                StartedAt = incident.StartedAt,
                ResolvedAt = incident.ResolvedAt,
                DurationMinutes = incident.DurationMinutes,
            };

        public static IncidentDetailDto ToDetailDto(this Incident incident, string appName) =>
            new()
            {
                Id = incident.Id,
                ApplicationId = incident.ApplicationId,
                AppName = appName,
                Title = incident.Title,
                Severity = incident.Severity.ToDisplayString(),
                Status = incident.Status.ToDisplayString(),
                AffectedCheckType = incident.AffectedCheckType.ToDisplayString(),
                RootCause = incident.RootCause,
                StartedAt = incident.StartedAt,
                ResolvedAt = incident.ResolvedAt,
                DurationMinutes = incident.DurationMinutes,
                Events = incident.Events
                                           .OrderBy(e => e.CreatedAt)
                                           .Select(e => e.ToDto())
                                           .ToList(),
            };
    }



    public static class IncidentEventExtensions
    {
        public static IncidentEventDto ToDto(this IncidentEvent e) =>
            new()
            {
                Id = e.Id,
                IncidentId = e.IncidentId,
                Message = e.Message,
                CreatedByUserId = e.CreatedByUserId,
                Source = e.CreatedByUserId.HasValue ? "user" : "system",
                CreatedAt = e.CreatedAt,
            };
    }



    public static class AlertRuleExtensions
    {
        public static AlertRuleDto ToDto(this AlertRule rule) =>
            new()
            {
                Id = rule.Id,
                ApplicationId = rule.ApplicationId,
                Name = rule.Name,
                Condition = rule.Condition.ToDisplayString(),
                ThresholdValue = rule.ThresholdValue,
                IsActive = rule.IsActive,
                Channels = rule.Channels
                                    .Select(c => c.ToDto())
                                    .ToList(),
            };
    }



    public static class AlertChannelExtensions
    {
        public static AlertChannelDto ToDto(this AlertChannel channel) =>
            new()
            {
                Id = channel.Id,
                Type = channel.Type.ToDisplayString(),
                Destination = channel.Destination,
                IsActive = channel.IsActive,
            };
    }



    public static class AlertNotificationExtensions
    {
        public static AlertNotificationDto ToDto(this AlertNotification n) =>
            new()
            {
                Id = n.Id,
                AlertRuleId = n.AlertRuleId,
                IncidentId = n.IncidentId,
                Message = n.Message,
                Status = n.Status.ToDisplayString(),
                FailureReason = n.FailureReason,
                SentAt = n.SentAt,
            };
    }


    public static class MaintenanceWindowExtensions
    {
        public static MaintenanceWindowDto ToDto(this MaintenanceWindow w) =>
            new()
            {
                Id = w.Id,
                ApplicationId = w.ApplicationId,
                Reason = w.Reason,
                SuppressAlerts = w.SuppressAlerts,
                IsActive = w.StartsAt <= DateTime.UtcNow && w.EndsAt >= DateTime.UtcNow,
                StartsAt = w.StartsAt,
                EndsAt = w.EndsAt,
                CreatedByUserId = w.CreatedByUserId,
                CreatedAt = w.CreatedAt,
            };
    }



    public static class UserExtensions
    {
        public static UserDto ToDto(this User user) =>
            new()
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt,
                // PasswordHash intentionally excluded
            };
    }



    public static class ApplicationPermissionExtensions
    {
        public static ApplicationPermissionDto ToDto(this ApplicationPermission p) =>
            new()
            {
                Id = p.Id,
                ApplicationId = p.ApplicationId,
                UserId = p.UserId,
                UserName = p.User.Name,
                UserEmail = p.User.Email,
                Role = p.Role.ToDisplayString(),
                GrantedByUserId = p.GrantedByUserId,
                GrantedAt = p.GrantedAt,
            };
    }



    public static class EnumExtensions
    {
        public static string ToDisplayString(this EnvironmentType e) => e switch
        {
            EnvironmentType.Production => "Production",
            EnvironmentType.Staging => "Staging",
            _ => e.ToString()
        };

        public static string ToDisplayString(this CheckStatus s) => s switch
        {
            CheckStatus.Healthy => "Healthy",
            CheckStatus.Degraded => "Degraded",
            CheckStatus.Critical => "Critical",
            CheckStatus.Unknown => "Unknown",
            _ => s.ToString()
        };

        public static string ToDisplayString(this CheckType t) => t switch
        {
            CheckType.Http => "HTTP",
            CheckType.Database => "Database",
            CheckType.Ssl => "SSL",
            _ => t.ToString()
        };

        public static string ToDisplayString(this DatabaseProvider p) => p switch
        {
            DatabaseProvider.PostgreSql => "PostgreSQL",
            DatabaseProvider.SqlServer => "SQL Server",
            DatabaseProvider.MySql => "MySQL",
            DatabaseProvider.MongoDB => "MongoDB",
            DatabaseProvider.Redis => "Redis",
            DatabaseProvider.Other => "Other",
            _ => p.ToString()
        };

        public static string ToDisplayString(this SslStatus s) => s switch
        {
            SslStatus.Valid => "Valid",
            SslStatus.ExpiringSoon => "Expiring Soon",
            SslStatus.Expired => "Expired",
            SslStatus.Invalid => "Invalid",
            _ => s.ToString()
        };

        public static string ToDisplayString(this IncidentSeverity s) => s switch
        {
            IncidentSeverity.Critical => "Critical",
            IncidentSeverity.High => "High",
            IncidentSeverity.Medium => "Medium",
            IncidentSeverity.Low => "Low",
            _ => s.ToString()
        };

        public static string ToDisplayString(this IncidentStatus s) => s switch
        {
            IncidentStatus.Open => "Open",
            IncidentStatus.Investigating => "Investigating",
            IncidentStatus.Resolved => "Resolved",
            _ => s.ToString()
        };

        public static string ToDisplayString(this AlertCondition c) => c switch
        {
            AlertCondition.StatusChange => "Status Change",
            AlertCondition.LatencyThreshold => "Latency Threshold",
            AlertCondition.SslExpiry => "SSL Expiry",
            AlertCondition.DbDown => "Database Down",
            AlertCondition.ConsecutiveFailures => "Consecutive Failures",
            _ => c.ToString()
        };

        public static string ToDisplayString(this ChannelType t) => t switch
        {
            ChannelType.Email => "Email",
            ChannelType.Slack => "Slack",
            ChannelType.PagerDuty => "PagerDuty",
            ChannelType.Webhook => "Webhook",
            ChannelType.Sms => "SMS",
            _ => t.ToString()
        };

        public static string ToDisplayString(this NotificationStatus s) => s switch
        {
            NotificationStatus.Sent => "Sent",
            NotificationStatus.Failed => "Failed",
            NotificationStatus.Suppressed => "Suppressed",
            _ => s.ToString()
        };

        public static string ToDisplayString(this SystemRole r) => r switch
        {
            SystemRole.Owner => "Owner",
            SystemRole.Admin => "Admin",
            SystemRole.Member => "Member",
            _ => r.ToString()
        };

        public static string ToDisplayString(this AppRole r) => r switch
        {
            AppRole.Viewer => "Viewer",
            AppRole.Editor => "Editor",
            AppRole.Admin => "Admin",
            _ => r.ToString()
        };
    }
}

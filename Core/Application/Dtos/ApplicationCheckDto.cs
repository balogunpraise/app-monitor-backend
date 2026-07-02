using Core.Domain.Enums;

namespace Core.Application.Dtos
{
    public record ApplicationCheckDto
    {
        public Guid Id { get; init; }
        public Guid ApplicationId { get; init; }
        public string Type { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public int ResponseTimeMs { get; init; }
        public int StatusCode { get; init; }
        public string? ErrorMessage { get; init; }
        public DateTime CheckedAt { get; init; }
    }



    public record DatabaseConnectionDto
    {
        public Guid Id { get; init; }
        public Guid ApplicationId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Provider { get; init; } = string.Empty;
        public bool IsActive { get; init; }
        public DateTime CreatedAt { get; init; }
        public DatabaseCheckDto? LatestCheck { get; init; }
        // ConnectionString intentionally excluded — never expose
    }

    public record DatabaseCheckDto
    {
        public Guid Id { get; init; }
        public Guid DatabaseConnectionId { get; init; }
        public string Status { get; init; } = string.Empty;
        public int ResponseTimeMs { get; init; }
        public string? ErrorMessage { get; init; }
        public DateTime CheckedAt { get; init; }
    }

    public record CreateDatabaseConnectionRequest
    {
        public string Name { get; init; } = string.Empty;
        public DatabaseProvider Provider { get; init; }
        public string ConnectionString { get; init; } = string.Empty;
    }



    public record SslSummaryDto
    {
        public string Domain { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public int DaysUntilExpiry { get; init; }
        public DateTime ExpiresAt { get; init; }
    }

    public record SslCertificateDto
    {
        public Guid Id { get; init; }
        public Guid ApplicationId { get; init; }
        public string Domain { get; init; } = string.Empty;
        public string Issuer { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public int DaysUntilExpiry { get; init; }
        public DateTime IssuedAt { get; init; }
        public DateTime ExpiresAt { get; init; }
        public DateTime LastCheckedAt { get; init; }
    }



    public record IncidentSummaryDto
    {
        public Guid Id { get; init; }
        public Guid ApplicationId { get; init; }
        public string AppName { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string Severity { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public string AffectedCheckType { get; init; } = string.Empty;
        public DateTime StartedAt { get; init; }
        public DateTime? ResolvedAt { get; init; }
        public int? DurationMinutes { get; init; }
    }

    public record IncidentDetailDto
    {
        public Guid Id { get; init; }
        public Guid ApplicationId { get; init; }
        public string AppName { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string Severity { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public string AffectedCheckType { get; init; } = string.Empty;
        public string? RootCause { get; init; }
        public DateTime StartedAt { get; init; }
        public DateTime? ResolvedAt { get; init; }
        public int? DurationMinutes { get; init; }
        public IReadOnlyList<IncidentEventDto> Events { get; init; } = [];
    }

    public record IncidentEventDto
    {
        public Guid Id { get; init; }
        public Guid IncidentId { get; init; }
        public string Message { get; init; } = string.Empty;
        public Guid? CreatedByUserId { get; init; }
        public string Source { get; init; } = string.Empty;   // "system" | "user"
        public DateTime CreatedAt { get; init; }
    }



    public record AlertRuleDto
    {
        public Guid Id { get; init; }
        public Guid ApplicationId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Condition { get; init; } = string.Empty;
        public int? ThresholdValue { get; init; }
        public bool IsActive { get; init; }
        public IReadOnlyList<AlertChannelDto> Channels { get; init; } = [];
    }

    public record AlertChannelDto
    {
        public Guid Id { get; init; }
        public string Type { get; init; } = string.Empty;
        public string Destination { get; init; } = string.Empty;
        public bool IsActive { get; init; }
    }

    public record AlertNotificationDto
    {
        public Guid Id { get; init; }
        public Guid AlertRuleId { get; init; }
        public Guid? IncidentId { get; init; }
        public string Message { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public string? FailureReason { get; init; }
        public DateTime SentAt { get; init; }
    }

    public record CreateAlertRuleRequest
    {
        public string Name { get; init; } = string.Empty;
        public AlertCondition Condition { get; init; }
        public int? ThresholdValue { get; init; }
        public IReadOnlyList<CreateAlertChannelRequest> Channels { get; init; } = [];
    }

    public record CreateAlertChannelRequest
    {
        public ChannelType Type { get; init; }
        public string Destination { get; init; } = string.Empty;
    }



    public record MaintenanceWindowDto
    {
        public Guid Id { get; init; }
        public Guid ApplicationId { get; init; }
        public string Reason { get; init; } = string.Empty;
        public bool SuppressAlerts { get; init; }
        public bool IsActive { get; init; }
        public DateTime StartsAt { get; init; }
        public DateTime EndsAt { get; init; }
        public Guid CreatedByUserId { get; init; }
        public DateTime CreatedAt { get; init; }
    }

    public record CreateMaintenanceWindowRequest
    {
        public string Reason { get; init; } = string.Empty;
        public bool SuppressAlerts { get; init; } = true;
        public DateTime StartsAt { get; init; }
        public DateTime EndsAt { get; init; }
    }



    public record UserDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string SystemRole { get; init; } = string.Empty;
        public bool IsActive { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime? LastLoginAt { get; init; }
    }

    public record ApplicationPermissionDto
    {
        public Guid Id { get; init; }
        public Guid ApplicationId { get; init; }
        public Guid UserId { get; init; }
        public string UserName { get; init; } = string.Empty;
        public string UserEmail { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
        public Guid GrantedByUserId { get; init; }
        public DateTime GrantedAt { get; init; }
    }

    public record GrantPermissionRequest
    {
        public Guid UserId { get; init; }
        public AppRole Role { get; init; }
    }

    public record UpdatePermissionRequest
    {
        public AppRole Role { get; init; }
    }
}

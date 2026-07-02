using Core.Domain.Enums;
using Finbuckle.MultiTenant.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Core.Domain.Entities
{
    [MultiTenant]
    public class AlertRule : BaseEntity
    {
        public Guid ApplicationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public AlertCondition Condition { get; set; }   // StatusChange, LatencyThreshold, SslExpiry, etc.
        public int? ThresholdValue { get; set; }         // e.g. 500 (ms) or 30 (days for SSL)
        public bool IsActive { get; set; } = true;

        public App Application { get; set; } = null!;
        public ICollection<AlertChannel> Channels { get; set; } = [];
        public ICollection<AlertNotification> Notifications { get; set; } = [];
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Domain.Enums
{
    public enum AlertCondition { StatusChange, LatencyThreshold, SslExpiry, DbDown, ConsecutiveFailures }
}

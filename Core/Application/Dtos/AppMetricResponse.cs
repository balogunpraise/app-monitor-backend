using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Dtos
{
    public class AppMetricResponse
    {
        public Guid ApplicationId { get; set; }
        public List<ChildMetricRespose> ChildMetrics { get; set; } = [];
    }


    public class ChildMetricRespose
    {
        public string Name { get; set; }
        public string GrandChildMetrics { get; set; }
    }

    public class GrandChildMetricResponse
    {
        public string ServiceName { get; set; }
    }


    public class MetricResponse
    {
        public Guid ApplicationId { get; set; }
        public List<ChildMetricResponse> ChildMetrics { get; set; } = [];
    }

    public class ChildMetricResponse
    {
        public string Name { get; set; }
        public List<object> GrandChildMetrics { get; set; } = [];
    }
}

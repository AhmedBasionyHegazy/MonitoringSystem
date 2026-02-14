using System;
using System.Collections.Generic;
using System.Text;

namespace MonitoringSystem.Application.Interfaces
{
    public interface IMetricService
    {
        Task CollectMetricsAsync();
    }
}

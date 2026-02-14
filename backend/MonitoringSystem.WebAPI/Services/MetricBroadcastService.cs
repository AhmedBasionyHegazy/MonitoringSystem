using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MonitoringSystem.Infrastructure.Persistence;
using MonitoringSystem.WebAPI.Hubs;

namespace MonitoringSystem.WebAPI.Services
{
    public class MetricBroadcastService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<MetricsHub> _hubContext;
        private readonly ILogger<MetricBroadcastService> _logger;

        public MetricBroadcastService(
            ApplicationDbContext context,
            IHubContext<MetricsHub> hubContext,
            ILogger<MetricBroadcastService> logger)
        {
            _context = context;
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task BroadcastLatestMetric()
        {
            try
            {
                var latestMetric = await _context.Metrics
                    .OrderByDescending(m => m.Timestamp)
                    .FirstOrDefaultAsync();

                if (latestMetric != null)
                {
                    var payload = new
                    {
                        cpuUsage = latestMetric.CpuUsage,
                        memoryUsage = latestMetric.MemoryUsage,
                        timestamp = latestMetric.Timestamp.ToString("HH:mm:ss")
                    };

                    await _hubContext.Clients.All.SendAsync("ReceiveMetric", payload);

                    _logger.LogDebug($"📤 Broadcast: CPU={latestMetric.CpuUsage}%, Mem={latestMetric.MemoryUsage}%");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error broadcasting metric");
            }
        }
    }
}
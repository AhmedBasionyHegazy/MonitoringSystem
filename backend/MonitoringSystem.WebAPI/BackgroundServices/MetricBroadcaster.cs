// MonitoringSystem.WebAPI/BackgroundServices/MetricBroadcaster.cs
using Microsoft.AspNetCore.SignalR;
using MonitoringSystem.Application.Interfaces;
using MonitoringSystem.WebAPI.Hubs;
using Microsoft.EntityFrameworkCore;

namespace MonitoringSystem.WebAPI.BackgroundServices
{
    public class MetricBroadcaster : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHubContext<MetricsHub> _hubContext;
        private readonly ILogger<MetricBroadcaster> _logger;

        public MetricBroadcaster(
            IServiceProvider serviceProvider,
            IHubContext<MetricsHub> hubContext,
            ILogger<MetricBroadcaster> logger)
        {
            _serviceProvider = serviceProvider;
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("MetricBroadcaster started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                        // Get the most recent metrics (last 5 seconds worth)
                        var cutoffTime = DateTime.UtcNow.AddSeconds(-5);
                        var recentMetrics = await context.Metrics
                            .Where(m => m.Timestamp > cutoffTime)
                            .OrderByDescending(m => m.Timestamp)
                            .Take(10)
                            .ToListAsync(stoppingToken);

                        // Broadcast each metric
                        foreach (var metric in recentMetrics)
                        {
                            await _hubContext.Clients.All.SendAsync("ReceiveMetric", new
                            {
                                cpuUsage = metric.CpuUsage,
                                memoryUsage = metric.MemoryUsage,
                                timestamp = metric.Timestamp.ToString("HH:mm:ss")
                            }, stoppingToken);
                        }
                    }

                    await Task.Delay(1000, stoppingToken); // Broadcast every second
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error broadcasting metrics");
                }
            }
        }
    }
}
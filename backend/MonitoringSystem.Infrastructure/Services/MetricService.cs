using MonitoringSystem.Application.Interfaces;
using MonitoringSystem.Domain.Entities;

public class MetricService : IMetricService
{
    private readonly ApplicationDbContext _context;

    public MetricService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CollectMetricsAsync()
    {
        var servers = _context.Servers.ToList();

        var random = new Random();

        foreach (var server in servers)
        {
            var metric = new Metric
            {
                ServerId = server.ServerId,
                CpuUsage = random.Next(0, 100),
                MemoryUsage = random.Next(0, 100),
                DiskUsage = random.Next(0, 100),
                ResponseTime = random.Next(1, 500),
                Status = "Up",
                Timestamp = DateTime.UtcNow
            };

            _context.Metrics.Add(metric);
        }

        await _context.SaveChangesAsync();
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MonitoringSystem.Domain.Entities;
using MonitoringSystem.Infrastructure.Persistence;
using MonitoringSystem.WebAPI.Hubs;

namespace MonitoringSystem.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly IHubContext<MetricsHub> _hubContext;
        private readonly ApplicationDbContext _context;

        public TestController(IHubContext<MetricsHub> hubContext, ApplicationDbContext context)
        {
            _hubContext = hubContext;
            _context = context;
        }

        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok(new { message = "Backend is working!", timestamp = DateTime.UtcNow });
        }

        [HttpGet("trigger-broadcast")]
        public async Task<IActionResult> TriggerBroadcast()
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

                    return Ok(new
                    {
                        success = true,
                        message = "Broadcast sent!",
                        metric = payload,
                        totalMetricsInDb = await _context.Metrics.CountAsync()
                    });
                }

                return Ok(new
                {
                    success = false,
                    message = "No metrics in database",
                    totalMetricsInDb = await _context.Metrics.CountAsync()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = ex.Message });
            }
        }

        [HttpPost("seed-data")]
        public async Task<IActionResult> SeedTestData()
        {
            // Check if servers exist
            if (!await _context.Servers.AnyAsync())
            {
                _context.Servers.Add(new Server
                {
                    Name = "Test Server",
                    IPAddress = "192.168.1.1",
                    Status = "Up",
                    CreatedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }

            var server = await _context.Servers.FirstAsync();
            var random = new Random();

            // Create 10 test metrics
            for (int i = 0; i < 10; i++)
            {
                _context.Metrics.Add(new Metric
                {
                    ServerId = server.ServerId,
                    CpuUsage = random.Next(20, 80),
                    MemoryUsage = random.Next(30, 70),
                    DiskUsage = random.Next(40, 60),
                    ResponseTime = random.Next(50, 200),
                    Status = "Up",
                    Timestamp = DateTime.UtcNow.AddSeconds(-i)
                });
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Test data created!",
                metricsCreated = 10
            });
        }

        [HttpGet("check-db")]
        public async Task<IActionResult> CheckDatabase()
        {
            var metricCount = await _context.Metrics.CountAsync();
            var serverCount = await _context.Servers.CountAsync();

            var latestMetrics = await _context.Metrics
                .OrderByDescending(m => m.Timestamp)
                .Take(5)
                .Select(m => new
                {
                    m.CpuUsage,
                    m.MemoryUsage,
                    m.Timestamp
                })
                .ToListAsync();

            return Ok(new
            {
                metrics = metricCount,
                servers = serverCount,
                latestMetrics
            });
        }
    }
}
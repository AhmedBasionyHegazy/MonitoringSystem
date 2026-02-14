using Microsoft.AspNetCore.SignalR;

namespace MonitoringSystem.WebAPI.Hubs
{
    public class MetricsHub : Hub
    {
        private readonly ILogger<MetricsHub> _logger;

        public MetricsHub(ILogger<MetricsHub> logger)
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            _logger.LogInformation($"✅ Client connected: {Context.ConnectionId}");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            _logger.LogWarning($"❌ Client disconnected: {Context.ConnectionId}. Reason: {exception?.Message}");
            await base.OnDisconnectedAsync(exception);
        }
    }
}
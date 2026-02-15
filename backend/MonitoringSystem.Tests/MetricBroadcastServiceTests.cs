using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Moq;
using MonitoringSystem.Infrastructure.Persistence;
using MonitoringSystem.WebAPI.Hubs;
using MonitoringSystem.WebAPI.Services;
using Microsoft.Extensions.Logging;
using MonitoringSystem.Domain.Entities;

namespace MonitoringSystem.Tests
{
    public class MetricBroadcastServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly string _databaseName;

        public MetricBroadcastServiceTests()
        {
            _databaseName = $"TestDb_{Guid.NewGuid()}";
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(_databaseName)
                .Options;

            _context = new ApplicationDbContext(options);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task BroadcastLatestMetric_Should_Send_Message_When_Metrics_Exist()
        {
            // Arrange
            // Add test metric
            _context.Metrics.Add(new Metric
            {
                CpuUsage = 45.5,
                MemoryUsage = 62.3,
                Timestamp = DateTime.UtcNow,
                Status = "Good"
            });
            await _context.SaveChangesAsync();

            var mockHubContext = new Mock<IHubContext<MetricsHub>>();
            var mockClients = new Mock<IHubClients>();
            var mockClientProxy = new Mock<IClientProxy>();
            var mockLogger = new Mock<ILogger<MetricBroadcastService>>();

            mockHubContext.Setup(x => x.Clients).Returns(mockClients.Object);
            mockClients.Setup(x => x.All).Returns(mockClientProxy.Object);

            mockClientProxy.Setup(x => x.SendCoreAsync(
                "ReceiveMetric",
                It.IsAny<object[]>(),
                It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var service = new MetricBroadcastService(
                _context,
                mockHubContext.Object,
                mockLogger.Object);

            // Act
            await service.BroadcastLatestMetric();

            // Assert
            mockClientProxy.Verify(x => x.SendCoreAsync(
                "ReceiveMetric",
                It.Is<object[]>(args => args != null && args.Length == 1),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task BroadcastLatestMetric_Should_Not_Send_Message_When_No_Metrics()
        {
            // Arrange
            // No metrics added - context is empty

            var mockHubContext = new Mock<IHubContext<MetricsHub>>();
            var mockClients = new Mock<IHubClients>();
            var mockClientProxy = new Mock<IClientProxy>();
            var mockLogger = new Mock<ILogger<MetricBroadcastService>>();

            mockHubContext.Setup(x => x.Clients).Returns(mockClients.Object);
            mockClients.Setup(x => x.All).Returns(mockClientProxy.Object);

            var service = new MetricBroadcastService(
                _context,
                mockHubContext.Object,
                mockLogger.Object);

            // Act
            await service.BroadcastLatestMetric();

            // Assert
            mockClientProxy.Verify(x => x.SendCoreAsync(
                "ReceiveMetric",
                It.IsAny<object[]>(),
                It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task BroadcastLatestMetric_Should_Log_Error_When_Exception_Occurs()
        {
            // Arrange
            // Add test metric
            _context.Metrics.Add(new Metric
            {
                CpuUsage = 45.5,
                MemoryUsage = 62.3,
                Timestamp = DateTime.UtcNow,
                Status = "Good"
            });
            await _context.SaveChangesAsync();

            var mockHubContext = new Mock<IHubContext<MetricsHub>>();
            var mockClients = new Mock<IHubClients>();
            var mockClientProxy = new Mock<IClientProxy>();
            var mockLogger = new Mock<ILogger<MetricBroadcastService>>();

            mockHubContext.Setup(x => x.Clients).Returns(mockClients.Object);
            mockClients.Setup(x => x.All).Returns(mockClientProxy.Object);

            // Simulate exception when sending
            mockClientProxy.Setup(x => x.SendCoreAsync(
                "ReceiveMetric",
                It.IsAny<object[]>(),
                It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("SignalR error"));

            var service = new MetricBroadcastService(
                _context,
                mockHubContext.Object,
                mockLogger.Object);

            // Act
            await service.BroadcastLatestMetric();

            // Assert
            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((o, t) => true),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task BroadcastLatestMetric_Should_Send_Correct_Payload_Format()
        {
            // Arrange
            var testTime = DateTime.UtcNow;

            // Add test metric
            _context.Metrics.Add(new Metric
            {
                CpuUsage = 75.5,
                MemoryUsage = 82.3,
                Timestamp = testTime,
                Status = "Warning"
            });
            await _context.SaveChangesAsync();

            var mockHubContext = new Mock<IHubContext<MetricsHub>>();
            var mockClients = new Mock<IHubClients>();
            var mockClientProxy = new Mock<IClientProxy>();
            var mockLogger = new Mock<ILogger<MetricBroadcastService>>();

            mockHubContext.Setup(x => x.Clients).Returns(mockClients.Object);
            mockClients.Setup(x => x.All).Returns(mockClientProxy.Object);

            object[] capturedArgs = null;
            mockClientProxy.Setup(x => x.SendCoreAsync(
                "ReceiveMetric",
                It.IsAny<object[]>(),
                It.IsAny<CancellationToken>()))
                .Callback<string, object[], CancellationToken>((method, args, token) => capturedArgs = args)
                .Returns(Task.CompletedTask);

            var service = new MetricBroadcastService(
                _context,
                mockHubContext.Object,
                mockLogger.Object);

            // Act
            await service.BroadcastLatestMetric();

            // Assert
            Assert.NotNull(capturedArgs);
            Assert.Single(capturedArgs);

            var payload = capturedArgs[0];
            var payloadType = payload.GetType();

            // Verify payload properties using reflection
            var cpuProperty = payloadType.GetProperty("cpuUsage");
            var memoryProperty = payloadType.GetProperty("memoryUsage");
            var timestampProperty = payloadType.GetProperty("timestamp");

            Assert.NotNull(cpuProperty);
            Assert.NotNull(memoryProperty);
            Assert.NotNull(timestampProperty);

            Assert.Equal(75.5, cpuProperty.GetValue(payload));
            Assert.Equal(82.3, memoryProperty.GetValue(payload));
            Assert.Equal(testTime.ToString("HH:mm:ss"), timestampProperty.GetValue(payload));
        }
    }
}
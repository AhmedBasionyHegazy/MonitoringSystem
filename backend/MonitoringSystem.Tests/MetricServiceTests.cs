using Microsoft.EntityFrameworkCore;

public class MetricServiceTests
{
    [Fact]
    public async Task Should_Create_Metric()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("test")
            .Options;

        var context = new ApplicationDbContext(options);

        var service = new MetricService(context);

        await service.CollectMetricsAsync();

        Assert.True(context.Metrics.Any());
    }
}

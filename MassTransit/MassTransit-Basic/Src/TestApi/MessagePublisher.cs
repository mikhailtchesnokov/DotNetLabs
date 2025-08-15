using MassTransit;

namespace TestApi;

public class MessagePublisher(IBus bus) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await bus.Publish(new CurrentTime { Value = $"{DateTime.UtcNow}" }, stoppingToken);

            await Task.Delay(1000, stoppingToken);
        }
    }
}
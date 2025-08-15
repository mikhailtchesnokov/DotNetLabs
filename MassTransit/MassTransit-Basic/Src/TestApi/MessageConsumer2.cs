using MassTransit;

namespace TestApi;

public class MessageConsumer2(ILogger<MessageConsumer1> logger) : IConsumer<CurrentTime>
{
    public Task Consume(ConsumeContext<CurrentTime> context)
    {
        logger.LogInformation("{Consumer} : {Message}", nameof(MessageConsumer2), context.Message);
        return Task.CompletedTask;
    }
}
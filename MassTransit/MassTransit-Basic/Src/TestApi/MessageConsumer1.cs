using MassTransit;

namespace TestApi;

public class MessageConsumer1(ILogger<MessageConsumer1> logger) : IConsumer<CurrentTime>
{
    public Task Consume(ConsumeContext<CurrentTime> context)
    {
        logger.LogInformation("{Consumer} : {Message}", nameof(MessageConsumer1), context.Message);
        return Task.CompletedTask;
    }
}
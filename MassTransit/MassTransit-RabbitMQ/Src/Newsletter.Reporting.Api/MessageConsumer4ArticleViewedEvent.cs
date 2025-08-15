using Contracts;
using MassTransit;

namespace Newsletter.Reporting.Api;

public class MessageConsumer4ArticleViewedEvent(ILogger<MessageConsumer4ArticleCreatedEvent> logger) : IConsumer<ArticleViewedEvent>
{
    public Task Consume(ConsumeContext<ArticleViewedEvent> context)
    {
        logger.LogInformation("{Consumer} : {Message}", nameof(MessageConsumer4ArticleViewedEvent), context.Message);
        return Task.CompletedTask;
    }
}
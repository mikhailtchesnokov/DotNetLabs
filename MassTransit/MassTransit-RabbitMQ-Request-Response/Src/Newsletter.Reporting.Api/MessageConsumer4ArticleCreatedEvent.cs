using Contracts;
using MassTransit;

namespace Newsletter.Reporting.Api;

public class MessageConsumer4ArticleCreatedEvent(ILogger<MessageConsumer4ArticleCreatedEvent> logger) : IConsumer<ArticleCreatedEvent>
{
    public Task Consume(ConsumeContext<ArticleCreatedEvent> context)
    {
        logger.LogInformation("{Consumer} : {Message}", nameof(MessageConsumer4ArticleCreatedEvent), context.Message);
        return Task.CompletedTask;
    }
}
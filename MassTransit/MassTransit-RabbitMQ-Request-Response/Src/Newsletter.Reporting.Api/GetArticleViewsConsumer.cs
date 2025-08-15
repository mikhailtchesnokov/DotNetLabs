using Contracts;
using MassTransit;

namespace Newsletter.Reporting.Api;

public class GetArticleViewsConsumer(ILogger<MessageConsumer4ArticleCreatedEvent> logger) : IConsumer<GetArticleViewsRequest>
{
    public Task Consume(ConsumeContext<GetArticleViewsRequest> context)
    {
        logger.LogInformation("{Consumer} : {Message}", nameof(GetArticleViewsConsumer), context.Message);

        var articleId = context.Message.Id;

        if (articleId == 100)
        {
            var notFoundResponse = new ArticleNotFoundResponse { Id = articleId };
            context.RespondAsync(notFoundResponse);
        }

        var getArticleViewsResponse = new GetArticleViewsResponse { Id = articleId, Views = 123 };

        context.RespondAsync(getArticleViewsResponse);

        return Task.CompletedTask;
    }
}
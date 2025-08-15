using System.Reflection;
using Contracts;
using MassTransit;
using Newsletter.Api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddMassTransit(configurator =>
{
    configurator.SetKebabCaseEndpointNameFormatter();

    //configurator.AddConsumer<MessageConsumer1>();
    //configurator.AddConsumer<MessageConsumer2>();

    configurator.AddConsumers(Assembly.GetExecutingAssembly());

    configurator.UsingRabbitMq((context, factoryConfigurator) =>
    {
        factoryConfigurator.Host(
            new Uri(builder.Configuration["MessageBroker:Host"]),
            h =>
            {
                h.Username(builder.Configuration["MessageBroker:Username"]);
                h.Password(builder.Configuration["MessageBroker:Password"]);
            });

        factoryConfigurator.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/articles", async (IPublishEndpoint publishEndpoint, CreateArticleRequest request) =>
{
    var article = new Article(1, request.Name, DateTime.UtcNow);

    await publishEndpoint.Publish(new ArticleCreatedEvent(article.Id, article.CreatedOnUtc));

    return article;
});


app.MapGet("/articles/{id}", async (IPublishEndpoint publishEndpoint, int id, IRequestClient<GetArticleViewsRequest> requestClient) =>
{
    var article = new Article(id, $"Article{id}", DateTime.UtcNow);

    await publishEndpoint.Publish(new ArticleViewedEvent(article.Id, article.CreatedOnUtc));

    var response = await requestClient.GetResponse<GetArticleViewsResponse, ArticleNotFoundResponse>(new GetArticleViewsRequest { Id = id });

    if (response.Is(out Response<ArticleNotFoundResponse>? result))
    {
        Console.WriteLine($"Article views not found {id}");
    }

    if (response.Is(out Response<GetArticleViewsResponse>? r2))
    {
        return new GetArticleResponse { Id = id, Name = "Article1", CreatedOnUtc = DateTime.UtcNow, Views = r2.Message.Views };
    }

    return new GetArticleResponse { Id = id, Name = "Article1", CreatedOnUtc = DateTime.UtcNow, Views = 0 };
});
app.Run();
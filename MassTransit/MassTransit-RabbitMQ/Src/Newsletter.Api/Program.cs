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
    var article = new Article(Guid.NewGuid(), request.Name, DateTime.UtcNow);

    await publishEndpoint.Publish(new ArticleCreatedEvent(article.Id, article.CreatedOnUtc));

    return article;
});


app.MapGet("/articles/{id}", async (IPublishEndpoint publishEndpoint, Guid id) =>
{
    var article = new Article(id, "Article1", DateTime.UtcNow);

    await publishEndpoint.Publish(new ArticleViewedEvent(article.Id, article.CreatedOnUtc));

    return article;
});

app.Run();
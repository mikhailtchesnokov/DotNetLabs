namespace Newsletter.Api;

public record GetArticleResponse
{
    public int Id { get; init; }

    public string Name { get; init; }

    public DateTime CreatedOnUtc { get; init; }

    public long Views { get; init; }
}
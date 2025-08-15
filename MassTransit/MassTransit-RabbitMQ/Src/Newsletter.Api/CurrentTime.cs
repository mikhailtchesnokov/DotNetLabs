namespace Newsletter.Api;

public record CurrentTime
{
    public string Value { get; init; } = string.Empty;
}
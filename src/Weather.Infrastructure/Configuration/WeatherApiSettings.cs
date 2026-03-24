namespace Weather.Infrastructure.Configuration;

public sealed class WeatherApiSettings
{
    public const string SectionName = "WeatherApi";

    public required string BaseUrl { get; init; }
    public required string ApiKey { get; init; }
    public required string Query { get; init; }
}

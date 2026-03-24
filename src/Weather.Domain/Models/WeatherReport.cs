namespace Weather.Domain.Models;

public sealed class WeatherReport
{
    public required CurrentWeather Current { get; init; }
    public required IReadOnlyList<HourlyWeather> Hourly { get; init; }
    public required IReadOnlyList<DailyForecast> Daily { get; init; }
}

public sealed class CurrentWeather
{
    public required string Condition { get; init; }
    public required string IconUrl { get; init; }
    public required decimal TemperatureC { get; init; }
    public required decimal FeelsLikeC { get; init; }
    public required int Humidity { get; init; }
    public required decimal WindKph { get; init; }
    public required DateTime LastUpdated { get; init; }
}

public sealed class HourlyWeather
{
    public required DateTime Time { get; init; }
    public required decimal TemperatureC { get; init; }
    public required string Condition { get; init; }
    public required string IconUrl { get; init; }
    public required int ChanceOfRain { get; init; }
}

public sealed class DailyForecast
{
    public required DateOnly Date { get; init; }
    public required decimal MinTempC { get; init; }
    public required decimal MaxTempC { get; init; }
    public required string Condition { get; init; }
    public required string IconUrl { get; init; }
}

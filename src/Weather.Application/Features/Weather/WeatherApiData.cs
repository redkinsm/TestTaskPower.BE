namespace Weather.Application.Features.Weather;

public sealed class WeatherApiData
{
    public required WeatherApiCurrent Current { get; init; }
    public required IReadOnlyList<WeatherApiForecastDay> ForecastDays { get; init; }
}

public sealed class WeatherApiCurrent
{
    public required long LastUpdatedEpoch { get; init; }
    public required decimal TempC { get; init; }
    public required decimal FeelsLikeC { get; init; }
    public required int Humidity { get; init; }
    public required decimal WindKph { get; init; }
    public required string ConditionText { get; init; }
    public required string ConditionIcon { get; init; }
}

public sealed class WeatherApiForecastDay
{
    public required DateOnly Date { get; init; }
    public required decimal MinTempC { get; init; }
    public required decimal MaxTempC { get; init; }
    public required string ConditionText { get; init; }
    public required string ConditionIcon { get; init; }
    public required IReadOnlyList<WeatherApiHour> Hours { get; init; }
}

public sealed class WeatherApiHour
{
    public required long TimeEpoch { get; init; }
    public required decimal TempC { get; init; }
    public required int ChanceOfRain { get; init; }
    public required string ConditionText { get; init; }
    public required string ConditionIcon { get; init; }
}

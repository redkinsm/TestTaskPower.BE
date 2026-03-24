using System.Text.Json.Serialization;

namespace Weather.Infrastructure.WeatherApi;

internal sealed class CurrentResponse
{
    [JsonPropertyName("current")]
    public CurrentData Current { get; init; } = default!;
}

internal sealed class ForecastResponse
{
    [JsonPropertyName("forecast")]
    public ForecastData Forecast { get; init; } = default!;
}

internal sealed class ForecastData
{
    [JsonPropertyName("forecastday")]
    public List<ForecastDayData> ForecastDays { get; init; } = [];
}

internal sealed class ForecastDayData
{
    [JsonPropertyName("date")]
    public DateOnly Date { get; init; }

    [JsonPropertyName("day")]
    public DayData Day { get; init; } = default!;

    [JsonPropertyName("hour")]
    public List<HourData> Hour { get; init; } = [];
}

internal sealed class DayData
{
    [JsonPropertyName("maxtemp_c")]
    public decimal MaxTempC { get; init; }

    [JsonPropertyName("mintemp_c")]
    public decimal MinTempC { get; init; }

    [JsonPropertyName("condition")]
    public ConditionData Condition { get; init; } = default!;
}

internal sealed class CurrentData
{
    [JsonPropertyName("last_updated_epoch")]
    public long LastUpdatedEpoch { get; init; }

    [JsonPropertyName("temp_c")]
    public decimal TempC { get; init; }

    [JsonPropertyName("feelslike_c")]
    public decimal FeelsLikeC { get; init; }

    [JsonPropertyName("humidity")]
    public int Humidity { get; init; }

    [JsonPropertyName("wind_kph")]
    public decimal WindKph { get; init; }

    [JsonPropertyName("condition")]
    public ConditionData Condition { get; init; } = default!;
}

internal sealed class HourData
{
    [JsonPropertyName("time_epoch")]
    public long TimeEpoch { get; init; }

    [JsonPropertyName("temp_c")]
    public decimal TempC { get; init; }

    [JsonPropertyName("chance_of_rain")]
    public int ChanceOfRain { get; init; }

    [JsonPropertyName("condition")]
    public ConditionData Condition { get; init; } = default!;
}

internal sealed class ConditionData
{
    [JsonPropertyName("text")]
    public string Text { get; init; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; init; } = string.Empty;
}

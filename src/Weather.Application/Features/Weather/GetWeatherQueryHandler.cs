using MediatR;
using Weather.Application.Abstractions;
using Weather.Domain.Models;

namespace Weather.Application.Features.Weather;

public sealed class GetWeatherQueryHandler(IWeatherService weatherService) : IRequestHandler<GetWeatherQuery, WeatherReport>
{
    public async Task<WeatherReport> Handle(GetWeatherQuery request, CancellationToken cancellationToken)
    {
        var weatherApiData = await weatherService.GetMoscowWeatherAsync(cancellationToken);
        var nowUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        var hourly = weatherApiData.ForecastDays
            .SelectMany(d => d.Hours)
            .Where(h => h.TimeEpoch >= nowUtc)
            .OrderBy(h => h.TimeEpoch)
            .Select(h => new HourlyWeather
            {
                Time = DateTimeOffset.FromUnixTimeSeconds(h.TimeEpoch).DateTime,
                TemperatureC = h.TempC,
                Condition = h.ConditionText.Trim(),
                IconUrl = NormalizeIcon(h.ConditionIcon),
                ChanceOfRain = h.ChanceOfRain
            })
            .ToList();

        var daily = weatherApiData.ForecastDays
            .Take(3)
            .Select(d => new DailyForecast
            {
                Date = d.Date,
                MinTempC = d.MinTempC,
                MaxTempC = d.MaxTempC,
                Condition = d.ConditionText.Trim(),
                IconUrl = NormalizeIcon(d.ConditionIcon)
            })
            .ToList();

        return new WeatherReport
        {
            Current = new CurrentWeather
            {
                Condition = weatherApiData.Current.ConditionText.Trim(),
                IconUrl = NormalizeIcon(weatherApiData.Current.ConditionIcon),
                TemperatureC = weatherApiData.Current.TempC,
                FeelsLikeC = weatherApiData.Current.FeelsLikeC,
                Humidity = weatherApiData.Current.Humidity,
                WindKph = weatherApiData.Current.WindKph,
                LastUpdated = DateTimeOffset.FromUnixTimeSeconds(weatherApiData.Current.LastUpdatedEpoch).DateTime
            },
            Hourly = hourly,
            Daily = daily
        };
    }

    private static string NormalizeIcon(string icon)
    {
        if (string.IsNullOrWhiteSpace(icon))
        {
            return string.Empty;
        }

        return icon.StartsWith("//", StringComparison.Ordinal) ? $"https:{icon}" : icon;
    }
}

using Weather.Application.Abstractions;
using Weather.Application.Features.Weather;

namespace Weather.Api.FunctionalTests;

internal sealed class FakeWeatherApiService : IWeatherService
{
    public Task<WeatherApiData> GetMoscowWeatherAsync(CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var tomorrow = today.AddDays(1);
        var dayAfter = today.AddDays(2);

        var hoursToday = Enumerable.Range(1, 4).Select(i => new WeatherApiHour
        {
            TimeEpoch = now + i * 3600L,
            TempC = 1 + i,
            ChanceOfRain = i % 2,
            ConditionText = "Partly Cloudy ",
            ConditionIcon = "//cdn.test/weather/64x64/day/116.png"
        }).ToList();

        var hoursTomorrow = Enumerable.Range(1, 4).Select(i => new WeatherApiHour
        {
            TimeEpoch = now + (24 + i) * 3600L,
            TempC = 2 + i,
            ChanceOfRain = 0,
            ConditionText = "Sunny",
            ConditionIcon = "//cdn.test/weather/64x64/day/113.png"
        }).ToList();

        var data = new WeatherApiData
        {
            Current = new WeatherApiCurrent
            {
                LastUpdatedEpoch = now - 120,
                TempC = 5.5m,
                FeelsLikeC = 4.5m,
                Humidity = 55,
                WindKph = 12.3m,
                ConditionText = "Clear ",
                ConditionIcon = "//cdn.test/weather/64x64/night/113.png"
            },
            ForecastDays =
            [
                new WeatherApiForecastDay
                {
                    Date = today,
                    MinTempC = 0.5m,
                    MaxTempC = 8.0m,
                    ConditionText = "Cloudy ",
                    ConditionIcon = "//cdn.test/weather/64x64/day/119.png",
                    Hours = hoursToday
                },
                new WeatherApiForecastDay
                {
                    Date = tomorrow,
                    MinTempC = -1.0m,
                    MaxTempC = 8.0m,
                    ConditionText = "Overcast ",
                    ConditionIcon = "//cdn.test/weather/64x64/day/122.png",
                    Hours = hoursTomorrow
                },
                new WeatherApiForecastDay
                {
                    Date = dayAfter,
                    MinTempC = -2.0m,
                    MaxTempC = 7.0m,
                    ConditionText = "Sunny",
                    ConditionIcon = "//cdn.test/weather/64x64/day/113.png",
                    Hours = []
                }
            ]
        };

        return Task.FromResult(data);
    }
}

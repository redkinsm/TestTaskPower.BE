using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Weather.Application.Abstractions;
using Weather.Application.Features.Weather;
using Weather.Infrastructure.Configuration;

namespace Weather.Infrastructure.WeatherApi;

internal sealed class WeatherApiClient(HttpClient httpClient, IOptions<WeatherApiSettings> options) : IWeatherService
{
    private readonly WeatherApiSettings _settings = options.Value;

    public async Task<WeatherApiData> GetMoscowWeatherAsync(CancellationToken cancellationToken)
    {
        var currentUrl = $"v1/current.json?key={_settings.ApiKey}&q={_settings.Query}";
        var forecastUrl = $"v1/forecast.json?key={_settings.ApiKey}&q={_settings.Query}&days=3";

        var currentResponse = await httpClient.GetAsync(currentUrl, cancellationToken);
        currentResponse.EnsureSuccessStatusCode();

        var forecastResponse = await httpClient.GetAsync(forecastUrl, cancellationToken);
        forecastResponse.EnsureSuccessStatusCode();

        var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        var current = await currentResponse.Content.ReadFromJsonAsync<CurrentResponse>(jsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Current weather response is empty.");

        var forecast = await forecastResponse.Content.ReadFromJsonAsync<ForecastResponse>(jsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Forecast weather response is empty.");

        return new WeatherApiData
        {
            Current = new WeatherApiCurrent
            {
                ConditionText = current.Current.Condition.Text,
                ConditionIcon = current.Current.Condition.Icon,
                TempC = current.Current.TempC,
                FeelsLikeC = current.Current.FeelsLikeC,
                Humidity = current.Current.Humidity,
                WindKph = current.Current.WindKph,
                LastUpdatedEpoch = current.Current.LastUpdatedEpoch
            },
            ForecastDays = forecast.Forecast.ForecastDays
                .Select(d => new WeatherApiForecastDay
                {
                    Date = d.Date,
                    MinTempC = d.Day.MinTempC,
                    MaxTempC = d.Day.MaxTempC,
                    ConditionText = d.Day.Condition.Text,
                    ConditionIcon = d.Day.Condition.Icon,
                    Hours = d.Hour.Select(h => new WeatherApiHour
                    {
                        TimeEpoch = h.TimeEpoch,
                        TempC = h.TempC,
                        ChanceOfRain = h.ChanceOfRain,
                        ConditionText = h.Condition.Text,
                        ConditionIcon = h.Condition.Icon
                    }).ToList()
                })
                .ToList()
        };
    }
}

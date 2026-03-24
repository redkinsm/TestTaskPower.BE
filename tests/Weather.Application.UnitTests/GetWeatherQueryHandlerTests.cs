using Moq;
using Weather.Application.Abstractions;
using Weather.Application.Features.Weather;

namespace Weather.Application.UnitTests;

public sealed class GetWeatherQueryHandlerTests
{
    private readonly Mock<IWeatherService> _weatherService = new();

    [Fact]
    public async Task Handle_maps_current_trims_condition_and_normalizes_protocol_relative_icon()
    {
        var apiData = new WeatherApiData
        {
            Current = new WeatherApiCurrent
            {
                LastUpdatedEpoch = 1_700_000_000L,
                TempC = 3.5m,
                FeelsLikeC = 2.0m,
                Humidity = 40,
                WindKph = 5.0m,
                ConditionText = "Rain ",
                ConditionIcon = "//cdn.example.com/icon.png"
            },
            ForecastDays = [MinimalForecastDay(hours: [])]
        };

        _weatherService
            .Setup(s => s.GetMoscowWeatherAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(apiData);

        var handler = new GetWeatherQueryHandler(_weatherService.Object);
        var report = await handler.Handle(new GetWeatherQuery(), CancellationToken.None);

        Assert.Equal("Rain", report.Current.Condition);
        Assert.Equal("https://cdn.example.com/icon.png", report.Current.IconUrl);
        Assert.Equal(3.5m, report.Current.TemperatureC);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1_700_000_000L).DateTime, report.Current.LastUpdated);

        _weatherService.Verify(s => s.GetMoscowWeatherAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_filters_hourly_to_future_epochs_and_orders_by_time()
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var apiData = new WeatherApiData
        {
            Current = MinimalCurrent(),
            ForecastDays =
            [
                MinimalForecastDay(
                    hours:
                    [
                        new WeatherApiHour
                        {
                            TimeEpoch = now + 7200,
                            TempC = 2,
                            ChanceOfRain = 0,
                            ConditionText = "Late ",
                            ConditionIcon = "/abs.png"
                        },
                        new WeatherApiHour
                        {
                            TimeEpoch = now - 3600,
                            TempC = 1,
                            ChanceOfRain = 0,
                            ConditionText = "Past ",
                            ConditionIcon = "/past.png"
                        },
                        new WeatherApiHour
                        {
                            TimeEpoch = now + 3600,
                            TempC = 3,
                            ChanceOfRain = 10,
                            ConditionText = "Soon ",
                            ConditionIcon = "/soon.png"
                        }
                    ])
            ]
        };

        _weatherService.Setup(s => s.GetMoscowWeatherAsync(It.IsAny<CancellationToken>())).ReturnsAsync(apiData);

        var handler = new GetWeatherQueryHandler(_weatherService.Object);
        var report = await handler.Handle(new GetWeatherQuery(), CancellationToken.None);

        Assert.Equal(2, report.Hourly.Count);
        Assert.Equal(now + 3600, ToUnixSecondsUtc(report.Hourly[0].Time));
        Assert.Equal(now + 7200, ToUnixSecondsUtc(report.Hourly[1].Time));
        Assert.Equal("Soon", report.Hourly[0].Condition);
        Assert.Equal("Late", report.Hourly[1].Condition);
    }

    [Fact]
    public async Task Handle_daily_takes_at_most_three_forecast_days()
    {
        var day = DateOnly.FromDateTime(DateTime.UtcNow);
        var apiData = new WeatherApiData
        {
            Current = MinimalCurrent(),
            ForecastDays =
            [
                MinimalForecastDay(day, hours: []),
                MinimalForecastDay(day.AddDays(1), hours: []),
                MinimalForecastDay(day.AddDays(2), hours: []),
                MinimalForecastDay(day.AddDays(3), hours: [])
            ]
        };

        _weatherService.Setup(s => s.GetMoscowWeatherAsync(It.IsAny<CancellationToken>())).ReturnsAsync(apiData);

        var handler = new GetWeatherQueryHandler(_weatherService.Object);
        var report = await handler.Handle(new GetWeatherQuery(), CancellationToken.None);

        Assert.Equal(3, report.Daily.Count);
        Assert.Equal(day, report.Daily[0].Date);
        Assert.Equal(day.AddDays(1), report.Daily[1].Date);
        Assert.Equal(day.AddDays(2), report.Daily[2].Date);
    }

    private static WeatherApiCurrent MinimalCurrent() => new()
    {
        LastUpdatedEpoch = 1_700_000_000L,
        TempC = 0,
        FeelsLikeC = 0,
        Humidity = 0,
        WindKph = 0,
        ConditionText = "Ok",
        ConditionIcon = "https://x/icon.png"
    };

    private static WeatherApiForecastDay MinimalForecastDay(
        DateOnly? date = null,
        IReadOnlyList<WeatherApiHour>? hours = null) => new()
    {
        Date = date ?? DateOnly.FromDateTime(DateTime.UtcNow),
        MinTempC = 0,
        MaxTempC = 1,
        ConditionText = "Day ",
        ConditionIcon = "https://day.png",
        Hours = hours ?? []
    };

    private static long ToUnixSecondsUtc(DateTime utcDateTime) =>
        new DateTimeOffset(DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc)).ToUnixTimeSeconds();
}

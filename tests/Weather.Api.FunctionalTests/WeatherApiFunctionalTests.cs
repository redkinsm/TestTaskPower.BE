using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Weather.Domain.Models;

namespace Weather.Api.FunctionalTests;

public sealed class WeatherApiFunctionalTests : IClassFixture<WeatherApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly HttpClient _client;

    public WeatherApiFunctionalTests(WeatherApiWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetWeather_returns_200_and_payload()
    {
        var response = await _client.GetAsync("/api/weather");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var report = await response.Content.ReadFromJsonAsync<WeatherReport>(JsonOptions);
        Assert.NotNull(report);
        Assert.Equal("Clear", report.Current.Condition);
        Assert.Equal("https://cdn.test/weather/64x64/night/113.png", report.Current.IconUrl);
        Assert.Equal(5.5m, report.Current.TemperatureC);
        Assert.True(report.Hourly.Count >= 4);
        Assert.Equal(3, report.Daily.Count);
        Assert.Equal("Cloudy", report.Daily[0].Condition);
    }
}

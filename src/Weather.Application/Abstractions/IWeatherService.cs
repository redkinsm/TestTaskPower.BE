using Weather.Application.Features.Weather;

namespace Weather.Application.Abstractions;

public interface IWeatherService
{
    Task<WeatherApiData> GetMoscowWeatherAsync(CancellationToken cancellationToken);
}

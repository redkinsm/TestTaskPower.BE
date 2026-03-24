using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Weather.Application.Abstractions;
using Weather.Infrastructure.Configuration;
using Weather.Infrastructure.WeatherApi;

namespace Weather.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<WeatherApiSettings>()
            .Bind(configuration.GetSection(WeatherApiSettings.SectionName))
            .ValidateOnStart();

        services.AddHttpClient<IWeatherService, WeatherApiClient>((provider, client) =>
        {
            var settings = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<WeatherApiSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
        });

        return services;
    }
}

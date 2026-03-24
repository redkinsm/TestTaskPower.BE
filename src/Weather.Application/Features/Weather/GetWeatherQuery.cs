using MediatR;
using Weather.Domain.Models;

namespace Weather.Application.Features.Weather;

public sealed record GetWeatherQuery : IRequest<WeatherReport>;

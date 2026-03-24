using MediatR;
using Microsoft.AspNetCore.Mvc;
using Weather.Application.Features.Weather;

namespace Weather.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class WeatherController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var weather = await mediator.Send(new GetWeatherQuery(), cancellationToken);
        return Ok(weather);
    }
}

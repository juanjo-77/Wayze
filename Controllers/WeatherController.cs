using Microsoft.AspNetCore.Mvc;
using AvanceWayze.DTOs;
using AvanceWayze.Helpers;

namespace AvanceWayze.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly WeatherHelper _weatherHelper;

    public WeatherController(WeatherHelper weatherHelper)
    {
        _weatherHelper = weatherHelper;
    }

    [HttpGet]
    public async Task<ActionResult<WeatherResponse>> GetWeather(
        [FromQuery] double lat, [FromQuery] double lon)
    {
        var result = await _weatherHelper.GetWeatherAsync(lat, lon);
        if (result == null)
            return StatusCode(503, new { message = "Clima no disponible." });
        return Ok(result);
    }
}

using Microsoft.AspNetCore.Mvc;

namespace DevOpsDemo.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Mumbai-Freezing", "Mumbai-Bracing", "Mumbai-Chilly", "Cool-v2", "Mild-v2", "Warm-v2", "Balmy-v2", "Hot-v2", "Sweltering-v2", "Scorching-v2"
    ];

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }
}

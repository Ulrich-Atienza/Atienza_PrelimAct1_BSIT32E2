using Microsoft.AspNetCore.Mvc;
using WebApplication_Prelim_BSIT32E2.Models;

namespace WebApplication_Prelim_BSIT32E2.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(ILogger<WeatherForecastController> logger)
    {
        _logger = logger;
    }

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
    [HttpGet("hello")]
    public IActionResult GetHello()
    {
        return Ok(new { greeting = "olla" });
    }

    [HttpPost("hello")]
    public IActionResult PostHello([FromBody] CreateStudentRequest dto)
    {
        return Ok(new CreateStudentResponse { Data = $"{dto.FirstName} {dto.LastName} - {dto.Course}" });
    }
    [HttpPut("hello")]
    public IActionResult PutHello([FromQuery] string update)
    {
        return Ok(new { message = $"Student Update -> {update}"});
    }
    [HttpDelete("hello")]
    public IActionResult DeleteHello([FromQuery] Boolean delete)
    {
        return Ok(new { message = $"Student Update -> {delete}" });
    }
}
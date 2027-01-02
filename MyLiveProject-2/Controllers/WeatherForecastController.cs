using Microsoft.AspNetCore.Mvc;

namespace MyLiveProject_2.Controllers
{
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
        // New endpoint to get a weather forecast by ID
        [HttpGet("GetWeatherForecastById/{id}")]
        public IActionResult GetWeatherForecastById(int id)
        {
            var forecast = new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(id)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            };
            return Ok(forecast);
        }

        // New endpoint to get a weather forecast by date

        [HttpGet("GetWeatherForecastByDate/{date}")]
        public IActionResult GetWeatherForecastByDate(DateOnly date)
        {
            var forecast = new WeatherForecast
            {
                Date = date,
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            };
            return Ok(forecast);
        }
        // New endpoint to get a weather forecast by temperature
        [HttpGet("GetWeatherForecastByTemperature/{temperature}")]
        public IActionResult GetWeatherForecastByTemperature(int temperature)
        {
            var forecast = new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now),
                TemperatureC = temperature,
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            };
            return Ok(forecast);
        }
    }
}

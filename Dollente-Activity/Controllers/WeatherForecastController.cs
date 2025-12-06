using Dollente_Activity.Models;
using Microsoft.AspNetCore.Mvc;
//ELECTIVE3_PA1_BSIT32E2_firstname_lastname
namespace Dollente_Activity.Controllers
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
        [HttpGet("hello")]
        public IActionResult GetHello([FromQuery] string? name, string? age)
        {
            return Ok("hello "  + name + " - " + age);
        }
        [HttpGet("hello/{name}")]
        public IActionResult GetHell2o(string name)
        {
            return Ok(new {name = name});
        }

        [HttpPost("hello")]
        public IActionResult PostHello([FromBody] CreatedStudentRequest dto)
        {
            return Ok(new { data = $"{dto.FirstName}{dto.LastName} - {dto.Course}" });
        }
        [HttpPut("hello")]
        public IActionResult PutHello([FromBody] UpdateStudentRequest dto)
        {
            return Ok(new { data = $"{dto.FirstName}{dto.LastName} - {dto.Course}" });
        }
        [HttpDelete("hello")]
        public IActionResult DeleteHello([FromQuery] string query)
        {
            return Ok(new { data = query });
        }
    }
}

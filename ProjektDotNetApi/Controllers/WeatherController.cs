using Microsoft.AspNetCore.Mvc;

namespace ProjektDotNetApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetWeather()
        {
            var weather = new[] { "Sunny", "Cloudy", "Rainy", "Windy" };
            return Ok(weather);
        }
    }
}
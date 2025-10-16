using Microsoft.AspNetCore.Mvc;

namespace ProjektDotNetApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetHello()
        {
            return Ok("Hello, World!");
        }

        [HttpPost]
        public IActionResult PostHello([FromBody] string name)
        {
            return Ok($"Hello, {name}!");
        }
    }
}
using Microsoft.AspNetCore.Mvc;

namespace ProjektDotNetApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TimeController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetTime()
        {
            var nowUtc = System.DateTimeOffset.UtcNow;
            var nowLocal = System.DateTimeOffset.Now;
            var tz = System.TimeZoneInfo.Local.StandardName;

            return Ok(new {
                utc = nowUtc.ToString("o"),
                local = nowLocal.ToString("o"),
                timezone = tz
            });
        }
    }
}

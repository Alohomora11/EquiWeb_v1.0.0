using Microsoft.AspNetCore.Mvc;
using SharedLibrary.Config;
using Microsoft.Extensions.Options;

namespace EquiBotWeb.Controllers
{
 [ApiController]
 [Route("api/[controller]")]
 public class StatusController : ControllerBase
 {
 private readonly AppSettings _settings;

 public StatusController(IOptions<AppSettings> opts)
 {
 _settings = opts.Value;
 }

 [HttpGet]
 public IActionResult Get()
 {
 var polygonKey = _settings.PolygonApiKey ?? System.Environment.GetEnvironmentVariable("POLYGON_API_KEY");
 var alpacaKey = _settings.AlpacaApiKey ?? System.Environment.GetEnvironmentVariable("ALPACA_API_KEY");
 var alpacaSecret = _settings.AlpacaApiSecret ?? System.Environment.GetEnvironmentVariable("ALPACA_API_SECRET");

 return Ok(new
 {
 polygon = new { hasKey = !string.IsNullOrEmpty(polygonKey) },
 alpaca = new { hasKey = !string.IsNullOrEmpty(alpacaKey), hasSecret = !string.IsNullOrEmpty(alpacaSecret) }
 });
 }
 }
}

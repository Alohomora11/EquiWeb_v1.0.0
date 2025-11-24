using Microsoft.AspNetCore.Mvc;

namespace EquiBotWeb.Controllers
{
 [ApiController]
 [Route("api/[controller]")]
 public class AggregatesConfigController : ControllerBase
 {
 private static string? _currentTicker;

 [HttpGet("ticker")]
 public IActionResult GetTicker()
 {
 return Ok(new { ticker = _currentTicker ?? string.Empty });
 }

 public class TickerDto
 {
 public string? ticker { get; set; }
 }

 [HttpPut("ticker")]
 public IActionResult SetTicker([FromBody] TickerDto dto)
 {
 if (dto == null || string.IsNullOrWhiteSpace(dto.ticker)) return BadRequest(new { error = "ticker required" });
 _currentTicker = dto.ticker.ToUpperInvariant();
 return Ok(new { ticker = _currentTicker });
 }
 }
}

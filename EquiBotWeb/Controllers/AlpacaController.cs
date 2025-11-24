using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using SharedLibrary.Services.Alpaca;
using SharedLibrary.Logic.DataIO.ClassLogic;
using System;
using System.Threading.Tasks;
using EquiBotWeb.Filters;
using SharedLibrary.Services.Alpaca.Models;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace EquiBotWeb.Controllers
{
 [ApiController]
 [Route("api/[controller]")]
 public class AlpacaController : ControllerBase
 {
 private readonly ILogger<AlpacaController> _logger;

 private AlpacaManager CreateManager()
 {
 var apiKey = Environment.GetEnvironmentVariable("ALPACA_API_KEY") ?? string.Empty;
 var apiSecret = Environment.GetEnvironmentVariable("ALPACA_API_SECRET") ?? string.Empty;
 var env = Environment.GetEnvironmentVariable("ALPACA_ENV") ?? "Paper";
 var environment = env.Equals("Live", StringComparison.OrdinalIgnoreCase) ? AlpacaEnvironment.Live : AlpacaEnvironment.Paper;
 return new AlpacaManager(apiKey, apiSecret, environment);
 }

 public AlpacaController(ILogger<AlpacaController> logger)
 {
 _logger = logger;
 }

 [HttpGet("account")]
 public async Task<ActionResult<AlpacaAccountDto>> Account()
 {
 using var m = CreateManager();
 try
 {
 _logger.LogInformation("Alpaca Account -> calling GetAccountAsync");
 var acc = await m.GetAccountAsync();

 _logger.LogInformation("Alpaca Account -> received: {@Acc}", acc);
 if (acc == null) return NotFound();
 return Ok(acc);
 }
 catch(Exception ex)
 {
 _logger.LogError(ex, "Alpaca Account error");
 return BadRequest(new { error = ex.Message });
 }
 }

 [HttpGet("positions")]
 public async Task<ActionResult<List<AlpacaPositionDto>>> Positions()
 {
 using var m = CreateManager();
 try
 {
 _logger.LogInformation("Alpaca Positions -> calling GetPositionsAsync");
 var res = await m.GetPositionsAsync();


 _logger.LogInformation("Alpaca Positions -> received count: {Count}", res?.Count ??0);
 if (res == null) return NotFound();
 return Ok(res);
 }
 catch(Exception ex)
 {
 _logger.LogError(ex, "Alpaca Positions error");
 return BadRequest(new { error = ex.Message });
 }
 }

 [HttpGet("active")]
 public async Task<ActionResult<List<AlpacaOrderDto>>> ActiveOrders()
 {
 using var m = CreateManager();
 try
 {
 _logger.LogInformation("Alpaca Active -> calling GetActiveOrdersAsync");
 var typed = await m.GetActiveOrdersAsync();
 _logger.LogInformation("Alpaca Active -> received count: {Count}", typed?.Count ??0);
 if (typed == null) return NotFound();
 return Ok(typed);
 }
 catch(Exception ex)
 {
 _logger.LogError(ex, "Alpaca Active error");
 return BadRequest(new { error = ex.Message });
 }
 }

 [HttpGet("history")]
 public async Task<ActionResult<List<AlpacaOrderDto>>> OrderHistory()
 {
 using var m = CreateManager();
 try
 {
 _logger.LogInformation("Alpaca History -> calling GetOrderHistoryAsync");
 var typed = await m.GetOrderHistoryAsync();
 _logger.LogInformation("Alpaca History -> received count: {Count}", typed?.Count ??0);
 if (typed == null) return NotFound();
 return Ok(typed);
 }
 catch(Exception ex)
 {
 _logger.LogError(ex, "Alpaca History error");
 return BadRequest(new { error = ex.Message });
 }
 }

 [HttpGet("order/{id}")]
 public async Task<IActionResult> GetOrder(string id)
 {
 using var m = CreateManager();
 var o = await m.GetOrderRawAsync(id);
 if (o == null) return NotFound();
 return Ok(o);
 }

 [ApiKeyAuth]
 [HttpPost("order")]
 public async Task<IActionResult> CreateOrder([FromBody] JObject payload)
 {
 using var m = CreateManager();
 try
 {
 var created = await m.CreateOrderAsync(payload);
 return Created(string.Empty, created);
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "Alpaca CreateOrder error");
 return BadRequest(new { error = ex.Message });
 }
 }

 [ApiKeyAuth]
 [HttpDelete("order/{id}")]
 public async Task<IActionResult> CancelOrder(string id)
 {
 using var m = CreateManager();
 try
 {
 var ok = await m.CancelOrderAsync(id);
 if (ok) return NoContent();
 return BadRequest(new { error = "failed to cancel" });
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "Alpaca CancelOrder error");
 return BadRequest(new { error = ex.Message });
 }
 }
 }
}

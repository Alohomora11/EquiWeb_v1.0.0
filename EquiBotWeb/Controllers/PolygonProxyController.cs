using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SharedLibrary.Config;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;

namespace EquiBotWeb.Controllers
{
 [ApiController]
 [Route("api/polygon")]
 public class PolygonProxyController : ControllerBase
 {
 private readonly HttpClient _http = new HttpClient();
 private readonly AppSettings _settings;
 private readonly ILogger<PolygonProxyController> _logger;
 private readonly IMemoryCache _cache;

 public PolygonProxyController(IOptions<AppSettings> opts, ILogger<PolygonProxyController> logger, IMemoryCache cache)
 {
 _settings = opts.Value;
 _logger = logger;
 _cache = cache;
 }

 private string GetKey()
 {
 return _settings.PolygonApiKey ?? System.Environment.GetEnvironmentVariable("POLYGON_API_KEY") ?? string.Empty;
 }

 [HttpGet("config")]
 public IActionResult Config()
 {
 var hasKey = !string.IsNullOrEmpty(GetKey());
 return Ok(new { hasKey });
 }

 [HttpGet("follow")]
 public async Task<IActionResult> Follow([FromQuery] string url)
 {
 var key = GetKey();
 if (string.IsNullOrEmpty(key)) return BadRequest(new { error = "POLYGON_API_KEY not configured" });
 if (string.IsNullOrEmpty(url)) return BadRequest(new { error = "url required" });

 // ensure apiKey present
 if (!url.Contains("apiKey="))
 {
 var sep = url.Contains("?") ? "&" : "?";
 url = url + sep + "apiKey=" + System.Net.WebUtility.UrlEncode(key);
 }

 _logger.LogInformation("Polygon follow -> {Url}", url);
 // do not cache follow responses (they are aggregates large) - but we can cache if desired
 var res = await _http.GetAsync(url);
 var txt = await res.Content.ReadAsStringAsync();
 _logger.LogInformation("Polygon follow response {Status} {Snippet}", (int)res.StatusCode, txt?.Length >0 ? txt.Substring(0, System.Math.Min(1000, txt.Length)) : string.Empty);
 return Content(txt, "application/json");
 }

 [HttpGet("aggs/ticker/{ticker}/range/{multiplier}/{timespan}/{from}/{to}")]
 public async Task<IActionResult> GetAggs(string ticker, int multiplier, string timespan, string from, string to, int limit =50000)
 {
 var key = GetKey();
 if (string.IsNullOrEmpty(key)) return BadRequest(new { error = "POLYGON_API_KEY not configured" });
 var url = $"https://api.polygon.io/v2/aggs/ticker/{ticker}/range/{multiplier}/{timespan}/{from}/{to}?limit={limit}&apiKey={key}";
 _logger.LogInformation("Polygon aggs -> {Url}", url);

 // cache by url
 if (_cache.TryGetValue(url, out string cached))
 {
 _logger.LogInformation("Cache hit for aggs {Url}", url);
 return Content(cached, "application/json");
 }

 var req = new HttpRequestMessage(System.Net.Http.HttpMethod.Get, url);
 req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
 var res = await _http.SendAsync(req);
 var txt = await res.Content.ReadAsStringAsync();
 _logger.LogInformation("Polygon aggs response {Status} {Snippet}", (int)res.StatusCode, txt?.Length >0 ? txt.Substring(0, System.Math.Min(1000, txt.Length)) : string.Empty);

 // cache successful responses for60s
 if (res.IsSuccessStatusCode)
 {
 _cache.Set(url, txt, TimeSpan.FromSeconds(60));
 }

 return Content(txt, "application/json");
 }

 // Back-compat EMA endpoint (kept) - delegate to generic handler
 [HttpGet("v1/indicators/ema/{ticker}")]
 public Task<IActionResult> GetEma(string ticker, [FromQuery] string timestamp, [FromQuery] string timespan = "day", [FromQuery] bool adjusted = true, [FromQuery] int window =90, [FromQuery] string series_type = "close", [FromQuery] string order = "desc", [FromQuery] int limit =500)
 {
 // forward to generic handler
 return GetIndicator("ema", ticker);
 }

 // Generic indicators proxy - forwards any indicator request to Polygon
 [HttpGet("v1/indicators/{indicator}/{ticker}")]
 public async Task<IActionResult> GetIndicator(string indicator, string ticker)
 {
 var key = GetKey();
 if (string.IsNullOrEmpty(key)) return BadRequest(new { error = "POLYGON_API_KEY not configured" });

 // preserve original querystring from the incoming request
 var qs = HttpContext.Request.QueryString.HasValue ? HttpContext.Request.QueryString.Value : string.Empty;

 // build target url
 string target = $"https://api.polygon.io/v1/indicators/{indicator}/{ticker}{qs}";

 if (!target.Contains("apiKey="))
 {
 var sep = target.Contains("?") ? "&" : "?";
 target = target + sep + "apiKey=" + System.Net.WebUtility.UrlEncode(key);
 }

 _logger.LogInformation("Polygon indicator -> {Target}", target);

 if (_cache.TryGetValue(target, out string cachedTxt))
 {
 _logger.LogInformation("Cache hit for indicator {Target}", target);
 return Content(cachedTxt, "application/json");
 }

 var res = await _http.GetAsync(target);
 var txt = await res.Content.ReadAsStringAsync();
 _logger.LogInformation("Polygon indicator response {Status} {Snippet}", (int)res.StatusCode, txt?.Length >0 ? txt.Substring(0, System.Math.Min(1000, txt.Length)) : string.Empty);

 if (res.IsSuccessStatusCode)
 {
 // cache indicators for shorter period (30s)
 _cache.Set(target, txt, TimeSpan.FromSeconds(30));
 }

 // Return original indicator response.
 return Content(txt, "application/json");
 }

 [HttpGet("v3/reference/tickers")]
 public async Task<IActionResult> GetTickers([FromQuery] string ticker_gte, [FromQuery] string ticker_lt, [FromQuery] string type = "CS", [FromQuery] string market = "stocks", [FromQuery] string exchange = "XNAS", [FromQuery] bool active = true, [FromQuery] int limit =1000)
 {
 var key = GetKey();
 if (string.IsNullOrEmpty(key)) return BadRequest(new { error = "POLYGON_API_KEY not configured" });
 var url = $"https://api.polygon.io/v3/reference/tickers?ticker.gte={ticker_gte}&ticker.lt={ticker_lt}&type={type}&market={market}&exchange={exchange}&active={active.ToString().ToLower()}&limit={limit}&apiKey={key}";
 _logger.LogInformation("Polygon tickers -> {Url}", url);

 if (_cache.TryGetValue(url, out string cachedTickers))
 {
 _logger.LogInformation("Cache hit for tickers {Url}", url);
 return Content(cachedTickers, "application/json");
 }

 var res = await _http.GetAsync(url);
 var txt = await res.Content.ReadAsStringAsync();
 _logger.LogInformation("Polygon tickers response {Status} {Snippet}", (int)res.StatusCode, txt?.Length >0 ? txt.Substring(0, System.Math.Min(1000, txt.Length)) : string.Empty);

 if (res.IsSuccessStatusCode)
 {
 _cache.Set(url, txt, TimeSpan.FromMinutes(5));
 }
 return Content(txt, "application/json");
 }
 }
}

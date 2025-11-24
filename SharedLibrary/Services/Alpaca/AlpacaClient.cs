using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace SharedLibrary.Services.Alpaca
{
 public enum AlpacaEnvironment
 {
 Paper,
 Live
 }

 public class AlpacaClient : IDisposable
 {
 private readonly HttpClient _http;
 private readonly string _baseUrl;
 private readonly CancellationTokenSource _cts = new CancellationTokenSource();

 public AlpacaClient(string apiKey, string apiSecret, AlpacaEnvironment env = AlpacaEnvironment.Paper)
 {
 _baseUrl = env == AlpacaEnvironment.Paper ? "https://paper-api.alpaca.markets" : "https://api.alpaca.markets";
 _http = new HttpClient
 {
 BaseAddress = new Uri(_baseUrl)
 };

 _http.DefaultRequestHeaders.Accept.Clear();
 _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
 if (!string.IsNullOrEmpty(apiKey))
 _http.DefaultRequestHeaders.Add("APCA-API-KEY-ID", apiKey);
 if (!string.IsNullOrEmpty(apiSecret))
 _http.DefaultRequestHeaders.Add("APCA-API-SECRET-KEY", apiSecret);
 }

 // Account
 public async Task<JObject?> GetAccountAsync(CancellationToken ct = default)
 {
 using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, _cts.Token);
 var res = await _http.GetAsync("/v2/account", linked.Token).ConfigureAwait(false);
 res.EnsureSuccessStatusCode();
 var text = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
 return JObject.Parse(text);
 }

 // Orders
 public async Task<JToken?> GetOrdersAsync(string? status = null, bool nested = false, CancellationToken ct = default)
 {
 using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, _cts.Token);
 var url = "/v2/orders";
 if (!string.IsNullOrEmpty(status)) url += $"?status={status}";
 var res = await _http.GetAsync(url, linked.Token).ConfigureAwait(false);
 res.EnsureSuccessStatusCode();
 var text = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
 return JToken.Parse(text);
 }

 public async Task<JObject?> GetOrderAsync(string orderId, CancellationToken ct = default)
 {
 using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, _cts.Token);
 var res = await _http.GetAsync($"/v2/orders/{orderId}", linked.Token).ConfigureAwait(false);
 res.EnsureSuccessStatusCode();
 var text = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
 return JObject.Parse(text);
 }

 public async Task<JObject?> CreateOrderAsync(object orderPayload, CancellationToken ct = default)
 {
 using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, _cts.Token);
 var content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(orderPayload));
 content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
 var res = await _http.PostAsync("/v2/orders", content, linked.Token).ConfigureAwait(false);
 res.EnsureSuccessStatusCode();
 var text = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
 return JObject.Parse(text);
 }

 public async Task<bool> CancelOrderAsync(string orderId, CancellationToken ct = default)
 {
 using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, _cts.Token);
 var res = await _http.DeleteAsync($"/v2/orders/{orderId}", linked.Token).ConfigureAwait(false);
 return res.IsSuccessStatusCode;
 }

 // Positions
 public async Task<JToken?> GetPositionsAsync(CancellationToken ct = default)
 {
 using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, _cts.Token);
 var res = await _http.GetAsync("/v2/positions", linked.Token).ConfigureAwait(false);
 res.EnsureSuccessStatusCode();
 var text = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
 return JToken.Parse(text);
 }

 public async Task<JObject?> GetPositionAsync(string symbol, CancellationToken ct = default)
 {
 using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, _cts.Token);
 var res = await _http.GetAsync($"/v2/positions/{symbol}", linked.Token).ConfigureAwait(false);
 res.EnsureSuccessStatusCode();
 var text = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
 return JObject.Parse(text);
 }

 // Monitoring helpers - simple polling with callbacks
 public async Task StartOrderMonitorAsync(Action<JToken> onUpdate, TimeSpan pollInterval, CancellationToken ct = default)
 {
 using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, _cts.Token);
 while (!linked.Token.IsCancellationRequested)
 {
 try
 {
 var orders = await GetOrdersAsync(null, false, linked.Token).ConfigureAwait(false);
 if (orders != null)
 onUpdate(orders);
 }
 catch (OperationCanceledException) { break; }
 catch { /* swallow network errors, continue */ }

 try { await Task.Delay(pollInterval, linked.Token).ConfigureAwait(false); } catch { break; }
 }
 }

 public async Task StartPositionsMonitorAsync(Action<JToken> onUpdate, TimeSpan pollInterval, CancellationToken ct = default)
 {
 using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, _cts.Token);
 while (!linked.Token.IsCancellationRequested)
 {
 try
 {
 var positions = await GetPositionsAsync(linked.Token).ConfigureAwait(false);
 if (positions != null)
 onUpdate(positions);
 }
 catch (OperationCanceledException) { break; }
 catch { /* swallow network errors, continue */ }

 try { await Task.Delay(pollInterval, linked.Token).ConfigureAwait(false); } catch { break; }
 }
 }

 public void Dispose()
 {
 try { _cts.Cancel(); } catch { }
 _http?.Dispose();
 _cts?.Dispose();
 }
 }
}

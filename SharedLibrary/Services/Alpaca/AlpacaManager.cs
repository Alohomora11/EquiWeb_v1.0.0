using Newtonsoft.Json.Linq;
using SharedLibrary.Services.Alpaca.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SharedLibrary.Services.Alpaca
{
    public class AlpacaManager : IDisposable
    {
        private readonly AlpacaClient _client;

        public string ApiKey { get; }
        public string ApiSecret { get; }
        public AlpacaEnvironment Environment { get; }

        public AlpacaManager(string apiKey, string apiSecret, AlpacaEnvironment env = AlpacaEnvironment.Paper)
        {
            ApiKey = apiKey;
            ApiSecret = apiSecret;
            Environment = env;
            _client = new AlpacaClient(apiKey, apiSecret, env);
        }

        // Raw accessors
        public virtual Task<JObject?> GetAccountRawAsync() => _client.GetAccountAsync();
        public virtual Task<JToken?> GetOrdersRawAsync(string? status = null) => _client.GetOrdersAsync(status);
        public virtual Task<JToken?> GetPositionsRawAsync() => _client.GetPositionsAsync();
        public virtual Task<JObject?> GetOrderRawAsync(string orderId) => _client.GetOrderAsync(orderId);

        // Typed helpers
        public virtual async Task<AlpacaAccountDto?> GetAccountAsync()
        {
            var j = await _client.GetAccountAsync().ConfigureAwait(false);
            if (j == null) return null;
            return new AlpacaAccountDto(
                id: j.Value<string>("id") ?? string.Empty,
                status: j.Value<string>("status") ?? string.Empty,
                cash: j.Value<decimal?>("cash") ??0,
                portfolio_value: j.Value<decimal?>("portfolio_value") ?? j.Value<decimal?>("equity") ??0,
                buying_power: j.Value<decimal?>("buying_power") ??0
            );
        }

        public virtual async Task<List<AlpacaPositionDto>?> GetPositionsAsync()
        {
            var t = await _client.GetPositionsAsync().ConfigureAwait(false);
            if (t == null) return null;
            var arr = t as JArray ?? (t is JObject o && o["positions"] is JArray a ? a : null);
            if (arr == null) return null;
            return arr.Select(p => new AlpacaPositionDto(
                symbol: p.Value<string>("symbol") ?? string.Empty,
                qty: Convert.ToDecimal(p.Value<string>("qty") ?? "0"),
                avg_entry_price: Convert.ToDecimal(p.Value<string>("avg_entry_price") ?? "0"),
                market_value: Convert.ToDecimal(p.Value<string>("market_value") ?? "0"),
                unrealized_pl: Convert.ToDecimal(p.Value<string>("unrealized_pl") ?? "0")
            )).ToList();
        }

        public virtual async Task<List<AlpacaOrderDto>?> GetActiveOrdersAsync()
        {
            var t = await _client.GetOrdersAsync("open").ConfigureAwait(false);
            if (t == null) return null;
            var arr = t as JArray ?? (t is JObject o && o["orders"] is JArray a ? a : null);
            if (arr == null) return null;
            return arr.Select(o => new AlpacaOrderDto(
                id: o.Value<string>("id") ?? string.Empty,
                symbol: o.Value<string>("symbol") ?? o.Value<string>("asset_symbol") ?? string.Empty,
                qty: Convert.ToInt32(o.Value<string>("qty") ?? "0"),
                side: o.Value<string>("side") ?? string.Empty,
                type: o.Value<string>("type") ?? string.Empty,
                status: o.Value<string>("status") ?? string.Empty,
                created_at: DateTime.TryParse(o.Value<string>("created_at"), out var dt) ? dt : DateTime.MinValue,
                filled_avg_price: o.Value<decimal?>("filled_avg_price") ?? null
            )).ToList();
        }

        public virtual async Task<List<AlpacaOrderDto>?> GetOrderHistoryAsync()
        {
            var t = await _client.GetOrdersAsync(null).ConfigureAwait(false);
            if (t == null) return null;
            var arr = t as JArray ?? (t is JObject o && o["orders"] is JArray a ? a : null);
            if (arr == null) return null;
            return arr.Select(o => new AlpacaOrderDto(
                id: o.Value<string>("id") ?? string.Empty,
                symbol: o.Value<string>("symbol") ?? o.Value<string>("asset_symbol") ?? string.Empty,
                qty: Convert.ToInt32(o.Value<string>("qty") ?? "0"),
                side: o.Value<string>("side") ?? string.Empty,
                type: o.Value<string>("type") ?? string.Empty,
                status: o.Value<string>("status") ?? string.Empty,
                created_at: DateTime.TryParse(o.Value<string>("created_at"), out var dt) ? dt : DateTime.MinValue,
                filled_avg_price: o.Value<decimal?>("filled_avg_price") ?? null
            )).ToList();
        }

        public virtual Task<JObject?> CreateOrderAsync(object payload) => _client.CreateOrderAsync(payload);
        public virtual Task<bool> CancelOrderAsync(string orderId) => _client.CancelOrderAsync(orderId);

        public void Dispose()
        {
            _client?.Dispose();
        }
    }
}

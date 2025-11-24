using System;

namespace SharedLibrary.Services.Alpaca
{
 public static class AlpacaFactory
 {
 public static AlpacaClient CreateFromConfig(string apiKey, string apiSecret, string environment = "Paper")
 {
 if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("apiKey required", nameof(apiKey));
 if (string.IsNullOrWhiteSpace(apiSecret)) throw new ArgumentException("apiSecret required", nameof(apiSecret));

 var env = environment.Equals("Live", StringComparison.OrdinalIgnoreCase) ? AlpacaEnvironment.Live : AlpacaEnvironment.Paper;
 return new AlpacaClient(apiKey, apiSecret, env);
 }
 }
}

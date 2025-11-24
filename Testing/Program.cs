using AggregatesLib.DataStructures;
using SharedLibrary.Services.Alpaca;
using SharedLibrary.Services.Alpaca.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;

public class Program
{
    public static async Task Main()
    {
        // Example: instantiate Alpaca client from config values (hardcoded here for testing)
        var apiKey = Environment.GetEnvironmentVariable("ALPACA_API_KEY") ?? "";
        var apiSecret = Environment.GetEnvironmentVariable("ALPACA_API_SECRET") ?? "";
        var envStr = Environment.GetEnvironmentVariable("ALPACA_ENV") ?? "Paper";

        if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret))
        {
            Console.WriteLine("ALPACA_API_KEY and ALPACA_API_SECRET must be set as environment variables for this demo.");
            return;
        }

        var env = envStr.Equals("Live", StringComparison.OrdinalIgnoreCase) ? AlpacaEnvironment.Live : AlpacaEnvironment.Paper;

        using var client = new AlpacaClient(apiKey, apiSecret, env);

        // Check account
        var account = await client.GetAccountAsync();
        Console.WriteLine("Account:");
        Console.WriteLine(account?.ToString());

        // List orders
        var orders = await client.GetOrdersAsync();
        Console.WriteLine("Orders:");
        Console.WriteLine(orders?.ToString());

        // List positions
        var positions = await client.GetPositionsAsync();
        Console.WriteLine("Positions:");
        Console.WriteLine(positions?.ToString());

        // Create a test order (market buy1 share) - use paper account for safety
        var newOrder = new NewOrderDto(symbol: "AAPL", qty:1, side: "buy", type: "market", time_in_force: "day");

        try
        {
            var created = await client.CreateOrderAsync(new { symbol = newOrder.symbol, qty = newOrder.qty, side = newOrder.side, type = newOrder.type, time_in_force = newOrder.time_in_force });
            Console.WriteLine("Created order:");
            Console.WriteLine(created?.ToString());

            var orderId = created?["id"]?.ToString();
            if(!string.IsNullOrEmpty(orderId))
            {
                // Cancel order example
                var canceled = await client.CancelOrderAsync(orderId);
                Console.WriteLine($"Cancel request returned: {canceled}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Order creation failed: " + ex.Message);
        }

        // Start monitors (demo short-lived)
        var monitorCts = new System.Threading.CancellationTokenSource();
        var monitorTask = client.StartOrderMonitorAsync(t => Console.WriteLine("Order monitor payload: " + t.ToString()), TimeSpan.FromSeconds(10), monitorCts.Token);

        // Run monitor for30 seconds
        await Task.Delay(TimeSpan.FromSeconds(30));
        monitorCts.Cancel();
        await Task.WhenAny(monitorTask, Task.Delay(1000));
    }
}

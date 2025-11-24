using SharedLibrary.Services.Alpaca;
using System;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SharedLibrary.Logic.DataIO.ClassLogic
{
 /// <summary>
 /// Simple file cache and manager for Alpaca account data, orders, and positions similar to Polygon APIManager logic.
 /// Stores JSON snapshots to disk under Data/Alpaca/{environment}.
 /// </summary>
 public static class AlpacaLogic
 {
 private static string BaseFolder => Path.Combine(AppContext.BaseDirectory, "Data", "Alpaca");

 private static void EnsureFolder(string env)
 {
 var folder = Path.Combine(BaseFolder, env);
 if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
 }

 public static async Task<JObject?> GetAccountSnapshotAsync(AlpacaManager manager)
 {
 var env = manager.Environment.ToString();
 EnsureFolder(env);
 var path = Path.Combine(BaseFolder, env, "account.json");
 try
 {
 var accountRaw = await manager.GetAccountRawAsync();
 if (accountRaw != null)
 {
 await File.WriteAllTextAsync(path, accountRaw.ToString());
 return accountRaw;
 }
 else if (File.Exists(path))
 {
 var text = await File.ReadAllTextAsync(path);
 return JObject.Parse(text);
 }
 return null;
 }
 catch
 {
 if (File.Exists(path))
 {
 var text = await File.ReadAllTextAsync(path);
 return JObject.Parse(text);
 }
 return null;
 }
 }

 public static async Task<JToken?> GetOrdersSnapshotAsync(AlpacaManager manager)
 {
 var env = manager.Environment.ToString();
 EnsureFolder(env);
 var path = Path.Combine(BaseFolder, env, "orders.json");
 try
 {
 var orders = await manager.GetOrdersRawAsync();
 if (orders != null)
 {
 await File.WriteAllTextAsync(path, orders.ToString());
 return orders;
 }
 else if (File.Exists(path))
 {
 var text = await File.ReadAllTextAsync(path);
 return JToken.Parse(text);
 }
 return null;
 }
 catch
 {
 if (File.Exists(path))
 {
 var text = await File.ReadAllTextAsync(path);
 return JToken.Parse(text);
 }
 return null;
 }
 }

 public static async Task<JToken?> GetPositionsSnapshotAsync(AlpacaManager manager)
 {
 var env = manager.Environment.ToString();
 EnsureFolder(env);
 var path = Path.Combine(BaseFolder, env, "positions.json");
 try
 {
 var positionsRaw = await manager.GetPositionsRawAsync();
 if (positionsRaw != null)
 {
 await File.WriteAllTextAsync(path, positionsRaw.ToString());
 return positionsRaw;
 }
 else if (File.Exists(path))
 {
 var text = await File.ReadAllTextAsync(path);
 return JToken.Parse(text);
 }
 return null;
 }
 catch
 {
 if (File.Exists(path))
 {
 var text = await File.ReadAllTextAsync(path);
 return JToken.Parse(text);
 }
 return null;
 }
 }

 public static async Task<JToken?> GetActiveOrdersSnapshotAsync(AlpacaManager manager)
 {
 var env = manager.Environment.ToString();
 EnsureFolder(env);
 var path = Path.Combine(BaseFolder, env, "active_orders.json");
 try
 {
 var orders = await manager.GetOrdersRawAsync("open");
 if (orders != null)
 {
 await File.WriteAllTextAsync(path, orders.ToString());
 return orders;
 }
 else if (File.Exists(path))
 {
 var text = await File.ReadAllTextAsync(path);
 return JToken.Parse(text);
 }
 return null;
 }
 catch
 {
 if (File.Exists(path))
 {
 var text = await File.ReadAllTextAsync(path);
 return JToken.Parse(text);
 }
 return null;
 }
 }

 public static async Task<JToken?> GetOrderHistorySnapshotAsync(AlpacaManager manager)
 {
 var env = manager.Environment.ToString();
 EnsureFolder(env);
 var path = Path.Combine(BaseFolder, env, "order_history.json");
 try
 {
 var orders = await manager.GetOrdersRawAsync(null);
 if (orders != null)
 {
 await File.WriteAllTextAsync(path, orders.ToString());
 return orders;
 }
 else if (File.Exists(path))
 {
 var text = await File.ReadAllTextAsync(path);
 return JToken.Parse(text);
 }
 return null;
 }
 catch
 {
 if (File.Exists(path))
 {
 var text = await File.ReadAllTextAsync(path);
 return JToken.Parse(text);
 }
 return null;
 }
 }
 }
}

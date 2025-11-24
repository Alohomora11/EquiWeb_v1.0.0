using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SharedLibrary.Services.Alpaca;
using SharedLibrary.Logic.DataIO.ClassLogic;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EquiBotWeb.Services
{
 public class AlpacaPollingService : BackgroundService
 {
 private readonly ILogger<AlpacaPollingService> _logger;
 private readonly AlpacaManager _manager;
 private readonly TimeSpan _interval;

 public AlpacaPollingService(ILogger<AlpacaPollingService> logger, AlpacaManager manager)
 {
 _logger = logger;
 _manager = manager;
 _interval = TimeSpan.FromSeconds(30);
 }

 protected override async Task ExecuteAsync(CancellationToken stoppingToken)
 {
 _logger.LogInformation("Alpaca polling service starting");

 while (!stoppingToken.IsCancellationRequested)
 {
 try
 {
 // snapshot operations
 await AlpacaLogic.GetAccountSnapshotAsync(_manager);
 await AlpacaLogic.GetOrdersSnapshotAsync(_manager);
 await AlpacaLogic.GetPositionsSnapshotAsync(_manager);
 await AlpacaLogic.GetActiveOrdersSnapshotAsync(_manager);
 await AlpacaLogic.GetOrderHistorySnapshotAsync(_manager);
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "Error fetching Alpaca data");
 }

 try { await Task.Delay(_interval, stoppingToken); } catch { break; }
 }

 _logger.LogInformation("Alpaca polling service stopping");
 }
 }
}

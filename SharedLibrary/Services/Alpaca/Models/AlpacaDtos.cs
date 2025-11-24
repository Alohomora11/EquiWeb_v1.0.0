using System;

namespace SharedLibrary.Services.Alpaca.Models
{
 public record AlpacaAccountDto(string id, string status, decimal cash, decimal portfolio_value, decimal buying_power);

 public record AlpacaPositionDto(string symbol, decimal qty, decimal avg_entry_price, decimal market_value, decimal unrealized_pl);

 public record AlpacaOrderDto(string id, string symbol, int qty, string side, string type, string status, DateTime created_at, decimal? filled_avg_price);
}

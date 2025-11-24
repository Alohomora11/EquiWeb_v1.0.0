namespace SharedLibrary.Services.Alpaca.Models
{
 public record NewOrderDto(string symbol, int qty, string side, string type, string time_in_force, decimal? limit = null, decimal? stop = null);
}

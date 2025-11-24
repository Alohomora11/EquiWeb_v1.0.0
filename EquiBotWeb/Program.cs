var builder = WebApplication.CreateBuilder(args);

// bind app settings
builder.Services.Configure<SharedLibrary.Config.AppSettings>(builder.Configuration);

// Add services to the container.
builder.Services.AddControllers();

// Register memory cache for caching external API responses
builder.Services.AddMemoryCache();

// Register Alpaca manager singleton from configuration
builder.Services.AddSingleton(provider =>
{
 var cfg = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<SharedLibrary.Config.AppSettings>>().Value;
 var apiKey = cfg.AlpacaApiKey ?? Environment.GetEnvironmentVariable("ALPACA_API_KEY") ?? string.Empty;
 var apiSecret = cfg.AlpacaApiSecret ?? Environment.GetEnvironmentVariable("ALPACA_API_SECRET") ?? string.Empty;
 var env = Environment.GetEnvironmentVariable("ALPACA_ENV") ?? "Paper";
 var environment = env.Equals("Live", StringComparison.OrdinalIgnoreCase) ? SharedLibrary.Services.Alpaca.AlpacaEnvironment.Live : SharedLibrary.Services.Alpaca.AlpacaEnvironment.Paper;
 return new SharedLibrary.Services.Alpaca.AlpacaManager(apiKey, apiSecret, environment);
});

// Register Alpaca polling hosted service
builder.Services.AddHostedService<EquiBotWeb.Services.AlpacaPollingService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
 name: "default",
 pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();

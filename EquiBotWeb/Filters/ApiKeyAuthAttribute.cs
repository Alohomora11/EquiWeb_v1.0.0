using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace EquiBotWeb.Filters
{
 [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
 public class ApiKeyAuthAttribute : Attribute, IAsyncActionFilter
 {
 private const string HEADER_NAME = "X-Api-Key";
 public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
 {
 var cfg = context.HttpContext.RequestServices.GetService(typeof(IConfiguration)) as IConfiguration;
 var configKey = cfg?["EQUIBOT_API_KEY"] ?? Environment.GetEnvironmentVariable("EQUIBOT_API_KEY");
 if (string.IsNullOrEmpty(configKey))
 {
 context.Result = new UnauthorizedResult();
 return;
 }

 var hasHeader = context.HttpContext.Request.Headers.TryGetValue(HEADER_NAME, out var providedKey);
 if (!hasHeader || string.IsNullOrEmpty(providedKey) || !string.Equals(providedKey, configKey, StringComparison.Ordinal))
 {
 context.Result = new UnauthorizedResult();
 return;
 }

 await next();
 }
 }
}

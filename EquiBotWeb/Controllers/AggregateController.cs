using AggregatesLib.DataStructures;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SharedLib.DataStructures;
using SharedLibrary.DataStructures;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
//using System.Web.Http;

namespace EquiBotWeb.Controllers
{
    public class AggregateController : Controller
    {
        private readonly ILogger<AggregateController> _logger;

        public AggregateController(ILogger<AggregateController> logger)
        {
            _logger = logger;
        }

        [Route("home/calc/{*url}")]
        [HttpPut]
        public async Task<IActionResult> CalcAggregates()
        {
            string body = string.Empty;
            try
            {
                using var reader = new System.IO.StreamReader(Request.Body);
                body = await reader.ReadToEndAsync();
                _logger.LogInformation("CalcAggregates incoming body length={Len}", body?.Length ??0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to read request body in CalcAggregates");
                return BadRequest(new { error = "failed to read request body" });
            }

            List<AggregatesList>? data = null;
            try
            {
                if (string.IsNullOrWhiteSpace(body)) return BadRequest(new { error = "empty body" });

                data = JsonConvert.DeserializeObject<List<AggregatesList>>(body);
                if (data == null)
                {
                    _logger.LogWarning("CalcAggregates: deserialized data is null. Returning raw body for inspection.");
                    return BadRequest(new { error = "invalid payload", bodySnippet = body?.Substring(0, Math.Min(500, body.Length)) });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CalcAggregates: JSON deserialization failed");
                return BadRequest(new { error = "json deserialization failed", message = ex.Message, bodySnippet = body?.Substring(0, Math.Min(500, body.Length)) });
            }

            // Log dataset counts and per-dataset results lengths
            try
            {
                _logger.LogInformation("CalcAggregates: datasets count={Count}", data.Count);
                for (int i =0; i < data.Count; i++)
                {
                    var d = data[i];
                    int len =0;
                    try { if (d?.results != null) len = (d.results as System.Collections.ICollection)?.Count ?? (d.results as System.Collections.Generic.ICollection<AggregatesLib.DataStructures.AggregatesData>)?.Count ??0; } catch { }
                    _logger.LogInformation("Dataset[{Idx}] ticker={Ticker} resultsCount={Len}", i, d?.ticker, len);
                }
            }
            catch (Exception ex) { _logger.LogError(ex, "Failed to log dataset diagnostics"); }

            // remove entries without results or empty results
            try
            {
                data.RemoveAll(d => d.results == null || (d.results is System.Collections.ICollection coll && coll.Count ==0) || (d.results is System.Collections.Generic.ICollection<AggregatesLib.DataStructures.AggregatesData> col && col.Count ==0));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CalcAggregates: error filtering data");
                return BadRequest(new { error = "invalid data structure", message = ex.Message });
            }

            // If nothing remains, return empty array
            if (data.Count ==0)
            {
                _logger.LogInformation("CalcAggregates: no data after filtering; returning empty result set");
                return Ok(new { results = new object[0], failures = new object[0] });
            }

            var results = new List<object>();
            var failures = new List<object>();

            // Process each dataset individually so one bad ticker doesn't fail the whole request
            for (int i =0; i < data.Count; i++)
            {
                var dataset = data[i];
                if (dataset == null) continue;
                int inputCount =0;
                try { inputCount = (dataset.results as System.Collections.ICollection)?.Count ?? (dataset.results as System.Collections.Generic.ICollection<AggregatesLib.DataStructures.AggregatesData>)?.Count ??0; } catch {}
                try
                {
                    var singleList = new List<AggregatesList> { dataset };
                    var ar = new AggregateResponse(null, singleList);
                    var aggr = ar.AggResults; // may throw
                    if (aggr != null)
                    {
                        // AggResults is a list; append its items with inputCount diagnostic
                        foreach (var item in aggr)
                        {
                            results.Add(new { ticker = item.ticker, bullish = item.bullish, crossBullish = item.crossBullish, bearish = item.bearish, crossBearish = item.crossBearish, inputCount });
                        }
                    }
                    else
                    {
                        failures.Add(new { idx = i, ticker = dataset.ticker, error = "no agg results", inputCount });
                        _logger.LogWarning("CalcAggregates: ticker {Ticker} produced no AggResults", dataset.ticker);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "CalcAggregates: aggregation failed for ticker {Ticker} at index {Idx}", dataset.ticker, i);
                    failures.Add(new { idx = i, ticker = dataset.ticker, error = ex.Message, inputCount });
                }
            }

            // Return partial success plus failures if any
            return Ok(new { results, failures });
        }

    }
}


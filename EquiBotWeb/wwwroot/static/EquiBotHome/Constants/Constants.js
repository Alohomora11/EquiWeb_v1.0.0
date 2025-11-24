/////////////////////////////////////////////////////
// Polygon proxy — client should call server endpoints; key kept server-side
/////////////////////////////////////////////////////

/////////////////////////////////////////////////////
const day =86400000;

const today = Date.now();
const twoWeeks = Date.now() -14 * day;
const ninetyDays = Date.now() -90 * day;
const thirtyDays = Date.now() -30 * day;

const now = new Date();
const year = now.getUTCFullYear();
const month = now.getUTCMonth();
const dayutc = now.getUTCDate();

const twoWeeksUTC = new Date();
twoWeeksUTC.setYear(year);
twoWeeksUTC.setMonth(month);
twoWeeksUTC.setDate(dayutc -14);
/////////////////////////////////////////////////////
window.EBVA = {}

EBVA.getAggs = function (ticker)
{
 // server proxy will forward to Polygon and inject API key
 // default:5-minute aggregates for last90 days
 return `/api/polygon/aggs/ticker/${ticker}/range/5/minute/${ninetyDays}/${today}?limit=50000`;
}

// daily aggregates helper: get daily bars for the last `days` days
EBVA.getDailyAggs = function(ticker, days) {
 const end = Date.now();
 const start = end - (Math.max(1, days ||90) * day);
 // use range/1/day endpoint via server proxy
 return `/api/polygon/aggs/ticker/${ticker}/range/1/day/${start}/${end}?limit=50000`;
}

EBVA.getNews = function (ticker)
{
 // use published_utc_gt (underscore) to match proxy parameter name
 return `/api/polygon/reference/news?ticker=${ticker}&published_utc_gt=${twoWeeks}&order=desc&limit=1000`;
}

EBVA.getEma = function(ticker) {
 return `/api/polygon/v1/indicators/ema/${ticker}?timestamp=${today}&timespan=day&adjusted=true&window=90&series_type=close&order=desc&limit=500`;
}

EBVA.getTickers = function (val1, val2)
{
 return `/api/polygon/v3/reference/tickers?ticker.gte=${val1}&ticker.lt=${val2}&type=CS&market=stocks&exchange=XNAS&active=true&limit=1000`;
}

EBVA.GetAllTickers = function()
{
 var allTickers =
 [
 EBVA.getTickers('A', 'E'),
 EBVA.getTickers('E', 'L'),
 EBVA.getTickers('L', 'R'),
 // Polygon requires a non-empty upper bound; use 'Z' to include R..Z range
 EBVA.getTickers('R', 'Z')
 ];

 return allTickers;
}
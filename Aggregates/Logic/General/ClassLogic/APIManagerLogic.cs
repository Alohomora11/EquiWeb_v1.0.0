using AggregatesLib.DataStructures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AggregatesLib.Logic.General
{
    //**********************************************************************************************************************************
    // Class    : DataIOLogic
    // Abstract : Entry point for general logic routes for APIManager class
    //**********************************************************************************************************************************
    internal class APIManagerLogic
    {
        #region Method: APIManagerLogicMain
        //==================================================================================================================================
        // Method   : APIManagerLogicMain
        // Abstract : routes caller to general logic by property name
        //==================================================================================================================================
        public static object? APIManagerLogicMain(APIManager caller, string member)
        {
            switch (member)
            {
                case nameof(APIManager.StartDate):
                    return StartDate(caller);

                case nameof(APIManager.StartDateStr):
                    return StartDateStr(caller);

                case nameof(APIManager.EndDate):
                    return EndDate(caller);

                case nameof(APIManager.EndDateStr):
                    return EndDateStr(caller);

                case nameof(APIManager.Ticker):
                    return Ticker(caller);

                case nameof(APIManager.Multiplier):
                    return Multiplier(caller);

                case nameof(APIManager.Interval):
                    return Interval(caller);

                case nameof(APIManager.Limit):
                    return Limit(caller);

                case nameof(APIManager.GetAggregatesPath):
                    return GetAggregatesPath(caller);

                default:
                    return null;
            }
        }
        #endregion

        #region Method: StartDate
        //==================================================================================================================================
        // Method   : StartDate
        // Abstract : processes the StartDate member of the class
        //==================================================================================================================================
        private static DateTime? StartDate(APIManager caller)
        {
            return Convert.ToDateTime(caller.EndDate).AddDays(-90);
        }
        #endregion

        #region Method: StartDateStr
        //==================================================================================================================================
        // Method   : StartDateStr
        // Abstract : processes the StartDateStr member of the class
        //==================================================================================================================================
        private static string? StartDateStr(APIManager caller)
        {
            return Convert.ToDateTime(caller.StartDate).ToString("yyyy-MM-dd");
        }
        #endregion

        #region Method: EndDate
        //==================================================================================================================================
        // Method   : EndDate
        // Abstract : processes the EndDate member of the class
        //==================================================================================================================================
        private static DateTime? EndDate(APIManager caller)
        {
            return DateTime.Today;
        }
        #endregion

        #region Method: EndDateStr
        //==================================================================================================================================
        // Method   : EndDateStr
        // Abstract : processes the EndDateStr member of the class
        //==================================================================================================================================
        private static string? EndDateStr(APIManager caller)
        {
            return Convert.ToDateTime(caller.EndDate).ToString("yyyy-MM-dd");
        }
        #endregion

        #region Method: Ticker
        //==================================================================================================================================
        // Method   : Ticker
        // Abstract : processes the Ticker member of the class
        //==================================================================================================================================
        private static string? Ticker(APIManager caller)
        {
            return "AAPL";
        }
        #endregion

        #region Method: Multiplier
        //==================================================================================================================================
        // Method   : Multiplier
        // Abstract : processes the Multiplier member of the class
        //==================================================================================================================================
        private static int? Multiplier(APIManager caller)
        {
            return 5;
        }
        #endregion

        #region Method: Interval
        //==================================================================================================================================
        // Method   : Interval
        // Abstract : processes the Interval member of the class
        //==================================================================================================================================
        private static string? Interval(APIManager caller)
        {
            return "minute";
        }
        #endregion

        #region Method: Limit
        //==================================================================================================================================
        // Method   : Limit
        // Abstract : processes the Limit member of the class
        //==================================================================================================================================
        private static int? Limit(APIManager caller)
        {
            return 50000;
        }
        #endregion

        #region Method: GetAggregatesPath
        //==================================================================================================================================
        // Method   : GetAggregatesPath
        // Abstract : processes the GetAggregatesPath member of the class
        //==================================================================================================================================
        private static string? GetAggregatesPath(APIManager caller)
        {
            return $"https://api.polygon.io/v2/aggs/ticker/{caller.Ticker}/range/{caller.Multiplier}/{caller.Interval}/{caller.StartDateStr}/{caller.EndDateStr}?limit={caller.Limit}&apiKey={caller.ApiKey}";
        }
        #endregion
    }
}

using AggregatesLib.DataStructures;
using SharedLib.DataStructures;
using SharedLibrary.DataStructures.SubStructures;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SharedLib.Logic.General
{
    //**********************************************************************************************************************************
    // Class    : AggregatesLogic
    // Abstract : Entry point for general logic routes for Aggregates class
    //**********************************************************************************************************************************
    internal class AggregateResponseLogic
    {
        #region Method: AggregatesLogicMain
        //==================================================================================================================================
        // Method   : AggregatesLogicMain
        // Abstract : routes caller to general logic by property name
        //==================================================================================================================================
        public static object? AggregateResponseLogicMain(AggregateResponse caller, string member)
        {
            switch (member)
            {
                case nameof(caller.AggResults):
                   return AggResults(caller);

                default:
                    return null;
            }
        }
        #endregion

        #region Method: PolygonAPIManager
        //==================================================================================================================================
        // Method   : PolygonAPIManager
        // Abstract : processes the PolygonAPIManager member of the class
        //==================================================================================================================================
        private static List<AggResultObj>? AggResults(AggregateResponse caller)
        {
            List<AggResultObj>? result = new List<AggResultObj>();
            AggResultObj aggResult;

            Aggregates aggregates;

            foreach (var dataset in caller.Input)
            {
                if (dataset != null)
                {
                    aggResult = new AggResultObj();
                    aggregates = new Aggregates(null);

                    aggregates.PolygonAPIManager.RawData = dataset;

                    aggResult.ticker = dataset.ticker;
                    aggResult.bullish = aggregates?.SMA?.Sum(x => x.Bullish?.Strength) ?? null;
                    aggResult.crossBullish = aggregates?.SMA?.Sum(x => x.SMA_CrossBullish?.Strength) ?? null;
                    aggResult.bearish = aggregates?.SMA?.Sum(x => x.Bearish?.Strength) ?? null;
                    aggResult.crossBearish = aggregates?.SMA?.Sum(x => x.SMA_CrossBearish?.Strength) ?? null;

                    result.Add(aggResult);
                }
            }
            return result;
        }
        #endregion
    }
}

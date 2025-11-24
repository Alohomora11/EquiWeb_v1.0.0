using AggregatesLib.DataStructures;

namespace AggregatesLib.Logic.General
{
    //**********************************************************************************************************************************
    // Class    : AggregatesLogic
    // Abstract : Entry point for general logic routes for Aggregates class
    //**********************************************************************************************************************************
    internal class AggregatesLogic
    {
        #region Method: AggregatesLogicMain
        //==================================================================================================================================
        // Method   : AggregatesLogicMain
        // Abstract : routes caller to general logic by property name
        //==================================================================================================================================
        public static object? AggregatesLogicMain(Aggregates caller, string member)
        {
            switch (member)
            {
                case nameof(caller.PolygonAPIManager):
                    return PolygonAPIManager(caller);

                case nameof(caller.MacroData):
                    return MacroData(caller);

                case nameof(caller.Metrics):
                    return Metrics(caller);

                case nameof(caller.SMA):
                    return SMA(caller);

                case nameof(caller.EMA):
                    return EMA(caller);

                case nameof(caller.Period):
                    return Period(caller);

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
        private static APIManager? PolygonAPIManager(Aggregates caller)
        {
            return new APIManager(caller);
        }
        #endregion

        #region Method: MacroData
        //==================================================================================================================================
        // Method   : MacroData
        // Abstract : processes the Horizon MacroData of the class
        //==================================================================================================================================
        private static AggregateMetrics? MacroData(Aggregates caller)
        {
            return new AggregateMetrics(caller, caller?.PolygonAPIManager?.MacroData?.results);
        }
        #endregion

        #region Method: Horizon
        //==================================================================================================================================
        // Method   : Horizon
        // Abstract : processes the Horizon member of the class
        //==================================================================================================================================
        private static AggregateMetrics? Metrics(Aggregates caller)
        {
            return new AggregateMetrics(caller, caller.PolygonAPIManager?.HorizonData?.results);
        }
        #endregion

        #region Method: SMA
        //==================================================================================================================================
        // Method   : SMA
        // Abstract : processes the SMA member of the class
        //==================================================================================================================================
        private static List<SMAMetrics>? SMA(Aggregates caller)
        {
            return new List<SMAMetrics>()
            {
                new SMAMetrics(caller, 10),
                new SMAMetrics(caller, 20),
                new SMAMetrics(caller, 50),
                new SMAMetrics(caller, 100),
                new SMAMetrics(caller, 200),
                new SMAMetrics(caller, 300)
            };
        }
        #endregion

        #region Method: EMA
        //==================================================================================================================================
        // Method   : EMA
        // Abstract : processes the EMA member of the class
        //==================================================================================================================================
        private static List<EMAMetrics>? EMA(Aggregates caller)
        {
            return new List<EMAMetrics>()
            {
                new EMAMetrics(caller, 10),
                new EMAMetrics(caller, 20),
                new EMAMetrics(caller, 50),
                new EMAMetrics(caller, 100),
                new EMAMetrics(caller, 200),
                new EMAMetrics(caller, 300)
            };
        }
        #endregion

        #region Method: Horizon
        //==================================================================================================================================
        // Method   : Horizon
        // Abstract : processes the Horizon member of the class
        //==================================================================================================================================
        private static int? Period(Aggregates caller)
        {
            return caller.Period = 10;
        }
        #endregion
    }
}

using AggregatesLib.DataStructures;

namespace AggregatesLib.Logic.General
{
    //**********************************************************************************************************************************
    // Class    : AggregateMetricsLogic
    // Abstract : Entry point for general logic routes for AggregateMetrics class
    //**********************************************************************************************************************************
    internal static class AggregateMetricsLogic
    {
        #region Method: AggregatesLogicMain      
        //==================================================================================================================================
        // Method   : AggregatesLogicMain
        // Abstract : routes caller to general logic by property name
        //==================================================================================================================================
        public static object? AggregateMetricsLogicMain(AggregateMetrics caller, string member)
        {
            switch (member)
            {
                case nameof(AggregateMetrics.Volume):
                    return Volume(caller);

                case nameof(AggregateMetrics.VolumeWeightedAVG):
                    return VolumeWeightedAVG(caller);

                case nameof(AggregateMetrics.OpenPrice):
                    return OpenPrice(caller);

                case nameof(AggregateMetrics.ClosingPrice):
                    return ClosingPrice(caller);

                case nameof(AggregateMetrics.HIGH):
                    return HIGH(caller);

                case nameof(AggregateMetrics.LOW):
                    return LOW(caller);

                case nameof(AggregateMetrics.Samples):
                    return Samples(caller);

                case nameof(AggregateMetrics.TimeStamp):
                    return TimeStamp(caller);

                default:
                    return null;
            }
        }
        #endregion

        #region Method: Volume
        //==================================================================================================================================
        // Method   : Volume
        // Abstract : processes the Volume member of the class
        //==================================================================================================================================
        private static List<double>? Volume(AggregateMetrics caller)
        {
            return caller.DataSet?.Select(x => x.v).ToList();
        }
        #endregion

        #region Method: VolumeWeightedAVG
        //==================================================================================================================================
        // Method   : VolumeWeightedAVG
        // Abstract : processes the VolumeWeightedAVG member of the class
        //==================================================================================================================================
        private static List<double>? VolumeWeightedAVG(AggregateMetrics caller)
        {
            return caller?.DataSet?.Select(x => x.vw).ToList();
        }
        #endregion

        #region Method: OpenPrice
        //==================================================================================================================================
        // Method   : OpenPrice
        // Abstract : processes the OpenPrice member of the class
        //==================================================================================================================================
        private static List<double>? OpenPrice(AggregateMetrics caller)
        {
            return caller?.DataSet?.Select(x => x.o).ToList();
        }
        #endregion

        #region Method: ClosingPrice
        //==================================================================================================================================
        // Method   : ClosingPrice
        // Abstract : processes the ClosingPrice member of the class
        //==================================================================================================================================
        private static List<double>? ClosingPrice(AggregateMetrics caller)
        {
            return caller?.DataSet?.Select(x => x.c).ToList();
        }
        #endregion

        #region Method: HIGH
        //==================================================================================================================================
        // Method   : HIGH
        // Abstract : processes the HIGH member of the class
        //==================================================================================================================================
        private static List<double>? HIGH(AggregateMetrics caller)
        {
            return caller?.DataSet?.Select(x => x.h).ToList();
        }
        #endregion

        #region Method: LOW
        //==================================================================================================================================
        // Method   : LOW
        // Abstract : processes the LOW member of the class
        //==================================================================================================================================
        private static List<double>? LOW(AggregateMetrics caller)
        {
            return caller?.DataSet?.Select(x => x.l).ToList();
        }
        #endregion

        #region Method: Samples
        //==================================================================================================================================
        // Method   : Samples
        // Abstract : processes the Samples member of the class
        //==================================================================================================================================
        private static List<double>? Samples(AggregateMetrics caller)
        {
            return caller?.DataSet?.Select(x => x.n).ToList();
        }
        #endregion

        #region Method: TimeStamp
        //==================================================================================================================================
        // Method   : TimeStamp
        // Abstract : processes the TimeStamp member of the class
        //==================================================================================================================================
        private static List<DateTime>? TimeStamp(AggregateMetrics caller)
        {
            List<DateTime>? timestamp = new List<DateTime>();
            List<long>?     unixTime = caller?.DataSet?.Select(x => x.t).ToList();

            unixTime?.ForEach(t =>
            {
                timestamp.Add(DateTimeOffset.FromUnixTimeMilliseconds(t).DateTime);
            });

            return timestamp;
        }
        #endregion
    }
}

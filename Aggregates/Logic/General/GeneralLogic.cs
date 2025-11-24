using AggregatesLib.DataStructures;

namespace AggregatesLib.Logic.General
{
    //**********************************************************************************************************************************
    // Class    : GeneralLogic
    // Abstract : Entry point for general logic routes
    //**********************************************************************************************************************************
    internal static class GeneralLogic
    {
        #region Method: GeneralLogicMain
        //==================================================================================================================================
        // Method   : GeneralLogicMain
        // Abstract : Entry point that routes caller to general purpose logic by class type
        //==================================================================================================================================
        public static object? GeneralLogicMain(object caller, string member, object? value1 = null, object? value2 = null)
        {
            switch (caller.GetType().Name)
            {
                case nameof(Aggregates):
                    return AggregatesLogic.AggregatesLogicMain((Aggregates)caller, member);

                case nameof(APIManager):
                    return APIManagerLogic.APIManagerLogicMain((APIManager)caller, member);

                case nameof(AggregateMetrics):
                    return AggregateMetricsLogic.AggregateMetricsLogicMain((AggregateMetrics)caller, member);

                default:
                    return null;
            }

        }
        #endregion
    }
}

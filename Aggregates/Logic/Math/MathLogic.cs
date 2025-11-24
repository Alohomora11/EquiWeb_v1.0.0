using AggregatesLib.DataStructures;
using System.Reflection;

namespace AggregatesLib.Logic.Math
{
    //**********************************************************************************************************************************
    // Class    : MathLogic
    // Abstract : Entry point for math logic routes
    //**********************************************************************************************************************************
    internal static class MathLogic
    {
        #region Method: MathLogicMain
        //==================================================================================================================================
        // Method   : MathLogicMain
        // Abstract : Entry point that routes caller to math logic by class type
        //==================================================================================================================================
        public static object? MathLogicMain(object caller, string member, object? value1 = null, object? value2 = null)
        {

            switch (caller.GetType().Name)
            {
                case nameof(AggregateMetrics):
                    return AggregatesLogic.AggregatesLogicMain((AggregateMetrics)caller, member);

                case nameof(SMAMetrics):
                    return SMAMetricsLogic.SMAMetricsLogicMain((SMAMetrics)caller, member, value1, value2);

                case nameof(EMAMetrics):
                    return EMAMetricsLogic.EMAMetricsLogicMain((EMAMetrics)caller, member, value1, value2);

                default:
                    return null;
            }
        }
        #endregion
    }
}

using AggregatesLib.DataStructures;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace AggregatesLib.Logic.DataIO
{
    //**********************************************************************************************************************************
    // Class    : AggregatesLogic
    // Abstract : Entry point for I/O logic routes for Aggregates class
    //**********************************************************************************************************************************
    internal static class AggregatesLogic
    {
        #region Method: AggregatesLogicMain
        //==================================================================================================================================
        // Method   : AggregatesLogicMain
        // Abstract : routes caller to I/O logic by property name
        //==================================================================================================================================
        public static object? AggregatesLogicMain(Aggregates caller, string member)
        {
            switch(member)
            {
                default:
                    return null;
            }
        }
        #endregion
    }
}

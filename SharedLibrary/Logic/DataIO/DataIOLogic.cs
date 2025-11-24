using SharedLib.DataStructures;

namespace SharedLib.Logic.DataIO
{
    //**********************************************************************************************************************************
    // Class    : DataIOLogic
    // Abstract : Entry point for IO/Database logic routes
    //**********************************************************************************************************************************
    internal static class DataIOLogic
    {
        #region Method: DataIOLogicMain    
        //==================================================================================================================================
        // Method   : DataIOLogicMain
        // Abstract : Entry point that routes caller to IO/Database logic by class type
        //==================================================================================================================================
        public static object? DataIOLogicMain(object caller, string member, object? value1 = null, object? value2 = null)
        {
            switch (caller.GetType().Name)
            {

                default:
                    return null;
            }
        }
        #endregion
    }
}

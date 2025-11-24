using SharedLib.DataStructures;
using System.Reflection;

namespace SharedLib.Logic.Math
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
                default:
                    return null;
            }
        }
        #endregion
    }
}

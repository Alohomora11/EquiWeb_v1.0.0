using AggregatesLib.Logic.DataIO;
using AggregatesLib.Logic.General;
using AggregatesLib.Logic.Math;
using GeneralLib.Interfaces;

namespace AggregatesLib
{
    public class AggregatesRouter : IRouter
    {
        #region Method: General
        //==================================================================================================================================
        // Method   : General
        // Abstract : Implements General member of IRouter interface
        //==================================================================================================================================
        public object? General(object caller, string member, object? value1 = null, object? value2 = null)
        {
            return GeneralLogic.GeneralLogicMain(caller, member, value1, value2);
        }
        #endregion

        #region Method: Math
        //==================================================================================================================================
        // Method   : Math
        // Abstract : Implements Math member of IRouter interface
        //==================================================================================================================================
        public object? Math(object caller, string member, object? value1 = null, object? value2 = null)
        {
            return MathLogic.MathLogicMain(caller, member, value1, value2);
        }
        #endregion

        #region Method: DataIO
        //==================================================================================================================================
        // Method   : DataIO
        // Abstract : Implements DataIO member of IRouter interface
        //==================================================================================================================================
        public object? DataIO(object caller, string member, object? value1 = null, object? value2 = null)
        {
            return DataIOLogic.DataIOLogicMain(caller, member, value1, value2);
        }
        #endregion
    }
}

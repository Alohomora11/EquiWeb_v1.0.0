using GeneralLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralLib.Routers
{    //**********************************************************************************************************************************
    // Class    : GenRouter
    // Abstract : Generic interface for top level abstract object functions
    //**********************************************************************************************************************************
    internal class RouterGen : IRouter
    {
        #region Method: DataIO
        //==================================================================================================================================
        // Method   : DataIO
        // Abstract : Implements DataIO member of IRouter interface
        //==================================================================================================================================
        public object DataIO(object caller, string member, object? value1 = null, object? value2 = null)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Method: General
        //==================================================================================================================================
        // Method   : General
        // Abstract : Implements General member of IRouter interface
        //==================================================================================================================================
        public object General(object caller, string member, object? value1 = null, object? value2 = null)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Method: Math
        //==================================================================================================================================
        // Method   : Math
        // Abstract : Implements Math member of IRouter interface
        //==================================================================================================================================
        public object Math(object caller, string member, object? value1 = null, object? value2 = null)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}

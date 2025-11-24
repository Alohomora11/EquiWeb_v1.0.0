using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralLib.Interfaces
{    //**********************************************************************************************************************************
    // Interface : IRouter
    // Abstract  : Interface for router functionality
    //**********************************************************************************************************************************
    public interface IRouter
    {
        #region Members

        #region Member: General
        object? General(object caller, string member, object? value1 = null, object? value2 = null);
        #endregion

        #region Member: Math
        object? Math(object caller, string member, object? value1 = null, object? value2 = null);
        #endregion

        #region Member: DataIO
        object? DataIO(object caller, string member, object? value1 = null, object? value2 = null);
        #endregion

        #endregion
    }
}

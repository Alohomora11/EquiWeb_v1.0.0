using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GeneralLib.DataStructures.GeneralBehavior
{
    //**********************************************************************************************************************************
    // Class    : PropertyGroups
    // Abstract : Class to maintain a list of properties
    //**********************************************************************************************************************************
    public class PropertyGroups : List<PropertyInfo>
    {
        #region Constructors
        //==================================================================================================================================
        // Method   : Constructor
        // Abstract : Constructor for the class
        //==================================================================================================================================
        public PropertyGroups() 
        { 
        
        }

        //==================================================================================================================================
        // Method   : Constructor
        // Abstract : Constructor for the class that accepts List<PropertyInfo> as an argument
        //==================================================================================================================================
        public PropertyGroups(List<PropertyInfo> props)
        {
            this.AddRange(props.ToArray());
        }

        #endregion
    }
}

using GeneralLib.DataStructures.GeneralBehavior;
using GeneralLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GeneralLib.DataStructures.Abstract
{
    public abstract class GenEquiBotList<T, I> : List<T> where I : IRouter where T : GenEquiBot<I>
    {
        #region Fields

        private object? _parent;
        private I? _router;
        private List<PropertyGroups>? _propertyGroups;

        #endregion

        #region Events

        private EventHandler? _resetEvent;

        #endregion

        #region Properties

        public object? Parent
        {
            get
            {
                return _parent;
            }
            protected set
            {
                _parent = value;
            }
        }

        protected I? Router
        {
            get
            {
                return this._router;
            }
            private set
            {
                this._router = value;
            }
        }

        protected List<PropertyGroups>? PropertyGroups
        {
            get
            {
                return _propertyGroups;
            }
            private set
            {
                _propertyGroups = value;
            }
        }

        public EventHandler? ResetEvent
        {
            get
            {
                return _resetEvent;
            }
            set
            {
                _resetEvent = value;
            }
        }

        #endregion

        #region Constructor
        //==================================================================================================================================
        // Method   : Constructor
        // Abstract : Constructor for the class
        //==================================================================================================================================
        public GenEquiBotList(object? parent)
        {
            this.Parent = parent;
            this.Router = (I?)Activator.CreateInstance(typeof(I), new object[] { });
            this.PropertyGroups = new List<PropertyGroups>();
        }
        #endregion

        #region Methods

        #region Shadowed
        public new void Add(T e)
        {
            if(e.GetType().IsSubclassOf(typeof(GenEquiBot<I>)))
            {
                try
                {
                    e.GetType().BaseType?.GetProperty(nameof(GenEquiBot<I>.Parent))?.SetValue(e, this);
                }
                catch(AmbiguousMatchException ex)
                {
                    e.GetType().BaseType?.BaseType?.GetProperty(nameof(GenEquiBot<I>.Parent))?.SetValue(e, this);
                }
            }

            base.Add(e);
        }
        #endregion

        #region Method: AddPropertyGrouping
        //==================================================================================================================================
        // Method   : AddPropertyGrouping
        // Abstract : Adds a new group of properties to PropertyGroup
        //==================================================================================================================================
        protected void AddPropertyGrouping(List<PropertyInfo> properties)
        {
            PropertyGroups props = new PropertyGroups(properties);

            props.RemoveAll(x => x == null);

            this.PropertyGroups?.Add(props);
        }
        #endregion

        #endregion
    }
}

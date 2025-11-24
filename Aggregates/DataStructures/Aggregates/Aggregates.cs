using GeneralLib.DataStructures.Abstract;

namespace AggregatesLib.DataStructures
{
    //**********************************************************************************************************************************
    // Class    : Aggregates
    // Abstract : Top level aggregate class
    //**********************************************************************************************************************************
    public sealed class Aggregates : GenEquiBot<AggregatesRouter>
    {
        #region Fields

        private APIManager?         _polygonAPIManager;
        private AggregateMetrics?   _macroData;
        private AggregateMetrics?   _metrics;
        private List<SMAMetrics>?   _sma;
        private List<EMAMetrics>?   _ema;
        private double?             _horizon;
        private int?                _period;

        #endregion

        #region Properties

        public APIManager? PolygonAPIManager
        {
            get 
            { 
                return _polygonAPIManager == null ? _polygonAPIManager = (APIManager?)Router?.General(this, nameof(PolygonAPIManager)) : _polygonAPIManager; 
            }
        }
        internal AggregateMetrics? MacroData
        {
            get 
            { 
                return _macroData == null ? _macroData = (AggregateMetrics?)Router?.General(this, nameof(MacroData)) : _macroData;
            }
        }
        public AggregateMetrics? Metrics
        {
            get 
            { 
                return _metrics == null ? _metrics = (AggregateMetrics?)Router?.General(this, nameof(Metrics)) : _metrics;
            }
        }
        public List<SMAMetrics>? SMA
        {
            get
            {
                return _sma == null ? _sma = (List<SMAMetrics>?)Router?.General(this, nameof(SMA)) : _sma;
            }
        }
        public List<EMAMetrics>? EMA
        {
            get
            {
                return _ema == null ? _ema = (List<EMAMetrics>?)Router?.General(this, nameof(EMA)) : _ema;
            }
        }
        public double? Horizon
        {
            get
            {
                return  _horizon;
            }
            set
            {
                _horizon = value;
            }
        }
        public int? Period
        {
            get
            {
                return _period == null ? _period = (int?)Router?.General(this, nameof(Period)) : _period;
            }
            set
            {
                _period = value;

                _sma = null;
                _ema = null;
            }
        }

        #endregion

        #region Constructor
        public Aggregates(object? parent) : base(parent)
        {
            ResetEvent += new EventHandler(ResetAggregateValues);
        }
        #endregion

        #region Methods
        #endregion

        #region EventHandlers

        #region Method: ResetAggregateValues
        //==================================================================================================================================
        // Method   : ResetAggregateValues
        // Abstract : Event to reset field values
        //==================================================================================================================================
        private void ResetAggregateValues(object? sender, EventArgs e)
        {
            _macroData  = null;
            _metrics    = null;
            _sma        = null;
            _ema        = null;
        }
        #endregion

        #endregion
    }
}

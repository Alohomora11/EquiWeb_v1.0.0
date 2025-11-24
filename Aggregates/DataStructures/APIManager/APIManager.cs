using GeneralLib.DataStructures.Abstract;

namespace AggregatesLib.DataStructures
{
    //**********************************************************************************************************************************
    // Class    : APIManager
    // Abstract : Handles functionality API functions
    //**********************************************************************************************************************************
    public sealed class APIManager : GenEquiBot<AggregatesRouter>
    {
        #region Fields      

        private DateTime?       _startDate;
        private string?         _startDateStr;
        private DateTime?       _endDate;
        private string?         _endDateStr;
        private string?         _ticker;
        private int?            _multiplier;
        private string?         _interval;
        private int?            _limit;
        private string?         _getAggregatesPath;
        private AggregatesList? _rawData;
        private AggregatesList? _macroData;
        private AggregatesList? _horizonData;

        #endregion

        #region Properties

        public new Aggregates?  Parent
        {
            get
            {
                return (Aggregates?)base.Parent;
            }
            set
            {
                base.Parent = value;
            }
        }
        public string           ApiKey
        {
            get
            {
                var key = System.Environment.GetEnvironmentVariable("POLYGON_API_KEY");
                if (!string.IsNullOrEmpty(key)) return key;

                // fallback to old hardcoded value
                return "K_wdiRgsgohPvFN1eCT0luYDPyLhmhFc";
            }
        }
        public DateTime?        StartDate
        {
            get
            {
                return _startDate == null ? (DateTime?)Router?.General(this, nameof(StartDate)) : _startDate;
            }
            set
            {
                _startDate = value;

                ResetEvent?.Invoke(this, new EventArgs());
                Parent?.ResetEvent?.Invoke(this, new EventArgs());
            }
        }
        public string?          StartDateStr
        {
            get
            {
                return _startDateStr == null ? _startDateStr = (string?)Router?.General(this, nameof(StartDateStr)) : _startDateStr;
            }
        }
        public DateTime?        EndDate
        {
            get
            {
                return _endDate == null ? (DateTime?)Router?.General(this, nameof(EndDate)) : _endDate;
            }
            set
            {
                _endDate = value;

                ResetEvent?.Invoke(this, new EventArgs());
                Parent?.ResetEvent?.Invoke(this, new EventArgs());
            }
        }
        public string?          EndDateStr
        {
            get
            {
                return _endDateStr == null ? _endDateStr = (string?)Router?.General(this, nameof(EndDateStr)) : _endDateStr;
            }
        }
        public string?          Ticker
        {
            get
            {
                return _ticker == null ? (string?)Router?.General(this, nameof(Ticker)) : _ticker;
            }
            set
            {
                _ticker = value;

                ResetEvent?.Invoke(this, new EventArgs());
                Parent?.ResetEvent?.Invoke(this, new EventArgs());
            }
        }
        public int?             Multiplier
        {
            get
            {
                return _multiplier == null ? (int?)Router?.General(this, nameof(Multiplier)) : _multiplier;
            }
            set
            {
                _multiplier = value;

                ResetEvent?.Invoke(this, new EventArgs());
                Parent?.ResetEvent?.Invoke(this, new EventArgs());
            }
        }
        public string?          Interval
        {
            get
            {
                return _interval == null ? (string?)Router?.General(this, nameof(Interval)) : _interval;
            }
            set
            {
                _interval = value;

                ResetEvent?.Invoke(this, new EventArgs());
                Parent?.ResetEvent?.Invoke(this, new EventArgs());
            }
        }
        public int?             Limit
        {
            get
            {
                return _limit == null ? (int?)Router?.General(this, nameof(Limit)) : _limit;
            }
            set
            {
                _limit = value;

                ResetEvent?.Invoke(this, new EventArgs());
                Parent?.ResetEvent?.Invoke(this, new EventArgs());
            }
        }
        public string?          GetAggregatesPath
        {
            get
            {
                return _getAggregatesPath == null ? (string?)Router?.General(this, nameof(GetAggregatesPath)) : _getAggregatesPath;
            }
        }
        public AggregatesList?  RawData
        {
            get
            {
                return _rawData == null ? _rawData = (AggregatesList?)Router?.DataIO(this, nameof(RawData)) : _rawData;
            }
            set
            { 
                _rawData = value;
            }
        }
        public AggregatesList?  MacroData
        {
            get
            {
                return _macroData == null ? _macroData = (AggregatesList?)Router?.DataIO(this, nameof(MacroData)) : _macroData;
            }
        }
        public AggregatesList?  HorizonData
        {
            get
            {
                return _horizonData == null ? _horizonData = (AggregatesList?)Router?.DataIO(this, nameof(HorizonData)) : _horizonData;
            }
        }

        #endregion

        #region Constructor
        public APIManager(object? parent) : base(parent)
        {
            ResetEvent += new EventHandler(ResetAPIManagerValues);
        }
        #endregion

        #region EventHandlers

        #region Method: ResetAPIManagerValues
        //==================================================================================================================================
        // Method   : ResetAPIManagerValues
        // Abstract : Event to reset field values
        //==================================================================================================================================
        private void ResetAPIManagerValues(object? sender, EventArgs e)
        {
            _getAggregatesPath  = null;
            _rawData            = null;
            _macroData          = null;
            _horizonData        = null;
        }
        #endregion

        #endregion
    }
}

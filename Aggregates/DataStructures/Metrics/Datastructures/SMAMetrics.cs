using GeneralLib.DataStructures.Abstract;
using System.Reflection;

namespace AggregatesLib.DataStructures
{
    //**********************************************************************************************************************************
    // Class    : SMAMetrics
    // Abstract : Handles functionality for SMA metric data
    //**********************************************************************************************************************************
    public sealed class SMAMetrics : GenEquiBot<AggregatesRouter>
    {
        #region Constants
        private static SortedList<int, float> _SMAData = new SortedList<int, float>()
        {
            { 10,  1.5f     },
            { 20,  2.25f    },
            { 50,  3.75f    },
            { 100, 5        },
            { 200, 8        },
            { 300, 10       }
        };
        #endregion

        #region Fields
        private int         _period;
        private bool?       _shortUpTrend;
        private bool?       _shortDownTrend;
        private bool?       _mediumUpTrend;
        private bool?       _mediumDownTrend;
        private bool?       _goldenCross;
        private bool?       _deathCross;
        private bool?       _posLongSentiment;
        private bool?       _negLongSentiment;
        private double?     _sma;
        private double?     _ROC_Modifier;
        private double?     _volumeModifier;
        private double?     _momentumModifier;
        private double?     _SMA_ROC_Modifier;
        private double?     _freqModifier;
        private double?     _crossoverFreqModifier;
        private double?     _multiFreqModifier;
        private Crossover?  _bullish;
        private Crossover?  _bearish;
        private Crossover?  _SMA_CrossBullish;
        private Crossover?  _SMA_CrossBearish;
        #endregion

        #region Properties
        public new Aggregates? Parent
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
        public SortedList<int, float>   SMAData
        {
            get
            {
                return _SMAData;
            }
        }
        public int Period
        {
            get
            {
                return _period;
            }
            private set
            {
                _period = value;
            }
        }
        public bool? ShortUpTrend
        {
            get
            {
                return _shortUpTrend == null ? _shortUpTrend = (bool?)Router?.Math(this, nameof(ShortUpTrend)) : _shortUpTrend;
            }
            private set
            {
                _shortUpTrend = value;
            }
        }
        public bool? ShortDownTrend
        {
            get
            {
                return _shortDownTrend == null ? _shortDownTrend = (bool?)Router?.Math(this, nameof(ShortDownTrend)) : _shortDownTrend;
            }
        }
        public bool? MediumUpTrend
        {
            get
            {
                return _mediumUpTrend == null ? _mediumUpTrend = (bool?)Router?.Math(this, nameof(MediumUpTrend)) : _mediumUpTrend;
            }
        }
        public bool? MediumDownTrend
        {
            get
            {
                return _mediumDownTrend == null ? _mediumDownTrend = (bool?)Router?.Math(this, nameof(MediumDownTrend)) : _mediumDownTrend;
            }
        }
        public bool? GoldenCross
        {
            get
            {
                return _goldenCross == null ? _goldenCross = (bool?)Router?.Math(this, nameof(GoldenCross)) : _goldenCross;
            }
        }
        public bool? DeathCross
        {
            get
            {
                return _deathCross == null ? _deathCross = (bool?)Router?.Math(this, nameof(DeathCross)) : _deathCross;
            }
        }
        public bool? PosLongSentiment
        {
            get
            {
                return _posLongSentiment == null ? _posLongSentiment = (bool?)Router?.Math(this, nameof(PosLongSentiment)) : _posLongSentiment;
            }
        }
        public bool? NegLongSentiment
        {
            get
            {
                return _negLongSentiment == null ? _negLongSentiment = (bool?)Router?.Math(this, nameof(NegLongSentiment)) : _negLongSentiment;
            }
        }
        public double? SMA
        {
            get
            {
                return _sma == null ? _sma = (double?)Router?.Math(this, nameof(SMA)) : _sma;
            }
        }
        public double? ROC_Modifier
        {
            get
            {
                return _ROC_Modifier == null ? _ROC_Modifier = (double?)Router?.Math(this, nameof(ROC_Modifier)) : _ROC_Modifier;
            }
        }
        public double? VolumeModifier
        {
            get
            {
                return _volumeModifier == null ? _volumeModifier = (double?)Router?.Math(this, nameof(VolumeModifier)) : _volumeModifier;
            }
        }
        public double? MomentumModifier
        {
            get
            {
                return _momentumModifier == null ? _momentumModifier = (double?)Router?.Math(this, nameof(MomentumModifier)) : _momentumModifier;
            }
        }
        public double? SMA_ROC_Modifier
        {
            get
            {
                return _SMA_ROC_Modifier == null ? _SMA_ROC_Modifier = (double?)Router?.Math(this, nameof(SMA_ROC_Modifier)) : _SMA_ROC_Modifier;
            }
        }
        public double? FreqModifier
        {
            get
            {
                return _freqModifier == null ? _freqModifier = (double?)Router?.Math(this, nameof(FreqModifier)) : _freqModifier;
            }
        }
        public double? CrossoverFreqModifier
        {
            get
            {
                return _crossoverFreqModifier == null ? _crossoverFreqModifier = (double?)Router?.Math(this, nameof(CrossoverFreqModifier)) : _crossoverFreqModifier;
            }
        }
        public double? MultiFreqModifier
        {
            get
            {
                return _multiFreqModifier == null ? _multiFreqModifier = (double?)Router?.Math(this, nameof(MultiFreqModifier)) : _multiFreqModifier;
            }
        }
        public Crossover? Bullish
        {
            get
            {
                return _bullish == null ? _bullish = (Crossover?)Router?.Math(this, nameof(Bullish)) : _bullish;
            }
        }
        public Crossover? Bearish
        {
            get
            {
                return _bearish == null ? _bearish = (Crossover?)Router?.Math(this, nameof(Bearish)) : _bearish;
            }
        }
        public Crossover? SMA_CrossBullish
        {
            get
            {
                return _SMA_CrossBullish == null ? _SMA_CrossBullish = (Crossover?)Router?.Math(this, nameof(SMA_CrossBullish)) : _SMA_CrossBullish;
            }
        }
        public Crossover? SMA_CrossBearish
        {
            get
            {
                return _SMA_CrossBearish == null ? _SMA_CrossBearish = (Crossover?)Router?.Math(this, nameof(SMA_CrossBearish)) : _SMA_CrossBearish;
            }
        }
        #endregion

        #region Constructor
        //==================================================================================================================================
        // Method   : Constructor
        // Abstract : Constructor for the class
        //==================================================================================================================================
        public SMAMetrics(object? parent, int period) : base(parent)
        {
            Period = period;
        }

        #endregion

        #region Methods
        #endregion
    }
}

using GeneralLib.DataStructures.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AggregatesLib.DataStructures
{
    //**********************************************************************************************************************************
    // Class    : EMAMetrics
    // Abstract : Handles functionality for SMA metric data
    //**********************************************************************************************************************************
    public sealed class EMAMetrics : GenEquiBot<AggregatesRouter>
    {
        #region Constants
        private static SortedList<int, float> _EMAData = new SortedList<int, float>()
        {
            { 10,  2.7f     },
            { 20,  3.3f     },
            { 50,  3.45f    },
            { 100, 4.5f     },
            { 200, 5.25f    },
            { 300, 8        }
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
        private double?     _ema;
        private double?     _momentumModifier;
        private double?     _EMA_ROC_Modifier;
        private double?     _freqModifier;
        private double?     _multiFreqModifier;
        private Crossover?  _bullish;
        private Crossover?  _bearish;
        private Crossover?  _EMA_CrossBullish;
        private Crossover?  _EMA_CrossBearish;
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
        public SortedList<int, float> EMAData
        {
            get
            {
                return _EMAData;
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
        public double? EMA
        {
            get
            {
                return _ema == null ? _ema = (double?)Router?.Math(this, nameof(EMA)) : _ema;
            }
        }
        public double? MomentumModifier
        {
            get
            {
                return _momentumModifier == null ? _momentumModifier = (double?)Router?.Math(this, nameof(MomentumModifier)) : _momentumModifier;
            }
        }
        public double? EMA_ROC_Modifier
        {
            get
            {
                return _EMA_ROC_Modifier == null ? _EMA_ROC_Modifier = (double?)Router?.Math(this, nameof(EMA_ROC_Modifier)) : _EMA_ROC_Modifier;
            }
        }
        public double? FreqModifier
        {
            get
            {
                return _freqModifier == null ? _freqModifier = (double?)Router?.Math(this, nameof(FreqModifier)) : _freqModifier;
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
        public Crossover? EMA_CrossBullish
        {
            get
            {
                return _EMA_CrossBullish == null ? _EMA_CrossBullish = (Crossover?)Router?.Math(this, nameof(EMA_CrossBullish)) : _EMA_CrossBullish;
            }
        }
        public Crossover? EMA_CrossBearish
        {
            get
            {
                return _EMA_CrossBearish == null ? _EMA_CrossBearish = (Crossover?)Router?.Math(this, nameof(EMA_CrossBearish)) : _EMA_CrossBearish;
            }
        }
        #endregion

        #region Constructor
        //==================================================================================================================================
        // Method   : Constructor
        // Abstract : Constructor for the class
        //==================================================================================================================================
        public EMAMetrics(object? parent, int period) : base(parent)
        {
            Period = period;
        }
        #endregion

        #region Methods
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using GeneralLib.DataStructures.Abstract;

namespace AggregatesLib.DataStructures
{
    //**********************************************************************************************************************************
    // Class    : AggregateMetrics
    // Abstract : Handles functionality for aggregate data
    //**********************************************************************************************************************************
    public sealed class AggregateMetrics : GenEquiBot<AggregatesRouter>
    {
        #region Fields
        private List<AggregatesData>?   _dataSet;
        private List<double>?           _volume;
        private List<double>?           _volumeWeightedAVG;
        private List<double>?           _openPrice;
        private List<double>?           _closingPrice;
        private List<double>?           _HIGH;
        private List<double>?           _LOW;
        private List<double>?           _samples;
        private List<DateTime>?         _timeStamp;
        private int?                    _period;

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
        public List<AggregatesData>? DataSet
        {
            get
            {
                return _dataSet;
            }
            private set
            {
                _dataSet = value;
            }
        }
        public List<double>? Volume
        {
            get
            {
                return _volume == null ? _volume = (List<double>?)Router?.General(this, nameof(Volume)) : _volume;
            }
        }
        public List<double>? VolumeWeightedAVG
        {
            get
            {
                return _volumeWeightedAVG == null ? _volumeWeightedAVG = (List<double>?)Router?.General(this, nameof(VolumeWeightedAVG)) : _volumeWeightedAVG;
            }
        }
        public List<double>? OpenPrice
        {
            get
            {
                return _openPrice == null ? _openPrice = (List<double>?)Router?.General(this, nameof(OpenPrice)) : _openPrice;
            }
        }
        public List<double>? ClosingPrice
        {
            get
            {
                return _closingPrice == null ? _closingPrice = (List<double>?)Router?.General(this, nameof(ClosingPrice)) : _closingPrice;
            }
        }
        public List<double>? HIGH
        {
            get
            {
                return _HIGH == null ? _HIGH = (List<double>?)Router?.General(this, nameof(HIGH)) : _HIGH;
            }
        }
        public List<double>? LOW
        {
            get
            {
                return _LOW == null ? _LOW = (List<double>?)Router?.General(this, nameof(LOW)) : _LOW;
            }
        }
        public List<double>? Samples
        {
            get
            {
                return _samples == null ? _samples = (List<double>?)Router?.General(this, nameof(Samples)) : _samples;
            }
        }
        public List<DateTime>? TimeStamp
        {
            get
            {
                return _timeStamp == null ? _timeStamp = (List<DateTime>?)Router?.General(this, nameof(TimeStamp)) : _timeStamp;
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
            }
        }

        #endregion

        #region Constructor
        public AggregateMetrics(object? parent, List<AggregatesData>? dataSet) : base(parent)
        {
            DataSet = dataSet;
        }
        #endregion

        #region Methods
        #endregion
    }
}

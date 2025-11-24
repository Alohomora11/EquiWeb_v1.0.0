using AggregatesLib.DataStructures;
using AggregatesLib.Math;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace AggregatesLib.Logic.Math
{
    //**********************************************************************************************************************************
    // Class    : EMAMetricsLogic
    // Abstract : Entry point for math logic routes for EMAMetrics class
    //**********************************************************************************************************************************
    internal static class EMAMetricsLogic
    {
        #region Method: EMAMetricsLogicMain
        //==================================================================================================================================
        // Method   : EMAMetricsLogicMain
        // Abstract : routes caller to math logic by property name
        //==================================================================================================================================
        public static object? EMAMetricsLogicMain(EMAMetrics caller, string member, object? value1 = null, object? value2 = null)
        {
            switch (member)
            {
                case nameof(caller.ShortUpTrend):
                    return ShortUpTrend(caller);

                case nameof(caller.ShortDownTrend):
                    return ShortDownTrend(caller);

                case nameof(caller.MediumUpTrend):
                    return MediumUpTrend(caller);

                case nameof(caller.MediumDownTrend):
                    return MediumDownTrend(caller);

                case nameof(caller.GoldenCross):
                    return GoldenCross(caller);

                case nameof(caller.DeathCross):
                    return DeathCross(caller);

                case nameof(caller.PosLongSentiment):
                    return PosLongSentiment(caller);

                case nameof(caller.NegLongSentiment):
                    return NegLongSentiment(caller);

                case nameof(caller.EMA):
                    return EMA(caller);

                case nameof(caller.MomentumModifier):
                    return MomentumModifier(caller);

                case nameof(caller.EMA_ROC_Modifier):
                    return EMA_ROC_Modifier(caller);

                case nameof(caller.FreqModifier):
                    return FreqModifier(caller);

                case nameof(caller.MultiFreqModifier):
                    return MultiFreqModifier(caller);

                case nameof(caller.Bullish):
                    return Bullish(caller);

                case nameof(caller.Bearish):
                    return Bearish(caller);

                case nameof(caller.EMA_CrossBullish):
                    return EMA_CrossBullish(caller);

                case nameof(caller.EMA_CrossBearish):
                    return EMA_CrossBearish(caller);

                default:
                    return null;
            }
        }
        #endregion

        #region Method: ShortUpTrend
        //==================================================================================================================================
        // Method   : ShortUpTrend
        // Abstract : processes the ShortUpTrend member of the class
        //==================================================================================================================================
        private static bool? ShortUpTrend(EMAMetrics caller)
        {
            List<double>? dataset = null;
            int? numOfPeriodsLong = caller.Parent?.Metrics?.ClosingPrice?.Count() / 20;

            if (numOfPeriodsLong != null)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(20 * (int)numOfPeriodsLong).ToList();
            }

            if (dataset != null)
            {
                return GenMath.EMA(10, dataset) - GenMath.EMA(20, dataset) > 0;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: ShortDownTrend
        //==================================================================================================================================
        // Method   : ShortDownTrend
        // Abstract : processes the ShortDownTrend member of the class
        //==================================================================================================================================
        private static bool? ShortDownTrend(EMAMetrics caller)
        {
            List<double>? dataset = null;
            int? numOfPeriodsLong = caller.Parent?.Metrics?.ClosingPrice?.Count() / 20;

            if (numOfPeriodsLong != null)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(20 * (int)numOfPeriodsLong).ToList();
            }

            if (dataset != null)
            {
                return GenMath.EMA(10, dataset) - GenMath.EMA(20, dataset) < 0;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: MediumUpTrend
        //==================================================================================================================================
        // Method   : MediumUpTrend
        // Abstract : processes the MediumUpTrend member of the class
        //==================================================================================================================================
        private static bool? MediumUpTrend(EMAMetrics caller)
        {
            List<double>? dataset = null;
            int? numOfPeriodsLong = caller.Parent?.Metrics?.ClosingPrice?.Count() / 50;

            if (numOfPeriodsLong != null)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(50 * (int)numOfPeriodsLong).ToList();
            }

            if (dataset != null)
            {
                return GenMath.EMA(20, dataset) - GenMath.EMA(50, dataset) > 0;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: MediumDownTrend
        //==================================================================================================================================
        // Method   : MediumDownTrend
        // Abstract : processes the MediumDownTrend member of the class
        //==================================================================================================================================
        private static bool? MediumDownTrend(EMAMetrics caller)
        {
            List<double>? dataset = null;
            int? numOfPeriodsLong = caller.Parent?.Metrics?.ClosingPrice?.Count() / 50;

            if (numOfPeriodsLong != null)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(50 * (int)numOfPeriodsLong).ToList();
            }

            if (dataset != null)
            {
                return GenMath.EMA(20, dataset) - GenMath.EMA(50, dataset) < 0;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: GoldenCross
        //==================================================================================================================================
        // Method   : GoldenCross
        // Abstract : processes the GoldenCross member of the class
        //==================================================================================================================================
        private static bool? GoldenCross(EMAMetrics caller)
        {
            List<double>? dataset = null;
            int? numOfPeriodsLong = caller.Parent?.Metrics?.ClosingPrice?.Count() / 200;

            if (numOfPeriodsLong != null)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(200 * (int)numOfPeriodsLong).ToList();
            }

            if (dataset != null)
            {
                return GenMath.EMA(50, dataset) - GenMath.EMA(200, dataset) > 0;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: DeathCross
        //==================================================================================================================================
        // Method   : DeathCross
        // Abstract : processes the DeathCross member of the class
        //==================================================================================================================================
        private static bool? DeathCross(EMAMetrics caller)
        {
            List<double>? dataset = null;
            int? numOfPeriodsLong = caller.Parent?.Metrics?.ClosingPrice?.Count() / 200;

            if (numOfPeriodsLong != null)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(200 * (int)numOfPeriodsLong).ToList();
            }

            if (dataset != null)
            {
                return GenMath.EMA(50, dataset) - GenMath.EMA(200, dataset) < 0;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: PosLongSentiment
        //==================================================================================================================================
        // Method   : PosLongSentiment
        // Abstract : processes the PosLongSentiment member of the class
        //==================================================================================================================================
        private static bool? PosLongSentiment(EMAMetrics caller)
        {
            List<double>? dataset = null;
            int? numOfPeriodsLong = caller.Parent?.Metrics?.ClosingPrice?.Count() / 300;

            if (numOfPeriodsLong != null)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(300 * (int)numOfPeriodsLong).ToList();
            }

            if (dataset != null)
            {
                return GenMath.EMA(200, dataset) - GenMath.EMA(300, dataset) > 0;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: NegLongSentiment
        //==================================================================================================================================
        // Method   : NegLongSentiment
        // Abstract : processes the NegLongSentiment member of the class
        //==================================================================================================================================
        private static bool? NegLongSentiment(EMAMetrics caller)
        {
            List<double>? dataset = null;
            int? numOfPeriodsLong = caller.Parent?.Metrics?.ClosingPrice?.Count() / 300;

            if (numOfPeriodsLong != null)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(300 * (int)numOfPeriodsLong).ToList();
            }

            if (dataset != null)
            {
                return GenMath.EMA(200, dataset) - GenMath.EMA(300, dataset) < 0;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: EMA
        //==================================================================================================================================
        // Method   : EMA
        // Abstract : processes the EMA member of the class
        //==================================================================================================================================
        private static double? EMA(EMAMetrics caller)
        {
            List<double>? dataset = null;
            int? numOfPeriods = caller.Parent?.Metrics?.ClosingPrice?.Count() / caller.Period;

            if (numOfPeriods != null)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(caller.Period * (int)numOfPeriods).ToList();
            }

            if (dataset != null)
            {
                return GenMath.EMA(caller.Period, dataset);
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: MomentumModifier
        //==================================================================================================================================
        // Method   : MomentumModifier
        // Abstract : processes the MomentumModifier member of the class
        //==================================================================================================================================
        private static double? MomentumModifier(EMAMetrics caller)
        {
            double? momentumModifier;
            SMAMetrics? sma = caller.Parent?.SMA.Where(sma => sma.Period == caller.Period).First();

            momentumModifier = (caller.EMA - sma?.SMA) / (double)caller.Period;

            return momentumModifier;
        }
        #endregion

        #region Method: EMA_ROC_Modifier
        //==================================================================================================================================
        // Method   : EMA_ROC_Modifier
        // Abstract : processes the SMA_ROC_Modifier member of the class
        //==================================================================================================================================
        private static double? EMA_ROC_Modifier(EMAMetrics caller)
        {
            double?         rocModifier;
            List<double>?   dataset         = null;
            int?            numberOfPeriods = caller.Parent?.Metrics?.ClosingPrice?.Count() / caller.Period;

            if (numberOfPeriods != null)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(caller.Period * (int)numberOfPeriods).ToList();

                dataset?.RemoveRange(dataset.Count - caller.Period, caller.Period);
            }

            if (dataset != null)
            {
                rocModifier = (caller.EMA - GenMath.EMA(caller.Period, dataset)) / GenMath.EMA(caller.Period, dataset);

                return rocModifier;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: FreqModifier
        //==================================================================================================================================
        // Method   : SMA_FreqModifier
        // Abstract : processes the SMA_FreqModifier member of the class
        //==================================================================================================================================
        private static double? FreqModifier(EMAMetrics caller)
        {
            //		FreqModifier		 = Count((ClosingPrice > (EMA_Value / (ClosingPrice)) for 90 days
            double? FreqModifier;
            int?    closingPrices;
            int?    trueCount = 0;

            caller?.Parent?.MacroData?.ClosingPrice?.ForEach(closingPrice =>
            {
                if (caller?.EMA > closingPrice)
                    trueCount++;
            });

            closingPrices = caller?.Parent?.MacroData?.ClosingPrice?.Count();

            FreqModifier    = (double?)trueCount / (double?)closingPrices;

            return FreqModifier;
        }
        #endregion

        #region Method: MultiFreqModifier
        //==================================================================================================================================
        // Method   : MultiFreqModifier
        // Abstract : processes the MultiFreqModifier member of the class
        //==================================================================================================================================
        private static double? MultiFreqModifier(EMAMetrics caller)
        {
            //		MultiEMA_FreqModifier	 = Count((ShorterEMA_Value > LongerEMA_Value) / N) where N is the number of datapoints for 300 days

            double? multiFreqModifier;
            List<double>? dataset = null;
            List<double>? dataRangeLong = null;
            int? totalCount = 0;
            int? trueCount = 0;
            AggregateMetrics? macroData = caller.Parent?.MacroData;
            SMAMetrics? sma = caller.Parent?.SMA.Where(sma => sma.Period == caller.Period).First();

            int currentIndex = caller.EMAData.IndexOfKey(caller.Period);
            int longerEMA = caller.EMAData.ElementAt(currentIndex + 1).Key;

            int? numOfPeriodsLong = caller.Parent?.Metrics?.ClosingPrice?.Count() / longerEMA;

            if (numOfPeriodsLong != null)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(caller.Period * (int)numOfPeriodsLong).ToList();
                totalCount = dataset?.Count();
            }

            if (dataset != null)
            {
                while (dataset?.Count() > longerEMA)
                {
                    dataRangeLong = dataset.Take(longerEMA).ToList();

                    dataRangeLong.ForEach(closingPrice =>
                    {
                        if (GenMath.EMA(caller.Period, dataset) > GenMath.EMA(longerEMA, dataset))
                            trueCount++;
                    });

                    dataset?.RemoveRange(dataset.Count - dataRangeLong.Count(), dataRangeLong.Count());

                }

                multiFreqModifier = ((double?)trueCount) / ((double?)totalCount - dataRangeLong?.Count());

                return multiFreqModifier;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: Bullish
        //==================================================================================================================================
        // Method   : Bullish
        // Abstract : processes the Bullish member of the class
        //==================================================================================================================================
        private static Crossover? Bullish(EMAMetrics caller)
        {
            Crossover   bullish;
            SMAMetrics? sma             = caller.Parent?.SMA.Where(sma => sma.Period == caller.Period).First();
            int         currentIndex    = caller.EMAData.IndexOfKey(caller.Period);
            float       modifier        = caller.EMAData.ElementAt(currentIndex).Value;

            bullish = new Crossover();
            bullish.Trigger = caller.EMA - sma?.SMA > 0;

            if (bullish.Trigger == false) return null;

            bullish.Name = $"EMA({caller.Period})";
            bullish.Strength = ((bullish.Strength ?? 0) + modifier + caller.MomentumModifier)
                                    * (1 + (sma?.ROC_Modifier + sma?.VolumeModifier + caller.FreqModifier));

            return bullish;
        }
        #endregion

        #region Method: Bearish
        //==================================================================================================================================
        // Method   : Bearish
        // Abstract : processes the Bearish member of the class
        //==================================================================================================================================
        private static Crossover? Bearish(EMAMetrics caller)
        {
            Crossover   bearish;
            SMAMetrics? sma             = caller.Parent?.SMA.Where(sma => sma.Period == caller.Period).First();
            int         currentIndex    = caller.EMAData.IndexOfKey(caller.Period);
            float       modifier        = caller.EMAData.ElementAt(currentIndex).Value;

            bearish = new Crossover();
            bearish.Trigger = caller.EMA - sma?.SMA < 0;

            if (bearish.Trigger == false) return null;

            bearish.Name = $"EMA({caller.Period})";
            bearish.Strength = ((bearish.Strength ?? 0) + modifier + caller.MomentumModifier)
                                    * (1 + (sma?.ROC_Modifier + sma?.VolumeModifier + caller.FreqModifier));

            return bearish;
        }
        #endregion

        #region Method: EMA_CrossBullish
        //==================================================================================================================================
        // Method   : EMA_CrossBullish
        // Abstract : processes the EMA_CrossBullish member of the class
        //==================================================================================================================================
        private static Crossover? EMA_CrossBullish(EMAMetrics caller)
        {
            Crossover bullish;
            SMAMetrics? sma = caller.Parent?.SMA.Where(sma => sma.Period == caller.Period).First(); ;
            List<double>? dataset = null;
            int currentIndex = caller.EMAData.IndexOfKey(caller.Period);

            float   modifier    = caller.EMAData.ElementAt(currentIndex).Value;
            int     period2     = caller.EMAData.ElementAtOrDefault(currentIndex + 1).Key;
            float   modifier2   = caller.EMAData.ElementAtOrDefault(currentIndex + 1).Value;

            if(period2 != default)
            {
                int? numOfPeriods = caller.Parent?.Metrics?.ClosingPrice?.Count() / period2;

                if (numOfPeriods != null)
                {
                    dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2 * (int)numOfPeriods).ToList();
                }
            }

            if (dataset != null)
            {
                bullish = new Crossover();
                bullish.Trigger = caller.EMA - GenMath.EMA(period2, dataset) > 0;

                if (bullish.Trigger == false) return null;

                bullish.Name = $"EMA({caller.Period}) - EMA({period2})";
                bullish.Strength = ((bullish.Strength ?? 0) + modifier + modifier2 + caller.MomentumModifier)
                                        * (1 + (sma?.ROC_Modifier + sma?.VolumeModifier + caller.FreqModifier + caller.MultiFreqModifier));

                return bullish;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: EMA_CrossBearish
        //==================================================================================================================================
        // Method   : EMA_CrossBearish
        // Abstract : processes the EMA_CrossBearish member of the class
        //==================================================================================================================================
        private static Crossover? EMA_CrossBearish(EMAMetrics caller)
        {
            Crossover       bearish;
            SMAMetrics?     sma             = caller.Parent?.SMA.Where(sma => sma.Period == caller.Period).First();
            List<double>?   dataset         = null;
            int             currentIndex    = caller.EMAData.IndexOfKey(caller.Period);

            float modifier  = caller.EMAData.ElementAt(currentIndex).Value;
            int period2     = caller.EMAData.ElementAtOrDefault(currentIndex + 1).Key;
            float modifier2 = caller.EMAData.ElementAtOrDefault(currentIndex + 1).Value;

            if (period2 != default)
            {
                int? numOfPeriods = caller.Parent?.Metrics?.ClosingPrice?.Count() / period2;

                if (numOfPeriods != null)
                {
                    dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2 * (int)numOfPeriods).ToList();
                }
            }

            if (dataset != null)
            {
                bearish = new Crossover();
                bearish.Trigger = caller.EMA - GenMath.EMA(period2, dataset) < 0;

                if (bearish.Trigger == false) return null;

                bearish.Name = $"EMA({caller.Period}) - EMA({period2})";
                bearish.Strength = ((bearish.Strength ?? 0) + modifier + modifier2 + caller.MomentumModifier)
                                        * (1 + (sma?.ROC_Modifier + sma?.VolumeModifier + caller.FreqModifier + caller.MultiFreqModifier));

                return bearish;
            }
            else
            {
                return null;
            }
        }
        #endregion
    }
}

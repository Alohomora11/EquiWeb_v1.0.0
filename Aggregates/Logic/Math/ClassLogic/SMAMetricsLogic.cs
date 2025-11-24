using AggregatesLib.DataStructures;
using AggregatesLib.Math;
using System.Data;

namespace AggregatesLib.Logic.Math
{
    //**********************************************************************************************************************************
    // Class    : SMAMetricsLogic
    // Abstract : Entry point for math logic routes for SMAMetrics class
    //**********************************************************************************************************************************
    internal static class SMAMetricsLogic
    {
        #region Method: SMAMetricsLogicMain
        //==================================================================================================================================
        // Method   : SMAMetricsLogicMain
        // Abstract : routes caller to math logic by property name
        //==================================================================================================================================
        public static object? SMAMetricsLogicMain(SMAMetrics caller, string member, object? value1 = null, object? value2 = null)
        {
            switch(member)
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

                case nameof(caller.SMA):
                    return SMA(caller);

                case nameof(caller.ROC_Modifier):
                    return ROC_Modifier(caller);

                case nameof(caller.VolumeModifier):
                    return VolumeModifier(caller);

                case nameof(caller.MomentumModifier):
                    return MomentumModifier(caller);

                case nameof(caller.SMA_ROC_Modifier):
                    return SMA_ROC_Modifier(caller);

                case nameof(caller.FreqModifier):
                    return FreqModifier(caller);

                case nameof(caller.CrossoverFreqModifier):
                    return CrossoverFreqModifier(caller);

                case nameof(caller.MultiFreqModifier):
                    return MultiFreqModifier(caller);

                case nameof(caller.Bullish):
                    return Bullish(caller);

                case nameof(caller.Bearish):
                    return Bearish(caller);

                case nameof(caller.SMA_CrossBullish):
                    return SMA_CrossBullish(caller);

                case nameof(caller.SMA_CrossBearish):
                    return SMA_CrossBearish(caller);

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
        private static bool? ShortUpTrend(SMAMetrics caller)
        {
            int period1 = 10;
            int period2 = 20;

            List<double>? dataset1 = null;
            List<double>? dataset2 = null;

            dataset1 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period1).ToList());
            dataset2 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2).ToList());

            if(dataset1 != null && dataset2 != null)
            {
                return (GenMath.SMA(dataset1) - GenMath.SMA(dataset2)) > 0;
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
        private static bool? ShortDownTrend(SMAMetrics caller)
        {
            int period1 = 10;
            int period2 = 20;

            List<double>? dataset1 = null;
            List<double>? dataset2 = null;

            dataset1 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period1).ToList());
            dataset2 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2).ToList());

            if (dataset1 != null && dataset2 != null)
            {
                return (GenMath.SMA(dataset1) - GenMath.SMA(dataset2)) < 0;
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
        private static bool? MediumUpTrend(SMAMetrics caller)
        {
            int period1 = 20;
            int period2 = 50;

            List<double>? dataset1 = null;
            List<double>? dataset2 = null;

            dataset1 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period1).ToList());
            dataset2 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2).ToList());

            if (dataset1 != null && dataset2 != null)
            {
                return (GenMath.SMA(dataset1) - GenMath.SMA(dataset2)) > 0;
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
        private static bool? MediumDownTrend(SMAMetrics caller)
        {
            int period1 = 20;
            int period2 = 50;

            List<double>? dataset1 = null;
            List<double>? dataset2 = null;

            dataset1 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period1).ToList());
            dataset2 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2).ToList());

            if (dataset1 != null && dataset2 != null)
            {
                return (GenMath.SMA(dataset1) - GenMath.SMA(dataset2)) < 0;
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
        private static bool? GoldenCross(SMAMetrics caller)
        {
            int period1 = 50;
            int period2 = 200;

            List<double>? dataset1 = null;
            List<double>? dataset2 = null;

            dataset1 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period1).ToList());
            dataset2 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2).ToList());

            if (dataset1 != null && dataset2 != null)
            {
                return (GenMath.SMA(dataset1) - GenMath.SMA(dataset2)) > 0;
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
        private static bool? DeathCross(SMAMetrics caller)
        {
            int period1 = 50;
            int period2 = 200;

            List<double>? dataset1 = null;
            List<double>? dataset2 = null;

            dataset1 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period1).ToList());
            dataset2 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2).ToList());

            if (dataset1 != null && dataset2 != null)
            {
                return (GenMath.SMA(dataset1) - GenMath.SMA(dataset2)) < 0;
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
        private static bool? PosLongSentiment(SMAMetrics caller)
        {
            int period1 = 200;
            int period2 = 300;

            List<double>? dataset1 = null;
            List<double>? dataset2 = null;

            dataset1 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period1).ToList());
            dataset2 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2).ToList());

            if (dataset1 != null && dataset2 != null)
            {
                return (GenMath.SMA(dataset1) - GenMath.SMA(dataset2)) > 0;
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
        private static bool? NegLongSentiment(SMAMetrics caller)
        {
            int period1 = 200;
            int period2 = 300;

            List<double>? dataset1 = null;
            List<double>? dataset2 = null;

            dataset1 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period1).ToList());
            dataset2 = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2).ToList());

            if (dataset1 != null && dataset2 != null)
            {
                return (GenMath.SMA(dataset1) - GenMath.SMA(dataset2)) < 0;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: SMA
        //==================================================================================================================================
        // Method   : SMA
        // Abstract : processes the SMA member of the class
        //==================================================================================================================================
        private static double? SMA(SMAMetrics caller)
        {
            double?         sma;
            List<double>?   dataset;

            dataset = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(caller.Period).ToList());

            sma     = dataset != null ? GenMath.SMA(dataset) : null;

            return sma;
        }
        #endregion

        #region Method: ROC_Modifier
        //==================================================================================================================================
        // Method   : ROC_Modifier
        // Abstract : processes the ROC_Modifier member of the class
        //==================================================================================================================================
        private static double? ROC_Modifier(SMAMetrics caller)
        {
            double? rocModifier;
            List<double>? dataset;
            double? currentPrice;
            double? periodFirstPrice;

            dataset = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(caller.Period).ToList());

            if(dataset != null)
            {
                currentPrice        = dataset?.Last();
                periodFirstPrice    = dataset?.First();

                rocModifier         = (currentPrice - periodFirstPrice) / periodFirstPrice;

                return rocModifier;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: VolumeModifier
        //==================================================================================================================================
        // Method   : Volume_Modifier
        // Abstract : processes the Volume_Modifier member of the class
        //==================================================================================================================================
        private static double? VolumeModifier(SMAMetrics caller)
        {
            double?             volumeModifier;
            double?             currentVolume;
            double?             avgVolume;
            AggregateMetrics?   macroData = caller?.Parent?.MacroData;

            currentVolume   = macroData?.Volume?.Last();
            avgVolume       = macroData?.Volume?.Average();

            volumeModifier = currentVolume / avgVolume;

            return volumeModifier;
        }
        #endregion

        #region Method: MomentumModifier
        //==================================================================================================================================
        // Method   : MomentumModifier
        // Abstract : processes the MomentumModifier member of the class
        //==================================================================================================================================
        private static double? MomentumModifier(SMAMetrics caller)
        {
            double?         momentumModifier;
            List<double>?   dataset;
            double?         high;
            double?         low;

            dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(caller.Period).ToList();

            if(dataset != null)
            {
                high    = dataset?.Max();
                low     = dataset?.Min();

                momentumModifier = (high - low) / (double)caller.Period;

                return momentumModifier;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: SMA_ROC_Modifier
        //==================================================================================================================================
        // Method   : SMA_ROC_Modifier
        // Abstract : processes the SMA_ROC_Modifier member of the class
        //==================================================================================================================================
        private static double? SMA_ROC_Modifier(SMAMetrics caller)
        {
            double? rocModifier = null;

            List<double>? previousPeriod = (caller.Parent?.Metrics?.ClosingPrice?.TakeLast(caller.Period * 2).ToList().Take(caller.Period).ToList());

            if (previousPeriod != null)
            {
                rocModifier = (caller.SMA - GenMath.SMA(previousPeriod)) / GenMath.SMA(previousPeriod);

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
        // Method   : FreqModifier
        // Abstract : processes the FreqModifier member of the class
        //==================================================================================================================================
        private static double? FreqModifier(SMAMetrics caller)
        {

            double?             sma_FreqModifier;
            int?                closingPrices;
            int?                trueCount = 0;
            AggregateMetrics?   macroData = caller?.Parent?.MacroData;

            macroData?.ClosingPrice?.ForEach(closingPrice =>
            {
                if (caller?.SMA > closingPrice)
                    trueCount++;
            });

            closingPrices = macroData?.ClosingPrice?.Count();

            sma_FreqModifier = (double?)trueCount / (double?)closingPrices;

            return sma_FreqModifier;
        }
        #endregion

        #region Method: SMA_CrossoverFreqModifier
        //==================================================================================================================================
        // Method   : SMA_CrossoverFreqModifier
        // Abstract : processes the SMA_CrossoverFreqModifier member of the class
        //==================================================================================================================================
        private static double? CrossoverFreqModifier(SMAMetrics caller)
        {
            double?         sma_CrossoverFreqModifier;
            List<double>?   dataset;
            List<double>?   dataRange;
            double?         sma;
            int?            totalClosingPrices = 0;
            int?            trueCount = 0;

            dataset = [.. caller.Parent?.Metrics?.ClosingPrice];
            dataset?.Reverse();

            totalClosingPrices = caller.Parent?.Metrics?.ClosingPrice?.Count();

            while (dataset?.Count() > caller.Period)
            {
                dataRange = dataset.Take(caller.Period).ToList();
                sma = GenMath.SMA(dataRange);

                dataRange?.ForEach(closingPrice =>
                {
                    if (sma > closingPrice)
                        trueCount++;
                });

                dataset.RemoveRange(0, System.Math.Min(caller.Period, dataset.Count));
            }

            sma_CrossoverFreqModifier = (double?)trueCount / (double?)totalClosingPrices;

            return sma_CrossoverFreqModifier;
        }
        #endregion

        #region Method: MultiSMA_FreqModifier
        //==================================================================================================================================
        // Method   : MultiSMA_FreqModifier
        // Abstract : processes the MultiSMA_FreqModifier member of the class
        //==================================================================================================================================
        private static double? MultiFreqModifier(SMAMetrics caller)
        {

            double?             multiSMA_FreqModifier;
            List<double>?       dataset;
            List<double>?       dataRangeShort;
            List<double>?       dataRangeLong;
            double?             shortSMA;
            double?             longSMA;
            int?                totalPeriods = 0;
            int?                trueCount = 0;
            AggregateMetrics? macroData = caller.Parent?.MacroData;

            dataset = [.. macroData?.ClosingPrice];
            dataset?.Reverse();

            while (dataset?.Count() > caller.Period * 5)
            {
                dataRangeShort  = dataset.Take(caller.Period).ToList();
                dataRangeLong   = dataset.Take(caller.Period * 5).ToList();

                shortSMA        = GenMath.SMA(dataRangeShort);
                longSMA         = GenMath.SMA(dataRangeLong);

                if (shortSMA > longSMA) trueCount++;

                totalPeriods++;

                dataset.RemoveRange(0, System.Math.Min(dataRangeLong.Count(), dataset.Count));
            }

            multiSMA_FreqModifier = (double?)trueCount / (double?)totalPeriods;

            return multiSMA_FreqModifier;
        }
        #endregion

        #region Method: Bullish
        //==================================================================================================================================
        // Method   : Bullish
        // Abstract : processes the Bullish member of the class
        //==================================================================================================================================
        private static Crossover? Bullish(SMAMetrics caller)
        {
            Crossover   bullish;
            double?     lastClosingPrice;
            float?      modifier;

            int currentIndex = caller.SMAData.IndexOfKey(caller.Period);

            modifier = caller.SMAData.ElementAt(currentIndex).Value;

            lastClosingPrice = caller.Parent?.Metrics?.ClosingPrice?.Last();

            if (lastClosingPrice != null)
            {
                bullish         = new Crossover();
                bullish.Trigger = lastClosingPrice - caller.SMA > 0;

                if (bullish.Trigger == false) return null;

                bullish.Name        = $"SMA({caller.Period})";
                bullish.Strength    = ((bullish.Strength ?? 0) + modifier + caller.MomentumModifier)
                                        * (1 + (caller.ROC_Modifier + caller.VolumeModifier + caller.FreqModifier + caller.CrossoverFreqModifier));


                return bullish;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: Bearish
        //==================================================================================================================================
        // Method   : Bearish
        // Abstract : processes the Bearish member of the class
        //==================================================================================================================================
        private static Crossover? Bearish(SMAMetrics caller)
        {
            Crossover       bearish;
            double?         lastClosingPrice;
            float?          modifier;

            int currentIndex = caller.SMAData.IndexOfKey(caller.Period);

            modifier = caller.SMAData.ElementAt(currentIndex).Value;

            lastClosingPrice    = caller.Parent?.Metrics?.ClosingPrice?.Last();

            if(lastClosingPrice != null)
            {
                bearish         = new Crossover();
                bearish.Trigger = lastClosingPrice - caller.SMA < 0;

                if (bearish.Trigger == false) return null;

                bearish.Name        = $"SMA({caller.Period})";
                bearish.Strength    = ((bearish.Strength ?? 0) + modifier + caller.MomentumModifier)
                                        * (1 + (caller.ROC_Modifier + caller.VolumeModifier + caller.FreqModifier + caller.CrossoverFreqModifier));


                return bearish;
            }
            else
            {
                return null;
            }

        }
        #endregion

        #region Method: SMA_CrossBullish
        //==================================================================================================================================
        // Method   : SMA_CrossBullish
        // Abstract : processes the SMA_CrossBullish member of the class
        //==================================================================================================================================
        private static Crossover? SMA_CrossBullish(SMAMetrics caller)
        {
            Crossover       bullish;
            List<double>?   dataset = null;
            int             period2;
            float           modifier1;
            float           modifier2;

            int currentIndex = caller.SMAData.IndexOfKey(caller.Period);

            modifier1   = caller.SMAData.ElementAt(currentIndex).Value;
            period2     = caller.SMAData.ElementAtOrDefault(currentIndex + 1).Key;
            modifier2   = caller.SMAData.ElementAtOrDefault(currentIndex + 1).Value;

            if(period2 != default)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2).ToList();
            }

            if (dataset != null)
            {
                bullish = new Crossover();

                bullish.Trigger = caller.SMA - GenMath.SMA(dataset) > 0;

                if (bullish.Trigger == false) return null;

                bullish.Name = $"SMA({caller.Period}) - SMA({period2})";
                bullish.Strength = ((bullish.Strength ?? 0) + modifier1 + modifier2 + caller.MomentumModifier)
                                        * (1 + (caller.SMA_ROC_Modifier + caller.VolumeModifier + caller.FreqModifier + caller.CrossoverFreqModifier));

                return bullish;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: SMA_CrossBearish
        //==================================================================================================================================
        // Method   : SMA_CrossBearish
        // Abstract : processes the SMA_CrossBearish member of the class
        //==================================================================================================================================
        private static Crossover? SMA_CrossBearish(SMAMetrics caller)
        {
            Crossover       bearish;
            List<double>?   dataset = null;
            int             period2;
            float?          modifier1;
            float?          modifier2;

            int currentIndex    = caller.SMAData.IndexOfKey(caller.Period);

            modifier1           = caller.SMAData.ElementAt(currentIndex).Value;
            period2             = caller.SMAData.ElementAtOrDefault(currentIndex + 1).Key;
            modifier2           = caller.SMAData.ElementAtOrDefault(currentIndex + 1).Value;

            

            if (period2 != default)
            {
                dataset = caller.Parent?.Metrics?.ClosingPrice?.TakeLast(period2).ToList();
            }

            if (dataset != null)
            {
                bearish = new Crossover();

                bearish.Trigger = caller.SMA - GenMath.SMA(dataset) < 0;

                if (bearish.Trigger == false) return null;

                bearish.Name = $"SMA({caller.Period}) - SMA({period2})";
                bearish.Strength = ((bearish.Strength ?? 0) + modifier1 + modifier2 + caller.MomentumModifier)
                                        * (1 + (caller.SMA_ROC_Modifier + caller.VolumeModifier + caller.FreqModifier + caller.CrossoverFreqModifier));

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

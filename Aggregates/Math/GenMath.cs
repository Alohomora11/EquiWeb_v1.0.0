using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace AggregatesLib.Math
{
    internal static class GenMath
    {
        public static double SMA(List<double> range)
        {
            double sma;
            double total = 0;
            double period = range.Count();

            foreach (double value in range)
            {
                    total += value;
            }

            sma = total / period;

            return sma;
        }

        internal static double EMA(int period, List<double> range)
        {
            double ema = 0;

            List<List<double>> rangeList = range.Select((x, i) => new { Index = i, Value = x })
                                                .GroupBy(x => x.Index / period)
                                                .Select(x => x.Select(v => v.Value).ToList())
                                                .ToList();

            foreach (var (data, i) in rangeList.Select((data, i) => (data, i)))
            {
                if (i == 0)
                {
                    ema = GenMath.SMA(data);
                }
                else
                {
                    ema = (2 / ((double)range.Count() + 1)) * data.Last() + (1 - (2 / ((double)range.Count() + 1))) * ema;
                }
            }

            return ema;
        }
    }
}

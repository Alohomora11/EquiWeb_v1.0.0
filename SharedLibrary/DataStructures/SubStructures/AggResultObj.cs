using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary.DataStructures.SubStructures
{
    public struct AggResultObj
    {
        public string? ticker {  get; set; }
        public double? bullish { get; set; }
        public double? crossBullish { get; set; }
        public double? bearish { get; set; }
        public double? crossBearish { get; set; }

    }
}


namespace AggregatesLib.DataStructures
{
    //**********************************************************************************************************************************
    // Class    : Crossover
    // Abstract : container for Bearish/Bullish data
    //**********************************************************************************************************************************
    public class Crossover
    {
        public string? Name { get; set; }
        public bool? Trigger { get; set; }
        public double? Strength { get; set; }
    }
}

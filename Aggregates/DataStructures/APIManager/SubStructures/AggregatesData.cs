using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace AggregatesLib.DataStructures
{
    //**********************************************************************************************************************************
    // Class    : AggregatesData
    // Abstract : Container for aggregate data retrieved from API
    //**********************************************************************************************************************************
    public class AggregatesData
    {
        #region Properties
        [JsonProperty("v")]
        [DataMember(Name = "v")]
        public double v { get; set; }

        [JsonProperty("vw")]
        [DataMember(Name = "vw")]
        public double vw { get; set; }

        [JsonProperty("o")]
        [DataMember(Name = "o")]
        public double o { get; set; }

        [JsonProperty("c")]
        [DataMember(Name = "c")]
        public double c { get; set; }

        [JsonProperty("h")]
        [DataMember(Name = "h")]
        public double h { get; set; }

        [JsonProperty("l")]
        [DataMember(Name = "l")]
        public double l { get; set; }

        [JsonProperty("t")]
        [DataMember(Name = "t")]
        public long t { get; set; }

        [JsonProperty("n")]
        [DataMember(Name = "n")]
        public double n { get; set; }
        #endregion
    }
}

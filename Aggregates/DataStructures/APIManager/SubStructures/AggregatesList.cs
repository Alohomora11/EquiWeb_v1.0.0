using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace AggregatesLib.DataStructures
{
    //**********************************************************************************************************************************
    // Class    : AggregatesList
    // Abstract : Container for list of aggregate data retrieved from API
    //**********************************************************************************************************************************
    public class AggregatesList
    {
        #region Properties
        //[JsonProperty("ticker")]
        public string? ticker {  get; set; }

        //[JsonProperty("results")]
        //[JsonArray.Net.JsonProperty(propertyName = "results")]
        public List<AggregatesData>? results { get; set; }
        #endregion
    }
}

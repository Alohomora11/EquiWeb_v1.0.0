using AggregatesLib.DataStructures;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace AggregatesLib.Logic.DataIO
{
    //**********************************************************************************************************************************
    // Class    : APIManagerLogic
    // Abstract : Entry point for I/O logic routes for APIManager class
    //**********************************************************************************************************************************
    internal class APIManagerLogic
    {
        #region Method: APIManagerLogicMain
        //==================================================================================================================================
        // Method   : AggregatesLogicMain
        // Abstract : routes caller to I/O logic by property name
        //==================================================================================================================================
        public static object? APIManagerLogicMain(APIManager caller, string member)
        {
            switch (member)
            {
                case nameof(APIManager.RawData):
                    return RawData(caller);

                case nameof(APIManager.MacroData):
                    return MacroData(caller);

                case nameof(APIManager.HorizonData):
                    return HorizonData(caller);

                default:
                    return null;
            }
        }
        #endregion

        #region Method: RawData
        //==================================================================================================================================
        // Method   : RawData
        // Abstract : processes the RawData member of the class
        //==================================================================================================================================
        private static AggregatesList? RawData(APIManager? caller)
        {
            if (caller?.GetAggregatesPath == null) return null;

            //(2:30 p.m. – 9:00 p.m.UTC)

            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(caller.GetAggregatesPath);

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            HttpResponseMessage response = client.GetAsync(caller.GetAggregatesPath).Result;

            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;

                return JsonConvert.DeserializeObject<AggregatesList>(result);
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region Method: MacroData
        //==================================================================================================================================
        // Method   : MacroData
        // Abstract : processes the MacroData member of the class
        //==================================================================================================================================
        private static AggregatesList? MacroData(APIManager? caller)
        {
            AggregatesList? data = new AggregatesList();
            data.results = new List<AggregatesData>();

            caller?.RawData?.results?.ForEach(t =>
            {
                DateTime time = DateTimeOffset.FromUnixTimeMilliseconds(t.t).DateTime;

                if((time.Hour > 14 || (time.Hour == 14 && time.Minute >= 30)) && ((time.Hour < 21) || (time.Hour == 21 && time.Minute == 0)))
                    data.results.Add(t);
            });

            return data;
        }
        #endregion

        #region Method: Data
        //==================================================================================================================================
        // Method   : Data
        // Abstract : processes the Data member of the class
        //==================================================================================================================================
        private static AggregatesList? HorizonData(APIManager caller)
        {
            AggregatesList? data    = new AggregatesList();
            data.results               = new List<AggregatesData>();
            DateTime dateHorizon    = Convert.ToDateTime(caller.EndDate).AddDays((double)(-(caller?.Parent?.Horizon ?? 14)));

            caller?.MacroData?.results?.ForEach(x => 
            {
                if (DateTimeOffset.FromUnixTimeMilliseconds(x.t).DateTime.CompareTo(dateHorizon) > 0)
                    data?.results?.Add(x);
            });

            return data;
        }
        #endregion
    }
}

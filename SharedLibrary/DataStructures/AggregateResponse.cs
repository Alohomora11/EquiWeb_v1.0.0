using AggregatesLib;
using AggregatesLib.DataStructures;
using GeneralLib.DataStructures.Abstract;
using SharedLibrary.DataStructures.SubStructures;
using System.Runtime.Intrinsics.X86;

namespace SharedLib.DataStructures
{
    public sealed class AggregateResponse : GenEquiBot<SharedLibRouter>
    {
        private List<AggregatesList> _input;
        private List<AggResultObj>? _aggResults;

        public List<AggregatesList> Input
        {
            get 
            { 
                return _input; 
            }
            set 
            { 
                _input = value; 
            }
        }

        public List<AggResultObj>? AggResults
        {  
            get 
            { 
                return _aggResults == null ? _aggResults = (List<AggResultObj>?)Router?.General(this, nameof(AggResults)) : _aggResults;
            } 
        }
        
        public AggregateResponse(object? parent, List<AggregatesList> data): base(parent)
        {
            Input = data;
        }
    }
}

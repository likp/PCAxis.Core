
namespace PCAxis.Paxiom.Operations
{

    public class EliminationDescription
    {

        private string _variableCode;
        public string VariableCode
        {
            get
            {
                return _variableCode;
            }
        }

        private bool _eliminationByValue;
        public bool EliminationByValue
        {
            get
            {
                return _eliminationByValue;
            }
        }

        public EliminationDescription(string variabelCode, bool eliminationByValue)
        {
            _variableCode = variabelCode;
            _eliminationByValue = eliminationByValue;
        }

    }

}
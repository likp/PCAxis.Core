using System.Collections.Generic;

namespace PCAxis.Paxiom.Operations
{

    public class SumWithConstantDescription
    {
        public enum SumWithConstantOperation : short
        {
            Subtraction = 0,
            Addition = 1,
            Division = 2,
            Multiplication = 3
        }

        public string VariableCode;
        public List<string> ValueCodes = new List<string>();
        public string NewValueName;
        public string NewValueCode;
        public bool KeepValues;
        public double ConstantValue;
        public SumWithConstantOperation ConstantOperation;
    }

}
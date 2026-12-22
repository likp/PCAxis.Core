using System.Collections.Generic;

namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Class supporting the Sum operations
    /// </summary>
    /// <remarks>
    /// Usage:
    /// For the VariableCode: Perform Operation on selected ValueCodes and place the Sum in a new value created from NewValueName/NewValueCode
    /// If KeepValues = false the operand values will be removed.
    /// </remarks>
    public class SumDescription
    {
        public string VariableCode;
        public List<string> ValueCodes = new List<string>();
        public string NewValueName;
        public string NewValueCode;
        public bool KeepValues;
        public double ConstantValue;
        public bool CalculateWithConstant;
        public SumOperationType Operation;
        public int GroupedVariableIndex = 0;
        public bool DoEliminationForSumAll = false; // If true the sumvariable will be removed if the result is only one value
    }

}
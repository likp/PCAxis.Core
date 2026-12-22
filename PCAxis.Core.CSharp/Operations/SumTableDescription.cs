
namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Class supporting the SumTable operations
    /// </summary>
    /// <remarks>
    /// If KeepValues = false the operand table will be removed.
    /// </remarks>
    public class SumTableDescription
    {
        public PXModel SumModel;
        public string NewVariable;
        public string NewValue1Name;
        public string NewValue1Code;
        public string NewValue2Name;
        public string NewValue2Code;
        public string NewValue3Name;
        public string NewValue3Code;
        public bool KeepValues;
        public double ConstantValue;
        public bool CalculateWithConstant;
        public SumOperationType Operation;
        public string Unit;
    }
}
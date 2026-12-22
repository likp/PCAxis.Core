
namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Class for supporting the CalculatePerPart Operation
    /// </summary>
    /// <remarks></remarks>
    public class CalculatePerPartDescription
    {
        public CalculatePerPartSelectionType CalculationVariant;
        public CalculatePerPartType OperationType;
        /// <summary>
        /// Variable/Value selection(s)
        /// </summary>
        /// <remarks>The order of the Variables is important! Must be the same as for the model.</remarks>
        public Selection[] ValueSelection;
        public string ValueName;
        public bool KeepValue;
        // Public UnitVariableValueIndex As Integer = 0
    }
}
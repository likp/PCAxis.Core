using System.Collections.Generic;

namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Class supporting the SumGrouping operation
    /// </summary>
    /// <remarks>
    /// Usage:
    /// If KeepValues = false the group values will be removed.
    /// </remarks>
    public class SumGroupingDescription
    {
        public Variables GroupVariables;
        public List<GroupingIncludesType> KeepValues;
    }

}
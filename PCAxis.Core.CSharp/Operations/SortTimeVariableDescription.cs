
namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Description class for the SortTimeVariable operation
    /// </summary>
    /// <remarks></remarks>
    public class SortTimeVariableDescription
    {

        /// <summary>
        /// Enumeration for sorting type
        /// </summary>
        /// <remarks></remarks>
        public enum SortOrderType
        {
            Ascending,
            Descending,
            None
        }

        public SortOrderType SortOrder;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="sort">Type of sorting</param>
        /// <remarks></remarks>
        public SortTimeVariableDescription(SortOrderType sort)
        {
            SortOrder = sort;
        }

    }
}

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Identifies a grouping
    /// </summary>
    /// <remarks></remarks>
    public class GroupingInfo : OperationsInfo
    {

        #region Constructors

        /// <summary>
        /// Defines how the grouping shall be presented (aggregated values, single values or both)
        /// </summary>
        /// <remarks></remarks>
        private GroupingIncludesType _groupPres;
        public GroupingIncludesType GroupPres
        {
            get
            {
                return _groupPres;
            }
            set
            {
                _groupPres = value;
            }
        }

        public GroupingInfo() : base()
        {

        }

        public GroupingInfo(string id) : base(id)
        {

        }

        public GroupingInfo(string id, int internalBufferSize) : base(id, internalBufferSize)
        {
        }

        // TODO: Readonly properties...

        /// <summary>
        /// Creates as deep copy of the GroupingInfo object instance
        /// </summary>
        /// <returns>A deep copy of the GroupingInfo object instance</returns>
        /// <remarks></remarks>
        public new GroupingInfo CreateCopy()
        {
            GroupingInfo newObject;

            newObject = (GroupingInfo)base.CreateCopy();

            return newObject;
        }

        #endregion
    }
}

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Information class for a valueset
    /// </summary>
    /// <remarks></remarks>
    public class ValueSetInfo : OperationsInfo
    {

        #region Constructors
        /// <summary>
        /// Empty Constructor
        /// </summary>
        /// <remarks></remarks>
        public ValueSetInfo() : base()
        {

        }

        /// <summary>
        /// Constructor with id as parameter
        /// </summary>
        /// <param name="id"></param>
        /// <remarks></remarks>
        public ValueSetInfo(string id) : base(id)
        {

        }

        /// <summary>
        /// Constructor with id and internalBufferSize as parameters
        /// </summary>
        /// <param name="id"></param>
        /// <param name="internalBufferSize"></param>
        /// <remarks></remarks>
        public ValueSetInfo(string id, int internalBufferSize) : base(id, internalBufferSize)
        {
        }
        #endregion

        /// <summary>
        /// Creates as deep copy of Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public new ValueSetInfo CreateCopy()
        {
            ValueSetInfo newObject;

            newObject = (ValueSetInfo)base.CreateCopy();

            return newObject;
        }

    }
}
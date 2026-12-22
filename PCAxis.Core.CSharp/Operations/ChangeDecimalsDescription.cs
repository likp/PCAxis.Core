
namespace PCAxis.Paxiom.Operations
{

    /// <summary>
    /// Class for supporting the ChangeDecimals operation
    /// </summary>
    /// <remarks></remarks>
    public class ChangeDecimalsDescription
    {
        /// <summary>
        /// Desired number of decimals 
        /// </summary>
        /// <remarks></remarks>
        public int Decimals;

        /// <summary>
        /// Empty constructor
        /// </summary>
        /// <remarks></remarks>
        public ChangeDecimalsDescription()
        {

        }

        /// <summary>
        /// Constructor initializing the decimals parameter
        /// </summary>
        /// <remarks></remarks>
        public ChangeDecimalsDescription(int decimals)
        {
            Decimals = decimals;
        }

    }

}
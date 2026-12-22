using System;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Base class for all of the exception that should be thrown from PC-Axis
    /// </summary>
    /// <remarks>
    /// All PC-Axis specific exception should inherit this class
    /// </remarks>
    public class PXException : Exception
    {

        #region Protected fields
        protected string m_errorCode;
        protected object[] m_params;
        #endregion

        #region Constructors

        /// <summary>
        /// Defalut constructor
        /// </summary>
        /// <remarks></remarks>
        public PXException()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message">The error message</param>
        /// <remarks></remarks>
        public PXException(string message) : base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message">The error message</param>
        /// <param name="errorCode">The error code of the specific error</param>
        /// <param name="params">parameters to the error message that the error code specifies</param>
        /// <remarks>The String.Format function is used to insert the params into the error message</remarks>
        public PXException(string message, string errorCode, object[] @params) : base(message)
        {
            m_errorCode = errorCode;
            m_params = @params;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="message">the error message</param>
        /// <param name="ex"> An inner exception</param>
        /// <remarks></remarks>
        public PXException(string message, Exception ex) : base(message, ex)
        {
            m_errorCode = "N/A"; // TODO set it to unknown
        }

        #endregion

        #region Properties

        /// <summary>
        /// Retrieves the error code
        /// </summary>
        /// <value>The error code</value>
        /// <returns>The error code</returns>
        /// <remarks>
        /// The error code is a string that is used to 
        /// look upp the actuall error message using the 
        /// localization functionallity
        /// </remarks>
        public string ErrorCode
        {
            get
            {
                return m_errorCode;
            }
        }

        /// <summary>
        /// Parameters to the error message
        /// </summary>
        /// <value>The error message parameters</value>
        /// <returns>The error message parameters</returns>
        /// <remarks>
        /// Error messageas are stored in resource 
        /// files that are translated to specific languages. 
        /// The error messages can also contain placeholders for 
        /// parameters. The parameters will be placed into this 
        /// placeholders using the string.Format function.
        /// <example>
        /// If the error massage is
        /// <code>The variable {0} could not be found</code>
        /// then this error message will have one placeholder that will 
        /// be filled in with the first object in the Paramaters array.
        /// </example>
        /// </remarks>
        public object[] Parameters
        {
            get
            {
                return m_params;
            }
        }

        #endregion

    }
}
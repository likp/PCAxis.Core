using System;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Exception that should be thrown when a operation fails to execute
    /// </summary>
    /// <remarks></remarks>
    public class PXOperationException : PXException
    {

        #region Constructors

        public PXOperationException()
        {

        }

        /// <summary>
        /// </summary>
        /// <param name="message">The error message</param>
        public PXOperationException(string message) : base(message)
        {
        }


        public PXOperationException(string message, string errorCode) : base(message)
        {
            m_errorCode = errorCode;
        }


        public PXOperationException(string message, Exception ex) : base(message, ex)
        {
            m_errorCode = ErrorCode;
        }

        #endregion


    }
}
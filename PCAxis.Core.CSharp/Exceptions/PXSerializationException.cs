using System;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Exception  that should be thrown when a exception uccurs in the serializer
    /// </summary>
    /// <remarks></remarks>
    public class PXSerializationException : PXException
    {

        #region Constructors

        public PXSerializationException()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <remarks></remarks>
        public PXSerializationException(string message) : base(message)
        {
        }

        public PXSerializationException(string message, string errorCode) : base(message)
        {
            m_errorCode = errorCode;
        }

        public PXSerializationException(string message, Exception ex) : base(message, ex)
        {
            m_errorCode = "N/A"; // TODO set it to unknown
        }
        #endregion

    }
}
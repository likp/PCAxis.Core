using System;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Exception that should be used when a unrecoverable error occurs in the PXModelParser 
    /// </summary>
    /// <remarks></remarks>
    public class PXModelParserException : PXException
    {


        #region Constructors

        public PXModelParserException()
        {

        }


        public PXModelParserException(string message) : base(message)
        {
        }

        public PXModelParserException(string message, string errorCode) : base(message)
        {
            m_errorCode = errorCode;
        }


        public PXModelParserException(string message, Exception ex) : base(message, ex)
        {
            m_errorCode = "N/A";
        }

        #endregion


    }
}
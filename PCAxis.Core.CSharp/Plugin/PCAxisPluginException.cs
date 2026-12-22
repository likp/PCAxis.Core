using System;

namespace PCAxis.PlugIn
{

    /// <summary>
    /// This exception should be thrown when a problem with 
    /// locating och activating a plugin occurs.
    /// </summary>
    /// <remarks></remarks>
    public class PCAxisPlugInException : Paxiom.PXException
    {

        public PCAxisPlugInException() : base()
        {
        }

        public PCAxisPlugInException(string msg) : base(msg)
        {
        }

        public PCAxisPlugInException(string msg, Exception ex) : base(msg, ex)
        {
        }

    }

}
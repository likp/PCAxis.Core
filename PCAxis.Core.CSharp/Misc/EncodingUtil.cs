using System;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Utility class for handling of encodings
    /// </summary>
    /// <remarks></remarks>
    public class EncodingUtil
    {

        /// <summary>
        /// Gets the encoding object by the name.
        /// </summary>
        /// <param name="name">The name of the encoding</param>
        /// <returns>a Encoding object</returns>
        /// <remarks>
        /// If the rigth encoding object is not found then the default encoding will
        /// be returned
        /// </remarks>
        public static System.Text.Encoding GetEncoding(string name)
        {
            var enc = System.Text.Encoding.Default;
            if (!string.IsNullOrEmpty(name))
            {
                try
                {
                    enc = System.Text.Encoding.GetEncoding(name);
                }
                catch (ArgumentException ex)
                {
                    var Logger = log4net.LogManager.GetLogger(typeof(EncodingUtil));
                    Logger.Warn(ex);
                }
            }
            return enc;
        }
    }

}
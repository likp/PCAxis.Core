
namespace PCAxis.Paxiom
{

    /// <summary>
    /// Class for waring messages.
    /// </summary>
    /// <remarks></remarks>
    public class WarningMessage
    {
        public string Code;
        public object[] Params;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public WarningMessage()
        {
        }


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="code">the code of the error message</param>
        /// <remarks>The actual error message is stored in a resource file</remarks>
        public WarningMessage(string code)
        {
            Code = code;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="code">the code of the error message</param>
        /// <param name="params">
        /// parameters that should be inserted in the error message
        /// </param>
        /// <remarks>
        /// The actual error message is stored in a resource file and 
        /// the params is used to insert values inte the placeholders
        /// using the String.Format metod.
        /// </remarks>
        public WarningMessage(string code, object[] @params)
        {
            Code = code;
            Params = @params;
        }
    }
}
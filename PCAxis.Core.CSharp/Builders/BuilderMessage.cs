
namespace PCAxis.Paxiom
{
    // Error-/warning message created during the build process of the PXModel
    public class BuilderMessage
    {
        public string Code;
        public object[] Params;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public BuilderMessage()
        {
        }


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="code">the code of the error message</param>
        /// <remarks>The actual error message is stored in a resource file</remarks>
        public BuilderMessage(string code)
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
        public BuilderMessage(string code, object[] @params)
        {
            Code = code;
            Params = @params;
        }
    }
}
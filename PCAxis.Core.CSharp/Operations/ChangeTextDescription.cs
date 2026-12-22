using System.Collections.Generic;

namespace PCAxis.Paxiom.Operations
{

    /// <summary>
    /// Class for supporting the ChangeText operation
    /// </summary>
    /// <remarks></remarks>
    public class ChangeTextDescription
    {

        /// <summary>
        /// Table content
        /// </summary>
        /// <remarks></remarks>
        public string Content;

        /// <summary>
        /// Units
        /// </summary>
        /// <remarks></remarks>
        public string Units;

        /// <summary>
        /// Variable names
        /// </summary>
        /// <remarks></remarks>
        public List<KeyValuePair<string, string>> Variables;

        /// <summary>
        /// Empty constructor
        /// </summary>
        /// <remarks></remarks>
        public ChangeTextDescription()
        {
            Variables = new List<KeyValuePair<string, string>>();
        }

        /// <summary>
        /// Constructor initializing the parameter
        /// </summary>
        /// <remarks></remarks>
        public ChangeTextDescription(string content, string units, List<KeyValuePair<string, string>> variables)
        {
            Content = content;
            Units = units;
            Variables = variables;
        }
    }

}
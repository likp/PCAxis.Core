using System.Collections.Generic;

namespace PCAxis.Paxiom.Operations
{

    /// <summary>
    /// Class for supporting the ChangeTextCodePresentation operation
    /// </summary>
    /// <remarks></remarks>
    public class ChangeTextCodePresentationDescription
    {
        public Dictionary<string, HeaderPresentationType> PresentationDictionary;

        /// <summary>
        /// Empty constructor
        /// </summary>
        /// <remarks></remarks>
        public ChangeTextCodePresentationDescription()
        {
            PresentationDictionary = new Dictionary<string, HeaderPresentationType>();
        }

        /// <summary>
        /// Constructor initializing the parameter
        /// </summary>
        /// <remarks></remarks>
        public ChangeTextCodePresentationDescription(Dictionary<string, HeaderPresentationType> presDictionary)
        {
            PresentationDictionary = presDictionary;
        }
    }

}
using System;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Base class for all notes
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class NoteBase
    {
        // Implements System.Runtime.Serialization.ISerializable

        private string _text;

        /// <summary>
        /// the Text of the note
        /// </summary>
        /// <value>the Text of the note</value>
        /// <returns>the Text of the note</returns>
        /// <remarks></remarks>
        public string Text
        {
            get
            {
                return _text;
            }
            set
            {
                _text = value;
            }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public NoteBase()
        {

        }

        /// <summary>
        /// Create a deep copy of me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public NoteBase CreateCopy()
        {
            NoteBase newObject;

            newObject = (NoteBase)MemberwiseClone();

            return newObject;
        }
    }

}
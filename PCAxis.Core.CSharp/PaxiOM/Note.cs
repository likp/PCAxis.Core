using System;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Class for notes
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class Note : NoteBase, System.Runtime.Serialization.ISerializable
    {


        #region Private fields

        private NoteType _type;
        private bool _mandatory = false;

        #endregion

        #region Public Properties
        /// <summary>
        /// The type of note
        /// </summary>
        /// <value>The type of the note. In other words where i should be applied</value>
        /// <returns></returns>
        /// <remarks></remarks>
        public NoteType Type
        {
            get
            {
                return _type;
            }
            set
            {
                _type = value;
            }
        }

        /// <summary>
        /// If the note is mandantory
        /// </summary>
        /// <value>If the note is mandantory</value>
        /// <returns>True if the note is mandantory otherwise False</returns>
        /// <remarks></remarks>
        public bool Mandantory
        {
            get
            {
                return _mandatory;
            }
            set
            {
                _mandatory = value;
            }
        }

        #endregion

        #region Constructor(s)
        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public Note()
        {

        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="text">note text</param>
        /// <param name="type">note type</param>
        /// <param name="mandantory">if it should be a mandantory note</param>
        /// <remarks></remarks>
        public Note(string text, NoteType @type, bool mandantory)
        {
            Text = text;
            _type = type;
            _mandatory = mandantory;
        }

        #endregion

        /// <summary>
        /// Constructor for custom serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        protected internal Note(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            // MyBase.new(info, context)
            Text = info.GetString("Text");
            _mandatory = info.GetBoolean("Mandatory");
            _type = (NoteType)info.GetInt32("Type");
        }

        /// <summary>
        /// custom serializer
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            // MyBase.GetObjectData(info, context)
            info.AddValue("Text", Text);
            info.AddValue("Mandatory", _mandatory);
            info.AddValue("Type", (int)_type);
        }

        /// <summary>
        /// Create a deep copy of Me
        /// </summary>
        /// <returns>A deep clone of the note</returns>
        /// <remarks></remarks>
        public new Note CreateCopy()
        {
            Note newObject;

            newObject = (Note)MemberwiseClone();

            // Handle reference types
            // None at the moment

            return newObject;
        }
    }


}
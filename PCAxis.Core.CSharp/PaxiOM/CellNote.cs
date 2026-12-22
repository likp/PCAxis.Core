using System;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Class holding information about a cell notes in a PC Axis file
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class CellNote : NoteBase, System.Runtime.Serialization.ISerializable
    {

        #region Private fields

        // '<value>A string which in the same format as in the PC Axis file</value>
        // Private mLocation As String
        // <value>The note text</value>
        // Private mText As String
        // <value>Flag if the cell note is mandantory or not</value>
        private bool _mandatory = false;
        private VariableValuePairs _conditions = new VariableValuePairs();

        #endregion

        #region Public properties

        /// <summary>
        /// Condition that specifies which cell are effected by the cell note
        /// </summary>
        /// <value>The conditions</value>
        /// <returns>The conditions</returns>
        /// <remarks></remarks>
        public VariableValuePairs Conditions
        {
            get
            {
                return _conditions;
            }
        }


        /// <summary>
        /// Flag if the cell note is mandantory or not
        /// </summary>
        /// <value>If the cell note is mandantory or not</value>
        /// <returns>If the cell note is mandantory or not</returns>
        /// <remarks></remarks>
        public bool Mandatory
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

        #region Constructors

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public CellNote()
        {

        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="cond">condition for the cell note</param>
        /// <remarks></remarks>
        public CellNote(VariableValuePairs cond)
        {
            _conditions = cond;
        }

        #endregion

        /// <summary>
        /// Constructor for custom serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        protected internal CellNote(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            // MyBase.new(info, context)
            Text = info.GetString("Text");
            _mandatory = info.GetBoolean("Mandatory");
            _conditions = (VariableValuePairs)info.GetValue("Conditions", typeof(VariableValuePairs));

        }

        /// <summary>
        /// Custom serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            // MyBase.GetObjectData(info, context)
            info.AddValue("Text", Text);
            info.AddValue("Mandatory", _mandatory);
            info.AddValue("Conditions", _conditions);

        }

        /// <summary>
        /// Create a deep copy of me
        /// </summary>
        /// <returns>A deep copy of me</returns>
        /// <remarks></remarks>
        public new CellNote CreateCopy()
        {
            CellNote newObject;

            newObject = (CellNote)MemberwiseClone();

            if (_conditions is not null)
            {
                newObject._conditions = _conditions.CreateCopy();
            }

            return newObject;
        }
    }

}
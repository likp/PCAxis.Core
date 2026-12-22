using System;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Class for holding a cell data note
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class DataNoteCell : NoteBase, System.Runtime.Serialization.ISerializable
    {


        #region Private fields


        private VariableValuePairs _conditions = new VariableValuePairs();

        #endregion

        #region Public properties
        /// <summary>
        /// A set of variable value pairs that makes a condition 
        /// for which cells is affected by the note
        /// </summary>
        /// <value>the coditions</value>
        /// <returns>the conditions</returns>
        /// <remarks></remarks>
        public VariableValuePairs Conditions
        {
            get
            {
                return _conditions;
            }
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public DataNoteCell()
        {

        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="cond">the condition of the note</param>
        /// <remarks></remarks>
        public DataNoteCell(VariableValuePairs cond)
        {
            _conditions = cond;
        }

        #endregion

        /// <summary>
        /// Create a deep copy of me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public new DataNoteCell CreateCopy()
        {
            DataNoteCell newObject;

            newObject = (DataNoteCell)MemberwiseClone();

            if (_conditions is not null)
            {
                newObject._conditions = _conditions.CreateCopy();
            }

            return newObject;
        }

        /// <summary>
        /// Constructor for custom serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        protected internal DataNoteCell(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            // MyBase.new(info, context)
            Text = info.GetString("Text");
            _conditions = (VariableValuePairs)info.GetValue("Conditions", typeof(VariableValuePairs));

        }

        /// <summary>
        /// Custom serializer
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            // MyBase.GetObjectData(info, context)
            info.AddValue("Text", Text);
            info.AddValue("Conditions", _conditions);

        }
    }
}
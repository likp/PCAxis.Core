using System;
using System.Collections.Generic;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// List of cell notes
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class CellNotes : List<CellNote>, System.Runtime.Serialization.ISerializable
    {


        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public CellNotes()
        {

        }

        /// <summary>
        /// Create deep copy of me
        /// </summary>
        /// <returns> Create deep copy of me</returns>
        /// <remarks></remarks>
        public CellNotes CreateCopy()
        {
            var newObject = new CellNotes();

            foreach (CellNote cn in this)
                newObject.Add(cn.CreateCopy());

            return newObject;
        }

        /// <summary>
        /// Constructor for custom serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        protected internal CellNotes(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            CellNote note;
            int c;
            c = info.GetInt32("NoOfCellNotes");

            for (int i = 1, loopTo = c; i <= loopTo; i++)
                note = (CellNote)info.GetValue("CellNote" + i, typeof(CellNote));

        }

        /// <summary>
        /// Custom serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            var c = default(int);
            info.AddValue("NoOfCellNotes", c);
            for (int i = 1, loopTo = c; i <= loopTo; i++)
                info.AddValue("CellNote" + i, this[i - 1]);
        }

    }
}
using System;
using System.Collections.Generic;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Class for holding cell data notes
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class DataNoteCells : List<DataNoteCell>, System.Runtime.Serialization.ISerializable
    {

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public DataNoteCells()
        {

        }

        /// <summary>
        /// Create deep copy of me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public DataNoteCells CreateCopy()
        {
            var newObject = new DataNoteCells();

            foreach (DataNoteCell dnc in this)
                newObject.Add(dnc.CreateCopy());

            return newObject;
        }

        /// <summary>
        /// Constructor for custom serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        protected internal DataNoteCells(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            DataNoteCell note;
            int c;
            c = info.GetInt32("NoOfDataNoteCells");

            for (int i = 1, loopTo = c; i <= loopTo; i++)
                note = (DataNoteCell)info.GetValue("DataNoteCell" + i, typeof(DataNoteCell));

        }

        /// <summary>
        /// Custom serializer
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            var c = default(int);
            info.AddValue("NoOfDataNoteCells", c);
            for (int i = 1, loopTo = c; i <= loopTo; i++)
                info.AddValue("DataNoteCell" + i, this[i - 1]);
        }
    }

}
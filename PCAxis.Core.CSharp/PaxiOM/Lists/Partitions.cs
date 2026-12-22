using System;
using System.Collections.Generic;

namespace PCAxis.Paxiom
{
    [Serializable()]
    public class Partitions : List<Partition>, System.Runtime.Serialization.ISerializable
    {

        public Partition FindByValues(int startIndex, int length)
        {
            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if (this[i].StartIndex == startIndex & this[i].Length == length)
                {
                    return this[i];
                }
            }

            return null;
        }

        /// <summary>
        /// Empty constructor
        /// </summary>
        /// <remarks></remarks>
        public Partitions()
        {

        }

        /// <summary>
        /// Constructor used by Serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        private Partitions(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            Partition p;
            int c;
            c = info.GetInt32("NoOfPartitions");
            for (int i = 1, loopTo = c; i <= loopTo; i++)
            {
                p = (Partition)info.GetValue("Partition" + i, typeof(Partition));
                Add(p);
            }
        }

        /// <summary>
        /// Functionality used by Serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            int c = Count;
            info.AddValue("NoOfPartitions", c);
            for (int i = 1, loopTo = c; i <= loopTo; i++)
                info.AddValue("Partition" + i, this[i - 1]);
        }

        /// <summary>
        /// Create a deep copy of Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public Partitions CreateCopy()
        {
            var newObject = new Partitions();

            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
                newObject.Add(this[i].CreateCopy());

            return newObject;
        }
    }
}
using System;
using System.Collections.Generic;

namespace PCAxis.Paxiom
{
    [Serializable()]
    public class HierarchyLevels : List<HierarchyLevel>, System.Runtime.Serialization.ISerializable
    {

        /// <summary>
        /// Empty constructor
        /// </summary>
        /// <remarks></remarks>
        public HierarchyLevels()
        {

        }

        /// <summary>
        /// Constructor used by Serialization
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        /// <remarks></remarks>
        private HierarchyLevels(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            HierarchyLevel h;
            int c;
            c = info.GetInt32("NoOfHierarchies");
            for (int i = 1, loopTo = c; i <= loopTo; i++)
            {
                h = (HierarchyLevel)info.GetValue("HierarchLevel" + i, typeof(HierarchyLevel));
                Add(h);
            }
        }

        /// <summary>
        /// Add object data to SerializationInfo
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            int c;
            c = Count;
            info.AddValue("NoOfHierarchies", c);
            for (int i = 1, loopTo = c; i <= loopTo; i++)
                info.AddValue("HierarchLevel" + i, this[i - 1]);
        }

        /// <summary>
        /// Create a deep copy of Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public HierarchyLevels CreateCopy()
        {
            var newObject = new HierarchyLevels();

            foreach (HierarchyLevel hl in this)
                newObject.Add(hl.CreateCopy());

            return newObject;
        }
    }

}
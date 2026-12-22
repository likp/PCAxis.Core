using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// List for storing extended properties
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class ExtendedPropertiesList : SerializableDictionary<string, string>, System.Runtime.Serialization.ISerializable
    {

        /// <summary>
        /// Empty Constructor
        /// </summary>
        /// <remarks></remarks>
        public ExtendedPropertiesList()
        {

        }

        /// <summary>
        /// Create a deep copy of me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public ExtendedPropertiesList CreateCopy()
        {
            var newObject = new ExtendedPropertiesList();

            foreach (KeyValuePair<string, string> kvp in this)
                newObject.Add(kvp.Key, kvp.Value);

            return newObject;
        }

        /// <summary>
        /// Constructor used by Serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        private ExtendedPropertiesList(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            int c;
            c = Conversions.ToInteger(info.GetValue("NoOfProperties", typeof(int)));
            if (c > 0)
            {
                var kd = new Dictionary<int, string>();
                string key;
                string value;

                // Reads all keys
                for (int i = 1, loopTo = c; i <= loopTo; i++)
                {
                    key = Conversions.ToString(info.GetValue("Key" + i, typeof(string)));
                    Add(key, null);
                    kd.Add(i, key);
                }

                // reads all values
                for (int i = 1, loopTo1 = c; i <= loopTo1; i++)
                {
                    value = Conversions.ToString(info.GetValue("Value" + i, typeof(string)));
                    this[kd[i]] = value;
                }
            }

        }

        /// <summary>
        /// Serialization functionality
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        public new void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            int c;
            c = Count;
            info.AddValue("NoOfProperties", c);
            int i;
            i = 0;
            foreach (string key in Keys)
            {
                i += 1;
                info.AddValue("Key" + i, key);
            }

            i = 0;
            foreach (string key in Keys)
            {
                i += 1;
                info.AddValue("Value" + i, this[key]);
            }
        }
    }
}
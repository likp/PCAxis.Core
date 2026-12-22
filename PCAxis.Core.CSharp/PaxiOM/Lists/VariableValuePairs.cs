using System;
using System.Collections.Generic;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// List of variable and value pairs
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class VariableValuePairs : List<VariableValuePair>, System.Runtime.Serialization.ISerializable
    {

        /// <summary>
        /// Looks for a VariableValuePair with the specified variable code
        /// </summary>
        /// <param name="variableCode">the variable code</param>
        /// <returns>
        /// The first instance of a VariableValuePair having the 
        /// variable code variableCode
        /// </returns>
        /// <remarks>
        /// If no VariableValuePair whit the given variable code then function
        /// will return Nothing/null
        /// </remarks>
        public VariableValuePair FindByVariableCode(string variableCode)
        {
            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if ((this[i].VariableCode ?? "") == (variableCode ?? ""))
                {
                    return this[i];
                }
            }

            return null;
        }

        public VariableValuePairs()
        {

        }

        protected internal VariableValuePairs(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            VariableValuePair pair;
            int c;
            c = info.GetInt32("NoOfPairs");
            for (int i = 1, loopTo = c; i <= loopTo; i++)
            {
                pair = (VariableValuePair)info.GetValue("Pair" + i, typeof(VariableValuePair));
                Add(pair);
            }
        }

        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            int c;
            c = Count;
            info.AddValue("NoOfPairs", c);
            for (int i = 1, loopTo = c; i <= loopTo; i++)
                info.AddValue("Pair" + i, this[i - 1]);
        }

        /// <summary>
        /// Create a Deep copy of Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public VariableValuePairs CreateCopy()
        {
            var newObject = new VariableValuePairs();

            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
                newObject.Add(this[i].CreateCopy());

            return newObject;
        }

        /// <summary>
        /// Class for comparing equality between VariableValuePairs-objects
        /// </summary>
        /// <remarks></remarks>
        public class EqualityComparer : IEqualityComparer<VariableValuePairs>
        {

            public bool Equals(VariableValuePairs x, VariableValuePairs y)
            {
                bool found;

                if (x.Count != y.Count)
                {
                    return false;
                }

                for (int i = 0, loopTo = x.Count - 1; i <= loopTo; i++)
                {
                    found = false;

                    for (int j = 0, loopTo1 = y.Count - 1; j <= loopTo1; j++)
                    {
                        if (x[i].VariableCode.Equals(y[j].VariableCode) & x[i].ValueCode.Equals(y[j].ValueCode))
                        {
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        return false;
                    }
                }

                return true;
            }

            public int GetHashCode(VariableValuePairs obj)
            {
                int hCode = 1;

                // Some algorithm to create a bucket as unique as possible...
                foreach (VariableValuePair x in obj)
                    hCode = hCode * x.VariableCode.Length * x.ValueCode.Length;
                return hCode.GetHashCode();
            }
        }

    }

}
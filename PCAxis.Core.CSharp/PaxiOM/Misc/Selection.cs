using System;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// A value selection for a variable
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class Selection
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="variableCode">The variable code for the selection</param>
        /// <remarks></remarks>
        public Selection(string variableCode)
        {
            _variableCode = variableCode;

        }

        private string _variableCode;
        /// <summary>
        /// The variable code that the selection applies to
        /// </summary>
        /// <value>the variable code</value>
        /// <returns>the variable code</returns>
        /// <remarks></remarks>
        public string VariableCode
        {
            get
            {
                return _variableCode;
            }
        }

        private System.Collections.Specialized.StringCollection _values = new System.Collections.Specialized.StringCollection();
        /// <summary>
        /// List of the value codes that is included in the selection
        /// </summary>
        /// <value>List of the value codes that is included in the selection</value>
        /// <returns>List of the value codes that is included in the selection</returns>
        /// <remarks></remarks>
        public System.Collections.Specialized.StringCollection ValueCodes
        {
            get
            {
                return _values;
            }
        }

        #region Helper functions

        /// <summary>
        /// Creates a selection for all the values for all the variables in meta
        /// </summary>
        /// <param name="meta">the metadata</param>
        /// <returns>A selection array</returns>
        /// <remarks></remarks>
        public static Selection[] SelectAll(PXMeta meta)
        {
            Selection[] s;
            s = new Selection[meta.Variables.Count];
            Variable v;
            for (int i = 0, loopTo = meta.Variables.Count - 1; i <= loopTo; i++)
            {
                v = meta.Variables[i];
                s[i] = new Selection(v.Code);
                for (int j = 0, loopTo1 = v.Values.Count - 1; j <= loopTo1; j++)
                    s[i].ValueCodes.Add(v.Values[j].Code);
            }
            return s;
        }

        /// <summary>
        /// Select all values for the variable
        /// </summary>
        /// <param name="variable">the variable</param>
        /// <returns>a selection object</returns>
        /// <remarks></remarks>
        public static Selection SelectAll(Variable variable)
        {
            Selection s;

            s = new Selection(variable.Code);
            for (int j = 0, loopTo = variable.Values.Count - 1; j <= loopTo; j++)
                s.ValueCodes.Add(variable.Values[j].Code);
            return s;
        }

        #endregion

    }

}
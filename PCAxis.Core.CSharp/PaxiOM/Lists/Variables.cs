using System;
using System.Collections.Generic;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// List of variables
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class Variables : List<Variable>, System.Runtime.Serialization.ISerializable
    {

        private PXMeta _meta;

        /// <summary>
        /// Add a variable to itself
        /// </summary>
        /// <param name="item">the variable to add</param>
        /// <remarks></remarks>
        public new void Add(Variable item)
        {
            base.Add(item);
            item.SetMeta(Meta);
        }

        /// <summary>
        /// Inserts a variable to itself into a specific position
        /// </summary>
        /// <param name="index">the index that the variable will be inserted to</param>
        /// <param name="item">the variabel the is inserted</param>
        /// <remarks></remarks>
        public new void Insert(int index, Variable item)
        {
            base.Insert(index, item);
            item.SetMeta(Meta);
        }

        /// <summary>
        /// Inserts a range of variables into a specific position
        /// </summary>
        /// <param name="index">index of the position</param>
        /// <param name="range">the variables that should be added</param>
        /// <remarks></remarks>
        public new void InsertRange(int index, IEnumerable<Variable> range)
        {
            base.InsertRange(index, range);
            foreach (Variable v in range)
                v.SetMeta(Meta);
        }

        /// <summary>
        /// Looks for the index of the variable having the Code equal to code
        /// </summary>
        /// <param name="code">the code</param>
        /// <returns>return the index of the variable</returns>
        /// <remarks>
        /// If no variable with code as Code is found then this function will return -1
        /// </remarks>
        public int GetIndexByCode(string code)
        {
            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if ((code ?? "") == (this[i].Code ?? ""))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Get a variable by code
        /// </summary>
        /// <param name="code">the code that the variable should have</param>
        /// <returns>a Variable</returns>
        /// <remarks>
        /// If no variable with code as Code is found then Nothing/null will be returned
        /// </remarks>
        public Variable GetByCode(string code)
        {
            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if ((code ?? "") == (this[i].Code ?? ""))
                {
                    return this[i];
                }
            }

            return null;
        }

        /// <summary>
        /// Searches in the current selected language scope for a variable with the Name
        /// equal to name and returns that.
        /// </summary>
        /// <param name="name">The name to look for</param>
        /// <returns>A Variable</returns>
        /// <remarks>
        /// If no variable with name as the Name is found then Nothing/null will be returned
        /// </remarks>
        public Variable GetByName(string name)
        {
            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if ((name ?? "") == (this[i].Name ?? ""))
                {
                    return this[i];
                }
            }

            return null;
        }

        /// <summary>
        /// Gets a variable by the variable name
        /// </summary>
        /// <param name="name">name of the variable</param>
        /// <param name="allLanguages">
        /// if it should search for the name in all the languages available
        /// </param>
        /// <returns>a variable</returns>
        /// <remarks>
        /// If no variable with name as the Name is found then Nothing/null will be returned
        /// </remarks>
        public Variable GetByName(string name, bool allLanguages)
        {
            // The current language is searched
            var @var = GetByName(name);
            if (!allLanguages)
            {
                return @var;
            }

            // If we have to continou the search for the variable in other languages
            if (@var is null)
            {
                int lc = 0;
                if (Count > 0)
                {
                    lc = this[0].m_name.Length - 1;
                }

                // Searches all langauages
                for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
                {
                    for (int j = 0, loopTo1 = lc; j <= loopTo1; j++)
                    {
                        if ((name ?? "") == (this[i].m_name[j] ?? ""))
                        {
                            return this[i];
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Gets a variable by the variable name
        /// </summary>
        /// <param name="name">name of the variable</param>
        /// <param name="languageIndex">
        /// a the index of the language index
        /// </param>
        /// <returns></returns>
        /// <remarks></remarks>
        public Variable GetByName(string name, int languageIndex)
        {
            int lc = 0;
            if (Count > 0)
            {
                lc = this[0].m_name.Length - 1;
            }

            // If no such language
            if (languageIndex > lc)
            {
                return null;
            }

            // Search in the specified language
            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if ((name ?? "") == (this[i].m_name[languageIndex] ?? ""))
                {
                    return this[i];
                }
            }

            return null;
        }

        public Variables()
        {

        }

        private Variables(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            Variable v;
            int c;
            c = info.GetInt32("NoOfVariables");
            for (int i = 1, loopTo = c; i <= loopTo; i++)
            {
                v = (Variable)info.GetValue("Variable" + i, typeof(Variable));
                Add(v);
            }
        }

        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            int c;
            c = Count;

            info.AddValue("NoOfVariables", c);
            for (int i = 1, loopTo = c; i <= loopTo; i++)
                info.AddValue("Variable" + i, this[i - 1]);
        }

        /// <summary>
        /// Is grouping applied to one or more of the variables
        /// </summary>
        /// <returns>True if at least one variabe has grouping applied to it, else false</returns>
        /// <remarks></remarks>
        public bool HasGroupingsApplied()
        {
            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if (this[i].CurrentGrouping is not null)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Create a deep copy of Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public Variables CreateCopy()
        {
            var newObject = new Variables();

            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
                newObject.Add(this[i].CreateCopyWithValues());

            newObject.SetMeta(null);

            return newObject;
        }

        protected internal void SetMeta(PXMeta meta)
        {
            _meta = meta;

            foreach (Variable variable in this)
                variable.SetMeta(meta);
        }

        /// <summary>
        /// The meta object that the list is attached to  
        /// </summary>
        /// <value>the meta object that the list is attached to </value>
        /// <returns>the meta object that the list is attached to </returns>
        /// <remarks></remarks>
        public PXMeta Meta
        {
            get
            {
                return _meta;
            }
        }
    }

}
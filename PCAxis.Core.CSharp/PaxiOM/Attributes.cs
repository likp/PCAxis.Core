using System;
using System.Collections.Generic;
using System.Linq;
using PCAxis.Paxiom.ClassAttributes;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Holds the attributes on cell level for the table
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class Attributes
    {

        #region Private fields
        protected internal int mLanguageIndex = 0;
        private List<string> _identities = new List<string>();
        [LanguageDependent()]
        private List<string>[] _names = new List<string>[1];
        private string[] _defaultAttributes = new string[1];
        private Dictionary<VariableValuePairs, string[]> _cellAttributes = new Dictionary<VariableValuePairs, string[]>(new VariableValuePairs.EqualityComparer());
        #endregion

        #region Public properties
        /// <summary>
        /// List of attribute identities
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public List<string> Identities
        {
            get
            {
                return _identities;
            }
        }

        /// <summary>
        /// List of attributes names
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public List<string> Names
        {
            get
            {
                return _names[mLanguageIndex];
            }
        }

        /// <summary>
        /// Dictionary containing all cell attributes
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public Dictionary<VariableValuePairs, string[]> CellAttributes
        {
            get
            {
                return _cellAttributes;
            }
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Create a deep copy of the Attributes object
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public Attributes CreateCopy()
        {
            Attributes newObject;

            newObject = (Attributes)MemberwiseClone();

            // Handle reference types

            // Handle identities
            newObject._identities = null;
            if (_identities is not null)
            {
                newObject._identities = new List<string>();
                foreach (string identity in _identities)
                    newObject._identities.Add(identity);
            }

            // Handle names
            newObject._names = null;
            if (_names is not null)
            {
                newObject._names = new List<string>[(_names.Count())];
                for (int i = 0, loopTo = _names.Count() - 1; i <= loopTo; i++)
                {
                    newObject._names[i] = new List<string>();
                    if (_names[i] is not null)
                    {
                        foreach (string name in _names[i])
                            newObject._names[i].Add(name);
                    }
                }
            }

            // Handle default attributes
            newObject._defaultAttributes = null;
            if (_defaultAttributes is not null)
            {
                newObject._defaultAttributes = new string[(_defaultAttributes.Count())];
                for (int i = 0, loopTo1 = _defaultAttributes.Count() - 1; i <= loopTo1; i++)
                    newObject._defaultAttributes[i] = _defaultAttributes[i];
            }

            // Handle cell attributes
            newObject._cellAttributes = null;
            if (_cellAttributes is not null)
            {
                newObject._cellAttributes = new Dictionary<VariableValuePairs, string[]>(new VariableValuePairs.EqualityComparer());
                foreach (KeyValuePair<VariableValuePairs, string[]> kvp in _cellAttributes)
                {
                    var key = kvp.Key.CreateCopy();
                    string[] val = new string[(kvp.Value.Count())];
                    for (int i = 0, loopTo2 = kvp.Value.Count() - 1; i <= loopTo2; i++)
                        val[i] = kvp.Value[i];
                    newObject._cellAttributes.Add(key, val);
                }
            }

            return newObject;
        }

        /// <summary>
        /// Add attribute name
        /// </summary>
        /// <param name="name">Attribute name</param>
        /// <remarks></remarks>
        public void AddName(string name)
        {
            if (_names[mLanguageIndex] is null)
            {
                _names[mLanguageIndex] = new List<string>();
            }

            _names[mLanguageIndex].Add(name);
        }

        /// <summary>
        /// Set the default attributes
        /// </summary>
        /// <param name="attributeValues">Collection of default attribute values</param>
        /// <returns>True if the operation completed successfully else false</returns>
        /// <remarks>
        /// Attribute identities must have been added before this call. 
        /// The number of default attribute values must equal the number of attribute identities
        /// </remarks>
        public bool SetDefaultAttributes(System.Collections.Specialized.StringCollection attributeValues)
        {
            if (_identities.Count == 0 | attributeValues.Count == 0 | _identities.Count != attributeValues.Count)
            {
                return false;
            }

            _defaultAttributes = new string[_identities.Count];

            for (int i = 0, loopTo = _identities.Count - 1; i <= loopTo; i++)
                _defaultAttributes[i] = attributeValues[i];

            return true;
        }

        /// <summary>
        /// Returns list with key-value pairs for the default attributes
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public List<KeyValuePair<string, string>> GetDefaultAttributes()
        {
            var lst = new List<KeyValuePair<string, string>>();
            KeyValuePair<string, string> attr;

            for (int i = 0, loopTo = _identities.Count - 1; i <= loopTo; i++)
            {
                attr = new KeyValuePair<string, string>(_names[mLanguageIndex][i], _defaultAttributes[i]);
                lst.Add(attr);
            }

            return lst;
        }

        #endregion

        #region Language stuff
        /// <summary>
        /// Set current language
        /// </summary>
        /// <param name="languageIndex">Index of the selected language</param>
        /// <remarks></remarks>
        protected internal void SetLanguage(int languageIndex)
        {
            mLanguageIndex = languageIndex;
        }

        /// <summary>
        /// Change the number of available languages
        /// </summary>
        /// <param name="size">Number of languages</param>
        /// <remarks></remarks>
        protected internal void ResizeLanguageVariables(int size)
        {
            Util.ResizeLanguageDependentFields(this, size);
        }

        /// <summary>
        /// Sets the current language as the default language of the model.
        /// </summary>
        /// <remarks>
        /// </remarks>
        protected internal void SetCurrentLanguageDefault()
        {
            if (mLanguageIndex > 0)
            {
                // Switch text values between current language and the old default language
                Util.SwitchLanguages(this, 0, mLanguageIndex);
            }
        }

        #endregion

    }

}
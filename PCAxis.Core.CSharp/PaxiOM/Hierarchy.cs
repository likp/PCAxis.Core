using System;
using System.Collections.Specialized;
using System.Linq;
using PCAxis.Paxiom.ClassAttributes;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Hirearchy
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class Hierarchy : System.Runtime.Serialization.ISerializable
    {

        protected internal int mLanguageIndex = 0;

        #region Private fields
        private int _openLevel;
        private int _levels = -1;
        [LanguageDependent()]
        private StringCollection[] _names;
        private HierarchyLevel _rootLevel;
        #endregion

        #region Public properties
        /// <summary>
        /// Number of hierarchies that should be opened by default
        /// </summary>
        /// <value>Number of hierarchies that should be opened by default</value>
        /// <returns>The number of hierarchies that should be opened by default</returns>
        /// <remarks></remarks>
        public int OpenLevel
        {
            get
            {
                return _openLevel;
            }
            set
            {
                _openLevel = value;
            }
        }

        /// <summary>
        /// The number of levels existing for a symmetrical tree
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks>Has the default value of -1 if the property is not set</remarks>
        public int Levels
        {
            get
            {
                return _levels;
            }
            set
            {
                _levels = value;
            }
        }

        /// <summary>
        /// Collection of names for the levels in a symmetrical tree
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public StringCollection Names
        {
            get
            {
                return _names[mLanguageIndex];
            }
            set
            {
                _names[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// Root level of the hierarchy
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public HierarchyLevel RootLevel
        {
            get
            {
                return _rootLevel;
            }
            set
            {
                _rootLevel = value;
            }
        }

        /// <summary>
        /// Check i there is a hierarchy
        /// </summary>
        /// <value>Check i there is a hierarchy</value>
        /// <returns>True if there is hierarchylevels defined</returns>
        /// <remarks></remarks>
        public bool IsHierarchy
        {
            get
            {
                if (_rootLevel is null)
                {
                    return false;
                }
                return true;
            }
        }

        #endregion

        #region Constructors
        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public Hierarchy()
        {
            _names = new StringCollection[1];
            _names[0] = new StringCollection();
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="internalBufferSize">Number of language the Hierarchy should be dimensioned for</param>
        /// <remarks></remarks>
        public Hierarchy(int internalBufferSize)
        {
            _names = new StringCollection[internalBufferSize + 1];
            for (int i = 0, loopTo = internalBufferSize; i <= loopTo; i++)
                _names[i] = new StringCollection();
        }
        #endregion

        /// <summary>
        /// Constructor used by Serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        private Hierarchy(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            _openLevel = info.GetInt32("OpenLevel");
            _levels = info.GetInt32("Levels");
            _names = (StringCollection[])info.GetValue("Names", typeof(StringCollection[]));
            _rootLevel = (HierarchyLevel)info.GetValue("RootLevel", typeof(HierarchyLevel));
        }

        /// <summary>
        /// Add object data to SerializationInfo
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            info.AddValue("OpenLevel", _openLevel);
            info.AddValue("Levels", _levels);
            info.AddValue("Names", _names);
            info.AddValue("RootLevel", _rootLevel);
        }

        /// <summary>
        /// Create a deep copy of Me
        /// </summary>
        /// <returns>A deep clone of it self.</returns>
        /// <remarks></remarks>
        public Hierarchy CreateCopy()
        {
            Hierarchy newObject;

            newObject = (Hierarchy)MemberwiseClone();

            newObject._names = null;
            if (_names is not null)
            {
                newObject._names = new StringCollection[(_names.Count())];
                for (int i = 0, loopTo = _names.Count() - 1; i <= loopTo; i++)
                {
                    newObject._names[i] = new StringCollection();
                    if (_names[i] is not null)
                    {
                        foreach (string name in _names[i])
                            newObject._names[i].Add(name);
                    }
                }
            }

            newObject._rootLevel = null;
            if (_rootLevel is not null)
            {
                newObject._rootLevel = _rootLevel.CreateCopy();
            }

            return newObject;
        }

        /// <summary>
        /// Clears the hierarchy
        /// </summary>
        /// <remarks></remarks>
        public void Clear()
        {
            _openLevel = 0;
            _levels = -1;
            _rootLevel = null;
            for (int i = 0, loopTo = _names.Count() - 1; i <= loopTo; i++)
                _names[i].Clear();
        }

        #region Language stuff

        protected internal void ResizeLanguageVariables(int size)
        {
            Util.ResizeLanguageDependentFields(this, size);
        }

        protected internal void SetLanguage(int languageIndex)
        {
            mLanguageIndex = languageIndex;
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
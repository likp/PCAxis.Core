using System.Linq;
using PCAxis.Paxiom.ClassAttributes;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Base class for other operations
    /// </summary>
    /// <remarks></remarks>
    public abstract class OperationsInfo
    {

        protected internal int mLanguageIndex = 0;
        protected string m_id;
        [LanguageDependent()]
        private string[] _name;

        /// <summary>
        /// The name
        /// </summary>
        /// <value>The name</value>
        /// <returns>The name</returns>
        /// <remarks></remarks>
        public string Name
        {
            get
            {
                return _name[mLanguageIndex];
            }
            set
            {
                _name[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The identity of the operation
        /// </summary>
        /// <value>The identity of the operation</value>
        /// <returns>The identity of the operation</returns>
        /// <remarks></remarks>
        public string ID
        {
            get
            {
                return m_id;
            }
            set
            {
                m_id = value;
            }
        }

        #region Language stuff

        /// <summary>
        /// Resizes language secific values
        /// </summary>
        /// <param name="size">number of languages</param>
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

        /// <summary>
        /// Sets the current language
        /// </summary>
        /// <param name="languageIndex"></param>
        /// <remarks></remarks>
        protected internal void SetLanguage(int languageIndex)
        {
            mLanguageIndex = languageIndex;
        }

        #endregion

        #region Constructors
        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public OperationsInfo()
        {
            _name = new string[1];

        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="id">identity of the operation</param>
        /// <remarks></remarks>
        public OperationsInfo(string id)
        {
            m_id = id;
            _name = new string[1];

        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="id">identity of the operation</param>
        /// <param name="internalBufferSize">number of languages</param>
        /// <remarks></remarks>
        public OperationsInfo(string id, int internalBufferSize)
        {
            _name = new string[internalBufferSize + 1];
            m_id = id;
        }

        #endregion

        /// <summary>
        /// Create a deep copy of Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public OperationsInfo CreateCopy()
        {
            OperationsInfo newObject;

            newObject = (OperationsInfo)MemberwiseClone();

            // Handle reference types
            newObject._name = new string[(_name.Count())];
            for (int i = 0, loopTo = _name.Count() - 1; i <= loopTo; i++)
                newObject._name[i] = _name[i];

            return newObject;
        }
    }

}
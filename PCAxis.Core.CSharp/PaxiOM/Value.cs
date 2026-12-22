using System;
using System.Linq;
using PCAxis.Paxiom.ClassAttributes;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Value class
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class Value : System.Runtime.Serialization.ISerializable
    {

        #region Private fields
        protected internal int mLanguageIndex = 0;
        private Variable _variable;
        [LanguageDependent()]
        private string[] mValue;
        private string mCode = null;
        private int mPrecision = -1;
        // Private mNotes As NoteCollection = Nothing
        [LanguageDependent()]
        private Notes[] mNotes;
        private ContInfo mContentInfo;
        private string mTimeValue;

        [LanguageDependent()]
        private string[] _datanote = new string[1];
        [LanguageDependent()]
        private string[] _metaId = new string[1];

        #endregion

        #region Language stuff

        protected internal void SetLanguage(int languageIndex)
        {
            mLanguageIndex = languageIndex;
            if (mContentInfo is not null)
            {
                mContentInfo.SetLanguage(languageIndex);
            }
        }

        protected internal void ResizeLanguageVariables(int size)
        {
            Util.ResizeLanguageDependentFields(this, size);

            if (mContentInfo is not null)
            {
                mContentInfo.ResizeLanguageVariables(size);
            }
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

                if (mContentInfo is not null)
                {
                    mContentInfo.SetCurrentLanguageDefault();
                }
            }
        }
        #endregion

        /// <summary>
        /// Set which variable the value belongs to
        /// </summary>
        /// <param name="variable">The variable</param>
        /// <remarks></remarks>
        protected internal void SetVariable(Variable variable)
        {
            _variable = variable;
        }

        #region Public Properties
        /// <summary>
        /// The variable that the value belongs to
        /// </summary>
        /// <value>The variable that the value belongs to</value>
        /// <returns>The variable that the value belongs to</returns>
        /// <remarks></remarks>
        public Variable Variable
        {
            get
            {
                return _variable;
            }
        }

        /// <summary>
        /// The name/value of the value
        /// </summary>
        /// <value>The name/value of the value</value>
        /// <returns>The name/value of the value</returns>
        /// <remarks></remarks>
        public string ValueString
        {
            get
            {
                return mValue[mLanguageIndex];
            }
            set
            {
                mValue[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string TimeValue
        {
            get
            {
                return mTimeValue;
            }
            set
            {
                mTimeValue = value;
            }
        }

        /// <summary>
        /// The code of the value
        /// </summary>
        /// <value>The code of the value</value>
        /// <returns>The code of the value</returns>
        /// <remarks>The code could be fictional and should then not be presisted</remarks>
        public string Code
        {
            get
            {
                return mCode;
            }
        }

        /// <summary>
        /// The precision
        /// </summary>
        /// <value>The precision</value>
        /// <returns>The precision</returns>
        /// <remarks></remarks>
        public int Precision
        {
            get
            {
                if (mPrecision < 0)
                {
                    return default;
                }
                return mPrecision;
            }
            set
            {
                if (value > -1 & value < 7)
                {
                    mPrecision = value;
                }
            }
        }

        /// <summary>
        /// List of valuenotes
        /// </summary>
        /// <value>List of valuenotes</value>
        /// <returns></returns>
        /// <remarks></remarks>
        public Notes Notes
        {
            get
            {
                if (mNotes is null)
                {
                    return null;
                }
                return mNotes[mLanguageIndex];
            }
        }

        /// <summary>
        /// Content info
        /// </summary>
        /// <value>the content info</value>
        /// <returns>the content info</returns>
        /// <remarks>This is only set when the values belongs to a content variable</remarks>
        public ContInfo ContentInfo
        {
            get
            {
                return mContentInfo;
            }
            set
            {
                mContentInfo = value;
            }
        }


        /// <summary>
        /// Returns Code, Value or combination of Code and Value depending on PresentationText (PRESTEXT)
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Text
        {
            get
            {
                if (_variable is null)
                {
                    return ValueString;
                }
                else
                {
                    switch (_variable.PresentationText)
                    {
                        case 0:
                            return Code;
                        case 1:
                            return ValueString;
                        case 2:
                            return Code + " " + ValueString;
                        case 3:
                            return ValueString + " " + Code;
                    }
                }
                return ValueString;
            }

        }

        /// <summary>
        /// Returns Code and Value.
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks>If codes are fictional only Value is returned</remarks>
        public string CodeAndValue
        {
            get
            {
                if (_variable is null)
                {
                    return ValueString;
                }
                else if (IsFictional())
                {
                    return ValueString;
                }
                else
                {
                    return Code + " " + ValueString;
                }
            }
        }

        /// <summary>
        /// Datanote is used to indicate that a note exist for the value
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Datanote
        {
            get
            {
                return _datanote[mLanguageIndex];
            }
            set
            {
                _datanote[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// A Metadata Id for the value
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string MetaId
        {
            get
            {
                return _metaId[mLanguageIndex];
            }
            set
            {
                _metaId[mLanguageIndex] = value;
            }
        }
        #endregion

        #region Has-functions

        /// <summary>
        /// Checks to see if a precision has been specified
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool HasPrecision()
        {
            if (mPrecision < 1)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Checks to see if the value have any notes.
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool HasNotes()
        {
            if (mNotes is null)
            {
                return false;
            }

            if (mNotes[mLanguageIndex] is null)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Checks to se if the value have any content info
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool HasContentInfo()
        {
            if (mContentInfo is null)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Checks is the value have any code
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool HasCode()
        {
            if (mCode is null)
            {
                return false;
            }

            return true;
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public Value()
        {
            mValue = new string[1];
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="value">value name</param>
        /// <remarks></remarks>
        public Value(string value)
        {
            mValue = new string[1];
            mValue[mLanguageIndex] = value;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="value">value name</param>
        /// <param name="internalBufferSize">
        /// a size of how many languages that should be allocated for
        /// </param>
        /// <remarks></remarks>
        public Value(string value, int internalBufferSize)
        {
            mValue = new string[internalBufferSize + 1];
            for (int i = 0, loopTo = internalBufferSize; i <= loopTo; i++)
                mValue[i] = value;
            _metaId = new string[internalBufferSize + 1];
            _datanote = new string[internalBufferSize + 1];
            // Me.mValue(mLanguageIndex) = value
        }

        #endregion

        #region Set functions

        /// <summary>
        /// sets the code
        /// </summary>
        /// <param name="code"></param>
        /// <remarks></remarks>
        protected internal void SetCode(string code)
        {
            mCode = code;
        }

        [Obsolete()]
        protected internal void SetPrecision(int p)
        {
            if (p > -1 & p < 7)
            {
                mPrecision = p;
            }
        }

        /// <summary>
        /// Adds a note to the value
        /// </summary>
        /// <param name="note">note to add to the Notes list of the value</param>
        /// <remarks>
        /// One should always use this function to add notes since this 
        /// function reassures that the Notes list is created.
        /// </remarks>
        public void AddNote(Note note)
        {
            if (mNotes is null)
            {
                // Me.mNotes = New NoteCollection
                mNotes = new Notes[mValue.Length];
            }

            if (mNotes[mLanguageIndex] is null)
            {
                mNotes[mLanguageIndex] = new Notes();
            }

            mNotes[mLanguageIndex].Add(note);
        }

        // TODO PETROS CHECK that the variable is a content variable
        /// <summary>
        /// sets the content info
        /// </summary>
        /// <param name="name">name of the property in contentinfo</param>
        /// <param name="value">the value</param>
        /// <remarks></remarks>
        protected internal void SetContentInfo(string name, string value)
        {
            if (mContentInfo is null)
            {
                mContentInfo = new ContInfo(mValue.Length - 1);
            }
            mContentInfo.SetProperty(name, value, mLanguageIndex);
        }

        #endregion

        #region Overrides
        public override string ToString()
        {
            // Return Me.mValue(mLanguageIndex)
            return Text;
        }
        #endregion

        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            info.AddValue("Value", mValue);
            info.AddValue("Code", mCode);
            info.AddValue("Precision", mPrecision);
            // info.AddValue("Selected", mSelected)
            info.AddValue("ContentInfo", mContentInfo);
            info.AddValue("Notes", mNotes);
        }

        private Value(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            mValue = (string[])info.GetValue("Value", typeof(string[]));
            mCode = info.GetString("Code");
            mPrecision = info.GetInt32("Precision");
            // mSelected = info.GetBoolean("Selected")
            mContentInfo = (ContInfo)info.GetValue("ContentInfo", typeof(ContInfo));
            mNotes = (Notes[])info.GetValue("Notes", typeof(Notes[]));
        }

        /// <summary>
        /// Create a deep copy of me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public ValueType CreateCopy()
        {
            ValueType newObject;
            newObject = (ValueType)MemberwiseClone();

            newObject.SetVariable(null);

            // Handle reference types
            newObject.mValue = null;
            if (mValue is not null)
            {
                newObject.mValue = new string[(mValue.Count())];
                for (int i = 0, loopTo = mValue.Count() - 1; i <= loopTo; i++)
                    newObject.mValue[i] = mValue[i];
            }

            newObject.mNotes = null;
            if (mNotes is not null)
            {
                newObject.mNotes = new Notes[(mNotes.Count())];
                for (int i = 0, loopTo1 = mNotes.Count() - 1; i <= loopTo1; i++)
                    newObject.mNotes[i] = mNotes[i];
            }

            newObject.ContentInfo = null;
            if (ContentInfo is not null)
            {
                newObject.ContentInfo = ContentInfo.CreateCopy();
            }

            return newObject;
        }

        /// <summary>
        /// Checks if the code is fictional
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        /// The value must belong to a Values list otherwise this 
        /// function assumes that the values are fictional
        /// </remarks>
        public bool IsFictional()
        {
            if (Variable is not null)
            {
                return Variable.Values.IsCodesFictional;
            }
            // Assume fictional if the value doesn�t belong to a variable
            return true;
        }

    }

}
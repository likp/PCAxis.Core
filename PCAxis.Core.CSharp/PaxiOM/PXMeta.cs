using System;
using System.Collections.Generic;
using System.Linq;
using PCAxis.Paxiom.ClassAttributes;
using PCAxis.Paxiom.Localization;
// Imports System.Windows.Forms

namespace PCAxis.Paxiom
{

    /// <summary>
    /// The metadata for a statistical cube.
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class PXMeta : System.Runtime.Serialization.ISerializable
    {



        #region Private fields

        protected internal int mLanguageIndex = 0;

        private PXModel _model;
        private string _charset;
        private string _matrix;
        private string _subjectCode;
        [LanguageDependent()]
        private string[] _subjectArea = new string[1];
        [LanguageDependent()]
        private string[] _contents = new string[1];
        private int _decimals = -1;
        [LanguageDependent()]
        private string[] _title = new string[1];
        [LanguageDependent()]
        private string[] _description = new string[1];
        private string _language;
        private string _axisVersion;
        private bool _aggregAllowed = true;
        private bool _autoOpen = false;
        private bool _descriptionDefault = false;
        private string _codePage;
        private string _creationDate;
        private bool _copyright;
        private int _showDecimals = -1;
        [LanguageDependent()]
        private string[] _source = new string[1];
        private int _confidential = 0;
        [LanguageDependent()]
        private string[] _database = new string[1];
        [LanguageDependent()]
        private string[] _infoFile = new string[1];
        private ContInfo _contentInfo;
        private string _updateFrequency;
        private string _nextUpdate;
        private string _PXServer;
        private string _directoryPath;
        [LanguageDependent()]
        private string[] _information = new string[1];
        [LanguageDependent()]
        private string[] _link = new string[1];
        [LanguageDependent()]
        private string[] _survey = new string[1];
        private string _tableID;
        private int _defaultGraph = int.MinValue;
        [LanguageDependent()]
        private string[] _dataNoteSum = new string[1];
        [LanguageDependent()]
        private Notes[] _notes = new Notes[1];
        private Variables _variables = new Variables();
        private Variables _heading = new Variables();
        private Variables _stub = new Variables();
        [LanguageDependent()]
        private CellNotes[] _cellNotes = new CellNotes[1];
        [LanguageDependent()]
        private DataNoteCells[] _dataNoteCells = new DataNoteCells[1];
        private Variable _contentVariable = null;
        private RoundingType _rounding = RoundingType.None;
        private string _synonyms;
        private string _currentLanguage;

        [LanguageDependent()]
        private string[] _dataSymbol1 = new string[1];
        [LanguageDependent()]
        private string[] _dataSymbol2 = new string[1];
        [LanguageDependent()]
        private string[] _dataSymbol3 = new string[1];
        [LanguageDependent()]
        private string[] _dataSymbol4 = new string[1];
        [LanguageDependent()]
        private string[] _dataSymbol5 = new string[1];
        [LanguageDependent()]
        private string[] _dataSymbol6 = new string[1];
        [LanguageDependent()]
        private string[] _dataSymbol7 = new string[1];
        [LanguageDependent()]
        private string[] _dataSymbolNIL = new string[1];
        [LanguageDependent()]
        private string[] _dataSymbolSum = new string[1];

        private string _mainTable;

        private ExtendedPropertiesList _extendedProperties = new ExtendedPropertiesList();

        private Dictionary<string, int> mLanguages = new Dictionary<string, int>();
        private bool _officialStatistics = false;
        private Attributes _attributes = new Attributes();

        private string _preferredLanguage = null;

        private string _firstPublished;
        [LanguageDependent()]
        private string[] _datanote = new string[1];
        [LanguageDependent()]
        private string[] _metaId = new string[1];

        #endregion

        #region Public properties
        /// <summary>
        /// The model that the metadata belongs to
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Model
        {
            get
            {
                return _model;
            }
        }

        /// <summary>
        ///   preferred Charset
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Charset
        {
            get
            {
                return _charset;
            }
            set
            {
                _charset = value;
            }
        }

        /// <summary>
        /// The Matrix name
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Matrix
        {
            get
            {
                return _matrix;
            }
            set
            {
                _matrix = value;
            }
        }

        /// <summary>
        /// The subject code
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string SubjectCode
        {
            get
            {
                return _subjectCode;
            }
            set
            {
                _subjectCode = value;
            }
        }

        /// <summary>
        /// The subject area
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string SubjectArea
        {
            get
            {
                return _subjectArea[mLanguageIndex];
            }
            set
            {
                _subjectArea[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The contents
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Contents
        {
            get
            {
                return _contents[mLanguageIndex];
            }
            set
            {
                _contents[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The number of decimals
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int Decimals
        {
            get
            {
                return _decimals;
            }
            set
            {
                _decimals = value;
            }
        }

        /// <summary>
        /// The title of the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Title
        {
            get
            {
                return _title[mLanguageIndex];
            }
            set
            {
                _title[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The description of the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Description
        {
            get
            {
                return _description[mLanguageIndex];
            }
            set
            {
                _description[mLanguageIndex] = value;
            }
        }


        /// <summary>
        /// The PC-Axis version
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string AxisVersion
        {
            get
            {
                return _axisVersion;
            }
            set
            {
                _axisVersion = value;
            }
        }

        /// <summary>
        /// If aggregations are allowed do be done to the data in the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool AggregAllowed
        {
            get
            {
                return _aggregAllowed;
            }
            set
            {
                _aggregAllowed = value;
            }
        }

        /// <summary>
        /// If the cube should automaticlly be opend
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool AutoOpen
        {
            get
            {
                return _autoOpen;
            }
            set
            {
                _autoOpen = value;
            }
        }

        /// <summary>
        /// The description defalut
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool DescriptionDefault
        {
            get
            {
                return _descriptionDefault;
            }
            set
            {
                _descriptionDefault = value;
            }
        }

        /// <summary>
        /// The preferred codepage to use when storing the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string CodePage
        {
            get
            {
                return _codePage;
            }
            set
            {
                _codePage = value;
            }
        }

        /// <summary>
        /// Creation date
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string CreationDate
        {
            get
            {
                return _creationDate;
            }
            set
            {
                _creationDate = value;
            }
        }

        /// <summary>
        /// Preferred number of decimals that should be used 
        /// when displaying the measurs of the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int ShowDecimals
        {
            get
            {
                return _showDecimals;
            }
            set
            {
                _showDecimals = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool Copyright
        {
            get
            {
                return _copyright;
            }
            set
            {
                _copyright = value;
            }
        }

        /// <summary>
        /// Source of the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Source
        {
            get
            {
                return _source[mLanguageIndex];
            }
            set
            {
                _source[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int Confidential
        {
            get
            {
                return _confidential;
            }
            set
            {
                _confidential = value;
            }
        }

        /// <summary>
        /// The database
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Database
        {
            get
            {
                return _database[mLanguageIndex];
            }
            set
            {
                _database[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// Aditional information file location
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string InfoFile
        {
            get
            {
                return _infoFile[mLanguageIndex];
            }
            set
            {
                _infoFile[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// Variables that are placed in the stub of the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public Variables Stub
        {
            get
            {
                return _stub;
            }
        }


        /// <summary>
        /// List of variables that are placed in the heading of the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public Variables Heading
        {
            get
            {
                return _heading;
            }
        }

        /// <summary>
        /// A list of all variables of the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public Variables Variables
        {
            get
            {
                return _variables;
            }
        }

        /// <summary>
        /// Content information of the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public ContInfo ContentInfo
        {
            get
            {
                return _contentInfo;
            }
            set
            {
                _contentInfo = value;
            }
        }

        /// <summary>
        /// Notes for the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public Notes Notes
        {
            get
            {
                if (_notes[mLanguageIndex] is null)
                {
                    _notes[mLanguageIndex] = new Notes();
                }
                return _notes[mLanguageIndex];
            }
        }

        /// <summary>
        /// Notes for individual measures
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public CellNotes CellNotes
        {
            get
            {
                if (_cellNotes[mLanguageIndex] is null)
                {
                    _cellNotes[mLanguageIndex] = new CellNotes();
                }
                return _cellNotes[mLanguageIndex];
            }
        }

        /// <summary>
        /// Data notes of individual measures that will be displayed when 
        /// the measures are displayed
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public DataNoteCells DataNoteCells
        {
            get
            {
                if (_dataNoteCells[mLanguageIndex] is null)
                {
                    _dataNoteCells[mLanguageIndex] = new DataNoteCells();
                }
                return _dataNoteCells[mLanguageIndex];
            }
        }

        // TODO Serialization fix
        /// <summary>
        /// The content variable of the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public Variable ContentVariable
        {
            get
            {
                return _contentVariable;
            }
            set
            {
                _contentVariable = value;
            }
        }

        /// <summary>
        /// The data symbols to use for NPM 1
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string DataSymbol1
        {
            get
            {
                // If _dataSymbol1(mLanguageIndex) Is Nothing Then
                // Return Settings.DataSymbols.Symbol(1)
                // End If
                return _dataSymbol1[mLanguageIndex];
            }
            set
            {
                _dataSymbol1[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The data symbols to use for NPM 2
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string DataSymbol2
        {
            get
            {
                // If _dataSymbol2(mLanguageIndex) Is Nothing Then
                // Return Settings.DataSymbols.Symbol(2)
                // End If
                return _dataSymbol2[mLanguageIndex];
            }
            set
            {
                _dataSymbol2[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The data symbols to use for NPM 3
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string DataSymbol3
        {
            get
            {
                // If _dataSymbol3(mLanguageIndex) Is Nothing Then
                // Return Settings.DataSymbols.Symbol(3)
                // End If
                return _dataSymbol3[mLanguageIndex];
            }
            set
            {
                _dataSymbol3[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The data symbols to use for NPM 4
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string DataSymbol4
        {
            get
            {
                // If _dataSymbol4(mLanguageIndex) Is Nothing Then
                // Return Settings.DataSymbols.Symbol(4)
                // End If
                return _dataSymbol4[mLanguageIndex];
            }
            set
            {
                _dataSymbol4[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The data symbols to use for NPM 5
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string DataSymbol5
        {
            get
            {
                // If _dataSymbol5(mLanguageIndex) Is Nothing Then
                // Return Settings.DataSymbols.Symbol(5)
                // End If
                return _dataSymbol5[mLanguageIndex];
            }
            set
            {
                _dataSymbol5[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The data symbols to use for NPM 6
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string DataSymbol6
        {
            get
            {
                // If _dataSymbol6(mLanguageIndex) Is Nothing Then
                // Return Settings.DataSymbols.Symbol(6)
                // End If
                return _dataSymbol6[mLanguageIndex];
            }
            set
            {
                _dataSymbol6[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The data symbols to use for NPM 7
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string DataSymbol7
        {
            get
            {
                // If _dataSymbol7(mLanguageIndex) Is Nothing Then
                // Return Settings.DataSymbols.Symbol(7)
                // End If
                return _dataSymbol7[mLanguageIndex];
            }
            set
            {
                _dataSymbol7[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The data symbols to use for NIL values
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string DataSymbolNIL
        {
            get
            {
                // If _dataSymbolNIL(mLanguageIndex) Is Nothing Then
                // Return Settings.DataSymbols.SymbolNIL
                // End If
                return _dataSymbolNIL[mLanguageIndex];
            }
            set
            {
                _dataSymbolNIL[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The data symbols to use for sum NPM values
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string DataSymbolSum
        {
            get
            {
                return _dataSymbolSum[mLanguageIndex];
            }
            set
            {
                _dataSymbolSum[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// The cubes updated frequency
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string UpdateFrequency
        {
            get
            {
                return _updateFrequency;
            }
            set
            {
                _updateFrequency = value;
            }
        }

        /// <summary>
        /// Next update 
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string NextUpdate
        {
            get
            {
                return _nextUpdate;
            }
            set
            {
                _nextUpdate = value;
            }
        }


        /// <summary>
        /// PXServer
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string PXServer
        {
            get
            {
                return _PXServer;
            }
            set
            {
                _PXServer = value;
            }
        }

        /// <summary>
        /// Directory path
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string DirectoryPath
        {
            get
            {
                return _directoryPath;
            }
            set
            {
                _directoryPath = value;
            }
        }

        /// <summary>
        /// Extra information
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Information
        {
            get
            {
                return _information[mLanguageIndex];
            }
            set
            {
                _information[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// Link to more infromation
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Link
        {
            get
            {
                return _link[mLanguageIndex];
            }
            set
            {
                _link[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// Survey
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Survey
        {
            get
            {
                return _survey[mLanguageIndex];
            }
            set
            {
                _survey[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// Table ID
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string TableID
        {
            get
            {
                return _tableID;
            }
            set
            {
                _tableID = value;
            }
        }

        /// <summary>
        /// Default graph
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int DefaultGraph
        {
            get
            {
                return _defaultGraph;
            }
            set
            {
                if (value > 0 & value < 11)
                {
                    _defaultGraph = value;
                }
            }
        }

        /// <summary>
        /// Data note sum
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string DataNoteSum
        {
            get
            {
                return _dataNoteSum[mLanguageIndex];
            }
            set
            {
                _dataNoteSum[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// Which rounding rule that should be applied when doing calculations on the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public RoundingType Rounding
        {
            get
            {
                return _rounding;
            }
            set
            {
                _rounding = value;
            }
        }

        /// <summary>
        /// Extended properties of the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public ExtendedPropertiesList ExtendedProperties
        {
            get
            {
                return _extendedProperties;
            }
        }

        /// <summary>
        /// Synomnyms 
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Synonyms
        {
            get
            {
                return _synonyms;
            }
            set
            {
                _synonyms = value;
            }
        }

        /// <summary>
        /// Identifies a SQL table
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string MainTable
        {
            get
            {
                return _mainTable;
            }
            set
            {
                _mainTable = value;
            }
        }

        /// <summary>
        /// If data is official statistics or not
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool OfficialStatistics
        {
            get
            {
                return _officialStatistics;
            }
            set
            {
                _officialStatistics = value;
            }
        }

        /// <summary>
        /// The attributes at cell level 
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public Attributes Attributes
        {
            get
            {
                return _attributes;
            }
        }

        /// <summary>
        /// The date when the data cube was first published in the format CCYYMMDD hh:mm.
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string FirstPublished
        {
            get
            {
                return _firstPublished;
            }
            set
            {
                _firstPublished = value;
            }
        }

        /// <summary>
        /// Datanote is used to indicate that a note exist for the table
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
        /// A Metadata Id for the table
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

        #region Language stuff
        /// <summary>
        /// The default language
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Language
        {
            get
            {
                return _language;
            }
            set
            {
                _language = value;
                _preferredLanguage = value;
                string key = value.ToLower();
                if (mLanguages.ContainsKey(key))
                {
                    mLanguages[key] = 0;
                }
                else
                {
                    // DefaultLaguage hav alway pos 0 in the Language matix
                    mLanguages.Add(key, 0);
                }
            }
        }

        /// <summary>
        /// The current language
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string CurrentLanguage
        {
            get
            {
                if (_currentLanguage is null)
                {
                    _currentLanguage = _language;
                }

                return _currentLanguage;
            }
        }

        /// <summary>
        /// Language index of the currently selected language
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int CurrentLanguageIndex
        {
            get
            {
                return mLanguageIndex;
            }
        }

        /// <summary>
        /// Number of available languages
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int NumberOfLanguages
        {
            get
            {
                return _LanguageCount;
            }
        }

        /// <summary>
        /// Changes the current language
        /// </summary>
        /// <param name="language">name of the language</param>
        /// <remarks>
        /// If the language do not exist then the language will 
        /// be set to the default language
        /// </remarks>
        public void SetLanguage(string language)
        {
            int index = GetLanguageIndex(language);
            SetLanguage(index);
        }

        /// <summary>
        /// Set the language by the language index
        /// </summary>
        /// <param name="languageIndex"></param>
        /// <remarks></remarks>
        public void SetLanguage(int languageIndex)
        {
            if (languageIndex >= _LanguageCount)
            {
                throw new IndexOutOfRangeException("Language do not exisist");
            }

            if (mLanguageIndex != languageIndex)
            {
                mLanguageIndex = languageIndex;

                for (int i = 0, loopTo = _variables.Count - 1; i <= loopTo; i++)
                    _variables[i].SetLanguage(languageIndex);

                if (_contentInfo is not null)
                {
                    _contentInfo.SetLanguage(languageIndex);
                }

                if (_attributes is not null)
                {
                    _attributes.SetLanguage(languageIndex);
                }

                // Set CurrentLanguage
                foreach (KeyValuePair<string, int> kvp in mLanguages)
                {
                    if (!kvp.Key.Equals("default"))
                    {
                        if (languageIndex == kvp.Value)
                        {
                            _currentLanguage = kvp.Key;
                            break;
                        }
                    }
                }
            }
        }


        /// <summary>
        /// Gets the index of the language specified.
        /// </summary>
        /// <returns>
        /// The index of the specified language. If the language dosn't exisit 
        /// the index of the default language will be returned.
        /// </returns>
        public int GetLanguageIndex(string language)
        {
            if (language is null)
            {
                return 0;
            }
            string lang = language.ToLower();

            if (mLanguages.ContainsKey(lang))
            {
                return mLanguages[lang];
            }

            // Return the default language if the language dosen't exist
            return 0;
        }

        /// <summary>
        /// returns all available languages for the cube
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public string[] GetAllLanguages()
        {

            // Test if multilingual
            if (_LanguageCount == 1)
            {
                return null;
            }

            var langs = new string[_LanguageCount];

            int i = 0;
            string lang = _language.ToLower();
            foreach (string key in mLanguages.Keys)
            {
                // Remove the default language
                if (key != "default")
                {
                    langs[i] = key;
                    i += 1;
                }
            }
            return langs;
        }

        /// <summary>
        /// Checks if the specified language exisit in the model
        /// </summary>
        /// <returns>
        /// Returns True if the specified language exist otherwise it returns False.
        /// </returns>
        public bool HasLanguage(string language)
        {
            if (language is null)
            {
                return true;
            }
            return mLanguages.ContainsKey(language.ToLower());
        }

        private int _LanguageCount = 1;

        /// <summary>
        /// Adds a language to the model
        /// </summary>
        /// <returns>
        /// Returns the index of the added language.
        /// </returns>
        /// <remark>
        /// If the language already exisit in the model then the existing index will be returned
        /// </remark>
        public int AddLanguage(string language)
        {
            string lang = language.ToLower();
            if (mLanguages.ContainsKey(lang))
            {
                return mLanguages[lang];
            }

            mLanguages.Add(lang, _LanguageCount);
            _LanguageCount += 1;
            ResizeLanguageVariables();
            return mLanguages[lang];
        }

        /// <summary>
        /// Adds languages to the model
        /// </summary>
        /// <returns>
        /// Returns the number of languages added
        /// </returns>
        public int AddLanguages(string[] languages)
        {
            string lang;
            int newLangCount = 0;

            for (int i = 0, loopTo = languages.Length - 1; i <= loopTo; i++)
            {
                lang = languages[i].ToLower();
                if (!mLanguages.ContainsKey(lang))
                {
                    // Add the new language
                    mLanguages.Add(lang, _LanguageCount);
                    _LanguageCount += 1;

                    newLangCount += 1;
                }
            }

            // if any laguages has been added resize the arrays
            if (newLangCount != 0)
            {
                ResizeLanguageVariables();
            }

            return newLangCount;
        }

        // Resizes the language dependent variables internal arrays
        protected void ResizeLanguageVariables()
        {
            Util.ResizeLanguageDependentFields(this, _LanguageCount);

            for (int i = 0, loopTo = _variables.Count - 1; i <= loopTo; i++)
                _variables[i].ResizeLanguageVariables(_LanguageCount);

            if (_contentInfo is not null)
            {
                _contentInfo.ResizeLanguageVariables(_LanguageCount);
            }

            if (_attributes is not null)
            {
                _attributes.ResizeLanguageVariables(_LanguageCount);
            }
        }


        /// <summary>
        /// Sets the current language as the default language of the model.
        /// </summary>
        /// <remarks>
        /// </remarks>
        public void SetCurrentLanguageDefault()
        {
            if (mLanguageIndex > 0)
            {
                // Switch index values between current language and the old default language
                mLanguages[_language] = mLanguageIndex;
                mLanguages[_currentLanguage] = 0;

                _language = _currentLanguage;

                // Switch text values between current language and the old default language
                Util.SwitchLanguages(this, 0, mLanguageIndex);

                for (int i = 0, loopTo = _variables.Count - 1; i <= loopTo; i++)
                    _variables[i].SetCurrentLanguageDefault();

                if (_contentInfo is not null)
                {
                    _contentInfo.SetCurrentLanguageDefault();
                }

                if (_attributes is not null)
                {
                    _attributes.SetCurrentLanguageDefault();
                }
            }
        }

        /// <summary>
        /// Deletes all languages except the current language from the model
        /// </summary>
        /// <remarks></remarks>
        public void DeleteAllLanguagesExceptCurrent()
        {
            var deleteList = new List<string>();

            SetCurrentLanguageDefault();

            // Find languages to delete
            foreach (KeyValuePair<string, int> kvp in mLanguages)
            {
                if ((kvp.Key ?? "") != (_currentLanguage ?? "") & kvp.Key.ToLower() != "default")
                {
                    deleteList.Add(kvp.Key);
                }
            }

            // Delete the languages
            foreach (string lang in deleteList)
                mLanguages.Remove(lang);

            _LanguageCount = 1;

            SetLanguage(0);
            ResizeLanguageVariables();
        }

        public void SetPreferredLanguage(string language)
        {
            _preferredLanguage = language;
            if (HasLanguage(language))
            {
                SetLanguage(language);
            }
        }

        public string GetPreferredLanguage()
        {
            return _preferredLanguage;
        }

        #endregion

        #region Count functions

        public int GetRowLength()
        {
            int length = 1;

            foreach (Variable v in _heading)
                length *= v.Values.Count;

            return length;
        }

        public int GetRowCount()
        {
            int count = 1;

            foreach (Variable v in _stub)
                count *= v.Values.Count;

            return count;
        }

        #endregion

        /// <summary>
        /// Creates the title for all languages in the current model.
        /// </summary>
        /// <remarks></remarks>
        public void CreateTitle()
        {
            string strBy = "";
            string strAnd = "";
            System.Text.StringBuilder title;
            string[] langs;
            int langIndex = 0;
            int oldCurrentLanguageIndex;
            var resourcemanager = PxResourceManager.GetResourceManager();

            var vars = new List<Variable>();

            if (Settings.Metadata.OmitContentsVariableInTitle)
            {
                foreach (Variable @var in Variables)
                {
                    if (!@var.IsContentVariable)
                    {
                        // Add all variables except the content variable
                        vars.Add(@var);
                    }
                }
            }
            else
            {
                foreach (Variable @var in Variables)
                {
                    if (!(Settings.Metadata.RemoveSingleContent && @var.IsContentVariable && @var.Values.Count == 1))
                    {
                        // Add all variables except the content variable if it only contains one value
                        vars.Add(@var);
                    }
                }
            }

            // Remember current language
            oldCurrentLanguageIndex = CurrentLanguageIndex;

            if (resourcemanager is not null)
            {
                langs = GetAllLanguages();

                if (langs is null)
                {
                    // Only default language exists - Add it to langs
                    langs = new string[1];
                    langs[0] = Language;
                }

                foreach (string lang in langs)
                {
                    // Get localized strings
                    strBy = resourcemanager.GetString("PxcMetaTitleBy", lang);
                    strAnd = resourcemanager.GetString("PxcMetaTitleAnd", lang);

                    // Change language on variables
                    foreach (Variable @var in vars)
                        @var.SetLanguage(langIndex);

                    // Build the title
                    title = new System.Text.StringBuilder(_contents[langIndex]);
                    title.Append(" " + strBy + " ");

                    for (int i = 0, loopTo = vars.Count - 3; i <= loopTo; i++)
                    {
                        title.Append(vars[i].Name);
                        title.Append(", ");
                    }
                    if (vars.Count > 1)
                    {
                        title.Append(vars[vars.Count - 2].Name);
                        title.Append(" " + strAnd + " ");
                        title.Append(vars[vars.Count - 1].Name);
                    }
                    else
                    {
                        title.Append(vars[vars.Count - 1].Name);
                    }
                    // Set title
                    _title[langIndex] = title.ToString();

                    langIndex = langIndex + 1;
                }

                // Restore to the selected language
                foreach (Variable @var in vars)
                    @var.SetLanguage(oldCurrentLanguageIndex);
            }
        }

        /// <summary>
        /// Gets the localized variablename for sortvariable ($$SORT)
        /// </summary>
        /// <param name="language">Actual language</param>
        /// <returns>The localized name of sortvariable</returns>
        /// <remarks>If language is nothing the defaultlanguage of the model is used</remarks>
        public string GetLocalizedSortVariableName(string language)
        {
            string name = "Sortvar";
            var resourcemanager = PxResourceManager.GetResourceManager();

            if (string.IsNullOrEmpty(language))
            {
                language = Language;
            }

            name = resourcemanager.GetString("PxcSortVariable", language);

            return name;
        }

        /// <summary>
        /// Adds a variable to the metadata
        /// </summary>
        /// <param name="variable">the variable to add</param>
        /// <remarks>Alway use this method to add variable because this will add the in the rigth collections</remarks>
        public void AddVariable(Variable variable)
        {
            if (variable.Placement == PlacementType.Heading)
            {
                Heading.Add(variable);
            }
            else
            {
                Stub.Add(variable);
            }

            BuildVariablesCollection();

            variable.SetMeta(this);
        }

        /// <summary>
        /// Inserts a variable into the metadata
        /// </summary>
        /// <param name="index">index to place the variable</param>
        /// <param name="variable">the variable to insert</param>
        /// <remarks>
        /// Always use this method to insert the variable into the 
        /// metadata since this method will place it in the rigth 
        /// collections and set the variables Meta property. 
        /// The index parameter is dependent of the placement of the variable. 
        /// </remarks>
        public void InsertVariable(int index, Variable variable)
        {
            if (variable.Placement == PlacementType.Heading)
            {
                Heading.Insert(index, variable);
            }
            else
            {
                Stub.Insert(index, variable);
            }

            BuildVariablesCollection();

            variable.SetMeta(this);
        }

        /// <summary>
        /// Removes a variable from the metadata
        /// </summary>
        /// <param name="variable">the variable to remove</param>
        /// <remarks>
        /// Always use this function to remove variables from the metadata since
        /// this method will remove the variable from all the rigth collection and 
        /// remove the Meta refrence of the variable
        /// </remarks>
        public void RemoveVariable(Variable variable)
        {
            if (variable.Placement == PlacementType.Heading)
            {
                Heading.Remove(variable);
            }
            else
            {
                Stub.Remove(variable);
            }

            BuildVariablesCollection();

            variable.SetMeta(null);
        }

        /// <summary>
        /// Create a deep copy of the PXMeta object
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXMeta CreateCopy()
        {
            PXMeta newObject;

            newObject = (PXMeta)MemberwiseClone();

            newObject.SetModel(null);

            // Handle reference types

            // Handle SubjectArea
            newObject._subjectArea = null;
            if (_subjectArea is not null)
            {
                newObject._subjectArea = new string[(_subjectArea.Count())];
                for (int i = 0, loopTo = _subjectArea.Count() - 1; i <= loopTo; i++)
                    newObject._subjectArea[i] = _subjectArea[i];
            }

            // Handle Contents
            newObject._contents = null;
            if (_contents is not null)
            {
                newObject._contents = new string[(_contents.Count())];
                for (int i = 0, loopTo1 = _contents.Count() - 1; i <= loopTo1; i++)
                    newObject._contents[i] = _contents[i];
            }

            // Handle title
            newObject._title = null;
            if (_title is not null)
            {
                newObject._title = new string[(_title.Count())];
                for (int i = 0, loopTo2 = _title.Count() - 1; i <= loopTo2; i++)
                    newObject._title[i] = _title[i];
            }

            // Handle Description
            newObject._description = null;
            if (_description is not null)
            {
                newObject._description = new string[(_description.Count())];
                for (int i = 0, loopTo3 = _description.Count() - 1; i <= loopTo3; i++)
                    newObject._description[i] = _description[i];
            }

            // Handle Source
            newObject._source = null;
            if (_source is not null)
            {
                newObject._source = new string[(_source.Count())];
                for (int i = 0, loopTo4 = _source.Count() - 1; i <= loopTo4; i++)
                    newObject._source[i] = _source[i];
            }

            // Handle Database
            newObject._database = null;
            if (_database is not null)
            {
                newObject._database = new string[(_database.Count())];
                for (int i = 0, loopTo5 = _database.Count() - 1; i <= loopTo5; i++)
                    newObject._database[i] = _database[i];
            }

            // Handle InfoFile
            newObject._infoFile = null;
            if (_infoFile is not null)
            {
                newObject._infoFile = new string[(_infoFile.Count())];
                for (int i = 0, loopTo6 = _infoFile.Count() - 1; i <= loopTo6; i++)
                    newObject._infoFile[i] = _infoFile[i];
            }

            // Handle ContentInfo
            newObject._contentInfo = null;
            if (_contentInfo is not null)
            {
                newObject._contentInfo = _contentInfo.CreateCopy();
            }

            // Handle Information
            newObject._information = null;
            if (_information is not null)
            {
                newObject._information = new string[(_information.Count())];
                for (int i = 0, loopTo7 = _information.Count() - 1; i <= loopTo7; i++)
                    newObject._information[i] = _information[i];
            }

            // Handle Link
            newObject._link = null;
            if (_link is not null)
            {
                newObject._link = new string[(_link.Count())];
                for (int i = 0, loopTo8 = _link.Count() - 1; i <= loopTo8; i++)
                    newObject._link[i] = _link[i];
            }

            // Handle Survey
            newObject._survey = null;
            if (_survey is not null)
            {
                newObject._survey = new string[(_survey.Count())];
                for (int i = 0, loopTo9 = _survey.Count() - 1; i <= loopTo9; i++)
                    newObject._survey[i] = _survey[i];
            }

            // Handle DataNoteSum
            newObject._dataNoteSum = null;
            if (_dataNoteSum is not null)
            {
                newObject._dataNoteSum = new string[(_dataNoteSum.Count())];
                for (int i = 0, loopTo10 = _dataNoteSum.Count() - 1; i <= loopTo10; i++)
                    newObject._dataNoteSum[i] = _dataNoteSum[i];
            }

            // Handle Notes
            newObject._notes = null;
            if (_notes is not null)
            {
                newObject._notes = new Notes[(_notes.Count())];
                for (int i = 0, loopTo11 = _notes.Count() - 1; i <= loopTo11; i++)
                {
                    if (_notes[i] is not null)
                    {
                        newObject._notes[i] = _notes[i].CreateCopy();
                    }
                }
            }

            // Handle Variable collections
            newObject._heading = Heading.CreateCopy(); // New Variables ' 
            newObject._heading.SetMeta(newObject);
            newObject._stub = Stub.CreateCopy(); // New Variables ' 
            newObject._stub.SetMeta(newObject);
            newObject._variables = new Variables();
            newObject.BuildVariablesCollection();
            newObject._variables.SetMeta(newObject);

            // Handle CellNotes
            newObject._cellNotes = null;
            if (_cellNotes is not null)
            {
                newObject._cellNotes = new CellNotes[(_cellNotes.Count())];
                for (int i = 0, loopTo12 = _cellNotes.Count() - 1; i <= loopTo12; i++)
                {
                    if (_cellNotes[i] is not null)
                    {
                        newObject._cellNotes[i] = _cellNotes[i].CreateCopy();
                    }
                }
            }

            // Handle DataNoteCells
            newObject._dataNoteCells = null;
            if (_dataNoteCells is not null)
            {
                newObject._dataNoteCells = new DataNoteCells[(_dataNoteCells.Count())];
                for (int i = 0, loopTo13 = _dataNoteCells.Count() - 1; i <= loopTo13; i++)
                {
                    if (_dataNoteCells[i] is not null)
                    {
                        newObject._dataNoteCells[i] = _dataNoteCells[i].CreateCopy();
                    }
                }
            }

            // Handle ContentVariable
            newObject._contentVariable = null;
            if (_contentVariable is not null)
            {
                newObject.SetContentVariable();
            }

            // Handle DataSymbol Arrays
            newObject._dataSymbol1 = null;
            if (_dataSymbol1 is not null)
            {
                newObject._dataSymbol1 = new string[(_dataSymbol1.Count())];
                for (int i = 0, loopTo14 = _dataSymbol1.Count() - 1; i <= loopTo14; i++)
                    newObject._dataSymbol1[i] = _dataSymbol1[i];
            }
            newObject._dataSymbol2 = null;
            if (_dataSymbol2 is not null)
            {
                newObject._dataSymbol2 = new string[(_dataSymbol2.Count())];
                for (int i = 0, loopTo15 = _dataSymbol2.Count() - 1; i <= loopTo15; i++)
                    newObject._dataSymbol2[i] = _dataSymbol2[i];
            }
            newObject._dataSymbol3 = null;
            if (_dataSymbol3 is not null)
            {
                newObject._dataSymbol3 = new string[(_dataSymbol3.Count())];
                for (int i = 0, loopTo16 = _dataSymbol3.Count() - 1; i <= loopTo16; i++)
                    newObject._dataSymbol3[i] = _dataSymbol3[i];
            }
            newObject._dataSymbol4 = null;
            if (_dataSymbol4 is not null)
            {
                newObject._dataSymbol4 = new string[(_dataSymbol4.Count())];
                for (int i = 0, loopTo17 = _dataSymbol4.Count() - 1; i <= loopTo17; i++)
                    newObject._dataSymbol4[i] = _dataSymbol4[i];
            }
            newObject._dataSymbol5 = null;
            if (_dataSymbol5 is not null)
            {
                newObject._dataSymbol5 = new string[(_dataSymbol5.Count())];
                for (int i = 0, loopTo18 = _dataSymbol5.Count() - 1; i <= loopTo18; i++)
                    newObject._dataSymbol5[i] = _dataSymbol5[i];
            }
            newObject._dataSymbol6 = null;
            if (_dataSymbol6 is not null)
            {
                newObject._dataSymbol6 = new string[(_dataSymbol6.Count())];
                for (int i = 0, loopTo19 = _dataSymbol6.Count() - 1; i <= loopTo19; i++)
                    newObject._dataSymbol6[i] = _dataSymbol6[i];
            }
            newObject._dataSymbol7 = null;
            if (_dataSymbol7 is not null)
            {
                newObject._dataSymbol7 = new string[(_dataSymbol7.Count())];
                for (int i = 0, loopTo20 = _dataSymbol7.Count() - 1; i <= loopTo20; i++)
                    newObject._dataSymbol7[i] = _dataSymbol7[i];
            }
            newObject._dataSymbolNIL = null;
            if (_dataSymbolNIL is not null)
            {
                newObject._dataSymbolNIL = new string[(_dataSymbolNIL.Count())];
                for (int i = 0, loopTo21 = _dataSymbolNIL.Count() - 1; i <= loopTo21; i++)
                    newObject._dataSymbolNIL[i] = _dataSymbolNIL[i];
            }
            newObject._dataSymbolSum = null;
            if (_dataSymbolSum is not null)
            {
                newObject._dataSymbolSum = new string[(_dataSymbolSum.Count())];
                for (int i = 0, loopTo22 = _dataSymbolSum.Count() - 1; i <= loopTo22; i++)
                    newObject._dataSymbolSum[i] = _dataSymbolSum[i];
            }

            // End DataSymbol Arrays

            // Handle ExtendedProperties
            newObject._extendedProperties = null;
            if (_extendedProperties is not null)
            {
                newObject._extendedProperties = _extendedProperties.CreateCopy();
            }

            // Handle Languages
            newObject.mLanguages = null;
            if (mLanguages is not null)
            {
                newObject.mLanguages = new Dictionary<string, int>();
                foreach (KeyValuePair<string, int> kvp in mLanguages)
                    newObject.mLanguages.Add(kvp.Key, kvp.Value);
            }

            // Handle Attributes
            newObject._attributes = null;
            if (_attributes is not null)
            {
                newObject._attributes = _attributes.CreateCopy();
            }

            return newObject;
        }

        // Public Sub CopyVariablesTo(ByRef newMeta As PXMeta)

        // End Sub
        // Public Sub CopyHeadingTo(ByRef newMeta As PXMeta)

        // End Sub
        // Public Sub CopyStubTo(ByRef newMeta As PXMeta)

        // End Sub

        /// <summary>
        /// Copy My CellNotes into parameter Meta object
        /// </summary>
        /// <param name="newMeta"></param>
        /// <remarks></remarks>
        public void CopyCellNotesTo(ref PXMeta newMeta)
        {
            VariableValuePair oldVariableValuePair;
            VariableValuePairs newVariableValuePairs;
            Variable newVariable;

            if (newMeta.Variables.Count == 0)
            {
                throw new PXException("New PXMeta does not have any Variables. CopyCellNotes aborted.");
            }

            for (int i = 0, loopTo = CellNotes.Count - 1; i <= loopTo; i++)
            {
                newVariableValuePairs = new VariableValuePairs();
                for (int j = 0, loopTo1 = CellNotes[i].Conditions.Count - 1; j <= loopTo1; j++)
                {
                    oldVariableValuePair = CellNotes[i].Conditions[j];
                    newVariable = newMeta.Variables.GetByCode(oldVariableValuePair.VariableCode);
                    if (newVariable is not null)
                    {
                        // Variable was there, now check the value
                        if (newVariable.Values.GetByCode(oldVariableValuePair.ValueCode) is not null)
                        {
                            newVariableValuePairs.Add(new VariableValuePair(oldVariableValuePair.VariableCode, oldVariableValuePair.ValueCode));
                        }
                    }
                }
                newMeta.CellNotes.Add(new CellNote(newVariableValuePairs));
            }
        }
        /// <summary>
        /// Copy My DataNoteCells into parameter Meta object
        /// </summary>
        /// <param name="newMeta"></param>
        /// <remarks></remarks>
        public void CopyDataNoteCellsTo(ref PXMeta newMeta)
        {
            VariableValuePair oldVariableValuePair;
            VariableValuePairs newVariableValuePairs;
            Variable newVariable;

            if (newMeta.Variables.Count == 0)
            {
                throw new PXException("New PXMeta does not have any Variables. CopyDataNoteCells aborted.");
            }

            for (int i = 0, loopTo = DataNoteCells.Count - 1; i <= loopTo; i++)
            {
                newVariableValuePairs = new VariableValuePairs();
                for (int j = 0, loopTo1 = DataNoteCells[i].Conditions.Count - 1; j <= loopTo1; j++)
                {
                    oldVariableValuePair = DataNoteCells[i].Conditions[j];
                    newVariable = newMeta.Variables.GetByCode(oldVariableValuePair.VariableCode);
                    if (newVariable is not null)
                    {
                        // Variable was there, now check the value
                        if (newVariable.Values.GetByCode(oldVariableValuePair.ValueCode) is not null)
                        {
                            newVariableValuePairs.Add(new VariableValuePair(oldVariableValuePair.VariableCode, oldVariableValuePair.ValueCode));
                        }
                    }
                }
                newMeta.DataNoteCells.Add(new DataNoteCell(newVariableValuePairs));
            }
        }
        /// <summary>
        /// Copy My ContentInfo into parameter Meta object
        /// </summary>
        /// <param name="newMeta"></param>
        /// <remarks></remarks>
        public void CopyContentInfoTo(ref PXMeta newMeta)
        {
            if (ContentInfo is not null)
            {
                newMeta.ContentInfo = ContentInfo.CreateCopy();
            }
        }
        // ''' <summary>
        // ''' Copy My ExtendedProperties into parameter Meta object
        // ''' </summary>
        // ''' <param name="newMeta"></param>
        // ''' <remarks></remarks>
        // Public Sub CopyExtendedPropertiesTo(ByRef newMeta As PXMeta)
        // With newMeta.ExtendedProperties
        // For Each kvp As Collections.Generic.KeyValuePair(Of String, String) In Me.ExtendedProperties
        // .Add(kvp.Key, kvp.Value)
        // Next
        // End With
        // End Sub
        /// <summary>
        /// Copy My Notes into parameter Meta object
        /// </summary>
        /// <param name="newMeta"></param>
        /// <remarks></remarks>
        public void CopyNotesTo(ref PXMeta newMeta)
        {
            if (Notes.Count > 0)
            {
                foreach (Note note in Notes)
                    newMeta.Notes.Add(new Note(note.Text, note.Type, note.Mandantory));
            }
        }

        /// <summary>
        /// Sets the content variable
        /// </summary>
        /// <remarks></remarks>
        private void SetContentVariable()
        {
            ContentVariable = null;
            foreach (Variable variable in Variables)
            {
                if (variable.IsContentVariable)
                {
                    ContentVariable = variable;
                    break;
                }
            }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public PXMeta()
        {
            _variables.SetMeta(this);
            _stub.SetMeta(this);
            _heading.SetMeta(this);
            _dataSymbolSum[mLanguageIndex] = ""; // "#SUM"
            mLanguages.Add("default", 0);
            _notes[0] = new Notes();
        }


        #region Helper fuctions
        /// <summary>
        /// Gets all mandantory notes
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public string GetAllMandantoryNotes()
        {
            var notes = _notes[mLanguageIndex];
            Variable @var;
            ValueType val;
            var sb = new System.Text.StringBuilder();

            // Adds all table notes
            if (notes is not null)
            {
                for (int i = 0, loopTo = notes.Count - 1; i <= loopTo; i++)
                {
                    if (notes[i].Mandantory)
                    {
                        sb.Append(notes[i].Text);
                        sb.Append(ControlChars.CrLf);
                        sb.Append(ControlChars.CrLf);
                    }
                }
            }

            // Adds all Variable notes
            for (int i = 0, loopTo1 = _variables.Count - 1; i <= loopTo1; i++)
            {
                @var = _variables[i];
                notes = @var.Notes;
                if (notes is not null)
                {
                    for (int j = 0, loopTo2 = notes.Count - 1; j <= loopTo2; j++)
                    {
                        if (notes[j].Mandantory)
                        {
                            sb.Append(@var.Name);
                            sb.Append(ControlChars.CrLf);
                            sb.Append(notes[j].Text);
                            sb.Append(ControlChars.CrLf);
                            sb.Append(ControlChars.CrLf);
                        }
                    }
                }
            }

            // Adds all Value notes
            for (int i = 0, loopTo3 = _variables.Count - 1; i <= loopTo3; i++)
            {
                @var = _variables[i];
                for (int j = 0, loopTo4 = @var.Values.Count - 1; j <= loopTo4; j++)
                {
                    val = @var.Values[j];
                    notes = val.Notes;
                    if (notes is not null)
                    {
                        for (int k = 0, loopTo5 = notes.Count - 1; k <= loopTo5; k++)
                        {
                            if (notes[k].Mandantory)
                            {
                                sb.Append(@var.Name);
                                sb.Append("=");
                                sb.Append(val.ValueString);
                                sb.Append(ControlChars.CrLf);
                                sb.Append(notes[k].Text);
                                sb.Append(ControlChars.CrLf);
                                sb.Append(ControlChars.CrLf);
                            }
                        }
                    }
                }
            }

            return sb.ToString();
        }

        public string GetAllNotes(InformationLevelType infoLevel)
        {
            var notes = _notes[mLanguageIndex];
            Variable @var;
            ValueType val;
            var sb = new System.Text.StringBuilder();

            // Add all table notes
            if (notes is not null)
            {
                for (int i = 0, loopTo = notes.Count - 1; i <= loopTo; i++)
                {
                    if (notes[i].Mandantory & infoLevel == InformationLevelType.MandantoryFootnotesOnly | infoLevel > InformationLevelType.MandantoryFootnotesOnly)
                    {
                        sb.Append(notes[i].Text);
                        sb.Append(ControlChars.CrLf);
                        sb.Append(ControlChars.CrLf);
                    }
                }
            }

            // Add all Variable notes
            for (int i = 0, loopTo1 = _variables.Count - 1; i <= loopTo1; i++)
            {
                @var = _variables[i];
                notes = @var.Notes;
                if (notes is not null)
                {
                    for (int j = 0, loopTo2 = notes.Count - 1; j <= loopTo2; j++)
                    {
                        if (notes[j].Mandantory & infoLevel == InformationLevelType.MandantoryFootnotesOnly | infoLevel > InformationLevelType.MandantoryFootnotesOnly)
                        {
                            sb.Append(@var.Name);
                            sb.Append(ControlChars.CrLf);
                            sb.Append(notes[j].Text);
                            sb.Append(ControlChars.CrLf);
                            sb.Append(ControlChars.CrLf);
                        }
                    }
                }
            }

            // Add all Value notes
            for (int i = 0, loopTo3 = _variables.Count - 1; i <= loopTo3; i++)
            {
                @var = _variables[i];
                for (int j = 0, loopTo4 = @var.Values.Count - 1; j <= loopTo4; j++)
                {
                    val = @var.Values[j];
                    notes = val.Notes;
                    if (notes is not null)
                    {
                        for (int k = 0, loopTo5 = notes.Count - 1; k <= loopTo5; k++)
                        {
                            if (notes[k].Mandantory & infoLevel == InformationLevelType.MandantoryFootnotesOnly | infoLevel > InformationLevelType.MandantoryFootnotesOnly)
                            {
                                sb.Append(@var.Name);
                                sb.Append("=");
                                sb.Append(val.ValueString);
                                sb.Append(ControlChars.CrLf);
                                sb.Append(notes[k].Text);
                                sb.Append(ControlChars.CrLf);
                                sb.Append(ControlChars.CrLf);
                            }
                        }
                    }
                }
            }

            // Add all cellnotes
            CellNote cn;
            VariableValuePair vvp;
            for (int i = 0, loopTo6 = CellNotes.Count - 1; i <= loopTo6; i++)
            {
                cn = CellNotes[i];
                if (cn.Mandatory & infoLevel == InformationLevelType.MandantoryFootnotesOnly | infoLevel > InformationLevelType.MandantoryFootnotesOnly)
                {
                    for (int j = 0, loopTo7 = cn.Conditions.Count - 1; j <= loopTo7; j++)
                    {
                        vvp = cn.Conditions[j];
                        @var = _variables.GetByCode(vvp.VariableCode);
                        val = @var.Values.GetByCode(vvp.ValueCode);
                        sb.Append(@var.Name);
                        sb.Append("=");
                        sb.Append(val.ValueString);
                        sb.Append(":");
                        sb.Append(ControlChars.CrLf);
                    }
                    sb.Append(cn.Text);
                    sb.Append(ControlChars.CrLf);
                    sb.Append(ControlChars.CrLf);
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// translates symbols constants to symbols strings
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public string GetDataSymbol(double value)
        {
            switch (value)
            {
                case PXConstant.DATASYMBOL_1:
                    return DataSymbol1;
                case PXConstant.DATASYMBOL_2:
                    return DataSymbol2;
                case PXConstant.DATASYMBOL_3:
                    return DataSymbol3;
                case PXConstant.DATASYMBOL_4:
                    return DataSymbol4;
                case PXConstant.DATASYMBOL_5:
                    return DataSymbol5;
                case PXConstant.DATASYMBOL_6:
                    return DataSymbol6;
                case PXConstant.DATASYMBOL_7:
                    return DataSymbol7;
                case PXConstant.DATASYMBOL_NIL:
                    return DataSymbolNIL;
                default:
                    return value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        #endregion

        private PXMeta(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            Variables vars;

            _variables.SetMeta(this);
            _stub.SetMeta(this);
            _heading.SetMeta(this);
            _charset = info.GetString("Charset");
            _matrix = info.GetString("Matrix");
            _subjectCode = info.GetString("SubjectCode");
            _subjectArea = (string[])info.GetValue("SubjectArea", typeof(string[]));
            _contents = (string[])info.GetValue("Contents", typeof(string[]));
            _decimals = info.GetInt32("Decimals");
            _title = (string[])info.GetValue("Title", typeof(string[]));
            _description = (string[])info.GetValue("Description", typeof(string[]));
            _language = info.GetString("Language");
            _axisVersion = info.GetString("AxisVersion");
            _aggregAllowed = info.GetBoolean("AggregAllowed");
            _autoOpen = info.GetBoolean("AutoOpen");
            _descriptionDefault = info.GetBoolean("DescriptionDefault");
            _codePage = info.GetString("CodePage");
            _creationDate = info.GetString("CreationDate");
            _copyright = info.GetBoolean("Copyright");
            _showDecimals = info.GetInt32("ShowDecimals");
            _source = (string[])info.GetValue("Source", typeof(string[]));
            _confidential = info.GetInt32("Confidential");
            _database = (string[])info.GetValue("Database", typeof(string[]));
            _infoFile = (string[])info.GetValue("InfoFile", typeof(string[]));
            _contentInfo = (ContInfo)info.GetValue("ContentInfo", typeof(ContInfo));
            _updateFrequency = info.GetString("UpdateFrequency");
            _nextUpdate = info.GetString("NextUpdate");
            _PXServer = info.GetString("PXServer");
            _directoryPath = info.GetString("DirectoryPath");
            _information = (string[])info.GetValue("Information", typeof(string[]));
            _link = (string[])info.GetValue("Link", typeof(string[]));
            _survey = (string[])info.GetValue("Survey", typeof(string[]));
            _tableID = info.GetString("TableID");
            _defaultGraph = info.GetInt32("DefaultGraph");
            _dataNoteSum = (string[])info.GetValue("DataNoteSum", typeof(string[]));
            _notes = (Notes[])info.GetValue("Notes", typeof(Notes[]));
            _cellNotes = (CellNotes[])info.GetValue("CellNotes", typeof(CellNotes[]));
            _dataNoteCells = (DataNoteCells[])info.GetValue("DataNoteCells", typeof(DataNoteCells[]));
            _dataSymbol1 = (string[])info.GetValue("DataSymbol1", typeof(string[]));
            _dataSymbol2 = (string[])info.GetValue("DataSymbol2", typeof(string[]));
            _dataSymbol3 = (string[])info.GetValue("DataSymbol3", typeof(string[]));
            _dataSymbol4 = (string[])info.GetValue("DataSymbol4", typeof(string[]));
            _dataSymbol5 = (string[])info.GetValue("DataSymbol5", typeof(string[]));
            _dataSymbol6 = (string[])info.GetValue("DataSymbol6", typeof(string[]));
            _dataSymbol7 = (string[])info.GetValue("DataSymbol7", typeof(string[]));
            _dataSymbolNIL = (string[])info.GetValue("DataSymbolNIL", typeof(string[]));
            _dataSymbolSum = (string[])info.GetValue("DataSymbolSum", typeof(string[]));

            vars = (Variables)info.GetValue("Variables", typeof(Variables));

            Variable v;
            for (int i = 0, loopTo = vars.Count - 1; i <= loopTo; i++)
            {
                v = vars[i];
                if (v.IsContentVariable)
                {
                    _contentVariable = v;
                }

                AddVariable(v);
            }
        }

        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            info.AddValue("Charset", _charset);
            info.AddValue("Matrix", _matrix);
            info.AddValue("SubjectCode", _subjectCode);
            info.AddValue("SubjectArea", _subjectArea); // array
            info.AddValue("Contents", _contents); // array
            info.AddValue("Decimals", _decimals);
            info.AddValue("Title", _title); // array
            info.AddValue("Description", _description); // array
            info.AddValue("Language", _language);
            info.AddValue("AxisVersion", _axisVersion);
            info.AddValue("AggregAllowed", _aggregAllowed);
            info.AddValue("AutoOpen", _autoOpen);
            info.AddValue("DescriptionDefault", _descriptionDefault);
            info.AddValue("CodePage", _codePage);
            info.AddValue("CreationDate", _creationDate);
            info.AddValue("Copyright", _copyright);
            info.AddValue("ShowDecimals", _showDecimals);
            info.AddValue("Source", _source); // array
            info.AddValue("Confidential", _confidential);
            info.AddValue("Database", _database); // array
            info.AddValue("InfoFile", _infoFile); // array
            info.AddValue("ContentInfo", _contentInfo);
            info.AddValue("UpdateFrequency", _updateFrequency);
            info.AddValue("NextUpdate", _nextUpdate);
            info.AddValue("PXServer", _PXServer);
            info.AddValue("DirectoryPath", _directoryPath);
            info.AddValue("Information", _information); // array
            info.AddValue("Link", _link); // array
            info.AddValue("Survey", _survey); // array
            info.AddValue("TableID", _tableID);
            info.AddValue("DefaultGraph", _defaultGraph);
            info.AddValue("DataNoteSum", _dataNoteSum);
            info.AddValue("Notes", _notes); // array
            info.AddValue("CellNotes", _cellNotes); // array
            info.AddValue("DataNoteCells", _dataNoteCells);
            info.AddValue("DataSymbol1", _dataSymbol1); // array
            info.AddValue("DataSymbol2", _dataSymbol2); // array
            info.AddValue("DataSymbol3", _dataSymbol3); // array
            info.AddValue("DataSymbol4", _dataSymbol4); // array
            info.AddValue("DataSymbol5", _dataSymbol5); // array
            info.AddValue("DataSymbol6", _dataSymbol6); // array
            info.AddValue("DataSymbol7", _dataSymbol7); // array
            info.AddValue("DataSymbolNIL", _dataSymbolNIL); // array
            info.AddValue("DataSymbolSum", _dataSymbolSum); // array
            info.AddValue("Variables", _variables);

        }

        /// <summary>
        /// Sync the Variables collection with Stub and Heading
        /// </summary>
        /// <remarks></remarks>
        public void BuildVariablesCollection()
        {
            Variables.Clear();
            for (int i = 0, loopTo = Stub.Count - 1; i <= loopTo; i++)
                Variables.Add(Stub[i]);

            for (int i = 0, loopTo1 = Heading.Count - 1; i <= loopTo1; i++)
                Variables.Add(Heading[i]);
        }

        /// <summary>
        /// Validate and Prune My objects
        /// </summary>
        /// <remarks></remarks>
        public void Prune()
        {

            PruneCellNotes();
            PruneDataNoteCells();
            PruneCellAttributes();

            // Checks if the content variable only has one value and if so removes the variable
            // and changes the contents
            if (Settings.Metadata.RemoveSingleContent)
            {
                if (ContentVariable is not null)
                {
                    if (ContentVariable.Values.Count == 1)
                    {
                        PruneSingleContent();
                        RemoveVariable(ContentVariable);
                        ContentVariable = null;
                        CreateTitle();
                    }
                }
            }

        }

        /// <summary>
        /// Remove unwanted cellnotes
        /// </summary>
        /// <remarks></remarks>
        private void PruneCellNotes()
        {
            bool doRemove;
            Variable checkVar;
            int languageIndex = mLanguageIndex; // Remember selected language

            // Remove cellnotes for each language
            for (int lang = 0, loopTo = _LanguageCount - 1; lang <= loopTo; lang++)
            {
                mLanguageIndex = lang;

                // Validate CellNotes - if Variable or Value is missing, remove the CellNote
                for (int j = CellNotes.Count - 1; j >= 0; j -= 1)
                {
                    doRemove = false;
                    for (int i = CellNotes[j].Conditions.Count - 1; i >= 0; i -= 1)
                    {
                        // Check the variable for existance
                        checkVar = Variables.GetByCode(CellNotes[j].Conditions[i].VariableCode);
                        // Check the variable
                        if (checkVar is null)
                        {
                            doRemove = true;
                            break;
                        }
                        // Check the value
                        else if (checkVar.Values.GetByCode(CellNotes[j].Conditions[i].ValueCode) is null)
                        {
                            doRemove = true;
                            break;
                        }
                    }
                    if (doRemove)
                    {
                        CellNotes.RemoveAt(j);
                    }
                }
            }

            // Restore to the selected language
            mLanguageIndex = languageIndex;
        }

        /// <summary>
        /// Remove unwanted datanotecells
        /// </summary>
        /// <remarks></remarks>
        private void PruneDataNoteCells()
        {
            bool doRemove;
            Variable checkVar;
            int languageIndex = mLanguageIndex; // Remember selected language

            // Remove datanotecells for each language
            for (int lang = 0, loopTo = _LanguageCount - 1; lang <= loopTo; lang++)
            {
                mLanguageIndex = lang;

                // Validate DataNoteCells - if Variable or Value is missing, remove the CellNote
                for (int j = DataNoteCells.Count - 1; j >= 0; j -= 1)
                {
                    doRemove = false;
                    for (int i = DataNoteCells[j].Conditions.Count - 1; i >= 0; i -= 1)
                    {
                        // Check the variable for existance
                        checkVar = Variables.GetByCode(DataNoteCells[j].Conditions[i].VariableCode);
                        // Check the variable
                        if (checkVar is null)
                        {
                            doRemove = true;
                            break;
                        }
                        // Check the value
                        else if (checkVar.Values.GetByCode(DataNoteCells[j].Conditions[i].ValueCode) is null)
                        {
                            doRemove = true;
                            break;
                        }
                    }

                    if (doRemove)
                    {
                        DataNoteCells.RemoveAt(j);
                    }
                }
            }

            // Restore to the selected language
            mLanguageIndex = languageIndex;
        }

        /// <summary>
        /// Remove unwanted cell attributes
        /// </summary>
        /// <remarks></remarks>
        private void PruneCellAttributes()
        {
            Variable checkVar;

            // List with cell attributes to delete
            var deleteList = new List<VariableValuePairs>();

            // Validate attributes at cell level - if Variable or Value is missing, remove the cell attribute
            foreach (KeyValuePair<VariableValuePairs, string[]> kvp in Attributes.CellAttributes)
            {
                foreach (VariableValuePair vvp in kvp.Key)
                {
                    // Check variable
                    checkVar = Variables.GetByCode(vvp.VariableCode);

                    if (checkVar is null)
                    {
                        deleteList.Add(kvp.Key);
                        break;
                    }
                    // Check value
                    else if (checkVar.Values.GetByCode(vvp.ValueCode) is null)
                    {
                        deleteList.Add(kvp.Key);
                        break;
                    }
                }
            }

            // Delete unwanted cell attributes...
            foreach (VariableValuePairs vvp in deleteList)
                Attributes.CellAttributes.Remove(vvp);
        }

        /// <summary>
        /// Move and remove information from the content variable
        /// </summary>
        /// <remarks></remarks>
        private void PruneSingleContent()
        {
            int languageIndex = mLanguageIndex; // Remember selected language

            // Copy (overwrite existing) contentinfo from content variable to PXMeta
            if (ContentVariable.Values[0].ContentInfo is not null)
            {
                ContentInfo = ContentVariable.Values[0].ContentInfo;
            }

            // Do for each language
            for (int lang = 0, loopTo = _LanguageCount - 1; lang <= loopTo; lang++)
            {
                SetLanguage(lang);

                // Setting the contents for each language
                if (string.IsNullOrEmpty(Contents))
                {
                    Contents = ContentVariable.Values[0].ValueString;
                }

                // Copy valuenotes from content variable to PXMeta
                if (ContentVariable.Values[0].HasNotes())
                {
                    foreach (Note n in ContentVariable.Values[0].Notes)
                    {
                        n.Type = NoteType.Table;
                        Notes.Add(n);
                    }
                }

                // Copy notes from content variable to PXMeta
                if (ContentVariable.HasNotes())
                {
                    foreach (Note n in ContentVariable.Notes)
                    {
                        n.Type = NoteType.Table;
                        Notes.Add(n);
                    }
                }

                // Remove Datanotes that belongs to the content variable
                for (int i = DataNoteCells.Count - 1; i >= 0; i -= 1)
                {
                    var datanote = DataNoteCells[i];
                    for (int j = datanote.Conditions.Count - 1; j >= 0; j -= 1)
                    {
                        var condition = datanote.Conditions[j];
                        if (condition.VariableCode.Equals(ContentVariable.Code))
                        {
                            if (condition.ValueCode.Equals(ContentVariable.Values[0].Code))
                            {
                                datanote.Conditions.Remove(condition);
                            }
                            else
                            {
                                DataNoteCells.Remove(datanote);
                            }
                        }
                    }
                }

                // Remove cellnotes that belongs to the content variable
                for (int i = CellNotes.Count - 1; i >= 0; i -= 1)
                {
                    var cellnote = CellNotes[i];
                    for (int j = cellnote.Conditions.Count - 1; j >= 0; j -= 1)
                    {
                        var condition = cellnote.Conditions[j];
                        if (condition.VariableCode.Equals(ContentVariable.Code))
                        {
                            if (condition.ValueCode.Equals(ContentVariable.Values[0].Code))
                            {
                                cellnote.Conditions.Remove(condition);
                            }
                            else
                            {
                                CellNotes.Remove(cellnote);
                            }
                        }
                    }
                }
            }

            // Restore to the selected language
            SetLanguage(languageIndex);
        }

        protected internal void SetModel(PXModel model)
        {
            _model = model;
        }


    }

    public enum RoundingType
    {
        None = -1,
        BankersRounding = 0,
        RoundUp = 1
    }
}
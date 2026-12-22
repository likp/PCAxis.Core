using System.Collections;

namespace PCAxis.Paxiom
{

    public class PXKeywords
    {
        // Mandantory
        public const string MATRIX = "MATRIX";
        public const string SUBJECT_CODE = "SUBJECT-CODE";
        public const string SUBJECT_AREA = "SUBJECT-AREA";
        public const string CONTENTS = "CONTENTS";
        public const string UNITS = "UNITS";
        public const string DECIMALS = "DECIMALS";
        public const string TITLE = "TITLE";
        public const string DESCRIPTION = "DESCRIPTION";
        public const string STUB = "STUB";
        public const string HEADING = "HEADING";
        public const string VALUES = "VALUES";
        public const string DATA = "DATA";
        // Optional
        public const string AGGREGALLOWED = "AGGREGALLOWED";
        public const string AUTOPEN = "AUTOPEN";
        public const string AXIS_VERSION = "AXIS-VERSION";
        public const string BASEPERIOD = "BASEPERIOD";
        public const string CELLNOTE = "CELLNOTE";
        public const string CELLNOTEX = "CELLNOTEX";
        public const string CFPRICES = "CFPRICES";
        public const string CHARSET = "CHARSET";
        public const string CODEPAGE = "CODEPAGE";
        public const string CODES = "CODES";
        public const string CONFIDENTIAL = "CONFIDENTIAL";
        public const string CONTACT = "CONTACT";
        public const string CONTVARIABLE = "CONTVARIABLE";
        public const string COPYRIGHT = "COPYRIGHT";
        public const string CREATION_DATE = "CREATION-DATE";
        public const string DATABASE = "DATABASE";
        // Public Const DATANOTE As String = "DATANOTE"
        public const string DATANOTESUM = "DATANOTESUM";
        public const string DATASYMBOL1 = "DATASYMBOL1";
        public const string DATASYMBOL2 = "DATASYMBOL2";
        public const string DATASYMBOL3 = "DATASYMBOL3";
        public const string DATASYMBOL4 = "DATASYMBOL4";
        public const string DATASYMBOL5 = "DATASYMBOL5";
        public const string DATASYMBOL6 = "DATASYMBOL6";
        // Public Const DATASYMBOL7 As String = "DATASYMBOL7"
        public const string DATASYMBOLNIL = "DATASYMBOLNIL";
        public const string DATASYMBOLSUM = "DATASYMBOLSUM";
        public const string DAYADJ = "DAYADJ";
        // Public Const PX_DECIMAL As String = "DECIMAL"
        public const string DESCRIPTIONDEFAULT = "DESCRIPTIONDEFAULT";
        public const string DOMAIN = "DOMAIN";
        public const string DOUBLECOLUMN = "DOUBLECOLUMN";
        public const string ELIMINATION = "ELIMINATION";
        public const string INFOFILE = "INFOFILE";
        public const string KEYS = "KEYS";
        public const string LANGUAGE = "LANGUAGE";
        public const string LANGUAGES = "LANGUAGES";
        public const string LAST_UPDATED = "LAST-UPDATED";
        public const string MAP = "MAP";
        public const string NOTE = "NOTE";
        public const string NOTEX = "NOTEX";
        public const string PARTITIONED = "PARTITIONED";
        public const string PRECISION = "PRECISION";
        public const string PRESTEXT = "PRESTEXT";
        public const string REFPERIOD = "REFPERIOD";
        public const string SEASADJ = "SEASADJ";
        public const string SHOWDECIMALS = "SHOWDECIMALS";
        public const string SOURCE = "SOURCE";
        public const string STOCKFA = "STOCKFA";
        public const string TIMEVAL = "TIMEVAL";
        public const string VALUENOTE = "VALUENOTE";
        public const string VALUENOTEX = "VALUENOTEX";
        public const string UPDATE_FREQUENCY = "UPDATE-FREQUENCY";
        public const string NEXT_UPDATE = "NEXT-UPDATE";
        public const string PX_SERVER = "PX-SERVER";
        public const string DIRECTORY_PATH = "DIRECTORY-PATH";
        public const string INFO = "INFO";
        public const string LINK = "LINK";
        public const string SURVEY = "SURVEY";
        public const string TABLEID = "TABLEID";
        public const string DEFAULT_GRAPH = "DEFAULT-GRAPH";
        public const string VARIABLE_TYPE = "VARIABLE-TYPE";
        public const string HIERARCHIES = "HIERARCHIES";
        public const string HIERARCHYNAMES = "HIERARCHYNAMES";
        public const string HIERARCHYLEVELS = "HIERARCHYLEVELS";
        public const string HIERARCHYLEVELSOPEN = "HIERARCHYLEVELSOPEN";
        public const string DATANOTECELL = "DATANOTECELL";
        public const string ROUNDING = "ROUNDING";
        public const string SYNONYMS = "SYNONYMS";
        // EXTRA
        public const string VARIABLE_CODE = "VARIABLECODE";
        public const string EXTENDED_PROPERTIES = "EXTENDEDPROPERTIES";
        public const string VALUESET_ID = "VALUESET-ID";
        public const string VALUESET_NAME = "VALUESET-NAME";
        public const string GROUPING_ID = "GROUPING-ID";
        public const string GROUPING_NAME = "GROUPING-NAME";
        public const string GROUPING_GROUPPRES = "GROUPING-PRESENTATION";
        public const string REFRENCE_ID = "REFERENCE-ID";
        public const string VALUE_TEXT_OPTION = "VALUE-TEXT-OPTION";
        public const string MAINTABLE = "MAINTABLE";
        public const string OFFICIAL_STATISTICS = "OFFICIAL-STATISTICS";
        public const string ATTRIBUTE_ID = "ATTRIBUTE-ID";
        public const string ATTRIBUTE_TEXT = "ATTRIBUTE-TEXT";
        public const string ATTRIBUTES = "ATTRIBUTES";
        public const string FIRST_PUBLISHED = "FIRST-PUBLISHED";
        public const string DATANOTE = "DATANOTE";
        public const string META_ID = "META-ID";
        // UNDOCUMENTED PX Keywords used by CNMM
        public const string CNMM_ALTERNATIVE_CONTENTS_TEXT = "CNMM-ALTERNATIVE-CONTENTS-TEXT";

        #region Class KeywordInfo
        public class KeywordInfo
        {
            private bool mMandatory;
            private bool mMultiLingual;
            public bool IsMandantory
            {
                get
                {
                    return mMandatory;
                }
            }

            public bool IsMultiLingual
            {
                get
                {
                    return mMultiLingual;
                }
            }

            public KeywordInfo(bool mandantory, bool multiLingual)
            {
                mMandatory = mandantory;
                mMultiLingual = multiLingual;
            }
        }
        #endregion

        private static Hashtable mKeywords;

        static PXKeywords()
        {
            mKeywords = new Hashtable();

            // Mandantory
            mKeywords.Add(MATRIX, new KeywordInfo(true, false));
            mKeywords.Add(SUBJECT_CODE, new KeywordInfo(true, false));
            mKeywords.Add(SUBJECT_AREA, new KeywordInfo(true, true));
            mKeywords.Add(CONTENTS, new KeywordInfo(true, true));
            mKeywords.Add(UNITS, new KeywordInfo(true, true));
            mKeywords.Add(DECIMALS, new KeywordInfo(true, true));
            mKeywords.Add(TITLE, new KeywordInfo(true, true));
            mKeywords.Add(DESCRIPTION, new KeywordInfo(true, true));
            mKeywords.Add(STUB, new KeywordInfo(true, true));
            mKeywords.Add(HEADING, new KeywordInfo(true, true));
            mKeywords.Add(VALUES, new KeywordInfo(true, true));
            mKeywords.Add(DATA, new KeywordInfo(true, false));
            // Optional
            mKeywords.Add(AGGREGALLOWED, new KeywordInfo(false, false));
            mKeywords.Add(AUTOPEN, new KeywordInfo(false, false));
            mKeywords.Add(AXIS_VERSION, new KeywordInfo(false, false));
            mKeywords.Add(BASEPERIOD, new KeywordInfo(false, true));
            mKeywords.Add(CELLNOTE, new KeywordInfo(false, true));
            mKeywords.Add(CELLNOTEX, new KeywordInfo(false, true));
            mKeywords.Add(CFPRICES, new KeywordInfo(false, false));
            mKeywords.Add(CHARSET, new KeywordInfo(false, false));
            mKeywords.Add(CODEPAGE, new KeywordInfo(false, false));
            mKeywords.Add(CODES, new KeywordInfo(false, true));
            mKeywords.Add(CONFIDENTIAL, new KeywordInfo(false, false));
            mKeywords.Add(CONTACT, new KeywordInfo(false, true));
            mKeywords.Add(CONTVARIABLE, new KeywordInfo(false, true));
            mKeywords.Add(COPYRIGHT, new KeywordInfo(false, false));
            mKeywords.Add(CREATION_DATE, new KeywordInfo(false, false));
            mKeywords.Add(DATABASE, new KeywordInfo(false, true));
            // mKeywords.Add(DATANOTE, New KeywordInfo(False, True))
            mKeywords.Add(DATANOTESUM, new KeywordInfo(false, true));
            mKeywords.Add(DATASYMBOL1, new KeywordInfo(false, true));
            mKeywords.Add(DATASYMBOL2, new KeywordInfo(false, true));
            mKeywords.Add(DATASYMBOL3, new KeywordInfo(false, true));
            mKeywords.Add(DATASYMBOL4, new KeywordInfo(false, true));
            mKeywords.Add(DATASYMBOL5, new KeywordInfo(false, true));
            mKeywords.Add(DATASYMBOL6, new KeywordInfo(false, true));
            // mKeywords.Add(DATASYMBOL7, New KeywordInfo(False, True))
            mKeywords.Add(DATASYMBOLNIL, new KeywordInfo(false, true));
            mKeywords.Add(DATASYMBOLSUM, new KeywordInfo(false, true));
            mKeywords.Add(DAYADJ, new KeywordInfo(false, true));
            // mKeywords.Add(PX_DECIMAL, New KeywordInfo(False, False))
            mKeywords.Add(DESCRIPTIONDEFAULT, new KeywordInfo(false, false));
            mKeywords.Add(DOMAIN, new KeywordInfo(false, true));
            mKeywords.Add(DOUBLECOLUMN, new KeywordInfo(false, true));
            mKeywords.Add(ELIMINATION, new KeywordInfo(false, true));
            mKeywords.Add(INFOFILE, new KeywordInfo(false, true));
            mKeywords.Add(KEYS, new KeywordInfo(false, true));
            mKeywords.Add(LANGUAGE, new KeywordInfo(false, false));
            mKeywords.Add(LANGUAGES, new KeywordInfo(false, false));
            mKeywords.Add(LAST_UPDATED, new KeywordInfo(false, false));
            mKeywords.Add(MAP, new KeywordInfo(false, true));
            mKeywords.Add(NOTE, new KeywordInfo(false, true));
            mKeywords.Add(NOTEX, new KeywordInfo(false, true));
            mKeywords.Add(PARTITIONED, new KeywordInfo(false, true));
            mKeywords.Add(PRECISION, new KeywordInfo(false, true));
            mKeywords.Add(PRESTEXT, new KeywordInfo(false, true));
            mKeywords.Add(REFPERIOD, new KeywordInfo(false, true));
            mKeywords.Add(SEASADJ, new KeywordInfo(false, true));
            mKeywords.Add(SHOWDECIMALS, new KeywordInfo(false, false));
            mKeywords.Add(SOURCE, new KeywordInfo(false, true));
            mKeywords.Add(STOCKFA, new KeywordInfo(false, true));
            mKeywords.Add(TIMEVAL, new KeywordInfo(false, true));
            mKeywords.Add(VALUENOTE, new KeywordInfo(false, true));
            mKeywords.Add(VALUENOTEX, new KeywordInfo(false, true));
            mKeywords.Add(UPDATE_FREQUENCY, new KeywordInfo(false, false));
            mKeywords.Add(NEXT_UPDATE, new KeywordInfo(false, false));
            mKeywords.Add(PX_SERVER, new KeywordInfo(false, false));
            mKeywords.Add(DIRECTORY_PATH, new KeywordInfo(false, false));
            mKeywords.Add(INFO, new KeywordInfo(false, false));
            mKeywords.Add(LINK, new KeywordInfo(false, false));
            mKeywords.Add(SURVEY, new KeywordInfo(false, false));
            mKeywords.Add(DEFAULT_GRAPH, new KeywordInfo(false, false));
            mKeywords.Add(VARIABLE_TYPE, new KeywordInfo(false, false));
            mKeywords.Add(HIERARCHIES, new KeywordInfo(false, true));
            mKeywords.Add(HIERARCHYNAMES, new KeywordInfo(false, true));
            mKeywords.Add(HIERARCHYLEVELS, new KeywordInfo(false, true));
            mKeywords.Add(HIERARCHYLEVELSOPEN, new KeywordInfo(false, true));
            mKeywords.Add(DATANOTECELL, new KeywordInfo(false, true));
            mKeywords.Add(OFFICIAL_STATISTICS, new KeywordInfo(false, false));
            mKeywords.Add(ATTRIBUTE_ID, new KeywordInfo(false, false));
            mKeywords.Add(ATTRIBUTE_TEXT, new KeywordInfo(false, true));
            mKeywords.Add(ATTRIBUTES, new KeywordInfo(false, false));
            // Extras
            mKeywords.Add(VARIABLE_CODE, new KeywordInfo(false, false));
            mKeywords.Add(EXTENDED_PROPERTIES, new KeywordInfo(false, false));
            mKeywords.Add(FIRST_PUBLISHED, new KeywordInfo(false, false));
            mKeywords.Add(DATANOTE, new KeywordInfo(false, true));
            mKeywords.Add(META_ID, new KeywordInfo(false, true));

        }

        public static KeywordInfo get_Keywords(string keyword)
        {
            var obj = mKeywords[keyword];
            if (obj is null)
            {
                return null;
            }
            return (KeywordInfo)obj;
        }

    }

}
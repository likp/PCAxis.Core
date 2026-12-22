using System;
using System.Collections.Generic;
// TODO Move to plugin.core

using System.IO;

namespace PCAxis.Paxiom.Parsers
{

    public class PXFileParser : IDisposable, PlugIn.IPlugIn, IPXModelParser
    {

        private static log4net.ILog Logger = log4net.LogManager.GetLogger(typeof(PXFileParser));
        private bool _keepRunning;

        #region Members

        private StreamReader theStream;
        private bool mHasParsedMeta = false;
        private bool mHasParsedData = false;
        private bool InFnutt;
        // Internal state of the parser
        private ParserState state;
        // For interal use only
        protected bool disposed = false;
        private string DecimalSeparator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator;
        public const string DefaultDecimalSeparator = ".";

        private bool _inKeysFormat = false;
        private Dictionary<string, ValueCodeContainer> _stubVariables = new Dictionary<string, ValueCodeContainer>();
        private List<string> _stubVariableList = new List<string>();

        private System.Text.Encoding _encoding;
        private string _path;
        private long _position;

        #endregion

        #region Public properties

        public void SetPath(string path)
        {
            if (theStream is not null)
            {
                try
                {
                    theStream.Close();
                }
                catch (Exception ex)
                {
                    Logger.Error("", ex);
                }
            }

            _path = path;

            try
            {
                _encoding = GetEncoding();
            }
            catch (Exception ex)
            {
                _encoding = System.Text.Encoding.Default;
            }

            state = ParserState.ReadKeyword;
        }

        public System.Text.Encoding GetEncoding()
        {
            var encoding = GetEncodingFromCodePage(GetStream());

            if (encoding is null)
            {
                encoding = GetEncodingFromUde(GetStream(), 16000);
            }

            return encoding;
        }

        public static System.Text.Encoding GetEncoding(string path)
        {
            var encoding = GetEncodingFromCodePage(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read));

            if (encoding is null)
            {
                encoding = GetEncodingFromUde(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read), Convert.ToInt32(new FileInfo(path).Length));
            }

            return encoding;
        }


        private static System.Text.Encoding GetEncodingFromCodePage(Stream stream)
        {

            using (TextReader tr = new StreamReader(stream))
            {
                int lineCount = 1;
                string nextLine = tr.ReadLine();

                while (lineCount <= 100 && nextLine is not null && !nextLine.ToUpper().StartsWith("DATA="))
                {
                    if (nextLine.ToUpper().StartsWith("CODEPAGE="))
                    {
                        nextLine = nextLine.Substring(nextLine.IndexOf("\"") + 1);
                        nextLine = nextLine.Substring(0, nextLine.LastIndexOf("\""));
                        return System.Text.Encoding.GetEncoding(nextLine);
                    }

                    lineCount += 1;
                    nextLine = tr.ReadLine();
                }
            }

            return null;
        }

        private static System.Text.Encoding GetEncodingFromUde(Stream stream, int length)
        {
            string cs;

            int BUFFER_SIZE = 1024;
            var buffer = new byte[BUFFER_SIZE];
            int size;
            using (FileStream fs = (FileStream)stream)
            {
                Ude.ICharsetDetector det;
                det = new Ude.CharsetDetector();
                size = Math.Min(BUFFER_SIZE, length);
                size = fs.Read(buffer, 0, size);
                det.Feed(buffer, 0, size);
                det.DataEnd();

                cs = det.Charset;
            }

            if (Logger.IsDebugEnabled)
            {
                Logger.Debug("Character set = " + cs);
            }

            if (cs is null)
            {
                return System.Text.Encoding.Default;
            }

            // Fix fix it is ASCII it is probably the codepage of the machine
            if (string.Compare(cs, "ASCII", true) == 0)
            {
                return System.Text.Encoding.Default;
            }

            return System.Text.Encoding.GetEncoding(cs);
        }

        #endregion

        #region Constants

        // The default value of the data buffer size
        private const int DEFAULT_DATA_BUFFER_SIZE = 256;
        private const char START_SUBKEY = '(';
        private const char END_SUBKEY = ')';
        private const char START_VALUES = '=';
        private const char END_VALUES = ';';
        private const char FNUTT = '"';
        private const char COMMA = ',';
        private const char COLON = ':';
        private const char START_LANGUAGE = '[';
        private const char END_LANGUAGE = ']';
        private const char MINUS = '-';

        public const string FILENAME = "Filename";

        #endregion

        #region Enum(s)

        private enum ParserState
        {
            ReadKeyword,
            ReadLanguage,
            ReadSubkeys,
            ReadValues
        }

        private enum KeysStates
        {
            TrimWhiteSpaceBeforeKey,
            ReadKey,
            TrimWhiteSpaceAfterKey,
            TrimWiteSpaceSurroundValue,
            ReadValue
        }

        private enum ValueType
        {
            NotSet,
            FnuttValue,
            NoFnuttValue,
            ErrorValue
        }

        #endregion

        #region ParseMeta


        public void ParseMeta(IPXModelParser.MetaHandler handler, string preferredLanguage)
        {
            // Om man kontroll om man readan har l�stin all metadata
            if (mHasParsedMeta)
            {
                return;
            }

            // Checks that the object is still alive
            if (disposed)
            {
                throw new ObjectDisposedException(GetType().ToString(), "This object has been disposed.");
            }

            theStream = new StreamReader(GetStream(), _encoding);

            string keyword = null;
            string language = null;
            string subkey = null;
            System.Collections.Specialized.StringCollection values = null;
            bool hasLanguage = false;
            bool hasSubkeys = false;
            // Dim keepRunning As Boolean = True
            System.Text.StringBuilder sb;
            // Dim ws As Boolean
            int n;
            char ch;
            int currentRow = 0;
            InFnutt = false;
            var valueType = default(ValueType);
            int charCount = 0;

            _keepRunning = true;

            if (_encoding is not null)
            {
                values = new System.Collections.Specialized.StringCollection();
                values.Add(_encoding.WebName);
                handler(PXKeywords.CODEPAGE, null, null, values);
                values = null;
            }

            n = theStream.Read();
            charCount += 1;
            sb = new System.Text.StringBuilder();
            while (n > -1 & _keepRunning)
            {
                ch = Convert.ToChar(n);
                // Testar om man �r inom dubellfnuttar 
                if (ch == FNUTT)
                {
                    InFnutt = !InFnutt;
                }
                // G�r igenom en sektion
                bool exitWhile1 = false;
                switch (state)
                {
                    case ParserState.ReadKeyword:
                        {
                            bool exitWhile = false;
                            switch (ch)
                            {
                                case FNUTT:
                                    break;
                                case START_LANGUAGE:
                                    // Om vi redan har l�st in subkeys s� kastar vi ett fel
                                    if (hasSubkeys)
                                    {
                                        throw new PlugIn.PCAxisPlugInException("Invalid PX file");
                                    }
                                    keyword = sb.ToString();
                                    sb = new System.Text.StringBuilder();
                                    state = ParserState.ReadLanguage;
                                    hasLanguage = true;
                                    break;
                                case START_SUBKEY:
                                    if (!hasLanguage)
                                    {
                                        keyword = sb.ToString();
                                    }
                                    sb = new System.Text.StringBuilder();
                                    state = ParserState.ReadSubkeys;
                                    hasSubkeys = true;
                                    break;
                                case START_VALUES:
                                    if (!(hasSubkeys | hasLanguage))
                                    {
                                        keyword = sb.ToString();
                                    }
                                    values = new System.Collections.Specialized.StringCollection();
                                    sb = new System.Text.StringBuilder();
                                    state = ParserState.ReadValues;
                                    if (keyword == "DATA")
                                    {
                                        _keepRunning = false;
                                        exitWhile1 = exitWhile = true;
                                        break;
                                    }
                                    valueType = ValueType.NotSet;
                                    break;
                                case END_VALUES:
                                case END_LANGUAGE:
                                case END_SUBKEY:
                                    throw new PlugIn.PCAxisPlugInException("Invalid PX file");
                                default:
                                    if (InFnutt)
                                    {
                                        sb.Append(ch);
                                    }
                                    else if (!char.IsWhiteSpace(ch))
                                    {
                                        sb.Append(ch);
                                    }

                                    break;
                            }

                            if (exitWhile)
                            {
                                break;
                            }

                            break;
                        }
                    case ParserState.ReadLanguage:
                        if (char.IsWhiteSpace(ch))
                        {
                            throw new PlugIn.PCAxisPlugInException("Invalid PX file");
                        }
                        switch (ch)
                        {
                            case START_VALUES:
                            case START_SUBKEY:
                            case START_LANGUAGE:
                            case END_VALUES:
                            case END_SUBKEY:
                            case FNUTT:
                                throw new PlugIn.PCAxisPlugInException("Invalid PX file");
                            case END_LANGUAGE:
                                language = sb.ToString();
                                sb = new System.Text.StringBuilder();
                                state = ParserState.ReadKeyword;
                                break;
                            default:
                                sb.Append(ch);
                                break;
                        }

                        break;
                    case ParserState.ReadSubkeys:
                        switch (ch)
                        {
                            // Case START_VALUES, START_SUBKEY, START_LANGUAGE, END_VALUES, END_LANGUAGE
                            // Throw New FileParserException("Invalid PX file")
                            case FNUTT:
                                // Include these characters to subkey stringbuilder
                                // we will remove these before calling the handler further down
                                sb.Append(ch);
                                break;
                            // Exit Select
                            case END_SUBKEY:
                                if (InFnutt)
                                {
                                    sb.Append(ch);
                                }
                                else
                                {
                                    subkey = sb.ToString();
                                    sb = new System.Text.StringBuilder();
                                    state = ParserState.ReadKeyword;
                                }

                                break;
                            default:
                                if (InFnutt)
                                {
                                    sb.Append(ch);
                                }
                                else if (!char.IsWhiteSpace(ch))
                                {
                                    sb.Append(ch);
                                }

                                break;
                        }

                        break;
                    case ParserState.ReadValues:
                        if (valueType == ValueType.ErrorValue)
                        {
                            // There are errors in values -> Read to ; and send error
                            if (ch == END_VALUES)
                            {
                                values = new System.Collections.Specialized.StringCollection();
                                values.Add(keyword);
                                values.Add(language);
                                values.Add(subkey);

                                _keepRunning = handler("KEYWORD_ERROR", null, null, values);

                                keyword = null;
                                language = null;
                                subkey = null;
                                values = null;
                                hasLanguage = false;
                                hasSubkeys = false;
                                sb = new System.Text.StringBuilder();
                                state = ParserState.ReadKeyword;
                                InFnutt = false;
                            }
                        }
                        else if (InFnutt)
                        {
                            switch (valueType)
                            {
                                case ValueType.NotSet:
                                    valueType = ValueType.FnuttValue;
                                    if (!(ch == FNUTT))
                                    {
                                        sb.Append(ch);
                                    }

                                    break;
                                case ValueType.FnuttValue:
                                    if (!(ch == FNUTT))
                                    {
                                        sb.Append(ch);
                                    }

                                    break;
                                case ValueType.NoFnuttValue:
                                    // No fnutts allowed in NoFnuttValues!
                                    valueType = ValueType.ErrorValue;
                                    break;
                            }
                        }
                        else
                        {
                            if (char.IsWhiteSpace(ch) | ch == FNUTT)
                            {
                                break;
                            }
                            switch (ch)
                            {
                                case START_LANGUAGE:
                                case START_VALUES:
                                case END_LANGUAGE:
                                    throw new Exception("Invalid PX file");
                                case COMMA:
                                    values.Add(sb.ToString());
                                    sb = new System.Text.StringBuilder();
                                    // Some keywords (e.g. TIMEVAL) may have values of both type 
                                    // FnuttValue and NoFnuttValue. Reset ValueType between values 
                                    // to handle this
                                    valueType = ValueType.NotSet;
                                    break;
                                case COLON:
                                    // Hiearchyvalue - Add colon...
                                    sb.Append(ch);
                                    break;
                                case MINUS:
                                    switch (keyword ?? "")
                                    {
                                        case "TIMEVAL":
                                            // Timeval in interval format
                                            sb.Append(ch);
                                            // Read past the next "-character
                                            n = theStream.Read();
                                            charCount += 1;
                                            if (n != 34) // 34 = "
                                            {
                                                valueType = ValueType.ErrorValue;
                                            }
                                            InFnutt = true;
                                            break;
                                        default:
                                            valueType = ValueType.ErrorValue;
                                            break;
                                    }

                                    break;
                                case END_SUBKEY:
                                    switch (keyword ?? "")
                                    {
                                        case "TIMEVAL":
                                            // Timeval in interval format
                                            sb.Append(ch);
                                            break;
                                        default:
                                            valueType = ValueType.ErrorValue;
                                            break;
                                    }

                                    break;
                                case END_VALUES:

                                    values.Add(sb.ToString());

                                    // Remove start/ending FNUTT
                                    if (subkey is not null && subkey.Length > 0)
                                    {
                                        if ((subkey.Substring(0, 1) ?? "") == FNUTT.ToString())
                                            subkey = subkey.Substring(1);
                                        if (subkey.Length > 0 && (subkey.Substring(subkey.Length - 1, 1) ?? "") == FNUTT.ToString())
                                            subkey = subkey.Substring(0, subkey.Length - 1);
                                    }

                                    // Storing information if the data is in KEYS format
                                    if (string.IsNullOrEmpty(language))
                                    {
                                        switch (keyword ?? "")
                                        {
                                            case PXKeywords.STUB: // Adding info about the value 
                                                foreach (string variable in values)
                                                {
                                                    _stubVariables.Add(variable, new ValueCodeContainer());
                                                    _stubVariableList.Add(variable);
                                                }

                                                break;
                                            case PXKeywords.VALUES: // Storing info about the values for a variable in the stub
                                                if (_stubVariables.ContainsKey(subkey))
                                                {
                                                    _stubVariables[subkey].Values = values;
                                                }

                                                break;
                                            case PXKeywords.CODES: // Storing info about the codes for a variable in the stub
                                                if (_stubVariables.ContainsKey(subkey))
                                                {
                                                    _stubVariables[subkey].Codes = values;
                                                }

                                                break;
                                            case PXKeywords.KEYS: // Checks if the data is in KEYS format
                                                _inKeysFormat = true;
                                                if (_stubVariables.ContainsKey(subkey))
                                                {
                                                    _stubVariables[subkey].Key = values[0];
                                                }

                                                break;
                                        }
                                    }

                                    _keepRunning = handler(keyword, language, subkey, values);
                                    keyword = null;
                                    language = null;
                                    subkey = null;
                                    values = null;
                                    hasLanguage = false;
                                    hasSubkeys = false;
                                    sb = new System.Text.StringBuilder();
                                    state = ParserState.ReadKeyword; // TODO 20050810 F�r att f� med s�nt som st�r utan fnuttar i values
                                    break;
                                default:
                                    // 'Enbart bett v�rde utan fnuttar �r till�tet annars �r det ett fel i nyckelordet.
                                    // If values.Count = 0 Then
                                    // sb.Append(ch)
                                    // Else
                                    // 'TODO FIXA bugg
                                    // 'Signalera att det �r ett fel i keywordet
                                    // 'L�s till EOL eller semikolon
                                    // End If

                                    switch (valueType)
                                    {
                                        case ValueType.NotSet:
                                            valueType = ValueType.NoFnuttValue;
                                            if (values.Count == 0)
                                            {
                                                sb.Append(ch);
                                            }

                                            break;
                                        case ValueType.NoFnuttValue:
                                            if (values.Count == 0)
                                            {
                                                sb.Append(ch);
                                            }

                                            break;
                                        case ValueType.FnuttValue:
                                            // This is wrong...
                                            valueType = ValueType.ErrorValue;
                                            break;
                                    }

                                    break;
                            }
                        }

                        break;
                }

                if (exitWhile1)
                {
                    break;
                }
                n = theStream.Read();
                charCount += 1;
            }

            if (n == -1)
            {
                // Throw New PXModelParserException(Localization.PxResourceManager.GetResourceManager.GetString(ErrorCodes.DATA_MISSING))
                throw new PXModelParserException(ErrorCodes.DATA_MISSING);
            }
            else
            {
                mHasParsedMeta = true;
            }

            _position = charCount; // GetPosition(theStream)
            theStream.Close();
        }

        /// <summary>
        /// Stop parsing
        /// </summary>
        /// <remarks></remarks>
        public void StopParsing()
        {
            _keepRunning = false;
        }
        #endregion

        #region Helper functions

        private bool CheckWhiteSpace(char ch)
        {
            if (char.IsWhiteSpace(ch))
            {
                return true;
            }
            return false;
        }

        #endregion


        protected virtual Stream GetStream()
        {
            return new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.Read, 2048);
        }

        private void FastForward(StreamReader s, long charCount)
        {

            for (long index = 1L, loopTo = charCount; index <= loopTo; index++)
                s.Read();

        }

        #region ParseData

        public void ParseData(IPXModelParser.DataHandler handler, int preferredBufferSize)
        {

            // Checks that the object is still alive
            if (disposed)
            {
                throw new ObjectDisposedException(GetType().ToString(), "This object has been disposed.");
            }

            // Check that the metadata has been read
            if (!mHasParsedMeta)
            {
                return;
            }
            if (mHasParsedData)
            {
                return; // Data has aready been read.
            }

            theStream = new StreamReader(GetStream(), _encoding);
            // theStream.BaseStream.Seek(_position, IO.SeekOrigin.Begin)
            // theStream.DiscardBufferedData()
            FastForward(theStream, _position);


            if (_inKeysFormat)
            {
                ParseKeysData(handler, preferredBufferSize);
            }
            else
            {
                ParseMatrixData(handler, preferredBufferSize);
            }

            mHasParsedData = true;
            theStream.Close();
        }

        private void ParseKeysData(IPXModelParser.DataHandler handler, int preferredBufferSize)
        {
            bool DBG = Logger.IsDebugEnabled;

            // Contains a empty row
            var clearBuffer = new double[preferredBufferSize];
            // The buffer that will be used for the parsed values
            var buffer = new double[preferredBufferSize];

            // Number of variables in the stub
            int noOfVariables = _stubVariables.Keys.Count;
            // The number of rows in the entire matrix
            int rowSize = 1;
            // Matrix containing weights for variables in the stub
            var sMatrix = new int[noOfVariables];
            for (int i = 0, loopTo = noOfVariables - 1; i <= loopTo; i++)
            {
                sMatrix[i] = 1;
                rowSize *= _stubVariables[_stubVariableList[i]].Values.Count;
                for (int j = i + 1, loopTo1 = noOfVariables - 1; j <= loopTo1; j++)
                    sMatrix[i] *= _stubVariables[_stubVariableList[j]].Values.Count;
            }
            // The current row index
            int currentRow = 0;

            int keyCount = 0;
            int valueCount = 0;
            int columnSize = preferredBufferSize;
            int columnCount = 0;

            int keyRowIndex = 0;

            for (int i = 0, loopTo2 = preferredBufferSize - 1; i <= loopTo2; i++)
                clearBuffer[i] = 0.0d;

            char ch;
            int n;
            var sb = new System.Text.StringBuilder();
            string data;
            bool done = false;
            int currentIndex = 0;
            bool stopReading = false;
            var state = KeysStates.TrimWhiteSpaceBeforeKey;
            bool reEval = false;
            n = theStream.Read();
            while (n > -1 & !done)
            {
                ch = Convert.ToChar(n);
                reEval = true;

                while (reEval)
                {
                    reEval = false;

                    switch (state)
                    {
                        case KeysStates.TrimWhiteSpaceBeforeKey:
                            if (keyCount == noOfVariables)
                            {
                                state = KeysStates.TrimWiteSpaceSurroundValue;
                                columnCount = 0;
                                reEval = true;
                            }
                            else if (ch == FNUTT)
                            {
                                state = KeysStates.ReadKey;
                                sb = new System.Text.StringBuilder();
                            }
                            else if (char.IsWhiteSpace(ch))
                            {
                            }
                            // Continue remove white space
                            else
                            {
                                // TODO ERROR
                            }

                            break;
                        case KeysStates.ReadKey:
                            if (ch == FNUTT)
                            {
                                state = KeysStates.TrimWhiteSpaceAfterKey;

                                data = sb.ToString();

                                // Calculates the index of the roow in the entire matrix
                                System.Collections.Specialized.StringCollection list;
                                if (_stubVariables.ContainsKey(_stubVariableList[keyCount]))
                                {
                                    var vcc = _stubVariables[_stubVariableList[keyCount]];
                                    if (string.Compare(vcc.Key, "CODES", true) == 0)
                                    {
                                        list = vcc.Codes;
                                    }
                                    else
                                    {
                                        list = vcc.Values;
                                    }

                                    int vIndex;
                                    vIndex = list.IndexOf(data);
                                    if (vIndex > -1)
                                    {
                                        keyRowIndex += sMatrix[keyCount] * vIndex;
                                        keyCount += 1;

                                        if (DBG)
                                        {
                                            Logger.Debug(data);
                                        }
                                    }

                                    else
                                    {
                                        throw new PXModelParserException(string.Format("Value {0} dose not exist for variable {1}", data, _stubVariableList[keyCount]));
                                    }
                                }
                            }
                            else
                            {
                                sb.Append(ch);
                            }

                            break;
                        case KeysStates.TrimWhiteSpaceAfterKey:
                            if (ch == COMMA)
                            {
                                state = KeysStates.TrimWhiteSpaceBeforeKey;
                            }
                            // ---TODO reset
                            // reEval = True
                            else if (char.IsWhiteSpace(ch))
                            {
                            }
                            // Continue reading white spaces
                            else
                            {
                                // TODO ERROR
                            }

                            break;
                        case KeysStates.TrimWiteSpaceSurroundValue:
                            if (char.IsWhiteSpace(ch))
                            {
                            }
                            // Keep reading white spaces
                            else
                            {
                                sb = new System.Text.StringBuilder();
                                reEval = true;
                                state = KeysStates.ReadValue;
                            }

                            break;
                        case KeysStates.ReadValue:
                            if (char.IsWhiteSpace(ch))
                            {
                                data = sb.ToString();
                                // Create a new empty buffer to store the next value
                                sb = new System.Text.StringBuilder();
                                buffer[columnCount] = StringToDouble(data);
                                columnCount += 1;
                                if (columnCount == columnSize)
                                {
                                    // The hole line of data is read
                                    SignalNewData(handler, preferredBufferSize, clearBuffer, buffer, ref currentRow, ref keyCount, ref keyRowIndex, ref done, stopReading, ref state);
                                }
                            }

                            else if (ch == END_VALUES)
                            {
                                data = sb.ToString();
                                buffer[columnCount] = StringToDouble(data);
                                columnCount += 1;
                                if (columnCount == columnSize)
                                {
                                    // Last line of data has been read
                                    SignalNewData(handler, preferredBufferSize, clearBuffer, buffer, ref currentRow, ref keyCount, ref keyRowIndex, ref done, stopReading, ref state);
                                }
                                // writes the rest of the zeros
                                if (!done)
                                {
                                    int zeroCount;
                                    zeroCount = rowSize - currentRow;
                                    for (int i = 0, loopTo3 = zeroCount - 1; i <= loopTo3; i++)
                                    {
                                        handler(clearBuffer, 0, preferredBufferSize - 1, ref stopReading);
                                        if (stopReading)
                                        {
                                            done = true;
                                            break;
                                        }
                                        currentRow += 1;
                                    }
                                }
                                done = true;
                            }
                            else
                            {
                                sb.Append(ch);
                            }

                            break;
                    }
                }

                n = theStream.Read();
            }
        }

        private static void SignalNewData(IPXModelParser.DataHandler handler, int preferredBufferSize, double[] clearBuffer, double[] buffer, ref int currentRow, ref int keyCount, ref int keyRowIndex, ref bool done, bool stopReading, ref KeysStates state)
        {
            // Fills up with zeros
            int zeroCount;
            zeroCount = keyRowIndex - currentRow;
            for (int i = 0, loopTo = zeroCount - 1; i <= loopTo; i++)
            {
                handler(clearBuffer, 0, preferredBufferSize - 1, ref stopReading);
                if (stopReading)
                {
                    done = true;
                    break;
                }
                currentRow += 1;
            }
            // writes the data row
            handler(buffer, 0, preferredBufferSize - 1, ref stopReading);
            if (stopReading)
            {
                done = true;
            }
            currentRow += 1;

            state = KeysStates.TrimWhiteSpaceBeforeKey;
            keyCount = 0;
            keyRowIndex = 0;
        }

        private void ParseMatrixData(IPXModelParser.DataHandler handler, int preferredBufferSize)
        {
            bool DBG = Logger.IsDebugEnabled;
            char ch;
            int n;
            System.Text.StringBuilder sb;
            string data;
            double[] buffer;
            bool done = false;
            int bufferSize;
            int currentIndex = 0;
            bool stopReading = false;
            // Dim dc As String = PCAxis.AxiOM.PXModel.DecimalSeparator


            // Sets the databuffer size
            if (preferredBufferSize > 0)
            {
                bufferSize = preferredBufferSize;
            }
            else
            {
                bufferSize = DEFAULT_DATA_BUFFER_SIZE;
            }
            // Creates the databuffer
            buffer = new double[bufferSize];

            sb = new System.Text.StringBuilder();
            n = theStream.Read();
            while (n > -1 & !done)
            {
                ch = Convert.ToChar(n);

                // If we are at
                if (ch == END_VALUES)
                {
                    done = true;
                    data = sb.ToString();
                    sb = new System.Text.StringBuilder();
                    if (data is null | string.IsNullOrEmpty(data))
                    {
                        throw new PXModelParserException("Data in KEYS format is missing or corrupt", ErrorCodes.DATA_MISSING.ToString());
                    }
                    else
                    {
                        // handler(Double.Parse(data))
                        buffer[currentIndex] = StringToDouble(data);
                        currentIndex += 1;
                    }
                }
                else if (char.IsWhiteSpace(ch))
                {
                    data = sb.ToString();
                    sb = new System.Text.StringBuilder();
                    if (DBG)
                    {
                        Logger.Debug(data);
                    }

                    if (data is null | string.IsNullOrEmpty(data))
                    {
                    }
                    // Throw New PXModelParserException("Data in matrix format is missing or corrupt", ErrorCodes.DATA_MISSING)
                    else
                    {
                        buffer[currentIndex] = StringToDouble(data);
                        currentIndex += 1;

                    }
                }
                else
                {
                    sb.Append(ch);
                }

                // Check if buffer is full
                if (currentIndex >= bufferSize | done)
                {
                    handler(buffer, 0, currentIndex - 1, ref stopReading);
                    if (stopReading)
                    {
                        break;
                    }
                    // IF we are done we do not reallocate any space
                    if (!done)
                    {
                        buffer = new double[bufferSize + 1];
                        currentIndex = 0;
                    }
                }

                n = theStream.Read();
            }
        }

        #endregion

        #region CovertFunctions

        private static System.Globalization.NumberFormatInfo _NumberFormat;

        static PXFileParser()
        {
            try
            {
                _NumberFormat = (System.Globalization.NumberFormatInfo)System.Globalization.CultureInfo.InstalledUICulture.NumberFormat.Clone();
                _NumberFormat.NumberDecimalSeparator = ".";
            }
            catch (Exception ex)
            {
                Logger.Error("Could not create NumberFormat", ex);
            }

        }


        private double StringToDouble(string data)
        {
            double d;
            string dd; // = data.Trim()
            if (!double.TryParse(data, System.Globalization.NumberStyles.Number, _NumberFormat, out d))
            {
                dd = data.Trim();
                if (dd.StartsWith("\""))
                {
                    dd = dd.Substring(1);
                }
                if (dd.EndsWith("\""))
                {
                    dd = dd.Substring(0, dd.Length - 1);
                }
                switch (dd ?? "")
                {
                    case PXConstant.DATASYMBOL_1_STRING:
                        d = PXConstant.DATASYMBOL_1;
                        break;
                    case PXConstant.DATASYMBOL_2_STRING:
                        d = PXConstant.DATASYMBOL_2;
                        break;
                    case PXConstant.DATASYMBOL_3_STRING:
                        d = PXConstant.DATASYMBOL_3;
                        break;
                    case PXConstant.DATASYMBOL_4_STRING:
                        d = PXConstant.DATASYMBOL_4;
                        break;
                    case PXConstant.DATASYMBOL_5_STRING:
                        d = PXConstant.DATASYMBOL_5;
                        break;
                    case PXConstant.DATASYMBOL_6_STRING:
                        d = PXConstant.DATASYMBOL_6;
                        break;
                    case PXConstant.DATASYMBOL_7_STRING:
                        d = PXConstant.DATASYMBOL_7;
                        break;
                    case PXConstant.DATASYMBOL_NIL_STRING:
                        d = PXConstant.DATASYMBOL_NIL;
                        break;
                    default:
                        // TODO change to TryParse
                        // If DecimalSeparator <> DefaultDecimalSeparator Then
                        // d = Double.Parse(data.Replace(".", DecimalSeparator))
                        // Else
                        // d = Double.Parse(data)
                        // End If
                        d = double.Parse(data, _NumberFormat);
                        break;

                }

            }

            return d;
        }

        #endregion

        #region Constructor(s)

        public PXFileParser()
        {

        }

        public PXFileParser(string path)
        {
            _encoding = GetEncoding(path);
            theStream = new StreamReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 2048), _encoding);
            state = ParserState.ReadKeyword;
        }

        #endregion

        #region IPlugIn implementation

        public Guid Id
        {
            get
            {
                return new Guid("c6fd3c04-c14d-42ce-8271-e151a0bfdc8d");
            }
        }

        public string Name
        {
            get
            {
                return "PX-file parser";
            }
        }

        public string Description
        {
            get
            {
                return "This is the default plugin which reads a classical PC-Axis file";
            }
        }

        public void Initialize(PlugIn.IPlugInHost host, Dictionary<string, string> configuration)
        {
            string filename;
            // Checks that there is a filename 
            if (!configuration.ContainsKey(FILENAME))
            {
                throw new PXModelParserException("No file was given");
            }
            filename = configuration[FILENAME];

            // Dispose the previous stream if there was one
            if (theStream is not null)
            {
                theStream.Dispose();
            }

            // Opens a stream to the file
            _encoding = GetEncoding(filename);
            theStream = new StreamReader(new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read, 2048), _encoding);
            state = ParserState.ReadKeyword;
        }

        public void Terminate()
        {
            Dispose();
        }

        #endregion

        #region IDisposable implementation

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    if (theStream is not null)
                    {
                        theStream.Dispose();
                    }
                }
                // Add code here to release the unmanaged resource.
                theStream = null;
                // Note that this is not thread safe.
            }
            disposed = true;
        }


        // Do not change or add Overridable to these methods.
        // Put cleanup code in Dispose(ByVal disposing As Boolean).
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~PXFileParser()
        {
            Dispose(false);
        }
        #endregion

        #region Helper classes

        private class ValueCodeContainer
        {
            public System.Collections.Specialized.StringCollection Values;
            public System.Collections.Specialized.StringCollection Codes;
            public string Key;
        }

        #endregion

    }
}
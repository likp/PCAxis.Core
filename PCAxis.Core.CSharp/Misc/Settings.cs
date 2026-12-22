using System;
using System.Collections.Concurrent;
using System.Globalization;

namespace PCAxis.Paxiom
{

    public sealed class Settings
    {
        private static log4net.ILog Logger = log4net.LogManager.GetLogger(typeof(Settings));
        private static ConcurrentDictionary<string, LocaleSettings> _locales;

        public class Metadata
        {
            private static bool _removeContent = false;
            /// <summary>
            /// If a content variable should be removed when only one value i selected
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            public static bool RemoveSingleContent
            {
                get
                {
                    return _removeContent;
                }
                set
                {
                    _removeContent = value;
                }
            }

            private static bool _omitContentsVariableInTitle = false;
            /// <summary>
            /// If the contents variable should be omitted in the title
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks>Default value is False</remarks>
            public static bool OmitContentsVariableInTitle
            {
                get
                {
                    return _omitContentsVariableInTitle;
                }
                set
                {
                    _omitContentsVariableInTitle = value;
                }
            }
        }

        static Settings()
        {
            _locales = new ConcurrentDictionary<string, LocaleSettings>();
        }

        public static LocaleSettings GetLocale(string language)
        {

            // 'fix for Chinese / Taiwanese bug in net 3.5
            // #If v3_5 Then
            // If String.Compare(language, "zh", True) = 0 Then
            // language = "zh-TW"
            // End If
            // #End If

            language = Util.GetLanguageForNet3_5(language);

            LocaleSettings locale;
            if (_locales.ContainsKey(language))
            {
                locale = _locales[language];
            }
            else
            {
                locale = new LocaleSettings();
                try
                {
                    CultureInfo ci;
                    ci = new CultureInfo(language);
                    if (ci.IsNeutralCulture)
                    {
                        ci = CultureInfo.CreateSpecificCulture(language);
                    }
                    locale.DecimalSeparator = ci.NumberFormat.NumberDecimalSeparator;
                    locale.ThousandSeparator = ci.NumberFormat.NumberGroupSeparator;
                    // locale.DateFormat = ci.DateTimeFormat.SortableDateTimePattern
                    locale.DateFormat = ci.DateTimeFormat.ShortDatePattern;
                    _locales.GetOrAdd(language, locale);
                }
                catch (Exception ex)
                {
                    Logger.Warn("Could not create Culture for language " + language, ex);
                }
            }

            return locale;
        }



        #region DataSymbols

        public class DataSymbols
        {
            private static string[] _dataSymbols = new string[] { PXConstant.DATASYMBOL_NIL_STRING, PXConstant.DATASYMBOL_1_STRING, PXConstant.DATASYMBOL_2_STRING, PXConstant.DATASYMBOL_3_STRING, PXConstant.DATASYMBOL_4_STRING, PXConstant.DATASYMBOL_5_STRING, PXConstant.DATASYMBOL_6_STRING, PXConstant.DATASYMBOL_7_STRING };

            public static string get_Symbol(int index)
            {
                if (index > 0 & index < 8)
                {
                    return _dataSymbols[index];
                }
                else
                {
                    // TODO grive proper error code
                    throw new PXException();
                }
            }
            public static void set_Symbol(int index, string value)
            {
                if (index > 0 & index < 8)
                {
                    _dataSymbols[index] = value;
                }
                else
                {
                    // TODO grive proper error code
                    throw new PXException();
                }
            }

            public static string SymbolNIL
            {
                get
                {
                    return _dataSymbols[0];
                }
                set
                {
                    _dataSymbols[0] = value;
                }
            }

        }

        #endregion

        #region Datanotes
        public class DataNotes
        {
            private static DataNotePlacementType _placment = DataNotePlacementType.After;

            public static DataNotePlacementType Placment
            {
                get
                {
                    return _placment;
                }
                set
                {
                    _placment = value;
                }
            }
        }
        #endregion

        #region Numbers

        public class Numbers
        {
            private static MidpointRounding _roundingRule = MidpointRounding.ToEven;

            public static MidpointRounding RoundingRule
            {
                get
                {
                    return _roundingRule;
                }
                set
                {
                    _roundingRule = value;
                }
            }

            // Private Shared _decimalSeparator As String = System.Threading.Thread.CurrentThread.CurrentUICulture.NumberFormat.NumberDecimalSeparator
            // Public Shared Property DecimalSeparator() As String
            // Get
            // Return _decimalSeparator
            // End Get
            // Set(ByVal value As String)
            // _decimalSeparator = value
            // End Set
            // End Property

            // Private Shared _thousandSeparator As String = System.Threading.Thread.CurrentThread.CurrentUICulture.NumberFormat.NumberGroupSeparator
            // Public Shared Property ThousandSeparator() As String
            // Get
            // Return _thousandSeparator
            // End Get
            // Set(ByVal value As String)
            // _thousandSeparator = value
            // End Set
            // End Property


            private static SecrecyOptionType _secrecy = SecrecyOptionType.None;

            public static SecrecyOptionType SecrecyOption
            {
                get
                {
                    return _secrecy;
                }
                set
                {
                    _secrecy = value;
                }
            }
        }

        #endregion

        #region Locale settings

        public class LocaleSettings
        {

            public LocaleSettings()
            {
                _thousandSeparator = "";
                _decimalSeparator = ",";
                _dateFormat = "yyyy-MM-dd HH:mm";
            }

            private string _thousandSeparator;
            public string ThousandSeparator
            {
                get
                {
                    return _thousandSeparator;
                }
                set
                {
                    _thousandSeparator = value;
                }
            }

            private string _decimalSeparator;
            public string DecimalSeparator
            {
                get
                {
                    return _decimalSeparator;
                }
                set
                {
                    _decimalSeparator = value;
                }
            }

            private string _dateFormat;
            public string DateFormat
            {
                get
                {
                    return _dateFormat;
                }
                set
                {
                    _dateFormat = value;
                }
            }
        }

        #endregion

        #region Files
        /// <summary>
        /// Settings for files (Excel, text)
        /// </summary>
        /// <remarks></remarks>
        public class Files
        {
            /// <summary>
            /// Level of information that will be saved to files (Excel, text)
            /// </summary>
            /// <remarks></remarks>
            private static InformationLevelType _completeInfoFile = InformationLevelType.AllInformation;
            public static InformationLevelType CompleteInfoFile
            {
                get
                {
                    return _completeInfoFile;
                }
                set
                {
                    _completeInfoFile = value;
                }
            }
            /// <summary>
            /// What the filename will start with
            /// </summary>
            private static FileBaseNameType _fileBaseName = FileBaseNameType.Matrix;
            public static FileBaseNameType FileBaseName
            {
                get
                {
                    return _fileBaseName;
                }
                set
                {
                    _fileBaseName = value;
                }
            }

            /// <summary>
            /// How doublecolumn will work when saving files
            /// </summary>
            /// <remarks></remarks>
            private static DoubleColumnType _doubleColumnFile;
            public static DoubleColumnType DoubleColumnFile
            {
                get
                {
                    return _doubleColumnFile;
                }
                set
                {
                    _doubleColumnFile = value;
                }
            }
        }
        #endregion

        #region Save and Load settings

        // Public Shared Sub Save(ByVal path As String)
        // Dim p As String = System.IO.Path.GetDirectoryName(path)
        // If Not System.IO.Directory.Exists(p) Then
        // System.IO.Directory.CreateDirectory(p)
        // End If
        // Using writer As New System.Xml.XmlTextWriter(path, System.Text.Encoding.Default)
        // writer.WriteStartDocument()
        // 'DataSymbols
        // writer.WriteStartElement("Settings")
        // writer.WriteStartElement("DataSymbols")
        // writer.WriteStartElement("SymbolNIL")
        // writer.WriteCData(Settings.DataSymbols.SymbolNIL)
        // writer.WriteEndElement() 'SymbolNIL

        // For i As Integer = 1 To 7
        // writer.WriteStartElement("Symbol" & i.ToString())
        // writer.WriteCData(Settings.DataSymbols.Symbol(i))
        // writer.WriteEndElement() 'SymbolX
        // Next
        // writer.WriteEndElement() 'DataSymbols

        // 'DataNotes
        // writer.WriteStartElement("DataNotes")
        // writer.WriteElementString("Placement", CType(Settings.DataNotes.Placment, Integer).ToString())
        // writer.WriteEndElement() 'DataNotes

        // 'Numbers
        // writer.WriteStartElement("Numbers")
        // If Settings.Numbers.RoundingRule = MidpointRounding.AwayFromZero Then
        // writer.WriteElementString("RoundingRule", "1")
        // Else
        // writer.WriteElementString("RoundingRule", "0")
        // End If
        // writer.WriteElementString("DecimalSeparator", Settings.Numbers.DecimalSeparator)
        // writer.WriteElementString("ThousandSeparator", Settings.Numbers.ThousandSeparator)
        // writer.WriteEndElement() 'Numbers

        // 'Files
        // writer.WriteStartElement("Files")
        // Select Case Settings.Files.CompleteInfoFile
        // Case InformationLevelType.None
        // writer.WriteElementString("CompleteInfoFile", "0")
        // Case InformationLevelType.MandantoryFootnotesOnly
        // writer.WriteElementString("CompleteInfoFile", "1")
        // Case InformationLevelType.AllFootnotes
        // writer.WriteElementString("CompleteInfoFile", "2")
        // Case InformationLevelType.AllInformation
        // writer.WriteElementString("CompleteInfoFile", "3")
        // End Select

        // Select Case Settings.Files.DoubleColumnFile
        // Case DoubleColumnType.NoDoubleColumns
        // writer.WriteElementString("DoubleColumnFile", "0")
        // Case DoubleColumnType.AlwaysDoubleColumns
        // writer.WriteElementString("DoubleColumnFile", "1")
        // Case DoubleColumnType.OnlyDoubleColumnsWhenSpecified
        // writer.WriteElementString("DoubleColumnFile", "2")
        // End Select
        // writer.WriteEndElement() 'Files

        // writer.WriteEndElement() 'Settings
        // writer.WriteEndDocument()
        // End Using
        // End Sub

        // Public Shared Sub Load(ByVal path As String)
        // Dim doc As New System.Xml.XmlDocument
        // Dim value As Integer

        // Try
        // doc.Load(path)

        // Dim node As System.Xml.XmlNode

        // 'DataSymbols
        // node = doc.SelectSingleNode("//Settings/DataSymbols/SymbolNIL")

        // If node IsNot Nothing Then
        // Settings.DataSymbols.SymbolNIL = node.InnerText
        // End If

        // For i As Integer = 1 To 7
        // node = doc.SelectSingleNode("//Settings/DataSymbols/Symbol" & i.ToString())

        // If node IsNot Nothing Then
        // Settings.DataSymbols.Symbol(i) = node.InnerText
        // End If
        // Next

        // 'DataNotes
        // node = doc.SelectSingleNode("//Settings/DataNotes/Placement")
        // If node IsNot Nothing Then
        // If Integer.TryParse(node.InnerText, value) Then
        // Select Case value
        // Case 1
        // Settings.DataNotes.Placment = DataNotePlacementType.Before
        // Case Else
        // Settings.DataNotes.Placment = DataNotePlacementType.After
        // End Select
        // Else
        // Settings.DataNotes.Placment = DataNotePlacementType.After
        // End If

        // End If

        // 'Numbers
        // node = doc.SelectSingleNode("//Settings/Numbers/RoundingRule")
        // If node IsNot Nothing Then
        // If Integer.TryParse(node.InnerText, value) Then
        // If value = 1 Then
        // Settings.Numbers.RoundingRule = MidpointRounding.AwayFromZero
        // Else
        // Settings.Numbers.RoundingRule = MidpointRounding.ToEven
        // End If
        // Else
        // Settings.Numbers.RoundingRule = MidpointRounding.ToEven
        // End If

        // End If
        // node = doc.SelectSingleNode("//Settings/Numbers/DecimalSeparator")
        // If node IsNot Nothing Then
        // Settings.Numbers.DecimalSeparator = node.InnerText
        // End If

        // node = doc.SelectSingleNode("//Settings/Numbers/ThousandSeparator")
        // If node IsNot Nothing Then
        // Settings.Numbers.ThousandSeparator = node.InnerText
        // End If

        // 'Files
        // node = doc.SelectSingleNode("//Settings/Files/CompleteInfoFile")
        // If node IsNot Nothing Then
        // If Integer.TryParse(node.InnerText, value) Then
        // Select Case value
        // Case 0
        // Settings.Files.CompleteInfoFile = InformationLevelType.None
        // Case 1
        // Settings.Files.CompleteInfoFile = InformationLevelType.MandantoryFootnotesOnly
        // Case 2
        // Settings.Files.CompleteInfoFile = InformationLevelType.AllFootnotes
        // Case 3
        // Settings.Files.CompleteInfoFile = InformationLevelType.AllInformation
        // End Select
        // End If
        // End If

        // node = doc.SelectSingleNode("//Settings/Files/DoubleColumnFile")
        // If node IsNot Nothing Then
        // If Integer.TryParse(node.InnerText, value) Then
        // Select Case value
        // Case 0
        // Settings.Files.DoubleColumnFile = DoubleColumnType.NoDoubleColumns
        // Case 1
        // Settings.Files.DoubleColumnFile = DoubleColumnType.AlwaysDoubleColumns
        // Case 2
        // Settings.Files.DoubleColumnFile = DoubleColumnType.OnlyDoubleColumnsWhenSpecified
        // End Select
        // End If
        // End If

        // Catch ex As Exception
        // Logger.Warn("Error reading settings file " & path, ex)
        // End Try
        // End Sub

        #endregion


    }

}
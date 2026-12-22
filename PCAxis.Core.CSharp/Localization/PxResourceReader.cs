using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Xml;
using System.Xml.Schema;

namespace PCAxis.Paxiom.Localization
{

    /// <summary>
    /// Reader of paxiom language files
    /// </summary>
    /// <remarks></remarks>
    public class PxResourceReader : IResourceReader
    {


        private static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(PxResourceReader));

        private readonly string _culture = "";
        private readonly string _basename = "";
        private bool _validXML = true;

        private static string _languagePath = "";

        static PxResourceReader()
        {
            _languagePath = Configuration.ConfigurationHelper.LocalizationSection.FilesPath;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="basename">
        /// The basename of the paxiom language file
        /// </param>
        /// <param name="culture">
        /// The culture of the paxiom language file
        /// </param>
        /// <remarks>
        /// The basename combined with the culture gives which file to read.
        /// </remarks>
        public PxResourceReader(string basename, CultureInfo culture)
        {
            _culture = culture.ToString();
            _basename = basename;
        }

        /// <summary>
        /// Path to the folder with the language files
        /// </summary>
        /// <value>Path to the folder with the language files</value>
        /// <returns>Path to the folder with the language files</returns>
        /// <remarks>Use this property to override the setting specified in web.config</remarks>
        public static string LanguagePath
        {
            get
            {
                return _languagePath;
            }
            set
            {
                _languagePath = value;
            }
        }

        #region IResourceReader implementation
        public IEnumerator GetEnumerator()
        {
            return GetEnumerator1();
        }

        public void Close()
        {

        }

        /// <summary>
        /// Reads the paxiom language file
        /// </summary>
        /// <returns>
        /// Iterator for the language
        /// </returns>
        /// <remarks></remarks>
        public IDictionaryEnumerator GetEnumerator1()
        {
            var htLanguage = new Hashtable();
            string filename = "";
            string path = "";
            var xmldoc = new XmlDocument();
            XmlSchema schema;
            ValidationEventHandler eventHandler;
            XmlNodeList xmlnodes;
            string key = "";
            string value = "";

            if (string.IsNullOrEmpty(_culture))
            {
                filename = _basename + ".xml";
            }
            else
            {
                filename = _basename + "." + _culture + ".xml";
            }

            try
            {
                // If IO.Path.IsPathRooted(_languagePath) Then
                // path = _languagePath
                // Else
                path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _languagePath.TrimStart('\\', '/'));
                // End If

                path = Path.Combine(path, filename);

                if (File.Exists(path))
                {
                    var @file = new FileStream(path, FileMode.Open, FileAccess.Read);
                    xmldoc.Load(@file);
                    @file.Close();
                    _validXML = true;

                    var @assembly = typeof(PxResourceReader).GetTypeInfo().Assembly;
                    using (var s = assembly.GetManifestResourceStream("LanguageSchema.xsd"))
                    {
                        eventHandler = new ValidationEventHandler(ValidationEventHandler);

                        schema = XmlSchema.Read(s, eventHandler);
                        xmldoc.Schemas.Add(schema);
                        xmldoc.Validate(eventHandler);

                        if (_validXML)
                        {
                            _logger.InfoFormat("Loading language from {0}", path);
                            xmlnodes = xmldoc.GetElementsByTagName("sentence");

                            foreach (XmlNode node in xmlnodes)
                            {
                                key = node.Attributes["name"].Value;
                                value = node.Attributes["value"].Value;
                                htLanguage.Add(key, value);
                            }
                        }
                    }
                }
                else
                {
                    // _logger.WarnFormat("The Language file '{0}' does not exist", path)
                }
            }

            catch (Exception ex)
            {
            }

            return htLanguage.GetEnumerator();
        }

        IDictionaryEnumerator IResourceReader.GetEnumerator() => GetEnumerator1();

        /// <summary>
        /// Validates that the xml-file conforms with the xsd-schema
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void ValidationEventHandler(object sender, ValidationEventArgs e)
        {
            switch (e.Severity)
            {
                case XmlSeverityType.Error:
                    _logger.ErrorFormat("Validating language XML-file: " + e.Message);
                    break;
                case XmlSeverityType.Warning:
                    _logger.WarnFormat("Validating language XML-file: " + e.Message);
                    break;
            }
            _validXML = false;
        }

        private bool disposedValue = false;        // To detect redundant calls

        // IDisposable
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: free other state (managed objects).
                }

                // TODO: free your own state (unmanaged objects).
                // TODO: set large fields to null.
            }
            disposedValue = true;
        }

        #region  IDisposable Support 
        // This code added by Visual Basic to correctly implement the disposable pattern.
        public void Dispose()
        {
            // Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion
        #endregion


    }
}
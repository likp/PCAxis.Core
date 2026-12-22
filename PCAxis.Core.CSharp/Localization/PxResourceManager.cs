using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Resources;

namespace PCAxis.Paxiom.Localization
{

    /// <summary>
    /// Manager for the paxiom language files
    /// </summary>
    /// <remarks></remarks>
    public class PxResourceManager : ResourceManager
    {

        private static ConcurrentDictionary<string, PxResourceManager> _resourcemanagers;
        private string _basename = "";
        private Hashtable _resources;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="basename">The name of the xml-file to use as the fallback language</param>
        /// <remarks>
        /// Constructor is protected because PxResourceManager is implemented with the 
        /// Singelton design pattern
        /// </remarks>
        protected PxResourceManager(string basename)
        {
            _basename = basename;
            // ResourceSets = New Hashtable()
            _resources = new Hashtable();
        }

        /// <summary>
        /// Gets the resourcemanager for the given basename
        /// </summary>
        /// <param name="basename">The basename (filename) for the desired resourcemanager</param>
        /// <returns>The resourcemanager for the given basename</returns>
        /// <remarks></remarks>
        public static PxResourceManager GetResourceManager(string basename)
        {
            PxResourceManager resman = null;

            if (_resourcemanagers is null)
            {
                _resourcemanagers = new ConcurrentDictionary<string, PxResourceManager>();
            }

            if (_resourcemanagers.ContainsKey(basename))
            {
                resman = _resourcemanagers[basename];
            }
            else
            {
                resman = new PxResourceManager(basename);
                _resourcemanagers.GetOrAdd(basename, resman);
            }

            return resman;
        }

        /// <summary>
        /// Gets the default resourcemanager 
        /// </summary>      
        /// <returns>The default resourcemanager</returns>
        /// <remarks></remarks>
        public static PxResourceManager GetResourceManager()
        {
            PxResourceManager resman = null;
            string basename = Configuration.ConfigurationHelper.LocalizationSection.BaseFile;

            if (_resourcemanagers is null)
            {
                _resourcemanagers = new ConcurrentDictionary<string, PxResourceManager>();
            }

            if (_resourcemanagers.ContainsKey(basename))
            {
                resman = _resourcemanagers[basename];
            }
            else
            {
                resman = new PxResourceManager(basename);
                _resourcemanagers.GetOrAdd(basename, resman);
            }

            return resman;
        }

        /// <summary>
        /// Removes the default resourcemanager and adds it again. 
        /// New or changed sentences will then be accessible.
        /// </summary>
        /// <remarks></remarks>
        public static void ResetResourceManager()
        {
            string basename = Configuration.ConfigurationHelper.LocalizationSection.BaseFile;
            PxResourceManager resman = null;

            if (_resourcemanagers is null)
            {
                _resourcemanagers = new ConcurrentDictionary<string, PxResourceManager>();
            }

            if (_resourcemanagers.ContainsKey(basename))
            {
                resman = new PxResourceManager(basename);
                _resourcemanagers.TryRemove(basename, out resman);
            }

            resman = new PxResourceManager(basename);
            _resourcemanagers.GetOrAdd(basename, resman);
        }

        // Protected Overrides Function InternalGetResourceSet(ByVal culture As CultureInfo, _
        // ByVal createIfNotExists As Boolean, _
        // ByVal tryParents As Boolean) As ResourceSet
        // Dim rs As PxResourceSet = Nothing

        // If ResourceSets.Contains(culture.Name) Then
        // rs = CType(ResourceSets(culture.Name), PxResourceSet)
        // Else
        // rs = New PxResourceSet(_basename, culture)
        // ResourceSets.Add(culture.Name, rs)
        // End If

        // Return rs
        // End Function
        protected override ResourceSet InternalGetResourceSet(CultureInfo culture, bool createIfNotExists, bool tryParents)

        {
            PxResourceSet rs = null;

            if (_resources.Contains(culture.Name))
            {
                rs = (PxResourceSet)_resources[culture.Name];
            }
            else
            {
                lock (_resources)
                {
                    if (!_resources.Contains(culture.Name))
                    {
                        rs = new PxResourceSet(_basename, culture);
                        _resources.Add(culture.Name, rs);
                    }
                    else
                    {
                        rs = (PxResourceSet)_resources[culture.Name];
                    }
                }

            }

            return rs;
        }


        /// <summary>
        /// Loads a language into the resource manager.
        /// </summary>
        /// <param name="language">The language to be loaded</param>
        /// <returns>True if the language were succesfully loaded otherwise False.</returns>
        /// <remarks>This function is used to explicitly load a language into the resource manager.</remarks>
        // Public Function LoadLanguage(ByVal language As Language) As Boolean
        // Try
        // Dim culture As New CultureInfo(language.Name)
        // Dim rs As PxResourceSet = Nothing

        // rs = CType(InternalGetResourceSet(culture, True, True), PxResourceSet)
        // rs.LoadLanguage(language)

        // Return True
        // Catch ex As Exception
        // Return False
        // End Try
        // End Function

        /// <summary>
        /// Returns a sentece
        /// </summary>
        /// <param name="name">
        /// Key for the sentence to return
        /// </param>
        /// <returns>
        /// The sentence associated with the name parameter in the language defined by the 
        /// current thread.
        /// </returns>
        /// <remarks>
        /// If the sentence is not defined in the language of the current thread the
        /// fallback sentence is returned.
        /// </remarks>
        public override string GetString(string name)

        {

            string value = "";

            value = base.GetString(name);


            if (string.IsNullOrEmpty(value))
            {
                return name;
            }
            else
            {
                return value;
            }
        }

        /// <summary>
        /// Returns a sentence
        /// </summary>
        /// <param name="name">
        /// Key for the sentence to return
        /// </param>
        /// <param name="culture">
        /// Return the sentence in the language defined by culture
        /// </param>
        /// <returns>
        /// The sentence associated with the name parameter in the language defined by
        /// the culture parameter
        /// </returns>
        /// <remarks>
        /// If the sentence is not defined in the language given by culture the fallback
        /// sentence. If the sentence is not the fallback language either the key value
        /// is returned.
        /// </remarks>
        public override string GetString(string name, CultureInfo culture)
        {

            string value = "";

            value = base.GetString(name, culture);

            if (string.IsNullOrEmpty(value))
            {
                return name;
            }
            else
            {
                return value;
            }
        }

        /// <summary>
        /// Returns a sentence
        /// </summary>
        /// <param name="name">Key for the sentence to return</param>
        /// <param name="lang">Return the sentence in the language defined by lang</param>
        /// <returns>
        /// The sentence associated with the name parameter in the language defined by
        /// the culture parameter
        /// </returns>
        /// <remarks>
        /// This overload of GetString hides the creation of CultureInfo needed to get the sentence.
        /// If lang has a value of a not supported language the default language is used.
        /// </remarks>
        public string GetString(string name, string lang)
        {
            CultureInfo ci;

            if (string.IsNullOrEmpty(name))
            {
                return string.Empty;
            }

            if (string.IsNullOrEmpty(lang))
            {
                return GetString(name);
            }

            try
            {
                ci = new CultureInfo(lang);
            }
            catch (Exception ex)
            {
                ci = null;
            }

            if (ci is not null)
            {
                return GetString(name, ci);
            }
            else
            {
                return GetString(name);
            }
        }

    }
}
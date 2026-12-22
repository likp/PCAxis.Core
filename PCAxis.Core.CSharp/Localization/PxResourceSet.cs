using System;
using System.Globalization;
using System.Resources;

namespace PCAxis.Paxiom.Localization
{
    /// <summary>
    /// Contains all sentences for one language.
    /// </summary>
    /// <remarks></remarks>
    public class PxResourceSet : ResourceSet
    {

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="basename">
        /// The basename of the paxiom language file containing the sentences for the language
        /// </param>
        /// <param name="culture">
        /// The culture of the language
        /// </param>
        /// <remarks></remarks>
        public PxResourceSet(string basename, CultureInfo culture) : base(new PxResourceReader(basename, culture))
        {
        }

        /// <summary>
        /// Get a reader for the paxion language files
        /// </summary>
        /// <returns>
        /// The reader for the paxiom language files
        /// </returns>
        /// <remarks></remarks>
        public override Type GetDefaultReader()
        {
            return typeof(PxResourceReader);
        }

        /// <summary>
        /// Loads a language into the resourceset.
        /// </summary>
        /// <param name="language">The language to be loaded</param>
        /// <returns>True if the language were succesfully loaded otherwise False.</returns>
        /// <remarks>
        /// This function is used to explicitly load a language into the resourceset.
        /// Existing entries in the resourceset will be replaced and new ones will be added.
        /// </remarks>
        // Public Function LoadLanguage(ByVal language As Language) As Boolean
        // Try
        // For Each sentence As Sentence In language
        // If Me.Table.Contains(sentence.Name) Then
        // Me.Table(sentence.Name) = sentence.Value
        // Else
        // Me.Table.Add(sentence.Name, sentence.Value)
        // End If
        // Next

        // Return True
        // Catch ex As Exception
        // Return False
        // End Try
        // End Function

    }
}
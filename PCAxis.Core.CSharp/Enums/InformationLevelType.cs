
namespace PCAxis.Paxiom
{
    /// <summary>
    /// Specifies how much information that should be shown
    /// </summary>
    /// <remarks></remarks>
    public enum InformationLevelType
    {
        /// <summary>
        /// Show no information
        /// </summary>
        /// <remarks></remarks>
        None = 0,
        /// <summary>
        /// Show only mandatory footnotes
        /// </summary>
        /// <remarks></remarks>
        MandantoryFootnotesOnly = 1,
        /// <summary>
        /// Show all footnotes
        /// </summary>
        /// <remarks></remarks>
        AllFootnotes = 2,
        /// <summary>
        /// Show all footnotes and information
        /// </summary>
        /// <remarks></remarks>
        AllInformation = 3
    }

}
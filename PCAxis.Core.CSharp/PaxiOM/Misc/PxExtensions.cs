
namespace PCAxis.Paxiom.Extensions
{

    /// <summary>
    /// Extension methods for Paxiom
    /// </summary>
    /// <remarks></remarks>
    public static class PxExtensions
    {

        /// <summary>
        /// Get a localized string from PxResourceManager
        /// </summary>
        /// <param name="obj">Can be called from within all objects</param>
        /// <param name="key">Key for the string to get</param>
        /// <returns>The localized string defined by the language of the current thread</returns>
        /// <remarks></remarks>
        public static string GetLocalizedString(this object obj, string key)
        {
            return Localization.PxResourceManager.GetResourceManager().GetString(key);
        }

        /// <summary>
        /// Get a localized string from PxResourceManager
        /// </summary>
        /// <param name="meta">PXMeta object</param>
        /// <param name="key">Key for the string to get</param>
        /// <returns>The localized string defined by the current language of the PXMeta object</returns>
        /// <remarks></remarks>
        public static string GetLocalizedString(this PXMeta meta, string key)
        {
            return Localization.PxResourceManager.GetResourceManager().GetString(key, meta.CurrentLanguage);
        }

    }

}
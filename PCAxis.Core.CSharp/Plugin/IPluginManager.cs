using System;

namespace PCAxis.PlugIn
{

    /// <summary>
    /// A manager for loading an activating plugins
    /// </summary>
    /// <remarks></remarks>
    public interface IPlugInManager
    {

        /// <summary>
        /// Loads a plugin by id
        /// </summary>
        /// <param name="id">the identity of the plugin</param>
        /// <returns>A new instans of the plugin</returns>
        /// <remarks></remarks>
        IPlugIn GetPlugIn(Guid id);

        /// <summary>
        /// Loads a plugin by id
        /// </summary>
        /// <param name="id">the identity of the plugin which should be a guid</param>
        /// <returns>A new instans of the plugin</returns>
        /// <remarks></remarks>
        IPlugIn GetPlugIn(string id);

        /// <summary>
        /// Gets all plugins that implements a specific interface.
        /// </summary>
        /// <param name="interface">name of the interface that the plugin should implement</param>
        /// <returns>and array of new plugin instances</returns>
        /// <remarks></remarks>
        IPlugIn[] GetPlugIns(string @interface);

    }

}
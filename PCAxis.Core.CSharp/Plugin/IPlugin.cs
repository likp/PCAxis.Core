using System;
using System.Collections.Generic;

namespace PCAxis.PlugIn
{

    public interface IPlugIn
    {
        Guid Id { get; }
        string Name { get; }
        string Description { get; }
        void Initialize(IPlugInHost host, Dictionary<string, string> configuration);
        void Terminate();
    }

}
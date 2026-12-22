using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Registry for all groupings
    /// </summary>
    /// <remarks></remarks>
    public class GroupRegistry
    {

        #region GroupingInfoMeta class
        /// <summary>
        /// Holds metadata about a specific GroupingInfo-object
        /// </summary>
        /// <remarks></remarks>
        private class GroupingInfoMeta
        {
            /// <summary>
            /// The Valueset the GroupInfo object belong to
            /// </summary>
            /// <remarks></remarks>
            public Valueset Valueset;
            /// <summary>
            /// Path to the .agg-file 
            /// </summary>
            /// <remarks></remarks>
            public string Path;
            /// <summary>
            /// If the GroupInfo belongs to the default grouping directory or not
            /// </summary>
            /// <remarks></remarks>
            public bool DefaultDirectory;
        }
        #endregion

        private static GroupRegistry _groupRegistry;
        private bool _groupingsLoaded = false;
        private readonly string _groupingDir;
        private readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(GroupRegistry));

        /// <summary>
        /// Contains loaded valuesets. Used to determine if a valueset file has been loaded into the registry or not.
        /// Key = Full path to the valueset file (directory path + filename)
        /// Value = The valueset
        /// </summary>
        /// <remarks></remarks>
        private Dictionary<string, Valueset> _valuesets = new Dictionary<string, Valueset>();

        /// <summary>
        /// Tells which valueset a domain belongs to
        /// Key = Domain name
        /// Value = Dictionary of valuesets. Key = Path without filename to the valueset. Value = The valueset.
        /// </summary>
        /// <remarks></remarks>
        private Dictionary<string, Dictionary<string, Valueset>> _domains = new Dictionary<string, Dictionary<string, Valueset>>();

        /// <summary>
        /// Tells which GroupingInfoMeta that belongs to the GroupingInfo object
        /// Key = GroupingInfo object
        /// Value = Corresponding GroupingInfoMeta object
        /// </summary>
        /// <remarks></remarks>
        private Dictionary<GroupingInfo, GroupingInfoMeta> _groupingInfoMeta = new Dictionary<GroupingInfo, GroupingInfoMeta>();

        /// <summary>
        /// Path to the groupings files
        /// </summary>
        /// <remarks></remarks>
        private static string _groupingsPath = "~/";

        /// <summary>
        /// If strict check will be done for if aggregations belongs to the current valueset or not 
        /// </summary>
        /// <remarks></remarks>
        private bool _strict = true;

        /// <summary>
        /// Shared constructor
        /// </summary>
        /// <remarks></remarks>
        static GroupRegistry()
        {
            try
            {
                // Get path to the groupings files if it is defined in web.config
                if (Configuration.ConfigurationHelper.GroupingSection is not null)
                {
                    if (Configuration.ConfigurationHelper.GroupingSection.FilesPath is not null)
                    {
                        _groupingsPath = Configuration.ConfigurationHelper.GroupingSection.FilesPath;
                    }
                }
            }

            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// Path to the groupings files folder
        /// </summary>
        /// <value>Path to the groupings files folder</value>
        /// <returns>Path to the groupings files folder</returns>
        /// <remarks>Setting the property will override the web.config setting for the groupings files path</remarks>
        public static string GroupingsPath
        {
            get
            {
                return _groupingsPath;
            }
            set
            {
                _groupingsPath = value;
            }
        }

        /// <summary>
        /// If strict check will be performed on aggregations before they are added to a valueset or not
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool Strict
        {
            get
            {
                return _strict;
            }
            set
            {
                _strict = value;
            }
        }

        /// <summary>
        /// Gets the GroupRegistry object
        /// </summary>
        /// <returns>The GroupRegistry object</returns>
        /// <remarks></remarks>
        public static GroupRegistry GetRegistry()
        {
            if (_groupRegistry is null)
            {
                _groupRegistry = new GroupRegistry();
            }

            return _groupRegistry;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks>
        /// Constructor is protected because GroupRegistry is implemented with the 
        /// Singelton design pattern
        /// </remarks>
        protected GroupRegistry()
        {
            _logger.InfoFormat("GroupRegistry created");

            if (Path.IsPathRooted(_groupingsPath))
            {
                _groupingDir = _groupingsPath;
            }
            else
            {
                _groupingDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _groupingsPath.TrimStart('\\', '/'));
            }

            if (!Directory.Exists(_groupingDir))
            {
                _logger.WarnFormat("Groupingdirectory does not exists {0}", _groupingDir);
                _groupingDir = string.Empty;
            }

        }

        /// <summary>
        /// Loads all available groupings into the registry.
        /// </summary>
        /// <remarks>
        /// Groupings are loaded from the directory specified in the config-file
        /// </remarks>
        public void LoadGroupings()
        {
            LoadGroupings(null);
        }


        /// <summary>
        /// Loads available groupings asynchronously
        /// </summary>
        /// <remarks></remarks>
        public void LoadGroupingsAsync()
        {
            if (!System.Threading.ThreadPool.QueueUserWorkItem(new System.Threading.WaitCallback(LoadGroupings)))
            {
                // The task could not be queued...
                _logger.ErrorFormat("Error when queing work to load groupings from {0}", _groupingDir);
            }
        }

        /// <summary>
        /// Load Groupings
        /// </summary>
        /// <param name="stateInfo"></param>
        /// <remarks></remarks>
        private void LoadGroupings(object stateInfo)
        {
            DirectoryInfo dir;

            try
            {
                if (_groupingDir.Equals(string.Empty))
                {
                    return;
                }

                _logger.InfoFormat("Start loading groupings from {0}", _groupingDir);

                dir = new DirectoryInfo(_groupingDir);


                foreach (FileInfo f in dir.GetFiles("*", SearchOption.AllDirectories))
                {
                    // Get avaliable groupings from the vs-files in the directory
                    if (f.Extension.ToLower().Equals(".vs"))
                    {
                        ReadValuesetFile(f, _valuesets, _domains, _groupingInfoMeta, true);
                    }
                }

                _groupingsLoaded = true;
                _logger.InfoFormat("Finished loading groupings from {0}", _groupingDir);
            }

            catch (Exception ex)
            {
                _logger.ErrorFormat("Error when loading groupings from {0} : {1}", _groupingDir, ex.Message);
                return;
            }
        }

        /// <summary>
        /// The registry are emptied and the (default) grouping directory are reloaded
        /// All other groupings that may have been in the registry are deleted from the registry.
        /// </summary>
        /// <remarks></remarks>
        public void ReloadGroupings()
        {
            ReloadGroupings(null);
        }

        /// <summary>
        /// The registry are emptied and the (default) grouping directory are reloaded asynchronously
        /// All other groupings that may have been in the registry are deleted from the registry.
        /// </summary>
        /// <remarks></remarks>
        public void ReloadGroupingsAsync()
        {
            if (!System.Threading.ThreadPool.QueueUserWorkItem(new System.Threading.WaitCallback(ReloadGroupings)))
            {
                // The task could not be queued...
                _logger.ErrorFormat("Error when queing work to reload groupings from {0}", _groupingDir);
            }
        }

        /// <summary>
        /// The registry are emptied and the (default) grouping directory are reloaded
        /// All other groupings that may have been in the registry are deleted from the registry.
        /// </summary>
        /// <remarks></remarks>
        private void ReloadGroupings(object stateInfo)
        {
            DirectoryInfo dir;

            _groupingsLoaded = false;

            try
            {
                // Temporary dictionaries
                var valuesets = new Dictionary<string, Valueset>();
                var domains = new Dictionary<string, Dictionary<string, Valueset>>();
                var groupingInfoMeta = new Dictionary<GroupingInfo, GroupingInfoMeta>();

                if (_groupingDir.Equals(string.Empty))
                {
                    return;
                }

                dir = new DirectoryInfo(_groupingDir);

                foreach (FileInfo f in dir.GetFiles("*", SearchOption.AllDirectories))
                {
                    // Get avaliable groupings from the vs-files in the directory
                    if (f.Extension.ToLower().Equals(".vs"))
                    {
                        ReadValuesetFile(f, valuesets, domains, groupingInfoMeta, true);
                    }
                }

                // Assign new dictionaries to members
                _valuesets = valuesets;
                _domains = domains;
                _groupingInfoMeta = groupingInfoMeta;

                _groupingsLoaded = true;
                _logger.InfoFormat("Groupings are reloaded successfully from {0}", _groupingDir);
            }

            catch (Exception ex)
            {
                _logger.ErrorFormat("Error when loading groupings from {0} : {1}", _groupingDir, ex.Message);
                return;
            }

        }

        /// <summary>
        /// Loads the groupings in the specified path that belongs to the specified domain into the registry
        /// </summary>
        /// <param name="path">The path where to look for groupings</param>
        /// <param name="domain">The domain that the groupings to load shall belong to</param>
        /// <remarks></remarks>
        public void LoadGroupingsForPathAndDomain(string path, string domain)
        {
            DirectoryInfo dir;

            if (!Directory.Exists(path))
            {
                return;
            }

            if (domain is null)
            {
                return;
            }

            dir = new DirectoryInfo(path);

            foreach (FileInfo f in dir.GetFiles())
            {
                // Get avaliable groupings from the vs-files in the directory
                if (f.Extension.ToLower().Equals(".vs"))
                {
                    if (CheckDomain(f, domain))
                    {
                        ReadValuesetFile(f, _valuesets, _domains, _groupingInfoMeta, false);
                    }
                }
            }

        }

        /// <summary>
        /// Reads and loads the specified valueset (.vs) file into the GroupRegistry.
        /// All groupings (.agg) files in the valueset file are also loaded into the GroupRegistry.
        /// </summary>
        /// <param name="f">FileInfo object for the Valueset (.vs) file</param>
        /// <param name="valuesetDict">Dictionary of valuesets</param>
        /// <param name="domainsDict">Dictionary that tells which valueset a domain belongs to</param>
        /// <param name="groupingInfoMetaDict">Dictionary that tells which GroupingInfoMeta that belongs to a specific GroupingInfo object</param>
        /// <param name="defaultDirectory">Tells if the .vs file is in the (default) grouping directory or not</param>
        /// <remarks></remarks>
        private void ReadValuesetFile(FileInfo f, Dictionary<string, Valueset> valuesetDict, Dictionary<string, Dictionary<string, Valueset>> domainsDict, Dictionary<GroupingInfo, GroupingInfoMeta> groupingInfoMetaDict, bool defaultDirectory)
        {
            Valueset vs;
            var ini = new IniFile(f.FullName);
            ini.Load();
            IEnumerable<string> col1, col2;
            string code;
            string value;
            string domain;
            Dictionary<string, Valueset> vsDict;
            string vsPath;
            string grouping;
            GroupingInfo gi;
            string groupingPath = "";
            string valuesetName;
            string groupingName;
            GroupingInfoMeta giMeta;

            if (!File.Exists(f.FullName))
            {
                _logger.ErrorFormat("Valueset file does not exist {0}", f.FullName);
                return;
            }

            try
            {
                // Is the valueset with this path already added to the registry?
                if (!valuesetDict.ContainsKey(f.FullName))
                {
                    // 1. Set Valueset metadata
                    // 2. Add values to valueset
                    // --------------------------
                    vs = new Valueset()
                    {
                        Name = ini.GetValue("descr", "name").ToLower(),
                        Prestext = ini.GetValue("descr", "prestext")
                    };


                    col1 = ini.GetAllKeysInSection("valuecode");
                    col2 = ini.GetAllKeysInSection("valuetext");

                    if (col1.Count() != col2.Count())
                    {
                        throw new PXException("Valuecode and valuetext section must contain the same number of entries");
                    }

                    for (int i = 0, loopTo = col1.Count() - 1; i <= loopTo; i++)
                    {
                        code = ini.GetValue("valuecode", col1.ElementAtOrDefault(i));
                        if (i.Equals(999) & code.Equals("****"))
                        {
                            // Handle .vsc and .vsn files
                            ReadLargeValueset(f.FullName, vs);
                            break;
                        }
                        else
                        {
                            value = ini.GetValue("valuetext", col2.ElementAtOrDefault(i));
                            if (!vs.Values.ContainsKey(code))
                            {
                                vs.Values.Add(code, value);
                            }
                        }
                    }

                    // 3. Add groupings to valueset
                    // ---------------------------
                    // Get all keys in aggreg section
                    col1 = ini.GetAllKeysInSection("aggreg");

                    for (int i = 0, loopTo1 = col1.Count() - 1; i <= loopTo1; i++)
                    {
                        grouping = ini.GetValue("aggreg", col1.ElementAtOrDefault(i));
                        groupingPath = Path.Combine(f.DirectoryName, grouping);
                        if (File.Exists(groupingPath))
                        {
                            var iniGrp = new IniFile(groupingPath);
                            iniGrp.Load();
                            valuesetName = iniGrp.GetValue("aggreg", "valueset").ToLower();
                            // Verify that the aggregation belongs to the valueset (or if not check shall be done...)
                            if (_strict == false | valuesetName.Equals(vs.Name))
                            {
                                // Get name from the .agg file
                                groupingName = iniGrp.GetValue("aggreg", "name");
                                // Always use aggregated values for PX-file groupings
                                gi = new GroupingInfo(grouping)
                                {
                                    Name = groupingName,
                                    GroupPres = GroupingIncludesType.AggregatedValues
                                };
                                vs.Groupings.Add(gi);

                                giMeta = new GroupingInfoMeta()
                                {
                                    Valueset = vs,
                                    Path = groupingPath,
                                    DefaultDirectory = defaultDirectory
                                };

                                // Add to groupingInfoMeta dictionary
                                groupingInfoMetaDict.Add(gi, giMeta);
                            }
                        }
                    }

                    // 4. Add valueset to the valueset dictionary, full path to .vs-file is used as key
                    // --------------------------------------------------------------------------------
                    valuesetDict.Add(f.FullName, vs);

                    // 5. Add the domain(s) to the domain dictionary
                    // -------------------------------------------
                    // Get all keys in domain section
                    col1 = ini.GetAllKeysInSection("domain");

                    for (int i = 0, loopTo2 = col1.Count() - 1; i <= loopTo2; i++)
                    {
                        domain = ini.GetValue("domain", col1.ElementAtOrDefault(i)).ToLower();

                        if (defaultDirectory)
                        {
                            vsPath = "";
                        }
                        else
                        {
                            vsPath = Path.GetDirectoryName(groupingPath);
                        }

                        if (domainsDict.ContainsKey(domain))
                        {
                            vsDict = domainsDict[domain];
                            if (!vsDict.ContainsKey(vsPath))
                            {
                                vsDict.Add(vsPath, vs);
                            }
                            else
                            {
                                _logger.Info(domain + " already loaded for " + vsPath);
                            }
                        }
                        else
                        {
                            vsDict = new Dictionary<string, Valueset>() { { vsPath, vs } };
                            domainsDict.Add(domain, vsDict);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.ErrorFormat("Error loading the valueset file: {0}, Error message: {1}", f.FullName, ex.Message);
                return;
            }

        }

        /// <summary>
        /// If the valueset contains more than 1000 values only the first 999 values are located in the .vs file.
        /// The rest of the values are located in two other files .vsc (codes) and .vsn (value texts).
        /// This method loads codes and value texts from these files into the valueset
        /// </summary>
        /// <param name="valuesetFile">Path of the .vs file</param>
        /// <param name="vs">Valueset object</param>
        /// <remarks></remarks>
        private void ReadLargeValueset(string valuesetFile, Valueset vs)
        {
            if (File.Exists(valuesetFile + "c"))
            {
                // .vsc file exists

                bool vsnExist = File.Exists(valuesetFile + "n"); // If .vsn file exists or not
                var values = new List<string>();
                string value;
                string code;
                int i = 0;

                try
                {
                    if (vsnExist)
                    {
                        using (var vsn = new StreamReader(valuesetFile + "n"))
                        {
                            // Add all valuetexts in .vsn file to list
                            while (vsn.Peek() >= 0)
                                values.Add(vsn.ReadLine().Trim());
                        }
                    }

                    using (var vsc = new StreamReader(valuesetFile + "c"))
                    {
                        while (vsc.Peek() >= 0)
                        {
                            // Get code from .vsc file
                            code = vsc.ReadLine().Trim();

                            if (vsnExist)
                            {
                                value = values[i];
                            }
                            else
                            {
                                value = code;
                            }

                            // Add code and value to the valueset
                            vs.Values.Add(code, value);
                            i += 1;
                        }
                    }
                }
                catch (Exception e)
                {
                    _logger.ErrorFormat("Error reading large valueset for file {0}", valuesetFile);
                    return;
                }
            }
        }

        /// <summary>
        /// Checks that the given valueset file (.vs) has the specified domain
        /// </summary>
        /// <param name="f">The (.vs) file to check</param>
        /// <param name="domain">The wanted domain</param>
        /// <returns>True if the valueset belongs to the specified domain, else false</returns>
        /// <remarks></remarks>
        private bool CheckDomain(FileInfo f, string domain)
        {
            var ini = new IniFile(f.FullName);
            ini.Load();
            System.Collections.Specialized.StringCollection domains;
            string name;

            if (!File.Exists(f.FullName))
            {
                return false;
            }

            // Get all keys in domain section
            domains = (System.Collections.Specialized.StringCollection)ini.GetAllKeysInSection("domain");

            for (int i = 0, loopTo = domains.Count - 1; i <= loopTo; i++)
            {
                name = ini.GetValue("domain", domains[i]);
                if ((domain.ToLower() ?? "") == (name.ToLower() ?? ""))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Get all default groupings for the specified domain
        /// </summary>
        /// <param name="domain">The name of the domain to get groupings for</param>
        /// <returns>List of GroupingInfo-objects that the describes the available groupings</returns>
        /// <remarks></remarks>
        public List<GroupingInfo> GetDefaultGroupings(string domain)
        {
            return GetGroupingsFromPath(domain, "");
        }

        /// <summary>
        /// Get all groupings from the specified path (not belonging to the default path)
        /// </summary>
        /// <param name="domain">The name of the domain to get groupings for</param>
        /// <param name="path">Path of the groupings</param>
        /// <returns>List of GroupingInfo-objects that the describes the available groupings</returns>
        /// <remarks></remarks>
        public List<GroupingInfo> GetGroupingsFromPath(string domain, string path)
        {
            if (!string.IsNullOrEmpty(domain))
            {
                domain = domain.ToLower();
                if (_domains.ContainsKey(domain))
                {
                    var lst = new List<GroupingInfo>();

                    if (_domains[domain].ContainsKey(path))
                    {
                        foreach (GroupingInfo gi in _domains[domain][path].Groupings)
                            lst.Add(gi);
                    }

                    return lst;

                }
            }

            // Return empty list
            return new List<GroupingInfo>();
        }

        /// <summary>
        /// Get grouping by id
        /// </summary>
        /// <param name="id">Grouping id</param>
        /// <returns>Grouping identified by id. If not found Nothing is returned</returns>
        public Grouping GetGrouping(string id)
        {

            foreach (GroupingInfo groupInfo in _groupingInfoMeta.Keys)
            {
                if (groupInfo.ID.Equals(id, StringComparison.InvariantCultureIgnoreCase))
                {
                    return GetGrouping(groupInfo);
                }
            }

            return null;
        }

        /// <summary>
        /// Get the specified grouping. 
        /// </summary>
        /// <param name="gi">
        /// The GroupingInfo object that represents the Grouping
        /// Reads the .agg file specified by gi.
        /// </param>
        /// <returns>The specified grouping</returns>
        /// <remarks></remarks>
        public Grouping GetGrouping(GroupingInfo gi)
        {
            var grouping = new Grouping();
            IniFile ini;
            string path;
            IEnumerable<string> groupCodeKeys;
            IEnumerable<string> childCodeKeys;
            Group @group;
            GroupingInfoMeta giMeta;

            if (!_groupingInfoMeta.ContainsKey(gi))
            {
                return null;
            }

            giMeta = _groupingInfoMeta[gi];

            if (giMeta is null)
            {
                return null;
            }

            if (giMeta.Valueset is null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(giMeta.Path))
            {
                return null;
            }

            path = giMeta.Path;

            if (!File.Exists(path))
            {
                throw new PXException("Could not load grouping");
            }

            ini = new IniFile(path);
            ini.Load();

            grouping.ID = gi.ID;
            grouping.Name = ini.GetValue("aggreg", "name");
            grouping.Map = ini.GetValue("aggreg", "map");

            // Add groups to the grouping
            groupCodeKeys = ini.GetAllKeysInSection("aggtext");
            foreach (string groupCodeKey in groupCodeKeys)
            {
                group = new Group()
                {
                    GroupCode = ini.GetValue("aggreg", groupCodeKey),
                    Name = ini.GetValue("aggtext", groupCodeKey)
                };

                // Add childcodes to the group
                childCodeKeys = ini.GetAllKeysInSection(group.GroupCode);
                foreach (string childCodeKey in childCodeKeys)
                {
                    var child = new GroupChildValue() { Code = ini.GetValue(group.GroupCode, childCodeKey) };
                    bool localTryGetValue() { string argvalue = child.Name; var ret = giMeta.Valueset.Values.TryGetValue(child.Code, out argvalue); child.Name = argvalue; return ret; }

                    if (localTryGetValue())
                    {
                        group.ChildCodes.Add(child);
                    }
                }

                grouping.Groups.Add(group);
            }

            return grouping;
        }

        /// <summary>
        /// Are groupings loaded or not?
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool GroupingsLoaded
        {
            get
            {
                return _groupingsLoaded;
            }
        }
    }
}
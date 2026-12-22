using System.Configuration;

namespace PCAxis.Paxiom.Configuration.Sections
{
    public class GroupingSection : ConfigurationSection
    {

        private const string CONFIG_FILESPATH = "filespath";

        public GroupingSection()
        {
            // Set defaultvalues if no config file is present
            FilesPath = "";
        }

        [ConfigurationProperty(CONFIG_FILESPATH, IsRequired = true)]
        public string FilesPath
        {
            get
            {
                return this[CONFIG_FILESPATH].ToString();
            }
            set
            {
                this[CONFIG_FILESPATH] = value;
            }
        }
    }
}
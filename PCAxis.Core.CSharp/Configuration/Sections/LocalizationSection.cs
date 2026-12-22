using System.Configuration;

namespace PCAxis.Paxiom.Configuration.Sections
{
    public class LocalizationSection : ConfigurationSection
    {

        private const string CONFIG_FILESPATH = "filespath";
        private const string CONFIG_BASEFILE = "basefile";

        public LocalizationSection()
        {
            // Set defaultvalues if no config file is present
            FilesPath = "";
            BaseFile = "pxlang";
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

        [ConfigurationProperty(CONFIG_BASEFILE, IsRequired = true)]
        public string BaseFile
        {
            get
            {
                return this[CONFIG_BASEFILE].ToString();
            }
            set
            {
                this[CONFIG_BASEFILE] = value;
            }
        }

    }
}
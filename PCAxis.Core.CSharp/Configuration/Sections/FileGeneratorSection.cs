using System.Configuration;

namespace PCAxis.Paxiom.Configuration.Sections
{
    public class FileGeneratorSection : ConfigurationSection
    {

        private const string CONFIG_FILEPATH = "filepath";

        [ConfigurationProperty(CONFIG_FILEPATH, IsRequired = true)]
        public string ConfigFilePath
        {
            get
            {
                return this[CONFIG_FILEPATH].ToString();
            }
            set
            {
                this[CONFIG_FILEPATH] = value;
            }
        }

    }
}
using System.Configuration;
using PCAxis.Paxiom.Configuration.Sections;

namespace PCAxis.Paxiom.Configuration
{
    public class ConfigurationHelper
    {

        private const string CONFIG_LOCALIZATION = "pcaxis/paxiom/localization";
        private const string CONFIG_FILEGENERATOR = "pcaxis/paxiom/filegenerator";
        private const string CONFIG_GROUPING = "pcaxis/paxiom/grouping";

        public static LocalizationSection LocalizationSection
        {
            get
            {
                if (ConfigurationManager.GetSection(CONFIG_LOCALIZATION) is null)
                {
                    return new LocalizationSection();
                }
                else
                {
                    return (LocalizationSection)ConfigurationManager.GetSection(CONFIG_LOCALIZATION);
                }
            }
        }

        public static FileGeneratorSection FileGeneratorSection
        {
            get
            {
                return (FileGeneratorSection)ConfigurationManager.GetSection(CONFIG_FILEGENERATOR);
            }
        }

        public static GroupingSection GroupingSection
        {
            get
            {
                if (ConfigurationManager.GetSection(CONFIG_GROUPING) is null)
                {
                    return new GroupingSection();
                }
                else
                {
                    return (GroupingSection)ConfigurationManager.GetSection(CONFIG_GROUPING);
                }
            }
        }
    }
}
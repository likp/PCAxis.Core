using System;

namespace PCAxis.Paxiom.Configuration
{

    public static class AppSettingsHelper
    {

        public static string GetAppSettingsPath(string setting)
        {
            string p = System.Configuration.ConfigurationManager.AppSettings[setting];

            if (setting is null)
            {
                return null;
            }

            if (System.IO.Path.IsPathRooted(p))
            {
                return p;
            }
            p = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, p);

            return System.IO.Path.GetFullPath(new Uri(p).LocalPath);
        }

    }

}
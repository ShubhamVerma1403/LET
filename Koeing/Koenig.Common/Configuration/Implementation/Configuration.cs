using System.Configuration;

namespace Koenig.Common.Configuration.Implementation
{
    public class Configuration :IConfiguration
    {
        public bool GetAppSettingAsBoolean(string key)
        {
            string setting = ConfigurationManager.AppSettings[key];

            bool result;

            if (string.IsNullOrWhiteSpace(setting) || !bool.TryParse(setting, out result))
            {
                return false;
            }

            return result;
        }

        public string GetAppSetting(string key)
        {
            return ConfigurationManager.AppSettings[key];
        }

        public string GetConnectionString(string key)
        {
            return ConfigurationManager.ConnectionStrings[key].ConnectionString;
        }
    }
}

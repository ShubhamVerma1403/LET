using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.Common.Configuration
{
    public interface IConfiguration
    {
        string GetAppSetting(string key);

        string GetConnectionString(string key);

        bool GetAppSettingAsBoolean(string key);
    }
}

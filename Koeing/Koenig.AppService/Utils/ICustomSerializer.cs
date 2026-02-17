using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Utils
{
    public interface ICustomSerializer
    {
        T SerializeFromString<T>(string xml);

        string SerializeToString(object obj);
    }
}

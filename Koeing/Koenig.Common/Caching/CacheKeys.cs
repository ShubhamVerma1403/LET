using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.Common.Caching
{
    public class CacheKeys
    {
        public static string Subscribe(int Id)
        {
            return "subscribe-id-" + Id;
        }
        public static string Subscribe(string email)
        {
            return "subscribe-email-" + email;
        }
    }
}

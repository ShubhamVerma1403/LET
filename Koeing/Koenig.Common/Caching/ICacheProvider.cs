using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.Common.Caching
{
    public interface ICacheProvider
    {
        void Add(object item, string key);

        void Add(object item, string key, TimeSpan duration);

        void Clear(string key);

        bool Exists(string key);

        T Get<T>(string key) where T : class;

        T GetOrAddAndGet<T>(string key, Func<T> action) where T : class;

        T GetOrAddAndGet<T>(string key, TimeSpan duration, Func<T> action) where T : class;
    }
}

using System;
using System.Runtime.Caching;

namespace Koenig.Common.Caching.Implementation
{
    public class MemoryCacheProvider : ICacheProvider
    {
        private const int DefaultDurationMinutes = 120;

        private static readonly ObjectCache Cache = MemoryCache.Default;
        private static object lockObject = new object();

        public void Add(object item, string key)
        {
            Cache.Add(key, item, DateTimeOffset.Now.AddMinutes(DefaultDurationMinutes));
        }

        public void Add(object item, string key, TimeSpan duration)
        {
            Cache.Add(key, item, DateTimeOffset.Now.Add(duration));
        }

        public void Clear(string key)
        {
            Cache.Remove(key);
        }

        public bool Exists(string key)
        {
            return Cache.Contains(key);
        }

        public T Get<T>(string key) where T : class
        {
            return Cache.Get(key) as T;
        }

        /// <summary>
        /// Performs the check/lock/check pattern to handle multiple threads calling this at the same time. If the cache
        /// entry does not exist it will invoke the action, insert the result into the cache, then return.
        /// If you can come up with a better name for this method, feel free to rename :)
        /// </summary>
        public T GetOrAddAndGet<T>(string key, Func<T> action) where T : class
        {
            return GetOrAddAndGet(key, TimeSpan.FromMinutes(DefaultDurationMinutes), action);
        }

        /// <summary>
        /// Performs the check/lock/check pattern to handle multiple threads calling this at the same time. If the cache
        /// entry does not exist it will invoke the action, insert the result into the cache, then return.
        /// If you can come up with a better name for this method, feel free to rename :)
        /// </summary>
        public T GetOrAddAndGet<T>(string key, TimeSpan duration, Func<T> action) where T : class
        {
            if (Exists(key))
            {
                return Get<T>(key);
            }

            lock (lockObject)
            {
                //another thread may have updated the cache while we waited for the lock, so check again
                if (Exists(key))
                {
                    return Get<T>(key);
                }

                T cacheItem = action();

                if (cacheItem != null)
                {
                    Add(cacheItem, key, duration);
                }

                return cacheItem;
            }
        }
    }
}

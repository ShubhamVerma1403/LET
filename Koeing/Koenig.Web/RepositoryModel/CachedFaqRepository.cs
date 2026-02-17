using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web;
using System.Runtime.Caching;
using System.Collections;
using System.Threading.Tasks;

namespace Koenig.Web.RepositoryModel
{
    public class CachedFaqRepository
    {
        private static readonly object CacheLockObject = new object();
        public List<T> GetOrSetVendor<T>(Func<List<T>> getItemCallback) where T : class
        {
            const string cacheKey = "HomePageVenor";

            // Retrieve the value from the cache, see if it's there.
            var result = HttpRuntime.Cache[cacheKey] as List<T>;

            // If it's not in the cache OR we force a reload...
            if (result == null)
            {
                // ...then perform a lock.
                lock (CacheLockObject)
                {
                    // Check to see if we can get the value again.
                    // Reason: we may have been blocked from someone else
                    //         retrieving the value from cache.
                    result = HttpRuntime.Cache[cacheKey] as List<T>;
                    if (result == null)
                    {
                        // If we still don't have a value or we are 
                        // forcing a reload, then perform the retrieval
                        // of the data and cache it.
                        result = getItemCallback();
                        HttpRuntime.Cache.Insert(cacheKey, result, null, DateTime.Now.AddHours(24), TimeSpan.Zero);
                    }
                }
            }
            return result;
        }
        public List<T> GetOrSetTech<T>(Func<List<T>> getItemCallback) where T : class
        {
            const string cacheKey = "HomePageTech";

            // Retrieve the value from the cache, see if it's there.
            var result = HttpRuntime.Cache[cacheKey] as List<T>;

            // If it's not in the cache OR we force a reload...
            if (result == null)
            {
                // ...then perform a lock.
                lock (CacheLockObject)
                {
                    // Check to see if we can get the value again.
                    // Reason: we may have been blocked from someone else
                    //         retrieving the value from cache.
                    result = HttpRuntime.Cache[cacheKey] as List<T>;
                    if (result == null)
                    {
                        // If we still don't have a value or we are 
                        // forcing a reload, then perform the retrieval
                        // of the data and cache it.
                        result = getItemCallback();
                        HttpRuntime.Cache.Insert(cacheKey, result, null, DateTime.Now.AddHours(24), TimeSpan.Zero);
                    }
                }
            }
            return result;
        }
        public List<T> GetOrSetCourse<T>(Func<List<T>> getItemCallback) where T : class
        {
            const string cacheKey = "HomePageCourse";

            // Retrieve the value from the cache, see if it's there.
            var result = HttpRuntime.Cache[cacheKey] as List<T>;

            // If it's not in the cache OR we force a reload...
            if (result == null)
            {
                // ...then perform a lock.
                lock (CacheLockObject)
                {
                    // Check to see if we can get the value again.
                    // Reason: we may have been blocked from someone else
                    //         retrieving the value from cache.
                    result = HttpRuntime.Cache[cacheKey] as List<T>;
                    if (result == null)
                    {
                        // If we still don't have a value or we are 
                        // forcing a reload, then perform the retrieval
                        // of the data and cache it.
                        result = getItemCallback();
                        HttpRuntime.Cache.Insert(cacheKey, result, null, DateTime.Now.AddHours(24), TimeSpan.Zero);
                    }
                }
            }
            return result;
        }
    }




    public class InMemoryCache : ICache
    {
        private static readonly object CacheLockObject = new object();

        public TValue Get<TValue>(string cacheKey, Func<TValue> getItemCallback, TimeSpan durationInMinutes) where TValue : class
        {
            TValue item = MemoryCache.Default.Get(cacheKey) as TValue;
            if (item == null)
            {
                item = getItemCallback();
                MemoryCache.Default.Add(cacheKey, item, DateTime.Now.Add(durationInMinutes));
            }
            return item;
        }
        public TValue Get<TValue, TId>(string cacheKeyFormat, TId id, Func<TId, TValue> getItemCallback, TimeSpan durationInMinutes) where TValue : class
        {
            string cacheKey = string.Format(cacheKeyFormat, id);
            TValue item = MemoryCache.Default.Get(cacheKey) as TValue;
            if (item == null)
            {
                item = getItemCallback(id);
                MemoryCache.Default.Add(cacheKey, item, DateTime.Now.Add(durationInMinutes));
            }
            return item;
        }
        public T GetOrSetVendor<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration) where T : class
        {
            string cacheKey = GetCacheKey(getItemCallback, dependsOn);
            T item = MemoryCache.Default.Get(cacheKey) as T;
            if (item == null)
            {
                lock (CacheLockObject)
                {
                    item = getItemCallback();
                    if (item != null)
                    {
                        MemoryCache.Default.Add(cacheKey, item, DateTime.Now.Add(duration));
                    }
                }
            }
            return item;
        }
        public T GetOrSetParentMenu<T>(Func<T> getItemCallback) where T : class
        {
            string cacheKey = "ParentMenu";
            T item = DataStorSetting.GteParentMenu as T; //MemoryCache.Default.Get(cacheKey) as T;
            if (item == null)
            {
                item = getItemCallback();
                if (item != null)
                {
                    HttpContext.Current.Application[cacheKey] = item;
                }
            }
            return item;
        }
        public List<T> GetOrSetParentChildMenu<T>(Func<int, List<T>> getItemCallback, int Id) where T : class
        {
            string cacheKey = "ChildMenu" + Convert.ToString(Id);
            List<T> item = DataStorSetting.ChieldMenu(cacheKey) as List<T>; //MemoryCache.Default.Get(cacheKey) as T;
            if (item == null)
            {
                item = getItemCallback(Id) as List<T>;
                if (item != null)
                {
                    HttpContext.Current.Application[cacheKey] = item;
                }
            }
            return item;
        }
        public List<T> GetOrSetList<T>(Func<int, string, List<T>> getItemCallback, int Id, string id2) where T : class
        {
            string cacheKey = "TechIdWithVendorId" + Convert.ToString(Id);
            List<T> item = DataStorSetting.GetOrSetList(cacheKey) as List<T>; //MemoryCache.Default.Get(cacheKey) as T;
            if (item == null)
            {
                item = getItemCallback(Id, id2) as List<T>;
                if (item != null)
                {
                    HttpContext.Current.Application[cacheKey] = item;
                }
            }
            return item;
        }
        public List<T> GetOrSetData<T>(Func<int, List<T>> getItemCallback, int Id, object dependsOn, TimeSpan duration) where T : class
        {
            string cacheKey = GetNewCacheKey(getItemCallback, dependsOn);
            List<T> item = MemoryCache.Default.Get(cacheKey) as List<T>;
            if (item == null)
            {
                lock (CacheLockObject)
                {
                    item = getItemCallback(Id);
                    if (item != null)
                    {
                        MemoryCache.Default.Add(cacheKey, item, DateTime.Now.Add(duration));
                    }
                }
            }
            return item;




        }
        private string GetCacheKey<T>(Func<T> itemCallback, object dependsOn) where T : class
        {
            var serializedDependants = JsonConvert.SerializeObject(dependsOn);
            var methodType = itemCallback.GetType();
            return methodType.FullName + serializedDependants;
        }
        private string GetNewCacheKey<T>(Func<int, T> itemCallback, object dependsOn) where T : class
        {
            var serializedDependants = JsonConvert.SerializeObject(dependsOn);
            var methodType = itemCallback.GetType();
            return methodType.FullName + serializedDependants;
        }

        public async Task<T> AsyncGetOrSetVendor<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration) where T : class
        {
            string cacheKey = GetCacheKey(getItemCallback, dependsOn);
            T item = MemoryCache.Default.Get(cacheKey) as T;
            if (item == null)
            {
                item = await Task.Run(() => getItemCallback());
                lock (CacheLockObject)
                {
                    if (item != null)
                    {
                        MemoryCache.Default.Add(cacheKey, item, DateTime.Now.Add(duration));
                    }
                }
            }

            return item;
        }


        public List<T> GetOrSetList<T>(Func<int, string, string, List<T>> getItemCallback, int Id, string id2, string id3, object dependsOn, TimeSpan duration) where T : class
        {
            string cacheKey = GetCacheListKey(getItemCallback, dependsOn);
            List<T> item = MemoryCache.Default.Get(cacheKey) as List<T>;
            if (item == null)
            {
                lock (CacheLockObject)
                {
                    item = getItemCallback(Id, id2, id3);
                    if (item != null)
                    {
                        MemoryCache.Default.Add(cacheKey, item, DateTime.Now.Add(duration));
                    }
                }
            }
            return item;
        }

        private string GetCacheListKey<T>(Func<int, string, string, List<T>> itemCallback, object dependsOn) where T : class
        {
            var serializedDependants = JsonConvert.SerializeObject(dependsOn);
            var methodType = itemCallback.GetType();
            return methodType.FullName + serializedDependants;
        }

    }

    public interface ICache
    {
        T GetOrSetVendor<T>(Func<T> getItemCallback, object dependsOn, TimeSpan durationInMinutes) where T : class;
        TValue Get<TValue>(string cacheKey, Func<TValue> getItemCallback, TimeSpan durationInMinutes) where TValue : class;
        TValue Get<TValue, TId>(string cacheKeyFormat, TId id, Func<TId, TValue> getItemCallback, TimeSpan duration) where TValue : class;
        T GetOrSetParentMenu<T>(Func<T> getItemCallback) where T : class;
        List<T> GetOrSetParentChildMenu<T>(Func<int, List<T>> getItemCallback, int Id) where T : class;
        List<T> GetOrSetList<T>(Func<int, string, List<T>> getItemCallback, int Id, string id2) where T : class;
        List<T> GetOrSetList<T>(Func<int, string, String, List<T>> getItemCallback, int Id, string id2, string id3, object dependsOn, TimeSpan duration) where T : class;
        List<T> GetOrSetData<T>(Func<int, List<T>> getItemCallback, int Id, object dependsOn, TimeSpan duration) where T : class;
        Task<T> AsyncGetOrSetVendor<T>(Func<T> getItemCallback, object dependsOn, TimeSpan durationInMinutes) where T : class;
    }


}
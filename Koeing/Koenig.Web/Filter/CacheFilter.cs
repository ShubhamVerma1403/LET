//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net.Http;
//using System.Net.Http.Headers;
//using System.Runtime.Caching;
//using System.Threading;
//using System.Web;
//using System.Web.Http.Controllers;
//using System.Web.Http.Filters;

//namespace Koenig.Web.Filter
//{
//    public class CacheFilter : ActionFilterAttribute
//    {
//        public int TimeDuration { get; set; }
//        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
//        {
//            actionExecutedContext.Response.Headers.CacheControl = new CacheControlHeaderValue
//            {
//                MaxAge = TimeSpan.FromSeconds(TimeDuration),
//                MustRevalidate = true,
//                Public = true
//            };
//        }
//    }

//    public class WebApiOutputCacheAttribute : ActionFilterAttribute
//    {// cache length in seconds
//        private int _timespan;
//        // client cache length in seconds
//        private int _clientTimeSpan;
//        // cache for anonymous users only?
//        private bool _anonymousOnly;
//        // cache key
//        private string _cachekey;
//        // cache repository
//        private static readonly ObjectCache WebApiCache = MemoryCache.Default;

//        public WebApiOutputCacheAttribute(int timespan, int clientTimeSpan, bool anonymousOnly,string cachekey)
//        {
//            _timespan = timespan;
//            _clientTimeSpan = clientTimeSpan;
//            _anonymousOnly = anonymousOnly;
//            _cachekey = cachekey;
//        }

//        private bool _isCacheable(HttpActionContext ac)
//        {
//            if (_timespan > 0 && _clientTimeSpan > 0)
//            {
//                if (_anonymousOnly)
//                    if (Thread.CurrentPrincipal.Identity.IsAuthenticated)
//                        return false;
//                if (ac.Request.Method == HttpMethod.Get) return true;
//            }
//            else
//            {
//                throw new InvalidOperationException("Wrong Arguments");
//            }
//            return false;
//        }

//        private CacheControlHeaderValue setClientCache()
//        {
//            var cachecontrol = new CacheControlHeaderValue();
//            cachecontrol.MaxAge = TimeSpan.FromSeconds(_clientTimeSpan);
//            cachecontrol.MustRevalidate = true;
//            return cachecontrol;
//        }
         
//        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
//        {
//            if (!(WebApiCache.Contains(_cachekey)))
//            {
//                var body = actionExecutedContext.Response.Content.ReadAsStringAsync().Result;
//                WebApiCache.Add(_cachekey, body, DateTime.Now.AddSeconds(_timespan));
//                WebApiCache.Add(_cachekey + ":response-ct", actionExecutedContext.Response.Content.Headers.ContentType, DateTime.Now.AddSeconds(_timespan));
//            }
//            if (_isCacheable(actionExecutedContext.ActionContext))
//                actionExecutedContext.ActionContext.Response.Headers.CacheControl = setClientCache();
//        }
//    }
//}
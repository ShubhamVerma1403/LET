using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Caching;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Xml;

namespace Koenig.Web.Utility
{
    #region Oldmethod
    public class RedirectModule : IHttpModule
    {
        public void Init(HttpApplication context)
        {
            context.BeginRequest += Application_BeginRequest;
        }

        // Your BeginRequest event handler.
        private void Application_BeginRequest(Object source, EventArgs e)
        {
            // var url = HttpContext.Current.Request.Url.AbsoluteUri;
            var url = HttpContext.Current.Request.Url.Segments.Select(x => x).LastOrDefault();
            if (url == null) url = string.Empty;
            url = url.ToLower();
            if (HttpContext.Current.Request.Url.Segments.Where(x => x.ToLower() == "Home/".ToLower()).Any())
            {
                url = "Home/" + url;
                var urlList = UrlsToRedirect.GetAll().Where(u => u.OldUrl.ToLower().Equals(url.ToLower(), StringComparison.OrdinalIgnoreCase)).ToList();

                if (urlList.Count > 0)
                {
                    var item = urlList[0];
                    //If new URL is empty redirect to a default URL
                    //HttpContext.Current.Response.RedirectPermanent(string.IsNullOrEmpty(item.NewUrl) ? "https://www.koenig-solutions.com/" // Get this URL in real app from a config file 
                    //                                                   : item.NewUrl);

                    string rootUrl = Convert.ToString(WebConfigurationManager.AppSettings["rootUrl"]);
                    var newUrl = string.Concat(rootUrl, item.NewUrl);
                    HttpContext.Current.Response.RedirectPermanent(string.IsNullOrEmpty(item.NewUrl) ? rootUrl // Get this URL in real app from a config file 
                                                                     : newUrl);
                }
                else
                {
                    //Redirect to a default URL
                }

            }
            else
            {

                var urlList = UrlsToRedirect.GetAll().Where(u => u.OldUrl.ToLower().Equals(url.ToLower(), StringComparison.OrdinalIgnoreCase)).ToList();

                if (urlList.Count > 0)
                {
                    var item = urlList[0];
                    //If new URL is empty redirect to a default URL
                    //HttpContext.Current.Response.RedirectPermanent(string.IsNullOrEmpty(item.NewUrl) ? "https://www.koenig-solutions.com/" // Get this URL in real app from a config file 
                    //                                                   : item.NewUrl);
                    HttpContext.Current.Response.RedirectPermanent(string.IsNullOrEmpty(item.NewUrl) ? "https://www.koenig-solutions.com/" // Get this URL in real app from a config file 
                                                                     : item.NewUrl);
                }
                else
                {
                    //Redirect to a default URL
                }
            }
        }
        public void Dispose()
        {

        }
    }
    #endregion
    public class UrlsToRedirect
    {
        #region Fields
        private const string _xmlPath = "~/App_Data/UrlsToRedirect.xml";
        #endregion

        #region Properties
        public string OldUrl { get; set; }
        public string NewUrl { get; set; }

        #endregion

        #region Methods
        public static List<UrlsToRedirect> GetAll()
        {
            var result = HttpRuntime.Cache.Get("UrlsToRedirect") as List<UrlsToRedirect>;
            if (result != null && result.Count > 0) return result;

           // var result = new List<UrlsToRedirect>();
            result = new List<UrlsToRedirect>();

            var xmlDocument = new XmlDocument();
            xmlDocument.Load(HttpContext.Current.Server.MapPath(_xmlPath));
            XmlNodeList nodes = xmlDocument.SelectNodes("/urls/urlset");
            foreach (XmlNode xmlNode in nodes)
            {
                var item = new UrlsToRedirect
                {
                    OldUrl = xmlNode.SelectSingleNode("oldurl").InnerText,
                    NewUrl = xmlNode.SelectSingleNode("newurl").InnerText
                };

                result.Add(item);
            }
            HttpRuntime.Cache.Insert("UrlsToRedirect", result, null, DateTime.Now.AddHours(5), Cache.NoSlidingExpiration);
            return result;
        }
        #endregion
    }


}
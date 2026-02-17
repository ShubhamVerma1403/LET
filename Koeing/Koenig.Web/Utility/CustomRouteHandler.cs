using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Routing;

namespace Koenig.Web.Utility
{
    public class CustomRouteHandler : IRouteHandler
    {
        public IHttpHandler GetHttpHandler(RequestContext requestContext)
        {
            return new CustomHttpHandler();
        }
    }
    public class CustomHttpHandler : IHttpHandler
    {
        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
        public void ProcessRequest(HttpContext context)
        {
            context.Response.Redirect("https://www.dotnet-helpers.com", true);
        }
    }
    public class CustomRequireHttpsFilter : RequireHttpsAttribute
    {
        protected override void HandleNonHttpsRequest(AuthorizationContext filterContext)
        {
            // If the request does not have a GET or HEAD verb then we throw it away.
            //if (!String.Equals(filterContext.HttpContext.Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase)
            //    && !String.Equals(filterContext.HttpContext.Request.HttpMethod, "HEAD", StringComparison.OrdinalIgnoreCase))
            //{
            //    base.HandleNonHttpsRequest(filterContext);
            //}

            // Update the URL to use https instead of http
            //string url = "https://" + filterContext.HttpContext.Request.Url.Host + filterContext.HttpContext.Request.RawUrl;

            //// If it's localhost we are using IIS Express which has two different ports.
            //// update the url with the IIS Express port for redirect on local machine.
            //if (string.Equals(filterContext.HttpContext.Request.Url.Host, "localhost", StringComparison.OrdinalIgnoreCase))
            //{
            //    url = "https://" + filterContext.HttpContext.Request.Url.Host + ":44363" + filterContext.HttpContext.Request.RawUrl;
            //}

            //// Build the httpContext Response
            //// Setting a status of 301 and then telling the browser what the correct route is.
            //filterContext.HttpContext.Response.StatusCode = 301;
            //filterContext.HttpContext.Response.AppendHeader("Location", url);
            //filterContext.HttpContext.Response.End();
            var _urlList = UrlsToRedirect.GetAll();
            var url = HttpContext.Current.Request.Url.Segments.Select(x => x).LastOrDefault();
            if (url != null)
            {
                url = url.ToLower();
                if (HttpContext.Current.Request.Url.Segments.Where(x => x.ToLower() == "Home/".ToLower()).Any())
                {
                    url = "Home/" + url;
                    var urlList = _urlList.Where(u => u.OldUrl.ToLower().Equals(url.ToLower(), StringComparison.OrdinalIgnoreCase)).ToList();
                    if (urlList.Count > 0)
                    {
                        var item = urlList[0];
                        string rootUrl = Convert.ToString(WebConfigurationManager.AppSettings["rootUrl"]);
                        var newUrl = string.Concat(rootUrl, item.NewUrl);
                        filterContext.HttpContext.Response.StatusCode = 301;
                        filterContext.HttpContext.Response.Status = "301 Moved Permanently";
                        filterContext.HttpContext.Response.AppendHeader("Location", newUrl);
                        filterContext.HttpContext.Response.RedirectPermanent(newUrl);
                        filterContext.HttpContext.Response.End();
                    }

                }
                else
                {

                    var urlList = _urlList.Where(u => u.OldUrl.ToLower().Equals(url.ToLower(), StringComparison.OrdinalIgnoreCase)).ToList();
                    if (urlList.Count > 0)
                    {

                        var item = urlList[0];
                        string rootUrl = Convert.ToString(WebConfigurationManager.AppSettings["rootUrl"]);
                        var newUrl = string.Concat(rootUrl, item.NewUrl);
                        filterContext.HttpContext.Response.StatusCode = 301;
                        filterContext.HttpContext.Response.Status = "301 Moved Permanently";
                        filterContext.HttpContext.Response.AppendHeader("Location", newUrl);
                        filterContext.HttpContext.Response.RedirectPermanent(newUrl);
                        filterContext.HttpContext.Response.End();

                    }
                }
            }


        }


    }
}
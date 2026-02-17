using Koenig.AppService;
using Koenig.Data;
using Koenig.Web.Utility;
using Microsoft.Practices.Unity;
using System;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class BaseController : Controller
    {
        [Dependency]
        public IAppService AppService { get; set; }

        protected override void OnActionExecuting(ActionExecutingContext context)
        {
            //Check if you need to do 301 redirects
            //Get the url to redirect to 
            //requestContext.HttpContext.

            if (Request.UrlReferrer != null)
            {
                if (Session["IsUrlReferrer"] == null)
                {
                    Session["IsUrlReferrer"] = Request.UrlReferrer.ToString();
                }
            }
            else
            {
                if (Session["IsUrlReferrer"] == null)
                {
                    Session["IsUrlReferrer"] = "Direct";
                }

            }

            if (String.Equals(Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase) && !Request.IsAjaxRequest())
            {

                var _urlList = UrlsToRedirect.GetAll();
                var url = Request.Url.Segments.Select(x => x).LastOrDefault();
                if (url != null)
                {
                    url = url.ToLower();
                    if (Request.Url.Segments.Where(x => x.ToLower() == "Home/".ToLower()).Any())
                    {
                        url = "Home/" + url;
                        var urlList = _urlList.Where(u => u.OldUrl.ToLower().Equals(url.ToLower(), StringComparison.OrdinalIgnoreCase)).ToList();
                        if (urlList.Count > 0)
                        {
                            var item = urlList[0];
                            string rootUrl = Convert.ToString(WebConfigurationManager.AppSettings["rootUrl"]);
                            var newUrl = string.Concat(rootUrl, item.NewUrl);
                            Response.Clear();
                            //requestContext.HttpContext.
                            Response.Status = "301 Moved Permanently";
                            //requestContext.HttpContext.
                            Response.StatusCode = (int)HttpStatusCode.MovedPermanently;
                            //requestContext.HttpContext.
                            Response.AppendHeader("Location", newUrl); // Or requestContext.HttpContext.Response.RedirectLocation = "New URL Here";
                                                                       // requestContext.HttpContext.
                            Response.Flush();
                            //requestContext.HttpContext.
                            Response.End();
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
                            Response.Clear();
                            //requestContext.HttpContext.
                            Response.Status = "301 Moved Permanently";
                            //requestContext.HttpContext.
                            Response.StatusCode = (int)HttpStatusCode.MovedPermanently;
                            //requestContext.HttpContext.
                            Response.AppendHeader("Location", newUrl); // Or requestContext.HttpContext.Response.RedirectLocation = "New URL Here";
                                                                       // requestContext.HttpContext.
                            Response.Flush();
                            //requestContext.HttpContext.
                            Response.End();

                        }
                    }
                }




            }
            var response = context.RequestContext.HttpContext.Response;

            if (response != null)
            {
                response.AddHeader("Set-Cookie", "HttpOnly;Secure;SameSite=Strict");
                //Add more headers...
            }
            base.OnActionExecuting(context);
        }

        private IUnitOfWork _unitOfWork;

        public IUnitOfWork UnitOfWork
        {
            get
            {
                if (_unitOfWork == null)
                {
                    _unitOfWork = AppService.GetUnitOfWork();
                }

                return _unitOfWork;
            }
        }

        public string GetBaseUrl()
        {
            var request = HttpContext.Request;
            var appUrl = HttpRuntime.AppDomainAppVirtualPath;

            if (!string.IsNullOrWhiteSpace(appUrl)) appUrl += "/";

            var baseUrl = string.Format("{0}://{1}{2}", request.Url.Scheme, request.Url.Authority, appUrl);

            return baseUrl.TrimEnd('/') + '/';
        }

        public string GetCurrentUrl()
        {
            var request = HttpContext.Request;
            var appUrl = HttpRuntime.AppDomainAppVirtualPath;

            if (!string.IsNullOrWhiteSpace(appUrl)) appUrl += "/";

            var baseUrl = string.Format("{0}", request.Url);// //string.Format("{0}://{1}{2}", request.Url.Scheme, request.Url.Authority, appUrl);

            return baseUrl.TrimEnd('/') + '/';
        }
    }
}
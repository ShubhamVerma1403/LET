using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.App_Start
{
    public class UrlReferrerModel : RequireHttpsAttribute
    {
        protected override void HandleNonHttpsRequest(AuthorizationContext filterContext)
        {

            if (HttpContext.Current.Request.UrlReferrer != null)
            {
                if (HttpContext.Current.Session["IsUrlReferrer"] == null)
                {
                    HttpContext.Current.Session["IsUrlReferrer"] = HttpContext.Current.Request.UrlReferrer.ToString();
                }
            }
            else
            {
                if (HttpContext.Current.Session["IsUrlReferrer"] == null)
                {
                    HttpContext.Current.Session["IsUrlReferrer"] = "Direct";
                }

            }
        }
    }
}


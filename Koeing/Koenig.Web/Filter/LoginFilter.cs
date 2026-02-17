using Koenig.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Koenig.Web.Filter
{
    public class LoginFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            SessionHelper _SessionHelper = new SessionHelper();
            base.OnActionExecuting(filterContext);
            
            HttpContext ctx = HttpContext.Current;
            string x = (string)filterContext.RouteData.Values["action"];
            
            // if (ctx.Session["StdId"] == null)

            if (string.IsNullOrEmpty(_SessionHelper.UserId))
            {              
                //ctx.Response.Redirect("~/Login/SessionOut");
                filterContext.Result = new RedirectToRouteResult(
                   new RouteValueDictionary {{ "Controller", "Account" },
                                      { "Action", "Login" } });
            }
        }


    }
}
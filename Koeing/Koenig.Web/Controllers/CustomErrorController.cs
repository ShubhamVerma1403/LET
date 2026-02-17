using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class CustomErrorController : Controller
    {
        // GET: CustomError
        public ActionResult NotFound()
        {
           // Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
           // Response.Status = "503 Service Unavailable";
           //// Response.AppendHeader("Location", newUrl);
           // Response.TrySkipIisCustomErrors = true;
            return View();
        }
    }
}
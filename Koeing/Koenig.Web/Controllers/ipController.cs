using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class ipController : Controller
    {
        // GET: ip
        [HttpGet, Route("ip/moc-on-demand-training")]
        public ActionResult Index()
        {
            return View(@"~\Views\Home\MocOnDemandTraining.cshtml");
        }

        [HttpGet, Route("ip/moc-on-demand-training.aspx")]
        public ActionResult IndexWithaspx()
        {
            return View(@"~\Views\Home\MocOnDemandTraining.cshtml");
        }

        [HttpGet, Route("Ip/moc-on-demand-training.aspx")]
        public ActionResult IndexWithaspxIp()
        {
            return View(@"~\Views\Home\MocOnDemandTraining.cshtml");
        }


    }
}
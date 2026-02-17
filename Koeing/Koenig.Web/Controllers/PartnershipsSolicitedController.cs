using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class PartnershipsSolicitedController : Controller
    {
        // GET: PartnershipsSolicited
        public ActionResult Index()
        {
            return View("PartnershipsSolicited");
        }
    }
}
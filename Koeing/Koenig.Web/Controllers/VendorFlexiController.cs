using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class VendorFlexiController : Controller
    {
        // GET: VendorFlexi
        public ActionResult getFlexicourseList()
        {
            return View("pv_VendorFlexiList");
        }
    }
}
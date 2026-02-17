using Koenig.AppService;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Koenig.Web.Utility;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web.Mail;
using System.Web.Mvc;

using System.IO;
using System.Security.Cryptography;
using System.Text;

using Koenig.Web.Filter;
using System.Threading.Tasks;

using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Web;

// using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace Koenig.Web.Controllers
{
    
    public class StudentTCController : Controller
    {
        // GET: StudentTC
        public ActionResult Index()
        {
            //string selectedAssignment = string.Empty;
            //if (HttpContext.Session["TempSelectedAssignment"] != null)
            //{
            //    selectedAssignment = HttpContext.Session["TempSelectedAssignment"].ToString();
            //}

            //List<SelectListItem> objItem = new List<SelectListItem>();
            //if (HttpContext.Session["TempAssignmentList"] != null)
            //{
            //    objItem = HttpContext.Session["TempAssignmentList"] as List<SelectListItem>;
            //}

            //string TempIsTC = string.Empty;
            //if (HttpContext.Session["TempIsTC"] != null)
            //{
            //    TempIsTC = HttpContext.Session["TempIsTC"].ToString();
            //}

            //StudentModel model = new StudentModel();

            StudentModel modelOld = new StudentModel();

            //if (System.Web.HttpContext.Current.Session["modelInitialObj"] != null)
            //{
            //    modelOld = (StudentModel)HttpContext.Session["modelInitialObj"];
            //}


            return View(@"~\Views\Student\indexTC.cshtml", modelOld);
        }
    }
}
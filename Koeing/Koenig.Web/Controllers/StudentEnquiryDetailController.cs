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

namespace Koenig.Web.Controllers
{
    public class StudentEnquiryDetailController : Controller
    {
        // GET: StudentEnquiryDetail
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult StudentAssignment(long stdID_all)
        {
            StudentModel model = new StudentModel();
            try
            {
                int StdId = Convert.ToInt32(stdID_all);


             
                return PartialView(@"~\Views\Student\pv_EnquiryLogin.cshtml", model);
            }
            catch (Exception ex)
            {
                model.error = ex.Message.ToString() + ": Failure";
                // ExceptionMail("avishek.singh@koenig-solutions.com", "LET DD Exception", ex.Message.ToString()+"StudentAssignment()" + Id);
                return PartialView(@"~\Views\Student\LETErrorPage.cshtml");
            }      
        
        }


    }
}
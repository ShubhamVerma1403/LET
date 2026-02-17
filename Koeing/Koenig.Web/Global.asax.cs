using Koenig.Web.App_Start;
using Koenig.Web.ControllerFactory;
using Koenig.Web.Filter;
using Koenig.Web.Mapping;
using Microsoft.Practices.Unity;
using System;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Koenig.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        public static IUnityContainer Unity { get; private set; }
        protected void Application_Start()
        {

            Unity = UnityConfig.GetConfiguredContainer();
            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new RazorViewEngine());
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters, Unity);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            MapperConfig.RegisterMappingIfNotRegistered();
            ModelBinderConfig.RegisterModelBinders();
            //  AntiForgeryConfig.SuppressXFrameOptionsHeader = true;

        }

        protected void Application_PostAuthorizeRequest()
        {
            if (HttpContext.Current == null || HttpContext.Current.Request.AppRelativeCurrentExecutionFilePath == null)
            {
                return;
            }
        }

        protected void Application_BeginRequest()
        {
            int i = 0;
            string url = "";

            url = Context.Request.Url.ToString();

            //if (Request.Url.ToString().ToLower().Contains("koenig-solutions.com"))
            //{
            //    if (!Context.Request.IsSecureConnection)
            //    {
            //        i = 4;
            //        url = Context.Request.Url.ToString().Replace("http:", "https:");
            //    }
            //}
            //if (!Context.Request.IsSecureConnection && Request.Url.ToString().ToLower().Contains("www.koenig-solutions.com"))
            //{
            //    if (!Context.Request.IsSecureConnection)
            //    {
            //        i = 4;
            //        // url = Context.Request.Url.ToString().Replace("http:", "https:");
            //        url = "http://52.234.26.248"+ Request.Url.AbsolutePath;
            //        Response.Redirect(url);
            //    }
            //}

            if (Request.Url.ToString().ToLower().Contains(".aspx"))
            {
                i = 1;
                //url = Context.Request.Url.ToString().Replace(".aspx", "");
                url = "https://www.koenig-solutions.com" + Context.Request.Url.AbsolutePath.ToString().Replace(".aspx", "");
            }
            if (Request.Url.ToString().ToLower().Contains(".htm"))
            {
                i = 4;
                url = Context.Request.Url.ToString().Replace(".htm", "");
            }

            if (Request.Url.ToString().ToLower().Contains(".html"))
            {
                i = 4;
                url = Context.Request.Url.ToString().Replace(".html", "");
            }



            if (Request.Url.ToString().ToLower() == "https://www.koenig-solutions.com/ccna" || Request.Url.ToString().ToLower() == "http://www.koenig-solutions.com/ccna")
            {
                i = 1;
                url = "https://www.koenig-solutions.com/cisco-certified-network-associate-training-course";
            }
            if (Request.Url.ToString().ToLower() == "https://www.koenig-solutions.com/Home/AboutUs".ToLower() || Request.Url.ToString().ToLower() == "http://www.koenig-solutions.com/Home/AboutUs".ToLower() || Request.Url.ToString().ToLower() == "http://koenig-solutions.com/Home/AboutUs".ToLower() || Request.Url.ToString().ToLower() == "https://koenig-solutions.com/Home/AboutUs".ToLower())
            {
                i = 1;
                url = "https://www.koenig-solutions.com/about-koenig";
            }
            if (Request.Url.ToString().ToLower() == "https://www.koenig-solutions.com/Home/ClassRoomTraining".ToLower() || Request.Url.ToString().ToLower() == "http://www.koenig-solutions.com/Home/ClassRoomTraining".ToLower() || Request.Url.ToString().ToLower() == "http://koenig-solutions.com/Home/ClassRoomTraining".ToLower() || Request.Url.ToString().ToLower() == "https://koenig-solutions.com/Home/ClassRoomTraining".ToLower())
            {
                i = 1;
                url = "https://www.koenig-solutions.com/classroomtraining";
            }
            //if (Request.Url.ToString().ToLower().Contains(".com/specialization/") || Request.Url.ToString().Contains(".com/certification/"))
            //{
            //    i = 4;
            //    url = Context.Request.Url.ToString().Replace(".com/certification/", ".com/").Replace(".com/specialization/", ".com/");
            //}
            if (Request.Url.ToString().ToLower().Contains("/specialization/") || Request.Url.ToString().Contains("/certification/"))
            {
                i = 4;


                url = "https://www.koenig-solutions.com" + Context.Request.Url.AbsolutePath.ToString().Replace("/certification/", "/").Replace("/specialization/", "/");
            }
            if (Request.Url.ToString().ToLower() == "https://www.koenig-solutions.com/all-technologies".ToLower() || Request.Url.ToString().ToLower() == "http://www.koenig-solutions.com/all-technologies".ToLower() || Request.Url.ToString().ToLower() == "http://koenig-solutions.com/all-technologies".ToLower() || Request.Url.ToString().ToLower() == "https://koenig-solutions.com/all-technologies".ToLower())
            {
                i = 1;
                url = "https://www.koenig-solutions.com/technology-courses";
            }
            if (Request.Url.ToString().ToLower() == "https://www.koenig-solutions.com/blog/top-10-most-in-demand-microsoft-certifications-in-2019".ToLower() || Request.Url.ToString().ToLower() == "http://www.koenig-solutions.com/blog/top-10-most-in-demand-microsoft-certifications-in-2019".ToLower() || Request.Url.ToString().ToLower() == "https://koenig-solutions.com/blog/top-10-most-in-demand-microsoft-certifications-in-2019".ToLower() || Request.Url.ToString().ToLower() == "http://koenig-solutions.com/blog/top-10-most-in-demand-microsoft-certifications-in-2019".ToLower())
            {
                i = 1;
                url = "https://www.koenig-solutions.com/blog/top-10-most-in-demand-microsoft-certifications";
            }
            if (Request.Url.ToString().ToLower().Contains("https://koenig-solutions.com"))
            {
                i = 4;
                url = Context.Request.Url.ToString().Replace("https://koenig-solutions.com", "https://www.koenig-solutions.com");
            }

            if (Request.Url.ToString().ToLower().Contains("http://koenig-solutions.com"))
            {
                i = 4;
                url = Context.Request.Url.ToString().Replace("http://koenig-solutions.com", "https://www.koenig-solutions.com");
            }

            if (Request.Url.ToString().ToLower().Contains(".com/index.aspx"))
            {
                i = 4;
                url = Context.Request.Url.ToString().Replace("index.aspx", "");
            }

            ///excel/Training

            if (Request.Url.ToString().ToLower().Contains("/excel/training"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/microsoft-excel-training-certification-courses";
            }

            else if (Request.Url.ToString().ToLower().Contains("/home/search"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/";
            }
            else if (Request.Url.ToString().ToLower().Contains("/platinum/training-calendar-registration"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/";
            }

            else if (Request.Url.ToString().ToLower().Contains("/active-directory-services-windows-server-2012r2/active-directory-services-window-server-training"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/active-directory-services-window-server-training";
            }
            else if (Request.Url.ToString().ToLower().Contains("/lp/red-hat-certified-engineer-rhce"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/redhat-training-certification-courses";
            }
            else if (Request.Url.ToString().ToLower().Contains("/lp/ks/mcse-training-courses-ab"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/mcse-communication-certification";
            }
            else if (Request.Url.ToString().ToLower().Contains("/lp/cyber-security-webinar"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/upcoming-webinars";
            }
            else if (Request.Url.ToString().ToLower().Contains("/Oracle-OCA/Certification"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/oracle-oca-dba-11g-training-certification-course";
            }
            else if (Request.Url.ToString().ToLower().Contains("/oracle-oca/Certification"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/oracle-oca-dba-11g-training-certification-course";
            }
            else if (Request.Url.ToString().ToLower().Contains("/forms/internal-feedback-form-trainee"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/feedback";
            }
            else if (Request.Url.ToString().ToLower().Contains("/course-by-genre/business-analysis-training-courses"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/business-analysis-training-courses";
            }
            else if (Request.Url.ToString().ToLower().Contains("/sm/koenig-student-feedback"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/career";
            }
            else if (Request.Url.ToString().ToLower().Contains("/lp/ks/mcse-training-courses-ab"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/mcse-communication-certification";
            }
            else if (Request.Url.ToString().ToLower().Contains("/cciso/training"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/cciso-training";
            }
            else if (Request.Url.ToString().ToLower().Contains("/pmi-pba/training"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/pmi-pba-certification-professional-in-business-analysis-training";
            }
            else if (Request.Url.ToString().ToLower().Contains("/sm/"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/career";
            }
            else if (Request.Url.ToString().ToLower().Contains("/internal-newsletter/demo/"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/media-report";
            }

            else if (Request.Url.ToString().ToLower().Contains("/lp/red-hat-certified-engineer-rhce"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/redhat-training-certification-courses";
            }
            else if (Request.Url.ToString().ToLower().Contains("/lp/"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/upcoming-webinars";
            }
            else if (Request.Url.ToString().ToLower().Contains("/forms/login"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/account/login";
            }
            else if (Request.Url.ToString().ToLower().Contains("/microsoft/exam-vouchers"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/microsoft-exam-voucher";
            }

            else if (Request.Url.ToString().ToLower().Contains("/iiba/training"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/iiba-business-analysis-training-courses";
            }

            else if (Request.Url.ToString().ToLower().Contains("/forms/internal-feedback-form-trainee"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/feedback";
            }
            else if (Request.Url.ToString().ToLower().Contains("/ec-council/ceh-ethical-hacking-certification-training-course-delhi-ncr"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/certified-ethical-hacker-ceh-training-delhi";
            }
            else if (Request.Url.ToString().ToLower().Contains("/ec-council/ceh-ethical-hacking-certification-training-course-bangalore"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/certified-ethical-hacker-ceh-training-bangalore";
            }
            else if (Request.Url.ToString().ToLower().Contains("/cisco/ccna-certification-training-institute-delhi-ncr"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/ccna-cisco-certified-network-associate-training-course-delhi";
            }
            else if (Request.Url.ToString().ToLower().Contains("/cisco/ccna-certification-training-institute-bangalore"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/ccna-cisco-certified-network-associate-training-course-bangalore";
            }
            else if (Request.Url.ToString().ToLower().Contains("/project-management/pmp-certification-training-delhi-ncr"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/pmp-certification-training-delhi";
            }
            else if (Request.Url.ToString().ToLower().Contains("project-management/pmp-certification-training-bangalore"))
            {
                i = 4;
                url = "https://www.koenig-solutions.com/pmp-certification-training-bangalore";
            }




            if (HttpContext.Current.Request.Url.ToString().ToLower().Contains(".aspx") && i != 4)
            {
                HttpContext.Current.Response.Status = "301 Moved Permanently";
                HttpContext.Current.Response.AddHeader("Location", url);
            }
            else if (i == 1)
            {
                Response.Redirect(url);
            }
            else if (i == 4)
            {
                HttpContext.Current.Response.Status = "301 Moved Permanently";
                HttpContext.Current.Response.AddHeader("Location", url);
            }
        }


        protected void Session_End(object sender, EventArgs e)
        {
            // Perform logout logic here
            // This event is triggered when a session expires

            // Clear session variables, if any
            Session.Clear();
            Session.RemoveAll();
            Session.Abandon();


            // Redirect to the logout action or login page
            //return RedirectToAction("login", "account");
           // Response.Redirect("~/Account/Logout");
        }
    }
}
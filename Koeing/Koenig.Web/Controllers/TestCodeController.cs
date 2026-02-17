
using Koenig.Dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mail;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class TestCodeController : BaseController
    {
        // GET: TestCode


        public ActionResult Index()
        {

            try
            {

                //MailMessage mail = new MailMessage();
                //mail.To = "rajpal.yadav@koenig-solutions.com";                
                //mail.From = "info@koenig-solutions.com";
                //mail.Subject = "Testting";
                //mail.Body = "Test";
                //mail.BodyFormat = MailFormat.Html;
                //SmtpMail.Send(mail);

                String userName = "enquiry@koenig-solutions.com";
                String password = "Vor02417";
                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.CC.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));                     
                    mail.To.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = "Test";
                    mail.Body = "Test";
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }

                ViewBag.Succ = "Sent";
            }
            catch (Exception ex)
            {
                ViewBag.Err = ex;
            }

            return View();



        }

        public ActionResult Index1(bool q=true)
        {

            try
            {

                //MailMessage mail = new MailMessage();
                //mail.To = "rajpal.yadav@koenig-solutions.com";                
                //mail.From = "info@koenig-solutions.com";
                //mail.Subject = "Testting";
                //mail.Body = "Test";
                //mail.BodyFormat = MailFormat.Html;
                //SmtpMail.Send(mail);

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";
                String userName = "enquiry@koenig-solutions.com";
                String password = "Vor02417";
                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.CC.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.To.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = "Test";
                    mail.Body = "Test";
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = q;
                    client.Send(mail);
                }

                ViewBag.Succ = "Sent";
            }
            catch (Exception ex)
            {
                ViewBag.Err = ex;
            }

            return View("Index");



        }
        //public ActionResult Index()
        //{
        //    var ss = UnitOfWork.KoenigDB.ks_static_page.Where(x => x.PageType == "S" && x.Isactive == true && x.IsDeleted == false).ToList();

        //    var db = new CourseMasterDBEntities();
        //    var res = (from c1 in db.MST_Course
        //               join c2 in db.MST_VENDOR
        //                   on c1.VendorId equals c2.VId
        //               where c1.IsActive == true && c1.IsDiscontinued == false && c1.IsDuplicate == false
        //               && c1.CourseStatus == "Standard" && c1.CourseURL != ""
        //               && c2.IsAuthorised != 2 && c1.CourseURL != null && c1.CourseIntro!="" &&  c1.CourseIntro !=null
        //               select new
        //               {
        //                   c1.CId,
        //                   c1.CourseIntro
        //               }).AsQueryable().ToList();

        //    foreach (var item in res)
        //    {
        //        foreach (var item1 in ss)
        //        {
        //            int count = 0;
        //            var ss_1 = item1.MetaKeyword.Split(',');
        //            foreach (var ite in ss_1)
        //            {
        //               var  item2 = ite.Trim();
        //                if (!string.IsNullOrEmpty(item2)&& !string.IsNullOrWhiteSpace(item2))
        //                {
        //                    if (item.CourseIntro.Contains(item2))
        //                    {
        //                        count = count + 1;
        //                    }
        //                }

        //            }


        //        }

        //    }


        //    // UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseStatus == "Standard" && x.CourseURL!="" && x.mst_v).ToList();

        //    return View();
        //}

        //public ActionResult Index()
        //{
        //    var ss = UnitOfWork.KoenigDB.ks_static_page.Where(x => x.PageType == "S" && x.Isactive == true && x.IsDeleted == false).ToList();

        //    var db = new CourseMasterDBEntities();
        //    var res = (from c1 in db.MST_CATEGOTY_LIST
        //               join c2 in db.MST_VENDOR
        //                   on c1.VendorId equals c2.VId 
        //               where c1.IsActive == true
        //              && c2.IsActive==true
        //               && c2.IsAuthorised != 2 && c1.CUrl != null && c1.TopText != "" && c1.TopText != null
        //               select new
        //               {
        //                   c1.VendorId,
        //                   c1.TopText,
        //                   c1.BottomText
        //               }).AsQueryable().ToList();

        //    foreach (var item in res)
        //    {
        //        foreach (var item1 in ss)
        //        {
        //            int count = 0;
        //            var ss_1 = item1.MetaKeyword.Split(',');
        //            foreach (var ite in ss_1)
        //            {
        //                var item2 = ite.Trim();
        //                if (!string.IsNullOrEmpty(item2) && !string.IsNullOrWhiteSpace(item2))
        //                {
        //                    var BottomText = item.BottomText ?? "";
        //                    if (item.TopText.Contains(item2)|| BottomText.Contains(item2))
        //                    {
        //                        count = count + 1;
        //                    }
        //                }

        //            }


        //        }

        //    }


        //    // UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseStatus == "Standard" && x.CourseURL!="" && x.mst_v).ToList();

        //    return View();
        //}

        //public ActionResult Index()
        //{
        //    var ss = UnitOfWork.KoenigDB.ks_static_page.Where(x => x.PageType == "S" && x.Isactive == true && x.IsDeleted == false).ToList();

        //    var db = new CourseMasterDBEntities();
        //    var res = (from c1 in db.MST_CATEGOTY_LIST
        //               join c2 in db.MST_TECHNOLOGY
        //                   on c1.TechId equals c2.TECHID
        //               where c1.IsActive == true

        //              && c1.CUrl != null && c1.TopText != "" && c1.TopText != null
        //               select new
        //               {
        //                   c1.TechId,
        //                   c1.TopText,
        //                   c1.BottomText
        //               }).AsQueryable().ToList();

        //    foreach (var item in res)
        //    {
        //        foreach (var item1 in ss)
        //        {
        //            int count = 0;
        //            var ss_1 = item1.MetaKeyword.Split(',');
        //            foreach (var ite in ss_1)
        //            {
        //                var item2 = ite.Trim();
        //                if (!string.IsNullOrEmpty(item2) && !string.IsNullOrWhiteSpace(item2))
        //                {
        //                    var BottomText = item.BottomText ?? "";
        //                    if (item.TopText.Contains(item2) || BottomText.Contains(item2))
        //                    {
        //                        count = count + 1;
        //                    }
        //                }

        //            }


        //        }

        //    }


        //    // UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseStatus == "Standard" && x.CourseURL!="" && x.mst_v).ToList();

        //    return View();
        //}
        //public ActionResult Index()
        //{
        //    var ss = UnitOfWork.KoenigDB.ks_static_page.Where(x => x.PageType == "S" && x.Isactive == true && x.IsDeleted == false).ToList();

        //    var db = new CourseMasterDBEntities();


        //    var cert = (from c in db.MST_CERTIFICATION_COMBO
        //                 where c.ISACTIVE == true && c.CourseURL != null && c.CourseURL != ""
        //                 select new
        //                 {
        //                     c.CertifID,
        //                     c.CourseOverview,
        //                     c.CouseAudience
        //                 }
        //               ).ToList();

        //    var notin = (from c1 in db.MST_CERTIFICATION_COMBO
        //               join c2 in db.LNK_COURSE_CERTIFICATION on c1.CertifID equals c2.CertificationId
        //               join c3 in db.MST_Course on c2.CourseId equals c3.CId
        //               join c4 in db.MST_VENDOR on c3.VendorId equals c4.VId

        //               where c1.ISACTIVE == true
        //              && c1.CourseURL != null
        //              && c3.IsDiscontinued == false
        //              && c3.IsDuplicate == false
        //              && c4.IsAuthorised == 2
        //              && c3.IsActive == true
        //              && c3.CourseURL != null && c3.CourseURL != ""
        //               //&& c1.TopText != null
        //               select new
        //               {
        //                   c1.CertifID
        //               }).ToList();

        //    List<int> _notin = notin.Select(x => x.CertifID).Distinct().ToList();
        //    var res = cert.Where(x => !_notin.Contains(x.CertifID)).Select(x => new { x.CertifID, x.CourseOverview,x.CouseAudience }).OrderBy(x=>x.CertifID).ToList();

        //    foreach (var item in res)
        //    {
        //        foreach (var item1 in ss)
        //        {
        //            int count = 0;
        //            var ss_1 = item1.MetaKeyword.Split(',');
        //            foreach (var ite in ss_1)
        //            {
        //                var item2 = ite.Trim();
        //                if (!string.IsNullOrEmpty(item2) && !string.IsNullOrWhiteSpace(item2))
        //                {
        //                    var CouseAudience = item.CouseAudience ?? "";
        //                    var CourseOverview = item.CourseOverview ?? "";
        //                    if (CourseOverview.Contains(item2))
        //                    {
        //                        count = count + 1;
        //                    }
        //                }

        //            }


        //        }

        //    }


        //    // UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseStatus == "Standard" && x.CourseURL!="" && x.mst_v).ToList();

        //    return View();
        //}

    }
}
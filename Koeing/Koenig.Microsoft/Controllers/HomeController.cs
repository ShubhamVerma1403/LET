using Microsoft.Practices.Unity;
using Koenig.AppService;
using Koenig.Common;
using Koenig.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Mail;
using Koenig.Microsoft.Models;
using dto = Koenig.AppService.Dto;

namespace Koenig.Microsoft.Controllers
{
    public class HomeController : BaseController
    {
        #region Dependency

        [Dependency]
        public IMicrosoftEnquiryService MicrosoftEnquiryService { get; set; }

        #endregion Dependency

        // GET: Home
        public ActionResult Index()
        {

            var courseDetails = UnitOfWork.KoenigDB.ProcMicrosoftCourse().ToList();

            List <CourseViewModel> listModel = new List<CourseViewModel>();

            listModel = courseDetails.Select(x => new CourseViewModel()
            {
                CourseId = x.CourseId,
                CourseName = x.CourseName,
                CourseURL = x.CourseURL,
                MetaTitle = x.MetaTitle,
                MetaKeyword = x.MetaKeyword,
                MetaDescription = x.MetaDescription,
                OldIndiaFee=x.OldIndiaFee * 72,
                IndiaFee = x.IndiaFee * 72,
                OldDubaiFee=x.OldDubaiFee,
                DubaiFee = x.DubaiFee,
                IsWorkshop = x.IsWorkshop,
                UploadFilePath = (x.UploadFilePath == null? "" : x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/")),
                StDuration = x.StDuration,
                DateFees = UnitOfWork.KoenigDB.ProcMicrosoftSSTable1(x.CourseId).Where(y => y.Location != "Dubai").Select(z => new CourseFeeViewModel()
                {
                    CourseId=z.CourseId,
                    Duraion = z.Duraion,
                    Location = z.Location,
                    StartDate = z.StartDate??DateTime.Now,
                    EndDate = z.EndDate ?? DateTime.Now,
                }).ToList()

                //DateFees = courseFee.Select(z => new CourseFeeViewModel()
                //{
                //    Duraion = z.Duraion,
                //    Location = z.Location,
                //    StartDate = z.StartDate,
                //    EndDate = z.EndDate
                //}).ToList()
            }).ToList();

            return View(listModel);
        }

        public ActionResult Dubai()
        {
            var courseDetails = UnitOfWork.KoenigDB.ProcMicrosoftCourse().ToList();

            List<CourseViewModel> listModel = new List<CourseViewModel>();

            listModel = courseDetails.Select(x => new CourseViewModel()
            {
                CourseId = x.CourseId,
                CourseName = x.CourseName,
                CourseURL = x.CourseURL,
                MetaTitle = x.MetaTitle,
                MetaKeyword = x.MetaKeyword,
                MetaDescription = x.MetaDescription,
                OldIndiaFee = x.OldIndiaFee,
                IndiaFee = x.IndiaFee,
                OldDubaiFee = x.OldDubaiFee,
                DubaiFee = x.DubaiFee,
                IsWorkshop =x.IsWorkshop,
                UploadFilePath = (x.UploadFilePath == null ? "" : x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/")),
                StDuration = x.StDuration,
                DateFees = UnitOfWork.KoenigDB.ProcMicrosoftSSTable1(x.CourseId).Where(y=>y.Location.ToLower() == "dubai").Select(z => new CourseFeeViewModel()
                {
                    CourseId = z.CourseId,
                    Duraion = z.Duraion,
                    Location = z.Location,
                    StartDate = z.StartDate ?? DateTime.Now,
                    EndDate = z.EndDate ?? DateTime.Now,
                }).ToList()
            }).ToList();

            return View(listModel);
        }

        public JsonResult GetLocationBtCourseId(int courseId)
        {
            var locations = UnitOfWork.KoenigDB.ProcMicrosoftSSTable1(courseId).ToList();
            var result = Json(locations.Where(x=>x.Location !="Dubai").Select(y => new KeyValuePair<string, string>(y.Location, y.Location)).Distinct().ToList(), JsonRequestBehavior.AllowGet);
            return result;
        }

        public JsonResult GetDateRangeBtCourseId(int courseId)
        {
            var locations = UnitOfWork.KoenigDB.ProcMicrosoftSSTable1(courseId).Distinct().ToList();
            var result = Json(locations.Where(x => x.Location != "Dubai").Select(y => new KeyValuePair<string, string>(Convert.ToString(y.StartDate.Value.ToString("MM/dd/yyyy")), Convert.ToString(y.StartDate.Value.ToString("MM/dd/yyyy")))).Distinct().ToList(), JsonRequestBehavior.AllowGet);
            return result;
        }

        public JsonResult GetDateRangeBtCourseIdandLocation(int courseId,string location)
        {
            var locations = UnitOfWork.KoenigDB.ProcMicrosoftSSTable1(courseId).Distinct().ToList();
            var result = Json(locations.Where(x => x.Location == location).Select(y => new KeyValuePair<string, string>(Convert.ToString(y.StartDate.Value.ToString("MM/dd/yyyy")), Convert.ToString(y.StartDate.Value.ToString("MM/dd/yyyy")))).Distinct().ToList(), JsonRequestBehavior.AllowGet);
            return result;
        }

        [HttpPost]
        public JsonResult SendPrivateRegistEmail(PrivateEmailModel model)
        {
            bool status = true;

            bool eventStatus = true;
         
            var bookDate = model.DateRange == "Select Date" ? "01/01/2019" : model.DateRange;

            var microsoftEnquiry = new dto.MicrosoftEnquiry
            {
                Name = model.Name,
                Email = model.Email,
                CourseName = model.CourseName,
                CompanyName = model.CompanyName,
                Phone = model.PhoneNo,
                City = model.Location,
                BookingDate = Convert.ToDateTime(bookDate),
                BookingType = eventStatus

            };
            var result = MicrosoftEnquiryService.AddEnquery(microsoftEnquiry);

            SendPrivateRegEmail(model);
            return Json(status, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SendEmail(IndiaEmailModel model)
        {
            bool status = true;
            bool eventStatus = false;

            var bookDate = model.DateRange == "Select Date" ? "01/01/2019" : model.DateRange;

            var microsoftEnquiry = new dto.MicrosoftEnquiry
            {              
                Name = model.Name,
                Email = model.Email,
                CourseName = model.CourseName,
                CompanyName = model.CompanyName,
                Phone = model.PhoneNo,
                City = model.Location,
                BookingDate = Convert.ToDateTime(bookDate),
                BookingType = eventStatus

            };
            var result = MicrosoftEnquiryService.AddEnquery(microsoftEnquiry);


            if (!string.IsNullOrEmpty(model.Location))
            {
                SendCondidateRegisterEmail(model);
            }
            else
            {
                SendDubaiCondidateRegisterEmail(model);
            }         
            return Json(status, JsonRequestBehavior.AllowGet);

        }

        [NonAction]
        public void SendCondidateRegisterEmail(IndiaEmailModel vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string courseName = vm.CourseName;
            string companyName = vm.CompanyName;
            string name = vm.Name;
            string phoneNo = vm.PhoneNo;
            string location = vm.Location;
            string dateRange = vm.DateRange;
            //for sending msg to info                
            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            // body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";
            if (!string.IsNullOrEmpty(location))
            {
                body = body + "<tr><td width='35%'><font class=td1>Company Name</font></td>";
                body = body + "<td><font class='td2'><div align=justify>" + companyName + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Phone No</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + phoneNo + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + courseName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Location</font></td>";
            if(!string.IsNullOrEmpty(location))
            {
                body = body + "<td><font class='td2'><div align=justify>" + location + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Date</font></td>";
            }
         
            body = body + "<td><font class='td2'><div align=justify>" + dateRange + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Source of Enquiry</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + GetBaseUrl().Trim() + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();
                // m1.To = "Pradeep.deshwal@koenig-solutions.com";
                m1.To = "kritika.sehgal@koenig-solutions.com";
                m1.Cc = "test@koenig-solutions.com";
                m1.From = "info@koenig-solutions.com";
                m1.Bcc = "Pradeep.deshwal@koenig-solutions.com;";
                m1.Subject = "Enquiry By : " + emailId;
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                SmtpMail.Send(m1);

            }
            catch
            {
                try
                {
                }
                catch
                {
                }
            }
        }

        [NonAction]
        public void SendDubaiCondidateRegisterEmail(IndiaEmailModel vm)
        {

            string body = string.Empty;
            string emailId = vm.Email;
            string courseName = vm.CourseName;
            string name = vm.Name;
            string companyName = vm.CompanyName;
            string phoneNo = vm.PhoneNo;
            string location = vm.Location;
            string dateRange = vm.DateRange;
            //for sending msg to info                
            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            // body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";
            if (!string.IsNullOrEmpty(companyName))
            {
                body = body + "<tr><td width='35%'><font class=td1>Company Name</font></td>";
                body = body + "<td><font class='td2'><div align=justify>" + companyName + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Phone No</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + phoneNo + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + courseName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Date</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + dateRange + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Source of Enquiry</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + GetBaseUrl().Trim() + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();
                // m1.To = "Pradeep.deshwal@koenig-solutions.com";
                m1.To = "shuganya.g@koenig-solutions.com";
                m1.Cc = "test@koenig-solutions.com";
                m1.From = "info@koenig-solutions.com";
                m1.Bcc = "Pradeep.deshwal@koenig-solutions.com;";
                m1.Subject = "Enquiry By : " + emailId;
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                SmtpMail.Send(m1);

            }
            catch
            {
                try
                {
                }
                catch
                {
                }
            }
        }

        [NonAction]
        public void SendPrivateRegEmail(PrivateEmailModel vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string courseName = vm.CourseName;
            string companyName = vm.CompanyName;
            string name = vm.Name;
            string phoneNo = vm.PhoneNo;
            string location = vm.Location;
            string dateRange = vm.DateRange;
            string toEmail = string.Empty;//"kritika.sehgal@koenig-solutions.com";

            if (vm.Type == "Dubai")
            {
                toEmail = "shuganya.g@koenig-solutions.com";
            }
            else
            {
                toEmail = "kritika.sehgal@koenig-solutions.com";
            }



            //for sending msg to info                
            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Book Private Event Enquiry</B></font></td></tr><tr>";
            // body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";
            if (!string.IsNullOrEmpty(location))
            {
                body = body + "<tr><td width='35%'><font class=td1>Company Name</font></td>";
                body = body + "<td><font class='td2'><div align=justify>" + companyName + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Phone No</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + phoneNo + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + courseName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Location</font></td>";
            if (!string.IsNullOrEmpty(companyName))
            {
                body = body + "<td><font class='td2'><div align=justify>" + location + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Date</font></td>";
            }

            body = body + "<td><font class='td2'><div align=justify>" + dateRange + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Source of Enquiry</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + GetBaseUrl().Trim() + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();
                // m1.To = "Pradeep.deshwal@koenig-solutions.com";
                m1.To = toEmail;
                m1.Cc = "test@koenig-solutions.com";
                m1.From = "info@koenig-solutions.com";
                m1.Bcc = "Pradeep.deshwal@koenig-solutions.com;";
                m1.Subject = "Enquiry By : " + emailId;
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                SmtpMail.Send(m1);

            }
            catch
            {
                try
                {
                }
                catch
                {
                }
            }
        }



        //[NonAction]
        //public String GetCourseContant(int CourseId)
        //{

        //    String strPdfPath = "", strEx = "";

        //    DataTable dtPdfFile = new DataTable();
        //    dtPdfFile = course_faq.getCourseData(0, 0, 0, CourseId, "", "", "", 0, "1", "Sp_GetCustomCourse");
        //    if (dtPdfFile.Rows.Count > 0)
        //    {
        //        strPdfPath = Convert.ToString(dtPdfFile.Rows[0]["UploadFilePath"]);
        //        strPdfPath = strPdfPath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/");
        //        strPdfPath = strPdfPath.Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/");
        //        strPdfPath = strPdfPath.Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/");
        //    }
        //    if (strPdfPath != "")
        //    {
        //        strEx = @"<a target=_blank id='abc' href='" + strPdfPath.Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/") + "'> " + "<span style='color:Orange;'> Download Course Content </span>" + "</a>";
        //    }
        //    else
        //        strEx = "";


        //    return strEx;

        //}
    }
}
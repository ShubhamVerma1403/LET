using Koenig.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.Practices.Unity;
using Koenig.AppService;
using Koenig.Web.Models;
using System.Data.SqlClient;

namespace Koenig.Web.Controllers
{
    public class MicrosoftAzurefundamentalController : BaseController
    {
        SessionHelper _SessionHelper;
        public MicrosoftAzurefundamentalController()
        {
            _SessionHelper = new SessionHelper();
        }
        #region Dependency

        [Dependency]
        public ICourseService CourseService { get; set; }
        [Dependency]
        public ISsTable2Service SsTable2Service { get; set; }
        [Dependency]
        public IMrgOpportCoursService MrgOpportCoursService { get; set; }
        [Dependency]
        public IVendorService VendorService { get; set; }
        [Dependency]
        public ICaegoryListService CaegoryListService { get; set; }

        #endregion Dependency

        public ActionResult GetAiCourseList(string country)
        {
            List<ESIIndiaCourseViewModel> model = new List<ESIIndiaCourseViewModel>();
            var list = Utility.clsExecuteReader<ESIIndiaCourseViewModel>.ExecuteReaderList("proc_GetAzureFundamentalsCourseDetail", null);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list.Where(x => x.CourseId == 9250).ToList())
                {
                    ESIIndiaCourseViewModel _model = new ESIIndiaCourseViewModel();
                    _model = item;
                    _model.Dates = getAiDate();
                    _model.Fee = GetautoFeeForSS3(item.CourseId, country);
                    model.Add(_model);
                }


            }
            return View("pv_aitrainingfaculty", model);
        }
        [HttpGet, Route("azure-fundamentals/verify-email/{url}")]
        public ActionResult Getazureundamentals(string url)
        {
            var msg = clsEnquiry.InsertAzureFundamentalsUpdate(url);
            if (msg.IsVerified)
            {
                SendCondidateThanksEmail(msg.Email, msg.Name,msg.SubDomainId);
            }
            TempData["Name"] = msg.Name;
            Session["SubDomainId"] = msg.SubDomainId.ToString();
            return Redirect("/azure-fundamentals/thanks");
        }

        [HttpGet, Route("azure-fundamentals/thanks")]
        public ActionResult Thanks()
        {
            return View();
        }

        public ActionResult GetDataCourseList(string country)
        {
            List<ESIIndiaCourseViewModel> model = new List<ESIIndiaCourseViewModel>();
            var list = Utility.clsExecuteReader<ESIIndiaCourseViewModel>.ExecuteReaderList("proc_GetAzureFundamentalsCourseDetail", null);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list.Where(x => x.CourseId == 9249).ToList())
                {
                    ESIIndiaCourseViewModel _model = new ESIIndiaCourseViewModel();
                    _model = item;
                    _model.Dates = getDataDate();
                    _model.Fee = GetautoFeeForSS3(item.CourseId, country);
                    model.Add(_model);
                }


            }
            return View("pv_datatrainingfaculty", model);
        }
        public List<CourseDateViewModel> getAiDate()
        {
            List<CourseDateViewModel> date = new List<CourseDateViewModel>();
            var _date = new CourseDateViewModel();
            _date.StartDate = Convert.ToDateTime("03/15/2022");
            _date.EndDate = Convert.ToDateTime("03/17/2022");
            _date.Start_Time = "03:00 PM";
            _date.EndTime = "05:00 PM";
            _date.Duraion = 2;
            _date.TimeZone = "IST";
            date.Add(_date);
            return date;
        }
        public List<CourseDateViewModel> getDataDate()
        {
            List<CourseDateViewModel> date = new List<CourseDateViewModel>();
            var _date = new CourseDateViewModel();
            _date.StartDate = Convert.ToDateTime("03/28/2022");
            _date.EndDate = Convert.ToDateTime("03/30/2022");
            _date.Start_Time = "03:00 PM";
            _date.EndTime = "05:00 PM";
            _date.Duraion = 2;
            _date.TimeZone = "IST";
            date.Add(_date);
            return date;
        }
        public AutoFeeForSS3Model GetautoFeeForSS3(int CId, string country)
        {
            SqlParameter[] param = {
               new SqlParameter("@Cid",CId),
               new SqlParameter("@Country",country),
            };
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<AutoFeeForSS3Model>.ExecuteReader("proc_autoFeeForSS3_ForTechVendor", param);


            return _AutoFeeForSS3Model;
        }

        public ActionResult GetEnqueryForm()
        {
            ESIIndiaEnquiry model = new ESIIndiaEnquiry();
            return PartialView("pv_EnqueryForm", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PostSendEmail(ESIIndiaEnquiry model)
        {

            bool status = true;
            model.VirtualId = Guid.NewGuid().ToString() + "-" + System.DateTime.Now.ToString("ddMMyyhhmmss");
            var msg = clsEnquiry.InsertAzureFundamentals(model.Name, model.Email, model.Phone, model.InstituteName, model.Remark, model.CourseName, model.CourseId, model.SubDomainId, model.StartDate, model.EndDate, model.VirtualId);
            if (msg.IsVerified)
            {
                SendCondidateRegisterEmail(model);
            }
            else
            {
                status = false;

            }
            return Json(new { IsStatus = status }, JsonRequestBehavior.AllowGet);

        }
        [NonAction]
        public void SendCondidateRegisterEmail(ESIIndiaEnquiry vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string courseName = vm.CourseName;
            string InstituteName = vm.InstituteName;
            string name = vm.Name;
            string phoneNo = vm.Phone;


            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";

            body = body + "<tr><td width='35%'><font class=td1>Institute Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + InstituteName + "</div></font></td></tr>";

            body = body + "<tr><td width='35%'><font class=td1>Phone No</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + phoneNo + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + courseName + "</div></font></td></tr>";


            body = body + "<tr><td width='35%'><font class=td1>Date</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.StartDate.ToString("dd-MMM-yyyy") + " - " + vm.EndDate.ToString("dd-MMM-yyyy") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Time</font></td>";
            body = body + "<td><font class='td2'><div align=justify>03:00 PM - 05:00 PM IST </div></font></td></tr>";
            body = body + "<tr><td colspan='2' style='text-align:center'><font class='td2'><div align=justify><a  href='https://www.koenig-solutions.com/azure-fundamentals/verify-email/" + vm.VirtualId + "'>Verify Email</a></div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";


            try
            {

                string Subject = "Enquiry By : " + emailId;

                MailUtility.AzurefundamentalSendEmail(emailId, Subject, body);

            }
            catch
            {
            }
        }

        [NonAction]
        public void SendCondidateThanksEmail(string emailId, string name, int subdomainid)
        {
            string body = string.Empty;
            string Date = string.Empty;
            if (subdomainid == 14)
            {
                Date = "14th";

            }
            else
            {
                Date = "25th";

            }

            try
            {

                string Subject = "Enquiry By : " + emailId;
                body = "";
                body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
                body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3></font></td></tr><tr>";
                body = body + "<tr><td><font class=td1>Dear " + name + "</font></td>";
                body = body + "<tr><td'><font class=td1>Thanks for registering yourself for the session.</font></td>";
                body = body + "<tr><td'><font class=td1>Session link will be sent on " + Date + " March 2022.</font></td>";
                body = body + "<tr><td >&nbsp;</td></tr>";
                body = body + "<tr><td font class=td1>Regards,<br/>Koenig Solutions</td></tr>";
                body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
                MailUtility.ESiIndiaSendEmailThanks(emailId, Subject, body);
            }
            catch
            {
            }
        }

    }
}
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class WebpageESIIndiaController : BaseController
    {
        SessionHelper _SessionHelper;
        string MacIp = "";
        string IP = "";
        public WebpageESIIndiaController()
        {
            _SessionHelper = new SessionHelper();
            MacIp = SelectHelper.GetMacAddress();
            IP = SelectHelper.GetIP();
        }

        // GET: WebpageESIIndia
        public ActionResult Index()
        {
            return View("CourseDetail");
        }
        public ActionResult GetCourseList(string country)
        {
            List<ESIIndiaCourseViewModel> model = new List<ESIIndiaCourseViewModel>();
            var list = Utility.clsExecuteReader<ESIIndiaCourseViewModel>.ExecuteReaderList("proc_GetESIIndiaCourseDetail", null);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    ESIIndiaCourseViewModel _model = new ESIIndiaCourseViewModel();
                    _model = item;
                    _model.Dates = getDate();
                    _model.Fee = GetautoFeeForSS3(item.CourseId, country);
                    model.Add(_model);
                }


            }
            return View("pvCourseDetailList", model);
        }
        public AutoFeeForSS3Model GetautoFeeForSS3(int CId, string country)
        {
            SqlParameter[] param = {
               new SqlParameter("@Cid",CId),
               new SqlParameter("@Country",country),
            };
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<AutoFeeForSS3Model>.ExecuteReader("proc_autoFeeForSS3_ForTechVendor", param);
            //if (AutoFeeForSS3.Show_domestic_or_international == "Domestic")
            //{
            //    if (model.CurrenyWithDisplyFromSS3.Currency == "INR" && model.country == "india")
            //    {
            //        model.AutoFeeForSS3 = AutoFeeForSS3;// GetautoFeeForSS3(model.CourseId, model.CurrenyWithDisplyFromSS3.CountryId);
            //    }
            //    else
            //    {
            //        model.AutoFeeForSS3.Ps_Fee_Domestic_GT = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_Domestic_GT), model.CurrenyWithDisplyFromSS3.Currency));
            //        model.AutoFeeForSS3.Ps_Fee_1On1_Domestic = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_1On1_Domestic), model.CurrenyWithDisplyFromSS3.Currency));

            //    }

            //}

            return _AutoFeeForSS3Model;
        }
        public List<CourseDateViewModel> getDate()
        {
            List<CourseDateViewModel> date = new List<CourseDateViewModel>();
            var _date = new CourseDateViewModel();
            _date.StartDate = Convert.ToDateTime("02/17/2022");
            _date.EndDate = Convert.ToDateTime("02/19/2022");
            _date.Start_Time = "03:00 PM";
            _date.EndTime = "05:00 PM";
            _date.Duraion = 2;
            _date.TimeZone = "IST";
            date.Add(_date);
            return date;
        }

        public ActionResult GetEnqueryForm()
        {
            ESIIndiaEnquiry model = new ESIIndiaEnquiry();
            return PartialView("pvESIEnquiry", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PostSendEmail(ESIIndiaEnquiry model)
        {

            bool status = true;
            var msg = clsEnquiry.InsertSubDomainESI(model.Name, model.Email, model.Phone, model.InstituteName, model.Remark, model.CourseName, model.CourseId);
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

            //for sending msg to info                
            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            // body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";
            //if (!string.IsNullOrEmpty(location))
            //{
            body = body + "<tr><td width='35%'><font class=td1>Institute Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + InstituteName + "</div></font></td></tr>";
            //}

            body = body + "<tr><td width='35%'><font class=td1>Phone No</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + phoneNo + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + courseName + "</div></font></td></tr>";


            body = body + "<tr><td width='35%'><font class=td1>Date</font></td>";
            body = body + "<td><font class='td2'><div align=justify>17-Feb-2022 - 19-Feb-2022</div></font></td></tr>";
            //if (!string.IsNullOrEmpty(vm.Time))
            //{
            body = body + "<tr><td width='35%'><font class=td1>Time</font></td>";
            body = body + "<td><font class='td2'><div align=justify>03:00 PM - 05:00 PM IST </div></font></td></tr>";
            //}
            //body = body + "<tr><td width='35%'><font class=td1>Source of Enquiry</font></td>";
            //body = body + "<td><font class='td2'><div align=justify>" + GetBaseUrl().Trim() + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";


            try
            {

                string Subject = "Enquiry By : " + emailId;

                MailUtility.ESiIndiaSendEmail(emailId, Subject, body);
                body = "";
                body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
                body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3></font></td></tr><tr>";
                body = body + "<tr><td><font class=td1>Dear " + name + "</font></td>";
                body = body + "<tr><td'><font class=td1>Thanks for registering yourself for the session.</font></td>";
                body = body + "<tr><td'><font class=td1>We will soon send the invite for the session with you.</font></td>";
                body = body + "<tr><td >&nbsp;</td></tr>";
                body = body + "<tr><td font class=td1>Regards,<br/>Koenig Solutions</td></tr>";
                body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
                MailUtility.ESiIndiaSendEmailThanks(emailId, Subject, body);
            }
            catch
            {
            }
        }
        public ActionResult GetAWSCourseList(string country)
        {
            List<ESIIndiaCourseViewModel> model = new List<ESIIndiaCourseViewModel>();

            return View("pvCourseAWSList", model);
        }
        public ActionResult GetAWSEnqueryForm()
        {
            AWSESIEnquiry model = new AWSESIEnquiry();
            return PartialView("pvAWSESIEnquiry", model);
        }
        public ActionResult GetPDFAWSEnqueryForm(int CourseId)
        {
            AWSESIEnquiry model = new AWSESIEnquiry();
            model.CourseId = CourseId;
            return PartialView("pvPDFAWSESIEnquiry", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PostAWSESIEnquiry(AWSESIEnquiry model)
        {

            bool status = true;
            var msg = clsEnquiry.InsertSubDomainESIAWS(model.Name, model.Email, model.Phone, model.CompanyName, model.CourseName, model.CourseId, model.IsCertification, model.Date);
            if (msg.IsVerified)
            {
                SendAWSCondidateRegisterEmail(model);
            }
            else
            {
                status = false;

            }
            return Json(new { IsStatus = status }, JsonRequestBehavior.AllowGet);

        }

        [NonAction]
        public void SendAWSCondidateRegisterEmail(AWSESIEnquiry vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string courseName = vm.CourseName;

            string name = vm.Name;
            string phoneNo = vm.Phone;

            //for sending msg to info                
            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            // body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";
           

            body = body + "<tr><td width='35%'><font class=td1>Phone No</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + phoneNo + "</div></font></td></tr>";
            if (!string.IsNullOrEmpty(vm.CompanyName))
            {
                body = body + "<tr><td width='35%'><font class=td1>Company Name</font></td>";
                body = body + "<td><font class='td2'><div align=justify>" + vm.CompanyName + "</div></font></td></tr>";
            }
            body = body + "<tr><td width='35%'><font class=td1>Course</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + courseName + "</div></font></td></tr>";


            body = body + "<tr><td width='35%'><font class=td1>Date</font></td>";
            body = body + "<td><font class='td2'><div align=justify>"+vm.Date+"</div></font></td></tr>";
            if (vm.IsCertification)
            {
                body = body + "<tr><td colspan='2'><font class='td2'><div>I am intrested in certification</div></font></td>";

            }
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";


            try
            {

                string Subject = "Enquiry By : " + emailId;
                MailUtility.ESiAWSSendEmail(emailId, Subject, body);
                //body = "";
                //body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
                //body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3></font></td></tr><tr>";
                //body = body + "<tr><td><font class=td1>Dear " + name + "</font></td>";
                //body = body + "<tr><td'><font class=td1>Thanks for registering yourself for the session.</font></td>";
                //body = body + "<tr><td'><font class=td1>We will soon send the invite for the session with you.</font></td>";
                //body = body + "<tr><td >&nbsp;</td></tr>";
                //body = body + "<tr><td font class=td1>Regards,<br/>Koenig Solutions</td></tr>";
                //body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
                //MailUtility.ESiIndiaSendEmailThanks(emailId, Subject, body);
            }
            catch
            {
            }
        }
    }
}
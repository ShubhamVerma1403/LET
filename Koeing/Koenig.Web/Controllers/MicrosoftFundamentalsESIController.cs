using Koenig.AppService;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class MicrosoftFundamentalsESIController : BaseController
    {
        string MacIp = "";
        string IP = "";

        public MicrosoftFundamentalsESIController()
        {
            MacIp = SelectHelper.GetMacAddress();
            IP = SelectHelper.GetIP();
        }

        #region Dependency


        [Dependency]
        public ICourseService CourseService { get; set; }

        [Dependency]
        public ISsTable2Service SsTable2Service { get; set; }
        [Dependency]
        public IVendorService VendorService { get; set; }
        [Dependency]
        public ICaegoryListService CaegoryListService { get; set; }

        #endregion Dependency
        public ActionResult WesternAustralian(string country)
        {
            MicroSoftViewModel model = new MicroSoftViewModel();
            SessionHelper sessionHelper = new SessionHelper();
            TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
            string Domain = "koenig-solutions.com_australia-microsoft-fundamentals";
            int ZoneId = 0;

            model = UnitOfWork.KoenigDB.MST_SubDomainMaster.Where(x => x.SubDomainName == Domain && x.IsActive == true).ToList()
               .Select(x => new MicroSoftViewModel
               {
                   Id = x.Id,
                   SubDomainName = x.SubDomainName,
                   CountryFlag = x.CountryFlag,
                   PaymentFlag = x.PaymentFlag,
                   EmpId = x.EmpId,
                   Currency = x.Currency,
                   CultureInfoCode = x.CultureInfoCode,
               }).FirstOrDefault();
            if (model == null)
            {
                model = new MicroSoftViewModel();

            }


            var ZoneAbbreviation = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Where(x => x.MST_COUNTRY.CountryName.ToLower() == country.ToLower()).FirstOrDefault();
            if (ZoneAbbreviation != null)
            {
                ZoneId = ZoneAbbreviation.Id;
                model.AbbreviationsCode = ZoneAbbreviation.TimeZoneAbbreviation;
            }
            else
            {
                var _TimeZone = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.ToList().Select(x => new TimeZoneAbbreviationModel { TimeZoneAbbreviation = x.TimeZoneAbbreviation, Id = x.Id }).OrderBy(qu => Guid.NewGuid()).FirstOrDefault();

                ZoneId = _TimeZone.Id;
                model.AbbreviationsCode = _TimeZone.TimeZoneAbbreviation;
            }
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@SubDomainId",model.Id)
            };

            var CourseList = Utility.clsExecuteReader<AustraliaCourseViewModel>.ExecuteReaderList("ProcGetAustraliaMicrosoftCourse", param);
            if (CourseList != null && CourseList.Count > 0)
            {
                model.CourseList = new List<AustraliaCourseViewModel>();
                foreach (var item in CourseList)
                {
                    AustraliaCourseViewModel australiaCourseViewModel = item;


                    System.Data.SqlClient.SqlParameter[] param2 = {
                        new System.Data.SqlClient.SqlParameter("@CId",item.CourseId),
                        new System.Data.SqlClient.SqlParameter("@Country","india")
            };
                    australiaCourseViewModel.DateFees = Utility.clsExecuteReader<AustraliaCourseFeeViewModel>.ExecuteReaderList("Proc_GetGroupTrainingAssignment_India_V1", param2);
                    model.CourseList.Add(australiaCourseViewModel);

                }
            }


            return PartialView("pv_WesternAustralian", model);
        }
        //public ActionResult GetEnqueryForm(string Cname,int Cid,string StartDate,string EndDate,string Time)
        public ActionResult GetEnqueryForm()
        {
            AustraliaEnquiry australiaEnquiry = new AustraliaEnquiry();
            //australiaEnquiry.CourseName = Cname;
            //australiaEnquiry.CourseId = Cid;
            //australiaEnquiry.StartDate =Convert.ToDateTime(StartDate);
            //australiaEnquiry.EndDate = Convert.ToDateTime(EndDate);
            //australiaEnquiry.Time = Time;
            return PartialView("pv_EnqueryForm", australiaEnquiry);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PostNewSendEmail(AustraliaEnquiry model)
        {            
            bool status = true;                   
            SendCondidateRegisterEmail(model);
            return Json(new { IsStatus = status }, JsonRequestBehavior.AllowGet);
        }

        [NonAction]
        public void SendCondidateRegisterEmail(AustraliaEnquiry vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string courseName = vm.CourseName;
            string companyName = vm.CompanyName;
            string name = vm.Name;
            string phoneNo = vm.Phone;             
                           
            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Company Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + companyName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone No</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + phoneNo + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + courseName + "</div></font></td></tr>";            
            body = body + "<tr><td width='35%'><font class=td1>Start Date</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.StartDate.ToString("dd-MMM-yyyy") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>End Date</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.EndDate.ToString("dd-MMM-yyyy") + "</div></font></td></tr>";
            if (!string.IsNullOrEmpty(vm.Time))
            {
                body = body + "<tr><td width='35%'><font class=td1>Time</font></td>";
                body = body + "<td><font class='td2'><div align=justify>" + vm.Time + "</div></font></td></tr>";
            }
            body = body + "<tr><td width='35%'><font class=td1>Source of Enquiry</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + GetBaseUrl().Trim() + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
           // MailUtility.MicrosoftFundamentalsESISendEmail("", "Enquiry By : " + emailId, body);
        }

        public ActionResult GetOnRequestForm()
        {
            AustraliaOnRequest australiaEnquiry = new AustraliaOnRequest();            
            return PartialView("pv_OnRequestForm", australiaEnquiry);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PostNewRequestSendEmail(AustraliaOnRequest model)
        {
            bool status = true;
            SendRequestCondidateRegisterEmail(model);
            return Json(new { IsStatus = status }, JsonRequestBehavior.AllowGet);
        }

        [NonAction]
        public void SendRequestCondidateRegisterEmail(AustraliaOnRequest vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string courseName = vm.CourseName;             
            string name = vm.Name;
            string phoneNo = vm.Phone;

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";             
            body = body + "<tr><td width='35%'><font class=td1>Phone No</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + phoneNo + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + courseName + "</div></font></td></tr>";
            
            body = body + "<tr><td width='35%'><font class=td1>Source of Enquiry</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + GetBaseUrl().Trim() + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            // MailUtility.MicrosoftFundamentalsESISendEmail("", "Enquiry By : " + emailId, body);
        }

    }
}
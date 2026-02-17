using Koenig.Web.Helpers;
using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class MicrosoftWebpageController : BaseController
    {
        // GET: MicrosoftWebpage
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult AwsEmpowerEnquery()
        {
            var model = new AWSEmpowerRegModel();

            return PartialView(@"~\Views\MicrosoftWebpage\AwsEmpowerEnqueryForm.cshtml", model);
        }
        [HttpPost]
        public ActionResult AwsEmpowerEnquery(AWSEmpowerRegModel model)
        {


            var msg = clsEnquiry.InserIntoAwsEmpower(model.Name, model.Email, model.Description);
            if (msg.IsVerified)
            {
                SendCondidateRegisterEmail(model);
                TempData["Name"] = model.Name;
            }
            return Redirect("/aws-empower-scholarship-program/thanks");
        }
        [HttpGet, Route("aws-empower-scholarship-program/thanks")]
        public ActionResult Thanks()
        {
            return View();
        }
        [NonAction]
        public void SendCondidateRegisterEmail(AWSEmpowerRegModel vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string name = vm.Name;
            string remark = vm.Description;


            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry for Empower scholarship program</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Description</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + remark + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";


            try
            {

                string Subject = "Enquiry from  Empower your future scholarship program";
                MailUtility.AwsEmpowerSendEmail(emailId, Subject, body);

            }
            catch
            {
            }
        }

        #region aws-acceleration-program
        public ActionResult GetAwsAccelerationProgram(string Country)
        {
            List<AwsAccelerationProgramModel> model = new List<AwsAccelerationProgramModel>();
            var list = Utility.clsExecuteReader<AwsAccelerationProgramModel>.ExecuteReaderList("ProcGetAWSCourseInfo", null);
            var Datelist = Utility.clsExecuteReader<DateAwsAccelerationProgramModel>.ExecuteReaderList("ProcGetAWSDate", null);
            if (Datelist == null)
            {
                Datelist = new List<DateAwsAccelerationProgramModel>();
            }
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    DateAwsAccelerationProgramModel _model = new DateAwsAccelerationProgramModel();
                    item.Date = Datelist.Where(x => x.CourseId == item.CourseId).Select(x => new DateAwsAccelerationProgramModel
                    {
                        CourseId = x.CourseId,
                        EndDate = x.EndDate,
                        StartDate = x.StartDate,
                        StartTime = x.StartTime,
                        EndTime = x.EndTime,
                        ScheduleHours = x.ScheduleHours
                    }).ToList();
                    model.Add(item);
                }


            }
            return PartialView("pv_awsaccelerationprogram", model);
        }
        [HttpGet]
        public ActionResult AwsAccelerationEnquery()
        {
            var model = new AwsAccelerationEnquiry();

            return PartialView(@"~\Views\MicrosoftWebpage\AwsAccelerationEnquery.cshtml", model);
        }
        [HttpPost]
        public ActionResult PostAwsAccelerationEnquery(AwsAccelerationEnquiry model)
        {
            string message = "";
            string schedule = model.StartDate.ToString("dd") + "-" + model.EndDate.ToString("dd MMM") + " " + model.StartTime + " - " + model.EndTime;
            var msg = clsEnquiry.InsertAwsAcceleration(model.Name, model.Email, model.Phone, model.CompanyName, model.Remark, model.CourseName, model.CourseId, model.StartDate, model.EndDate, schedule);
            if (msg.IsVerified)
            {

                message = "Thank you for showing your interest in 2023 AWS Acceleration Program  " + model.CourseName + " program from training " + schedule + " with Koenig. This program needs the registration validation  through AWS. We are processing your registration  and post validation/ approval from AWS  we will confirm your seat & send the training invitation closer to the training start date.";
                SendAWSCondidateRegisterEmail(model);
                TempData["Name"] = model.Name;
            }
            return Json(new { Message = message, IsVerified = msg.IsVerified }, JsonRequestBehavior.AllowGet);

            //return Redirect("/aws-empower-scholarship-program/thanks");
        }
        [NonAction]
        public void SendAWSCondidateRegisterEmail(AwsAccelerationEnquiry vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string name = vm.Name;
            string remark = vm.Remark;
            string schedule = vm.StartDate.ToString("dd") + "-" + vm.EndDate.ToString("dd MMM") + " " + vm.StartTime + " - " + vm.EndTime;

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry for AWS Acceleration Program</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.Phone + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Company Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.CompanyName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.CourseName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Date</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + schedule + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Description</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + remark + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";


            try
            {

                string Subject = "Enquiry for 2023 AWS Acceleration Program";
                MailUtility.AWSAccelerationProgramSendEmail(emailId, Subject, body);

            }
            catch
            {
            }
        }
        #endregion


        #region NZ

        [HttpGet]
        public ActionResult KoenigAustraliaEnquery()
        {
            var model = new KoenigAustraliaEnqueryModel();

            return PartialView(@"~\Views\MicrosoftWebpage\KoenigAustraliaEnquery.cshtml", model);
        }
        [HttpPost]
        public ActionResult PostKoenigAustraliaEnquery(KoenigAustraliaEnqueryModel model)
        {
            string message = "";
            //string schedule = model.StartDate.ToString("dd") + "-" + model.EndDate.ToString("dd MMM") + " " + model.StartTime + " - " + model.EndTime;
            var msg = clsEnquiry.InsertKoenigAustralia(model.Name, model.Email, model.Phone,  model.Remark, model.CourseName,33);
            if (msg.IsVerified)
            {

                message = "Thank you for showing your interest in " + model.CourseName + " program.";
                SendKoenigAustraliaCondidateRegisterEmail(model);
                TempData["Name"] = model.Name;
            }
            return Json(new { Message = message, IsVerified = msg.IsVerified }, JsonRequestBehavior.AllowGet);

            //return Redirect("/aws-empower-scholarship-program/thanks");
        }
        [NonAction]
        public void SendKoenigAustraliaCondidateRegisterEmail(KoenigAustraliaEnqueryModel vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string name = vm.Name;
            string remark = vm.Remark;

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.Phone + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Track Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.CourseName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Description</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + remark + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {

                string Subject = "Enquiry for " + vm.CourseName;
                MailUtility.CommanSendEmail(emailId, Subject, body,1);

            }
            catch
            {
            }
        }
        [HttpGet]
        public ActionResult MSNewZealandEnquery()
        {
            var model = new KoenigAustraliaEnqueryModel();

            return PartialView(@"~\Views\MicrosoftWebpage\MSNewZealandEnquery.cshtml", model);
        }
        [HttpPost]
        public ActionResult PostMSNewZealandEnquery(KoenigAustraliaEnqueryModel model)
        {
            string message = "";
            //string schedule = model.StartDate.ToString("dd") + "-" + model.EndDate.ToString("dd MMM") + " " + model.StartTime + " - " + model.EndTime;
            var msg = clsEnquiry.InsertKoenigAustralia(model.Name, model.Email, model.Phone, model.Remark, model.CourseName,34);
            if (msg.IsVerified)
            {

                message = "Thank you for showing your interest in " + model.CourseName + " program.";
                SendMSNewZealandEnqueryRegisterEmail(model);
                TempData["Name"] = model.Name;
            }
            return Json(new { Message = message, IsVerified = msg.IsVerified }, JsonRequestBehavior.AllowGet);

            //return Redirect("/aws-empower-scholarship-program/thanks");
        }
        [NonAction]
        public void SendMSNewZealandEnqueryRegisterEmail(KoenigAustraliaEnqueryModel vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string name = vm.Name;
            string remark = vm.Remark;

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.Phone + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Track Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.CourseName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Description</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + remark + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {

                string Subject = "Enquiry for " + vm.CourseName;
                MailUtility.CommanSendEmail(emailId, Subject, body, 2);

            }
            catch
            {
            }
        }



        #endregion
    }
}
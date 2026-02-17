using Koenig.Web.Helpers;
using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class MicroTrainingController : BaseController
    {
        // GET: MicroTraining
        [HttpGet, Route("ko/{id}/{BatchId}")]        
        public ActionResult Index(int id, string BatchId)
        {
             
            MicroTrainingModel model = new MicroTrainingModel();
            System.Data.SqlClient.SqlParameter[] param1 = {
                        new System.Data.SqlClient.SqlParameter("@id",id),
                        new System.Data.SqlClient.SqlParameter("@batchid",BatchId)
                };
            var _model = Utility.clsExecuteReader<tblMicroTrainingRegistrationDateView>.ExecuteReader("get_MicroTrainingRegistrationDate", param1);
            //var _model = UnitOfWork.KoenigDB.tblMicroTrainingRegistrationDates.Where(x => x.CId == id && x.BatchId == BatchId).FirstOrDefault();
            if (_model != null && !string.IsNullOrEmpty(_model.BatchId))
            {
                model = new MicroTrainingModel
                {
                    AboutCourse = _model.AboutCourse,
                    BatchId = _model.BatchId,
                    CId = _model.CId,
                    Cname = _model.Cname,
                    CourseOutline = _model.CourseOutline,
                    Deliverables = _model.Deliverables,
                    DownloadCourseOutline = _model.DownloadCourseOutline,
                    Id = _model.Id,
                    JobRole = _model.JobRole,
                    Prerequisites = _model.Prerequisites,
                    Schedule = _model.Schedule,
                    SubHeading = _model.SubHeading,
                    TopHeading = _model.TopHeading,
                    TrainingDate = _model.TrainingDate,
                    CloseRegistration = _model.CloseRegistration
                };
            }
            else
            {
                return Redirect("/");
            }
            return View("micro-training", model);
        }
        
        //[HttpGet, Route("ko/{id}")]
        //public ActionResult Index1(int id)
        //{
        //    string BatchId = "";
        //    MicroTrainingModel model = new MicroTrainingModel();
        //    System.Data.SqlClient.SqlParameter[] param1 = {
        //                new System.Data.SqlClient.SqlParameter("@id",id),
        //                new System.Data.SqlClient.SqlParameter("@batchid",BatchId)
        //        };
        //    var _model = Utility.clsExecuteReader<tblMicroTrainingRegistrationDateView>.ExecuteReader("get_MicroTrainingRegistrationDate", param1);
        //    //var _model = UnitOfWork.KoenigDB.tblMicroTrainingRegistrationDates.Where(x => x.CId == id && x.BatchId == BatchId).FirstOrDefault();
        //    if (_model != null && !string.IsNullOrEmpty(_model.BatchId))
        //    {
        //        model = new MicroTrainingModel
        //        {
        //            AboutCourse = _model.AboutCourse,
        //            BatchId = _model.BatchId,
        //            CId = _model.CId,
        //            Cname = _model.Cname,
        //            CourseOutline = _model.CourseOutline,
        //            Deliverables = _model.Deliverables,
        //            DownloadCourseOutline = _model.DownloadCourseOutline,
        //            Id = _model.Id,
        //            JobRole = _model.JobRole,
        //            Prerequisites = _model.Prerequisites,
        //            Schedule = _model.Schedule,
        //            SubHeading = _model.SubHeading,
        //            TopHeading = _model.TopHeading,
        //            TrainingDate = _model.TrainingDate,
        //            CloseRegistration = _model.CloseRegistration
        //        };
        //    }
        //    else
        //    {
        //        return Redirect("/");
        //    }
        //    return View("micro-training", model);
        //}
        
        [HttpPost, Route("MicroTraining/Post/MicroTrainiEnquery")]
        public ActionResult MicroTrainiEnquery(MicroTrainingRegisterModel model)
        {
            //var msg = clsEnquiry.InserIntoMicroTrainig(model.Name, model.Email, model.Phone, model.Country, model.CompanyName, model.Certification, model.BatchId,"");
            var msg = clsEnquiry.InserIntoMicroTrainig(model.Name, model.Email, model.Phone, model.Country, model.CompanyName, model.BatchId, model.Date, model.StartDate, model.NominatedName, model.NominatedEmail, model.Nominatedby);
            if (msg.IsVerified)
            {
                SendCondidateRegisterEmail(model);
                TempData["Name"] = model.Name;
            }
            return Json(msg.IsVerified, JsonRequestBehavior.AllowGet);
            //return Redirect("/micro-training/thanks");
        }
        [HttpGet, Route("micro-training/thanks")]
        public ActionResult Thanks()
        {
            return View();
        }
        [NonAction]
        public void SendCondidateRegisterEmail(MicroTrainingRegisterModel vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string name = vm.Name;



            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry for Micro Training</B></font></td></tr><tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + name + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.Phone + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.Country + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Company Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.CompanyName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Date</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.Date + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Batch Id</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.BatchId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Nominated by</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.Nominatedby + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Nominated Name</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.NominatedName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Nominated Email</font></td>";
            body = body + "<td><font class='td2'><div align=justify>" + vm.NominatedEmail + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";


            try
            {

                string Subject = "Enquiry from  Micro Training";
                MailUtility.MicroTrainingSendEmail(emailId, Subject, body);
                TanksSendCondidateRegisterEmail(vm);

            }
            catch
            {
            }
        }

        public void TanksSendCondidateRegisterEmail(MicroTrainingRegisterModel vm)
        {
            string body = string.Empty;
            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Registration in Microsoft ESI Training</B></font></td></tr><tr>";
            body = body + "<tr><td>Hello " + vm.Name + "</td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<tr><td>Thank you for showing your interest in Microsoft ESI " + vm.CourseName + " program from " + vm.Date + " with Koenig. This program needs the registration validation  through Microsoft Learning.</td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<tr><td>We are processing your registration  and post validation we will confirm your seat & send the training invitation closer to the training start date.</td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<tr><td>If you have any further questions, please feel free to connect Emily , Mob:   +91- 8800443035 , Email id- emily@koenig-solutions.com</td></tr>";
            body = body + "<tr><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";


            try
            {

                string Subject = "Registration in Microsoft ESI Training";
                MailUtility.ThanksMicroTrainingSendEmail(vm.Email, Subject, body);

            }
            catch
            {
            }
        }
    }
}
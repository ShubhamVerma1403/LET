using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mail;
using System.Web.Mvc;
using Koenig.Github4trainers.Models;

namespace Koenig.Github4trainers.Controllers
{
    public class ContentController : BaseController
    {
        // GET: Content
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetCourse(string CourseName)
        {
            var list = UnitOfWork.KoenigDB.ProcQmsAutoSearch(CourseName).ToList();

            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SendErrorEmail(ErrorMailModel errorModel)
        {
            bool status = true;

            SendCondidateRegisterEmail(errorModel);

            return Json(status, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult AskQustion(ErrorMailModel model)
        {
            bool status = false;
            if(string.IsNullOrEmpty(model.Email))
              {
                status = true;
                SendAskQuestionEmail(model);
              }
          
            return Json(status, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DetailByCourseId(int Id)
        {
            var model = UnitOfWork.KoenigDB.ProcQmsDetailMvc(Id).ToList();

            var vm = from c in model
                                group c by new
                                {
                                    c.QMSType,
                                    c.TypeName,
                                } into gcs
                                select new CourseDetailModel()
                                {
                                    TypeId = gcs.Key.QMSType,
                                    TypeName = gcs.Key.TypeName,
                                    CourseModel = gcs.Select(x=> new Course {
                                              Description=x.Description,
                                              VideoLink=x.VideoLink,
                                              QMSPicturePath=x.QMSPicturePath
                                            }).ToList()
                                };

            var test = vm.ToList();

            return PartialView(@"~\Views\Content\Partial\CourseQuestion.cshtml", test);


            //DetailFileModels fileDetail = new DetailFileModels
            //{
            //    FileName = analyzedslave.UploadFileName,
            //    CreatedDate = analyzedslave.CreatedDate,
            //    UserName = SessionHelper.Customer.Company,
            //    FileDetail = coverd.Select(x => new Detail
            //    {
            //        ArticalNo = x.ArticalNo,
            //        ArticalTitel = x.ArticalTitel,
            //        ArticalSubTitel = x.SubTitel,
            //        FillText = x.NewFullText,
            //        Author = ""
            //    }).ToList(),
            //};

        }

        public ActionResult CourseDetailByVendorId(string vendorId)
        {
            if (string.IsNullOrEmpty(vendorId))
            {
                return View();
            }
            else
            {
                var model = UnitOfWork.KoenigDB.ProcQmsCourseDetailMvc(Convert.ToInt32(vendorId)).ToList(); ;
                return PartialView(@"~\Views\Content\Partial\CourseDetails.cshtml", model);
            }
           
        }

        public ActionResult Download(string fileViewId)
        {
            string _path = string.Empty;
            string fileExt = System.IO.Path.GetExtension(fileViewId);
            if (fileExt == ".pdf" || fileExt == ".pptx")
            {
                _path = @"http://rms.koenig-solutions.com" + fileViewId.ToString().Replace("..", "").Replace("~", "");
            }
            else
            {
                
            }
            return File(_path, "application/pdf");
        }

        //public ActionResult AskAQustion()
        //{  
        //    return this.Json(new
        //    {
        //        EnableError = true,ErrorTitle = "Error", ErrorMsg = "Something goes wrong, please try again later"
        //    });
        //}


        [NonAction]
        public void SendCondidateRegisterEmail(ErrorMailModel vm)
        {
            string body = string.Empty;
            string emailId = vm.Email;
            string description = vm.Description;
            string questionTitle = vm.QuestionDetail;
            //for sending msg to info                
            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            // body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Question</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + questionTitle + "</div></font></td></tr>";           
            body = body + "<tr><td width='35%'><font class=td1>Description</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + description + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Source of Enquiry</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + GetBaseUrl() + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();
               // m1.To = "Pradeep.deshwal@koenig-solutions.com";
                m1.To = "ravinder.kumar@koenig-solutions.com";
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
        public void SendAskQuestionEmail(ErrorMailModel vm)
        {
            string body = string.Empty;
            string emailId = vm.Email.Trim(); ;
            string description = vm.Description;
            string questionTitle = vm.QuestionDetail;

            //for sending msg to info                
            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Ask a Question</B></font></td></tr><tr>";
            // body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + emailId + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Description</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + description + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Source of Enquiry</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + GetBaseUrl() + "</div></font></td></tr>";
            body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<tr><td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();
                m1.To = "ravinder.kumar@koenig-solutions.com";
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
    }
}
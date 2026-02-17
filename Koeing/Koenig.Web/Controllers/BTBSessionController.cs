using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;
using reCAPTCHA.MVC;
using Koenig.AppService;
using Microsoft.Practices.Unity;

namespace Koenig.Web.Controllers
{
    public class BTBSessionController : BaseController
    {
        string MacIp = "";
        string IP = "";

        public BTBSessionController()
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
        public ActionResult GetBTBSession(string Country)
        {
            List<BTBSessionViewModel> model = new List<BTBSessionViewModel>();
            try
            {
                //    System.Data.SqlClient.SqlParameter[] param = {
                //            new System.Data.SqlClient.SqlParameter("@Country",Country),
                //               new System.Data.SqlClient.SqlParameter("@Type",Type)
                //};
                model = Utility.clsExecuteReader<BTBSessionViewModel>.ExecuteReaderList("getBTBSession", null);

            }
            catch (Exception ex)
            {


            }
            return PartialView("pv_BTBSession", model);

        }
        [HttpPost]
        public ActionResult GetBTBSessionEnquery(string Country)
        {
            BTBSessionEnquireModel model = new BTBSessionEnquireModel();
            model.Country = Country;
            return PartialView("pv_BTBEnquerySession", model);

        }
        [HttpPost]
        public ActionResult GetBTBRegistration(string Country, string id)
        {
            BTBSessionEnquireModel model = new BTBSessionEnquireModel();
            int btbid = 0;
            if (!string.IsNullOrEmpty(id))
            {
                int.TryParse(id, out btbid);
            }
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Id",btbid)
            };
           var _model1 = Utility.clsExecuteReader<BTBSessionViewModel>.ExecuteReaderList("getBTBSessionDetial", param).FirstOrDefault();
            if (_model1 != null)
            {
                model.TimeZoneName = "IST";
                model.Time = "09:00 AM IST";
                model.Date = _model1.AvailableDate.ToString("dd-MMM-yyyy");
                model.Id = _model1.Id;
                model.CourseName = _model1.CName;
            }
            model.Country = Country;
            return PartialView("pv_BTBEnquerySession", model);

        }
        [CaptchaValidator(ErrorMessage = "Invalid input captcha.", RequiredMessage = "The captcha field is required.")]
        public ActionResult PostBTBSessionEnquery(BTBSessionEnquireModel model, bool captchaValid)
        {
            bool isStatus = true;
            string Message = "";
            DateTime sessiondate = Convert.ToDateTime(model.Date);
            if (captchaValid)
            {
                try
                {

                    System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@BeyondId",model.Id),
                           new System.Data.SqlClient.SqlParameter("@Name",model.Name),
                           new System.Data.SqlClient.SqlParameter("@Email",model.Email),
                           new System.Data.SqlClient.SqlParameter("@Phone",model.Phone),
                           new System.Data.SqlClient.SqlParameter("@country",model.Country),
                            new System.Data.SqlClient.SqlParameter("@type",1),
                             new System.Data.SqlClient.SqlParameter("@SessionDate",sessiondate),
                              new System.Data.SqlClient.SqlParameter("@Query",model.Query)

            };
                    BTBSessionStatusModel _model = Utility.clsExecuteReader<BTBSessionStatusModel>.ExecuteReader_new("InsertToBTB", param);
                    if (_model.Status == 1)
                    {
                        if (string.IsNullOrEmpty(_model.MeetingLink))
                        {
                            System.Data.SqlClient.SqlParameter[] param2 = {
                        new System.Data.SqlClient.SqlParameter("@BeyondId",model.Id),
                        new System.Data.SqlClient.SqlParameter("@CName",model.CourseName)


            };
                            BTBSessionStatusModel _model2 = Utility.clsExecuteReader<BTBSessionStatusModel>.ExecuteReader_new("UpdateTOTWithBTB", param2);
                            CreateTeamMeetingResponse obj = new CreateTeamMeetingResponse();
                            //string MeetingLink = CreateMeetingLink(model, _model);
                            obj = CreateMeetingLink(model, _model);
                            _model.MeetingLink = obj.MeetingLink;
                            _model.MeetingId = obj.MeetingId;
                        }

                        System.Data.SqlClient.SqlParameter[] param1 = {
                        new System.Data.SqlClient.SqlParameter("@BeyondId",model.Id),
                           new System.Data.SqlClient.SqlParameter("@Name",model.Name),
                           new System.Data.SqlClient.SqlParameter("@Email",model.Email),
                           new System.Data.SqlClient.SqlParameter("@Phone",model.Phone),
                           new System.Data.SqlClient.SqlParameter("@country",model.Country),
                           new System.Data.SqlClient.SqlParameter("@MeetingLink",_model.MeetingLink),
                              new System.Data.SqlClient.SqlParameter("@MeetingId",_model.MeetingId),
                            new System.Data.SqlClient.SqlParameter("@type",2)

            };
                        BTBSessionStatusModel _model1 = Utility.clsExecuteReader<BTBSessionStatusModel>.ExecuteReader_new("InsertToBTB", param1);
                        if (_model1.Status == 3)
                        {
                            SendmailtoUser(model, _model1.MeetingLink, _model1.Pass);
                            SendmailtoTrainer(model, _model1.MeetingLink, _model1.TrainerName, _model1.TrainerEmal);
                        }
                        else
                        {
                            SendmailtoUser(model, "", _model1.Pass);
                        }
                    }
                    else if (_model.Status == 4)
                    {
                        SendmailtoUser(model, _model.MeetingLink, _model.Pass);

                    }
                    else if (_model.Status == 2)
                    {
                        isStatus = false;
                        Message = "You are allready register in selected session";
                    }
                    return Json(new { IsStatus = isStatus, Message = Message }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {

                    isStatus = false;
                    Message = ex.Message;
                }
            }
            else
            {
                //ViewBag.ErrMessage = "Error: captcha is not valid.";
                return Json(new { IsStatus = false, Message = "Error: captcha is not valid." }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { IsStatus = isStatus, Message });

        }
        public void SendmailtoUser(BTBSessionEnquireModel model, string MeetingLink,int Pass)
        {
            string body = "";
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B></B></font></td></tr><tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.Name + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.Email + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.Phone + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.CourseName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + textInfo1.ToTitleCase(model.Country) + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Date</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.Date + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Time</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.Time + "</div></font></td></tr>";
            //body = body + "<tr><td width='35%'><font class=td1>Meeting Link</font></td>";
            //body = body + "<td><font class=td2><div align=justify><a href='" + MeetingLink + "'>Meeting Link</a></div></font></td></tr>";
            body = body + "<tr><td colspan='2'><font class=td1>Kindly Log into LET (Learning Enhancement Tool) using the below details to access your course:</font></td></tr>";
            body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>UserName:-</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.Email + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Password:-</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            MailUtility.BTBSendEmail(model.Email, "Beyond the Book Session for " + model.CourseName, body);


        }
        public void SendmailtoTrainer(BTBSessionEnquireModel model, string MeetingLink, string tranerName,string TrainerEmal)
        {
            string Body = @"<html>
                                <body> <br/> <b>Dear " + tranerName + "</b> <br/> Beyond the Book Session has been created on below bentioned details:"
                                               + @"<br/><br/>Course Name:-" + model.CourseName
                                               + @"<br/>Date:-" + model.Date
                                              + @"<br/>Time:-" + model.Time
                                              + @"<br/><a href='" + MeetingLink + "'>Meeting Link</a>"
                                              + @"</body>
                                   </html>";


            MailUtility.BTBSendEmail(TrainerEmal, "Beyond the Book Session for " + model.CourseName, Body);


        }

        public CreateTeamMeetingResponse CreateMeetingLink(BTBSessionEnquireModel _model, BTBSessionStatusModel btb)
        {
            string ResponseString = "";
            CreateTeamMeetingResponse obj = new CreateTeamMeetingResponse();
            //  BTBRequestModel model = new BTBRequestModel();
            string StartDateTime = Convert.ToDateTime(_model.Date).ToString("dd-MMM-yyyy") + " " + Convert.ToDateTime(_model.Time.Replace(_model.TimeZoneName, "").Trim()).ToString("HH:mm:ss");
            string EndDateTime = Convert.ToDateTime(_model.Date).ToString("dd-MMM-yyyy") + " " + Convert.ToDateTime(_model.Time.Replace(_model.TimeZoneName, "").Trim()).AddHours(1).ToString("HH:mm:ss");
            //model.OrgniserEmailId = btb.TrainerEmal;
            //model.StartDateTime = StartDateTime;
            //model.EndDateTime = EndDateTime;
            //model.Duration = 60;
            //model.Subject = "Test Link";
            //model.Body = "<h1>Test Email</h1>";
            //model.ComplusaryAttendee.Add(new ComplusaryAttendee { useremail = btb.TrainerName, username = btb.TrainerEmal });
            //model.ComplusaryAttendee.Add(new ComplusaryAttendee { useremail = _model.Email, username = _model.Name });
            //model.OptionalAttendee.Add(new OptionalAttendee { useremail = btb.TrainerName, username = btb.TrainerEmal });
            //string json = JsonConvert.SerializeObject(model);
            //var stringContent = new StringContent(json.ToString(), UnicodeEncoding.UTF8, "application/json");
            //HttpClient client = new HttpClient();
            //string url = "http://api.koenig-solutions.com:8182/Nishant/GetMeetingLink";

            //string url = "http://koshish.koenig-solutions.com/api/Nishant/testTeamsAPI";
            //HttpResponseMessage responseMessage = client.PostAsync(url, stringContent).Result;
            //if (responseMessage.IsSuccessStatusCode)
            //{
            //    var responseData = responseMessage.Content.ReadAsStringAsync().Result;

            //}
            // SetOutlookAppointment();


            APIAttributes model = new APIAttributes();
            model.ComplusaryAttendee = string.Concat(btb.TrainerEmal, ";", _model.Email);// "mohammad.muqtada@koenig-solutions.com;nishant.sinha@koenig-solutions.com";
            model.OptionalAttendee = btb.TrainerEmal;
            model.Subject = "Beyond the Book Session";
            model.Body = "Beyond the Book";
            model.StartDateTime = StartDateTime;
            model.EndDateTime = EndDateTime;
            model.OrgniserEmailId = btb.TrainerEmal;
            model.OrgniserEmailPassowrd = "N/A";
            model.Duration = "1";

            //APIAttributes A = new APIAttributes();
            //A.ComplusaryAttendee = "mohammad.muqtada@koenig-solutions.com;nishant.sinha@koenig-solutions.com";
            //A.OptionalAttendee = "rajpal.yadav@koenig-solutions.com";
            //A.Subject = "Demo Link";
            //A.Body = "Demo";
            //A.StartDateTime = StartDateTime;
            //A.EndDateTime = EndDateTime;
            //A.OrgniserEmailId = "rajpal.yadav@koenig-solutions.com";
            //A.OrgniserEmailPassowrd = "raj@2149";
            //A.Duration = "1";

            try
            {
                using (var client = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(model);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                 //   var requestUri = "http://koshish.koenig-solutions.com/api/Nishant/testTeamsAPI";
                    //var requestUri = "http://api.koenig-solutions.com:8182/Nishant/GetMeetingLink";
                    var requestUri = "http://koshish.koenig-solutions.com/api/Nishant/CreateTeamMeeting";
                     
                    var result = client.PostAsync(requestUri, data).Result;
                    var responseData = result.Content.ReadAsStringAsync().Result;
                    obj = Newtonsoft.Json.JsonConvert.DeserializeObject<CreateTeamMeetingResponse>(responseData);
                   // ResponseString = result.Content.ReadAsStringAsync().Result;
                }
            }
            catch (Exception ex)
            {
                ResponseString = "";

            }
            return obj;// ResponseString;
        }

        //private string SetOutlookAppointment()
        //{
        //    try
        //    {
        //        StringBuilder strBuilder = new StringBuilder();
        //        APIAttributes A = new APIAttributes();
        //        A.ComplusaryAttendee = "mohammad.muqtada@koenig-solutions.com;nishant.sinha@koenig-solutions.com";
        //        A.OptionalAttendee = "rajpal.yadav@koenig-solutions.com";
        //        A.Subject = "Demo Link";
        //        A.Body = "Demo";
        //        A.StartDateTime = "15-Oct-2022 14:00:00";
        //        A.EndDateTime = "15-Oct-2022 15:00:00";
        //        A.OrgniserEmailId = "rajpal.yadav@koenig-solutions.com";
        //        A.OrgniserEmailPassowrd = "raj@2149";
        //        A.Duration = "1";
        //        string MeetingURL = GetMeetingLink(A);

        //        return MeetingURL;
        //    }

        //    catch (Exception ex)
        //    {

        //        return "";
        //    }
        //}

        //public string GetMeetingLink(APIAttributes A)
        //{
        //    string ResponseString = "";
        //    try
        //    {
        //        using (var client = new HttpClient())
        //        {
        //            var json = JsonConvert.SerializeObject(A);
        //            var data = new StringContent(json, Encoding.UTF8, "application/json");
        //            var requestUri = "http://koshish.koenig-solutions.com/api/Nishant/testTeamsAPI";
        //            var result = client.PostAsync(requestUri, data).Result;
        //            ResponseString = result.Content.ReadAsStringAsync().Result;
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return ResponseString;
        //}

    }
}
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mail;
using System.Web.Mvc;
using Twilio.AspNet.Common;
using Twilio.AspNet.Mvc;
using Twilio.TwiML;

namespace Koenig.Web.Controllers
{
    public class waresponseController : TwilioController
    {
        // GET: waresponse


        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public TwiMLResult waresp(SmsRequest request)
        {
            try
            {
                string From = request.From;
                string to = request.To;
                string sid = request.SmsSid;
                string msg = request.Body;
                string status = request.MessageStatus;
                string cname = SaveReceivedMessage(From, to, sid, msg, status);
                EmailToHR(From,msg, cname);
                var response = new MessagingResponse();
                response.Message("Thanks!\n");
                return TwiML(response);
            }
            catch (Exception ex)
            {
                MailMessage mail = new MailMessage();
                mail.To = "mohammad.muqtada@koenig-solutions.com";
                mail.From = "facts@koenig-solutions.com";
                mail.Subject = "Error while receiving Whatsapp messge";
                mail.Body = ex.ToString();
                mail.BodyFormat = MailFormat.Html;
                SmtpMail.Send(mail);
                var response = new MessagingResponse();
                return TwiML(response.Message());
            }
        }

        [HttpPost]
        public ActionResult DeliveryStatus()
        {
            var smsSid = Request.Form["SmsSid"];
            var messageStatus = Request.Form["MessageStatus"];
            var toNumber = Request.Form["To"];
            var fromNumber = Request.Form["From"];
            SendEmailForWhatsappMessageDelivery(smsSid, messageStatus);
            UpdateWhatsAppLog(fromNumber, toNumber, smsSid, messageStatus);
            return Content("Handled");
        }

        public void UpdateWhatsAppLog(string fromNumber, string toNumber, string sid, string status)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    //List<AdminDetail> usr = new List<AdminDetail>();
                    //usr = (List<AdminDetail>)HttpContext.Current.Session["EmpDetail"];

                    cmd.CommandText = "usp_WhasppLog";
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", 2);
                    cmd.Parameters.AddWithValue("@fromNumber", fromNumber);
                    cmd.Parameters.AddWithValue("@toNumber", toNumber);
                    cmd.Parameters.AddWithValue("@sid", sid);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                    cmd.Connection.Close();
                }
            }
        }

        public string SaveReceivedMessage(string fromNumber, string toNumber, string sid, string msg, string status)
        {
            string clientName;
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "usp_WhasppLog";
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", 4);
                    cmd.Parameters.AddWithValue("@fromNumber", fromNumber);
                    cmd.Parameters.AddWithValue("@toNumber", toNumber);
                    cmd.Parameters.AddWithValue("@sid", sid);
                    cmd.Parameters.AddWithValue("@msg", msg);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Connection.Open();
                    clientName = cmd.ExecuteScalar().ToString();
                    cmd.Connection.Close();
                }
            }
            return clientName;
        }

        protected void SendEmailForWhatsappMessageDelivery(string smsId,String messageStatus)
        {
            DataTable dt = new DataTable();
            dt = GetMessageDetails(smsId);
            string candidateMobile, message, recruiterEmail;
            if (dt.Rows.Count != 1)
            {
                MailMessage mail = new MailMessage();
                mail.To = "mohammad.muqtada@koenig-solutions.com";
                mail.From = "facts@koenig-solutions.com";
                mail.Subject = "Error in Whatsapp";
                mail.Body = "A Test" + smsId + messageStatus;
                mail.BodyFormat = MailFormat.Html;
                SmtpMail.Send(mail);
                return;
            }
            else
            {
                 candidateMobile = dt.Rows[0]["receiverMob"].ToString();
                 message = dt.Rows[0]["message"].ToString();
                //string status = dt.Rows[0]["deliveryStatus"].ToString();
                 recruiterEmail = dt.Rows[0]["author"].ToString();
            }
            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage mailTFE = new MailMessage();
                mailTFE.From = "rms@koenig-solutions.com";
                mailTFE.To = recruiterEmail;
                mailTFE.Cc = "teamrecruitment@koenig-solutions.com;hr@koenig-solutions.com";
                mailTFE.Bcc = "mohammad.muqtada@koenig-solutions.com";

                mailTFE.Subject = "Message Sent to candidate via whatsapp";

                string[] mailContent = new string[5];
                mailContent[0] = message;
                mailContent[1] = messageStatus;
                mailContent[2] = candidateMobile;
                string MailBody = String.Format(@"<html>
<head>
<meta http-equiv='Content-Type' content='text/html; charset=utf-8' />
<title>Training at Koenig</title>
</head>

<body>
<table width='100%' border='0' cellspacing='0' cellpadding='0' >

<tr><td>
<table width='100%' border='0' cellspacing='0' cellpadding='0' style=' border:1px solid #EBEBEB;' >
  <tr>
    <td></td>
  </tr>
<tr>
    <td style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; '>Dear Recruiter ,</br></br></td>
  </tr>
  <tr>
    <td style='font-family:Gisha, Arial; font-size:15px;  padding: 0 0 0 15px; '>Message {1} to :{2} as below:</br></br></td>
  </tr>
<tr>
    <td style='font-family:Gisha, Arial; font-size:15px;  padding: 0 0 0 15px; '>{0}</td>
  </tr>

<tr>
    <td style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 10px 0 0 15px; '></br>With regards.</br></td>
  </tr>
<tr>
    <td style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; font-weight:bold;color:#0089d0;'><b>HR Team</b></td>
  </tr>

<tr>
    <td style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; font-weight:bold;color:#0089d0;'>Koenig Solution Pvt. Ltd.</td>
  </tr>
<tr height='40'>
    <td style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; '><a href='http://www.koenig-solutions.com'>www.koenig-solutions.com</a></td>
  </tr>
</table>
</td></tr></table>
</body></html>", mailContent);
                mailTFE.Body = MailBody;
                mailTFE.BodyFormat = MailFormat.Html;
                SmtpMail.Send(mailTFE);
            }

            catch (Exception ex)
            {
                MailMessage mail = new MailMessage();
                mail.To = "mohammad.muqtada@koenig-solutions.com";
                mail.From = "facts@koenig-solutions.com";
                mail.Subject = "Error in Whatsapp";
                mail.Body = ex.ToString();
                mail.BodyFormat = MailFormat.Html;
                SmtpMail.Send(mail);
            }
        }

        private DataTable GetMessageDetails(string smsId)
        {
            DataTable table = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
                {
                    SqlCommand command = new SqlCommand();
                    command.CommandTimeout = 0;
                    command.CommandText = "[usp_WhasppLog]";
                    command.Parameters.AddWithValue("@Type", 3);
                    command.Parameters.AddWithValue("@sid", smsId);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Connection = con;
                    SqlDataAdapter dataAdapter = new SqlDataAdapter();
                    dataAdapter.SelectCommand = command;
                    dataAdapter.Fill(table);
                    return table;
                }
            }
            catch (Exception)
            {
                return table;
            }
        }

        private void EmailToHR(string from,string msg,string clientName)
        {
            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage mailTFE = new MailMessage();
                mailTFE.From = "rms@koenig-solutions.com";
                mailTFE.To = "teamrecruitment@koenig-solutions.com;hr@koenig-solutions.com";
                mailTFE.Bcc = "mohammad.muqtada@koenig-solutions.com";
                mailTFE.Subject = "Message received from : "+from+ " via whatsapp";

                string[] mailContent = new string[5];
                mailContent[0] = msg;
                mailContent[1] = "Received";
                mailContent[2] = from;
                mailContent[3] = clientName;
                string MailBody = String.Format(@"<html>
<head>
<meta http-equiv='Content-Type' content='text/html; charset=utf-8' />
<title>Training at Koenig</title>
</head>

<body>
<table width='100%' border='0' cellspacing='0' cellpadding='0' >

<tr><td>
<table width='100%' border='0' cellspacing='0' cellpadding='0' style=' border:1px solid #EBEBEB;' >
  <tr>
    <td></td>
  </tr>
<tr>
    <td style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; '>Dear Recruiter ,</br></br></td>
  </tr>
  <tr>
    <td style='font-family:Gisha, Arial; font-size:15px;  padding: 0 0 0 15px; '>Message {1} from {3}:{2} as below:</br></br></td>
  </tr>
<tr>
    <td style='font-family:Gisha, Arial; font-size:15px;  padding: 0 0 0 15px; '>{0}</td>
  </tr>

<tr>
    <td style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 10px 0 0 15px; '></br>With regards.</br></td>
  </tr>
<tr>
    <td style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; font-weight:bold;color:#0089d0;'><b>HR Team</b></td>
  </tr>

<tr>
    <td style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; font-weight:bold;color:#0089d0;'>Koenig Solution Pvt. Ltd.</td>
  </tr>
<tr height='40'>
    <td style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; '><a href='http://www.koenig-solutions.com'>www.koenig-solutions.com</a></td>
  </tr>
</table>
</td></tr></table>
</body></html>", mailContent);
                mailTFE.Body = MailBody;
                mailTFE.BodyFormat = MailFormat.Html;
                SmtpMail.Send(mailTFE);
            }

            catch (Exception ex)
            {
                MailMessage mail = new MailMessage();
                mail.To = "mohammad.muqtada@koenig-solutions.com";
                mail.From = "facts@koenig-solutions.com";
                mail.Subject = "Error in Whatsapp";
                mail.Body = ex.ToString();
                mail.BodyFormat = MailFormat.Html;
                SmtpMail.Send(mail);
            }
        }
    }
}
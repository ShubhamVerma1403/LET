//using Microsoft.AspNetCore.Mvc;
using Stripe;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Mail;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Koenig.Web.Models;
using Koenig.Web.Helpers;

namespace Koenig.Web.Controllers
{

    [RoutePrefix("api/Paymentstransaction")]
    public class PaymentTransactionController : ApiController
    {
        /// <summary>
        /// Stripe webhook handling
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Route("Transactions")]
        public IHttpActionResult StripeWebhook()
        {
            try
            {
                // var json = new StreamReader(HttpContext.Request.Body).ReadToEnd();
                var json = new StreamReader(HttpContext.Current.Request.InputStream).ReadToEnd();

                // validate webhook called by stripe only
                //var stripeEvent = EventUtility.ConstructEvent(json, HttpContext.Current.Request.Headers["Stripe-Signature"], "whsec_WB5SWASC7XfFgG46zLOzmsdBl4lhJ1K6");
                var stripeEvent = EventUtility.ConstructEvent(json, HttpContext.Current.Request.Headers["Stripe-Signature"], "whsec_tnQSjPP5JZQTZkbpXem4GqqhM2LRWyvT");

                switch (stripeEvent.Type)
                {
                    case "customer.created":
                        var customer = stripeEvent.Data.Object as Customer;
                        // do work

                        break;

                    case "customer.subscription.created":
                    case "customer.subscription.updated":
                    case "customer.subscription.deleted":
                    case "customer.subscription.trial_will_end":
                        var subscription = stripeEvent.Data.Object as Subscription;
                        // do work

                        break;

                    case "invoice.created":
                        var newinvoice = stripeEvent.Data.Object as Invoice;
                        // do work

                        break;

                    case "invoice.upcoming":
                    case "invoice.payment_succeeded":
                        var invoice_payment_succeeded = stripeEvent.Data.Object as Invoice;
                        StripeInDataBase(invoice_payment_succeeded, 58);
                        SendmailtoCCC(invoice_payment_succeeded, "<p style='color:Green;font-size:12px'>Payment received Stripe UK. Invoice must be from Koenig UK.</p>");


                        break;
                    case "invoice.payment_failed":
                        var invoice_payment_failed = stripeEvent.Data.Object as Invoice;
                        SendmailtoFaild(invoice_payment_failed);





                        break;

                    case "coupon.created":
                    case "coupon.updated":
                    case "coupon.deleted":
                        var coupon = stripeEvent.Data.Object as Coupon;
                        // do work

                        break;

                        // DO SAME FOR OTHER EVENTS
                }

                return Ok();
            }
            catch (StripeException ex)
            {
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    MailMessage mail = new MailMessage();
                    mail.To = "aditya.sharma@koenig-solutions.com";
                    mail.From = "sms@koenig-solutions.com";
                    mail.Subject = "Stripe Payment API Error";
                    mail.Body = "111-" + ex.ToString();
                    mail.BodyFormat = MailFormat.Html;
                    MailUtility.PaymentSendEmail(mail.To, mail.Subject, mail.Body);
                    SmtpMail.Send(mail);
                }
                catch
                {

                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");

                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    MailMessage mail = new MailMessage();
                    mail.To = "aditya.sharma@koenig-solutions.com";
                    mail.From = "sms@koenig-solutions.com";
                    mail.Subject = "Stripe Payment API Error";
                    mail.Body = "222-" + ex.ToString();
                    mail.BodyFormat = MailFormat.Html;
                    // SmtpMail.Send(mail);
                    MailUtility.PaymentSendEmail(mail.To, mail.Subject, mail.Body);
                }
                catch
                {

                }
                return BadRequest();
            }
        }

        [Route("CADTransactions")]
        public IHttpActionResult CADStripeWebhook()
        {
            try
            {
                // var json = new StreamReader(HttpContext.Request.Body).ReadToEnd();
                var json = new StreamReader(HttpContext.Current.Request.InputStream).ReadToEnd();

                // validate webhook called by stripe only
                var stripeEvent = EventUtility.ConstructEvent(json, HttpContext.Current.Request.Headers["Stripe-Signature"], "whsec_Xqxhcdke7uezJ3EaCxRQe9PXkjgBpdrd");

                switch (stripeEvent.Type)
                {
                    case "customer.created":
                        var customer = stripeEvent.Data.Object as Customer;
                        // do work

                        break;

                    case "customer.subscription.created":
                    case "customer.subscription.updated":
                    case "customer.subscription.deleted":
                    case "customer.subscription.trial_will_end":
                        var subscription = stripeEvent.Data.Object as Subscription;
                        // do work

                        break;

                    case "invoice.created":
                        var newinvoice = stripeEvent.Data.Object as Invoice;
                        // do work

                        break;

                    case "invoice.upcoming":
                    case "invoice.payment_succeeded":
                        var invoice_payment_succeeded = stripeEvent.Data.Object as Invoice;
                        StripeInDataBase(invoice_payment_succeeded, 61);
                        SendmailtoCCC(invoice_payment_succeeded, "<p style='color:Green;font-size:12px'>Payment received Stripe Canada. Invoice must be from Koenig Canada.</p>");


                        break;
                    case "invoice.payment_failed":
                        var invoice_payment_failed = stripeEvent.Data.Object as Invoice;
                        SendmailtoFaild(invoice_payment_failed);
                        break;

                    case "coupon.created":
                    case "coupon.updated":
                    case "coupon.deleted":
                        var coupon = stripeEvent.Data.Object as Coupon;
                        // do work

                        break;

                        // DO SAME FOR OTHER EVENTS
                }

                return Ok();
            }
            catch (StripeException ex)
            {
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");
                return BadRequest();
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");
                return BadRequest();
            }
        }

        [Route("SGDTransactions")]
        public IHttpActionResult SGDStripeWebhook()
        {
            try
            {
                // var json = new StreamReader(HttpContext.Request.Body).ReadToEnd();
                var json = new StreamReader(HttpContext.Current.Request.InputStream).ReadToEnd();

                // validate webhook called by stripe only
                var stripeEvent = EventUtility.ConstructEvent(json, HttpContext.Current.Request.Headers["Stripe-Signature"], "whsec_N7clLiJC47QlFenH6zpxo5bdzxIDQ2G9");

                switch (stripeEvent.Type)
                {
                    case "customer.created":
                        var customer = stripeEvent.Data.Object as Customer;
                        // do work

                        break;

                    case "customer.subscription.created":
                    case "customer.subscription.updated":
                    case "customer.subscription.deleted":
                    case "customer.subscription.trial_will_end":
                        var subscription = stripeEvent.Data.Object as Subscription;
                        // do work

                        break;

                    case "invoice.created":
                        var newinvoice = stripeEvent.Data.Object as Invoice;
                        // do work

                        break;

                    case "invoice.upcoming":
                    case "invoice.payment_succeeded":
                        var invoice_payment_succeeded = stripeEvent.Data.Object as Invoice;
                        StripeInDataBase(invoice_payment_succeeded, 60);
                        SendmailtoCCC(invoice_payment_succeeded, "<p style='color:Green;font-size:12px'>Payment received Stripe Singapore. Invoice must be from Koenig Singapore.</p>");


                        break;
                    case "invoice.payment_failed":
                        var invoice_payment_failed = stripeEvent.Data.Object as Invoice;
                        SendmailtoFaild(invoice_payment_failed);

                        break;

                    case "coupon.created":
                    case "coupon.updated":
                    case "coupon.deleted":
                        var coupon = stripeEvent.Data.Object as Coupon;
                        // do work

                        break;

                        // DO SAME FOR OTHER EVENTS
                }

                return Ok();
            }
            catch (StripeException ex)
            {
                string body = "";
                body = "HelpLink: " + ex.HelpLink + " HResult " + ex.HResult + " HttpStatusCode" + ex.HttpStatusCode + " InnerException: " + ex.InnerException + " Message :" + ex.Message;

                //MailUtility.ExceptionMail("aditya.sharma@koenig-solutions.com", "StripeException", body);
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");
                MailUtility.ExceptionMail(ex);
                return BadRequest();
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");

                //string _body = "";
                // _body = "HelpLink: " + ex.HelpLink + " HResult " + ex.HResult + " InnerException: " + ex.InnerException + " Message :" + ex.Message;
                MailUtility.ExceptionMail(ex);

                return BadRequest();
            }
        }


        [Route("AUDTransactions")]
        public IHttpActionResult AUDStripeWebhook()
        {
            try
            {
                // var json = new StreamReader(HttpContext.Request.Body).ReadToEnd();
                var json = new StreamReader(HttpContext.Current.Request.InputStream).ReadToEnd();

                // validate webhook called by stripe only
                var stripeEvent = EventUtility.ConstructEvent(json, HttpContext.Current.Request.Headers["Stripe-Signature"], "whsec_hUQj0nDd21ZL9zIsOAxy0Rz0iDQ6YGcM");

                switch (stripeEvent.Type)
                {
                    case "customer.created":
                        var customer = stripeEvent.Data.Object as Customer;
                        // do work

                        break;

                    case "customer.subscription.created":
                    case "customer.subscription.updated":
                    case "customer.subscription.deleted":
                    case "customer.subscription.trial_will_end":
                        var subscription = stripeEvent.Data.Object as Subscription;
                        // do work

                        break;

                    case "invoice.created":
                        var newinvoice = stripeEvent.Data.Object as Invoice;
                        // do work

                        break;

                    case "invoice.upcoming":
                    case "invoice.payment_succeeded":
                        var invoice_payment_succeeded = stripeEvent.Data.Object as Invoice;
                        StripeInDataBase(invoice_payment_succeeded, 62);
                        SendmailtoCCC(invoice_payment_succeeded, "<p style='color:Green;font-size:12px'>Payment received Stripe Australia. Invoice must be from Koenig Australia.</p> ");


                        break;
                    case "invoice.payment_failed":
                        var invoice_payment_failed = stripeEvent.Data.Object as Invoice;
                        SendmailtoFaild(invoice_payment_failed);





                        break;

                    case "coupon.created":
                    case "coupon.updated":
                    case "coupon.deleted":
                        var coupon = stripeEvent.Data.Object as Coupon;
                        // do work

                        break;

                        // DO SAME FOR OTHER EVENTS
                }

                return Ok();
            }
            catch (StripeException ex)
            {
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");
                return BadRequest();
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");
                return BadRequest();
            }
        }

        [Route("USDTransactions")]
        public IHttpActionResult USDStripeWebhook()
        {
            try
            {
                // var json = new StreamReader(HttpContext.Request.Body).ReadToEnd();
                var json = new StreamReader(HttpContext.Current.Request.InputStream).ReadToEnd();

                // validate webhook called by stripe only
                var stripeEvent = EventUtility.ConstructEvent(json, HttpContext.Current.Request.Headers["Stripe-Signature"], "whsec_i2iIZLPDV7oHHUznyuQqjWTTInxBL1b0");

                switch (stripeEvent.Type)
                {
                    case "customer.created":
                        var customer = stripeEvent.Data.Object as Customer;
                        // do work

                        break;

                    case "customer.subscription.created":
                    case "customer.subscription.updated":
                    case "customer.subscription.deleted":
                    case "customer.subscription.trial_will_end":
                        var subscription = stripeEvent.Data.Object as Subscription;
                        // do work

                        break;

                    case "invoice.created":
                        var newinvoice = stripeEvent.Data.Object as Invoice;
                        // do work

                        break;

                    case "invoice.upcoming":
                    case "invoice.payment_succeeded":
                        var invoice_payment_succeeded = stripeEvent.Data.Object as Invoice;
                        StripeInDataBase(invoice_payment_succeeded, 57);
                        SendmailtoCCC(invoice_payment_succeeded, "<p style='color:Green;font-size:12px'>Payment received Stripe USA. Invoice must be from Koenig USA.</p>");


                        break;
                    case "invoice.payment_failed":
                        var invoice_payment_failed = stripeEvent.Data.Object as Invoice;
                        SendmailtoFaild(invoice_payment_failed);





                        break;

                    case "coupon.created":
                    case "coupon.updated":
                    case "coupon.deleted":
                        var coupon = stripeEvent.Data.Object as Coupon;
                        // do work

                        break;

                        // DO SAME FOR OTHER EVENTS
                }

                return Ok();
            }
            catch (StripeException ex)
            {
                string body = "";
                body = "HelpLink: " + ex.HelpLink + " HResult " + ex.HResult + " HttpStatusCode" + ex.HttpStatusCode + " InnerException: " + ex.InnerException + " Message :" + ex.Message;

                //MailUtility.ExceptionMail("aditya.sharma@koenig-solutions.com", "StripeException", body);
                MailUtility.ExceptionMailStrip("aditya.sharma@koenig-solutions.com", "StripeException", body);
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");
                return BadRequest();
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");

                string _body = "";
                _body = "HelpLink: " + ex.HelpLink + " HResult " + ex.HResult + " InnerException: " + ex.InnerException + " Message :" + ex.Message;
                MailUtility.ExceptionMailStrip("aditya.sharma@koenig-solutions.com", "Exception", _body);

                return BadRequest();
            }
        }

        [Route("transactionaed")]
        public IHttpActionResult transactionaed()
        {
            try
            {
                // var json = new StreamReader(HttpContext.Request.Body).ReadToEnd();
                var json = new StreamReader(HttpContext.Current.Request.InputStream).ReadToEnd();

                // validate webhook called by stripe only
                var stripeEvent = EventUtility.ConstructEvent(json, HttpContext.Current.Request.Headers["Stripe-Signature"], "whsec_UqffEsrARHMaLBpWv74fDfm8MynPooek");

                switch (stripeEvent.Type)
                {
                    case "customer.created":
                        var customer = stripeEvent.Data.Object as Customer;
                        // do work

                        break;

                    case "customer.subscription.created":
                    case "customer.subscription.updated":
                    case "customer.subscription.deleted":
                    case "customer.subscription.trial_will_end":
                        var subscription = stripeEvent.Data.Object as Subscription;
                        // do work

                        break;

                    case "invoice.created":
                        var newinvoice = stripeEvent.Data.Object as Invoice;
                        // do work

                        break;

                    case "invoice.upcoming":
                    case "invoice.payment_succeeded":
                        var invoice_payment_succeeded = stripeEvent.Data.Object as Invoice;
                        StripeInDataBase(invoice_payment_succeeded, 67);
                        SendmailtoCCC(invoice_payment_succeeded, "<p style='color:Green;font-size:12px'>Payment received Stripe Dubai. Invoice must be from Koenig Dubai. </p>");


                        break;
                    case "invoice.payment_failed":
                        var invoice_payment_failed = stripeEvent.Data.Object as Invoice;
                        SendmailtoFaild(invoice_payment_failed);





                        break;

                    case "coupon.created":
                    case "coupon.updated":
                    case "coupon.deleted":
                        var coupon = stripeEvent.Data.Object as Coupon;
                        // do work

                        break;

                        // DO SAME FOR OTHER EVENTS
                }

                return Ok();
            }
            catch (StripeException ex)
            {
                string body = "";
                body = "HelpLink: " + ex.HelpLink + " HResult " + ex.HResult + " HttpStatusCode" + ex.HttpStatusCode + " InnerException: " + ex.InnerException + " Message :" + ex.Message;

                MailUtility.ExceptionMailStrip("aditya.sharma@koenig-solutions.com", "StripeException", body);
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");
                return BadRequest();
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, $"StripWebhook: {ex.Message}");

                string _body = "";
                _body = "HelpLink: " + ex.HelpLink + " HResult " + ex.HResult + " InnerException: " + ex.InnerException + " Message :" + ex.Message;
                MailUtility.ExceptionMailStrip("aditya.sharma@koenig-solutions.com", "Exception", _body);

                return BadRequest();
            }
        }


        [NonAction]
        private void SendmailtoCCC(Invoice obj, String Account = "")
        {
            try
            {
                //string mailBody = string.Empty, sBody = string.Empty;
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {

                    MailMessage mail = new MailMessage();


                    //mail.To = "aditya.sharma@koenig-solutions.com";


                    //mail.To = dt.Rows[i]["CCEmail"].ToString();
                    // mail.Cc = "vardaan.aggarwal@koenig-solutions.com";

                    DataTable dt = GetCCMAIL(obj.CustomerEmail);

                    try
                    {
                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Rows[0]["ccname"] != null)
                            {
                                if (dt.Rows[0]["ccname"].ToString().ToLower().Contains("@koenig-solutions.com"))
                                {
                                    mail.To = dt.Rows[0]["ccname"].ToString();
                                    mail.Cc = "vardaan.aggarwal@koenig-solutions.com;ar@koenig-solutions.com";
                                    mail.Bcc = "aditya.sharma@koenig-solutions.com";
                                }
                                else
                                {
                                    mail.To = "info@koenig-solutions.com;ar@koenig-solutions.com";
                                    mail.Bcc = "aditya.sharma@koenig-solutions.com;vardaan.aggarwal@koenig-solutions.com";
                                }
                            }
                            else
                            {

                                mail.To = "info@koenig-solutions.com;ar@koenig-solutions.com";
                                mail.Bcc = "aditya.sharma@koenig-solutions.com;vardaan.aggarwal@koenig-solutions.com";
                            }
                        }
                        else
                        {
                            mail.To = "info@koenig-solutions.com;ar@koenig-solutions.com";
                            mail.Bcc = "aditya.sharma@koenig-solutions.com;vardaan.aggarwal@koenig-solutions.com";
                        }
                    }
                    catch
                    {
                        mail.To = "info@koenig-solutions.com;ar@koenig-solutions.com";
                        mail.Bcc = "aditya.sharma@koenig-solutions.com;vardaan.aggarwal@koenig-solutions.com";
                    }

                    try
                    {
                        // obj.Currency = "";
                        //(obj.AmountPaid / 100)
                        //obj.CustomerEmail;

                        send_emailVoucher_toinfo(obj.CustomerEmail, (obj.AmountPaid / 100), obj.Currency);

                    }
                    catch (Exception)
                    {

                        // throw;
                    }


                    mail.From = "sms@koenig-solutions.com";


                    mail.Subject = "From Stripe Payment Received of Amount  " + obj.Currency.ToString() + " " + (obj.AmountPaid / 100).ToString();

                    mail.Body = @"<html>
                                <body>
                                <br/>
                                &nbsp;&nbsp;&nbsp;&nbsp; We received payment of Amount " + obj.Currency.ToString() + " " + (obj.AmountPaid / 100).ToString() + @" from " + obj.CustomerName.ToString() + @" (" + obj.CustomerEmail.ToString() + @").
                                <b>Other Transaction Info:-</b>
                                 Attempt Count:-" + obj.AttemptCount.ToString() + @" <br/><br/>

                                  "+Account+@" 

                                </body>
                                </html>";
                    mail.BodyFormat = MailFormat.Html;

                    if (obj.AmountPaid > 0)
                    {
                        MailUtility.PaymentSendEmail3(mail.To, mail.Subject, mail.Body, mail.Cc);
                    }
                    //SmtpMail.Send(mail);


                }
                catch
                {

                }
            }
            catch
            {

            }
        }


        public void send_emailVoucher_toinfo(string Email, decimal Price, string Currency)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {


                    System.Data.SqlClient.SqlParameter[] param1 = {
                        new System.Data.SqlClient.SqlParameter("@EmailId",Email),

            };
                    var Voucher = Utility.clsExecuteReader<GetVoucherAfterTransaction>.ExecuteReaderList("proc_GetVoucher", param1).FirstOrDefault();
                    if (Voucher != null && Voucher.Currency == Currency && Voucher.Price == Price)
                    {


                        MailMessage mail = new MailMessage();
                        // mail.To = "aditya.sharma@koenig-solutions.com";
                        //mail.To = "info@koenig-solutions.com";

                        mail.To = Email;
                        // mail.Cc="info@koenig-solutions.com";
                        mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com;deepak.goel@koenig-solutions.com";
                        mail.From = "sms@koenig-solutions.com";
                        //mail.Subject = Name + " wants to buy Exam " + model.ExamName;
                        mail.Subject = "Exam Paymentconfirmation!";
                        mail.Body = @"<html>
                                <body>
                                <br/>
                                We have recorded your online purchase as following:
                                <br/>
                                <br/>                               
                                  <br/>Email:-" + Email
                                    + @"<br/>Exam Name:-" + Voucher.Code;

                        if (!string.IsNullOrEmpty(Voucher.Voucher_No))
                        {
                            mail.Body = mail.Body + @"<br/>Display voucher (" + Voucher.Voucher_No + ") to the email address provided at time of making payment :";
                        }
                        mail.Body = mail.Body + @"<br/>
                                        <br/>You will shortly be contacted by a Customer Success Manager for the next step.</body>
                                   </html>";



                        mail.BodyFormat = MailFormat.Html;
                        MailUtility.PaymentSendEmail2(mail.To, mail.Subject, mail.Body);
                        // SmtpMail.Send(mail);

                    }
                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dtDateTime;
        }

        [NonAction]
        private void StripeInDataBase(Invoice obj, int BankId)
        {
            //try
            //{
            DateTime d = new DateTime();
            try
            {
                d = UnixTimeStampToDateTime(Convert.ToDouble(obj.Created));
            }
            catch
            {
                d = System.DateTime.Now;
            }

            SqlCommand cmd = GetCommand();
            cmd.CommandText = "[dbo].[Stripe_Capured]";
            cmd.Parameters.AddWithValue("@CustomerName", obj.CustomerName);
            cmd.Parameters.AddWithValue("@CustomerEmail", obj.CustomerEmail);
            cmd.Parameters.AddWithValue("@AmountPaid", obj.AmountPaid);
            cmd.Parameters.AddWithValue("@Currency", obj.Currency);
            cmd.Parameters.AddWithValue("@Narration", obj.Id.ToString());
            cmd.Parameters.AddWithValue("@TransDate", d);
            cmd.Parameters.AddWithValue("@BankId", BankId);
            int x = 0;
            x = Convert.ToInt32(ExecuteNonQuery(cmd));

            //    int x = 0;
            //    try
            //    {
            //        x = Convert.ToInt32(ExecuteNonQuery(cmd));
            //    }
            //    catch (Exception ex)
            //    {

            //    }
            //}
            //catch
            //{

            //}
        }

        public class UserColumnData
        {
            public string column_name { get; set; }
            public string string_value { get; set; }
        }

        public class gleadmain
        {
            public string lead_id { get; set; }
            public string form_id { get; set; }
            public IList<UserColumnData> user_column_data { get; set; }
            public string api_version { get; set; }
            public string google_key { get; set; }
        }

        [Route("gleadform")]
        public String gleadform(gleadmain obj)
        {
            String FullName = "", Email = "", Phone = "";

            for (int i = 0; i < obj.user_column_data.Count; i++)
            {
                if (obj.user_column_data[i].column_name == "Full Name")
                {
                    FullName = obj.user_column_data[i].string_value;
                }
                else if (obj.user_column_data[i].column_name == "User Email")
                {
                    Email = obj.user_column_data[i].string_value;
                }
                else if (obj.user_column_data[i].column_name == "User Phone")
                {
                    Phone = obj.user_column_data[i].string_value;
                }
            }

            //var abcd = UnitOfWork.KoenigDB.SaveINGoolge(obj.lead_id, obj.form_id, FullName, Email, Phone, "", "").FirstOrDefault();
            string CS = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;

            using (SqlConnection con = new SqlConnection(CS))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "SaveINGoolge";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@lead_id", obj.lead_id);
                    cmd.Parameters.AddWithValue("@form_id", obj.form_id);
                    cmd.Parameters.AddWithValue("@FullName", FullName);
                    cmd.Parameters.AddWithValue("@Email", Email);
                    cmd.Parameters.AddWithValue("@Phone", Phone);

                    con.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {

                        DataTable UpData = new DataTable();
                        sda.Fill(UpData);
                        con.Close();
                    }
                }
            }

            try
            {
                SendEnqurymail(FullName, Email, Phone);
            }
            catch
            {

            }

            return "200";
        }


        public void SendEnqurymail(String ClientName, String Email, String Phone)
        {
            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Google Lead Form Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";

            try
            {

                body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + GETCountyName(Phone) + "</div></font></td></tr>";

            }
            catch
            {

            }


            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            String xyz = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {


                MailMessage mail = new MailMessage();
                mail.To = "info@koenig-solutions.com";
                mail.Bcc = "aditya.sharma@koenig-solutions.com";
                mail.From = "enquiry@koenig-solutions.com";
                mail.Subject = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                mail.Body = body;
                mail.BodyFormat = MailFormat.Html;
                SmtpMail.Send(mail);


                MailMessage m = new MailMessage();
                m.To = Email;
                m.Bcc = "aditya.sharma@koenig-solutions.com";
                m.From = "info@koenig-solutions.com";
                //m.Bcc = "hemlata.gangwar@koenig-solutions.com";
                m.Subject = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                m.Body = returnClientMail();
                m.BodyFormat = MailFormat.Html;
                SmtpMail.Send(m);

            }
            catch { }


        }

        public string returnClientMail()
        {
            return @"
		   <html>
       <head></head>
     <body>
<table width='600' border='0' cellspacing='0' cellpadding='0' style='background:#f3f3f3; border:1px solid #e2e2e2;'>
  <tr>
    <td style='padding:0 20px;'>
       <table width='560' border='0' cellspacing='0' cellpadding='0' style='font-family:Arial, Helvetica, sans-serif;'>
          <tr>
            <td colspan='2' align='center' style='color:#196ece; padding:12px 0; font-size:15px; font-weight:bold; text-transform:uppercase; border-bottom:1px solid #e2e2e2'>Thank you for your enquiry</td>
          </tr>
              <tr><td>&nbsp;</td></tr>
          <tr>
            <td colspan='2' style='color:#414141; font-size:14px;'><p> You will receive a reply within 2 hours, barring exceptional communication. 
<br/><br/>Live chat with Koenig agent<a href= 'https://www.koenig-solutions.com'>click now</a><br/></p>
              </td>
          </tr>
          <tr>
            <td colspan='2' bgcolor='#ffffff' style='color:#414141; font-size:14px;'>&nbsp;</td>
          </tr>
                <tr><td>&nbsp;</td></tr>           
          <tr><td>&nbsp;</td></tr>
          <tr>
            <td>
<table width='500px'><tr>
<td width='100px'>Vancouver</td><td width='100px'>London</td><td width='100px'>Dubai</td><td  width='100px'>India</td><td width='100px'>Sydney</td>
</tr>
</table>
              </td>
          </tr>
         
          <tr><td>&nbsp;</td></tr>
          <tr>
                     <td colspan='2'>&nbsp;</td>
                  </tr>
          
          
          
                   <tr>
                     <td colspan='2'>&nbsp;</td>
                  </tr>
            </table>            </td>
          </tr>
           <tr>
                     <td colspan='2'>&nbsp;</td>
                  </tr>
            <tr>
            <td colspan='2' style='border-top:1px solid #e2e2e2;'>
              <table width='560' border='0' cellspacing='0' cellpadding='0'>
                  
                  <tr>
                    <td style='color:#414141; font-size:14px;' align='left'>
                    <strong style='text-transform:uppercase; font-size:12px; line-height:22px; font-family:Arial, Helvetica, sans-serif;'>Follow us at</strong><br />
                        <a href='http://www.facebook.com/KoenigSolutions' target='_blank'><img src='http://www.koenig-solutions.com/images/fb.gif' width='32' height='31' border='0' alt='Facebook' /></a>
                        <a href='http://twitter.com/Koenigsolutions' target='_blank'><img src='http://www.koenig-solutions.com/images/twitter.gif' width='32' height='31' border='0' alt='Twitter' /></a>
                        <a href='http://www.linkedin.com/company/419519?trk=pro_other_cmpy' target='_blank'><img src='http://www.koenig-solutions.com/images/linkedin.gif' width='32' height='31' border='0' alt='Linkedin' /></a>
                        <a href='http://www.youtube.com/KoenigSol' target='_blank'><img src='http://www.koenig-solutions.com/images/youtube.gif' width='32' height='31' border='0' alt='Youtube' /></a>
                        <!-- <a href='http://blog.koenig-solutions.com/' target='_blank'><img src='http://www.koenig-solutions.com/images/rss1.gif' width='32' height='31' border='0' alt='RSS' /></a>                    </td> -->
                    <td align='right'><a href='http://www.koenig-solutions.com/' target='_blank'><img src='http://www.koenig-solutions.com/images/koenig-solutions.gif'  border='0' alt='koenig-solutions.com' /></a></td>
                  </tr>
                  <tr>
                     <td colspan='2'>&nbsp;</td>
                  </tr>
  </table>            </td></tr></table></td></tr></table></body></html>
		  ";

        }

        public String GETCountyName(String Phone)
        {
            String CountryName = "";
            try
            {

                DataTable dt = new DataTable();
                string CS = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;

                using (SqlConnection con = new SqlConnection(CS))
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = "Get_CountryName_By_Contact_number";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Phone", Phone);


                        con.Open();
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {


                            sda.Fill(dt);
                            con.Close();

                        }
                    }
                }
                CountryName = dt.Rows[0]["CountryName"].ToString();
            }
            catch
            {

            }
            return CountryName;
        }
        public static SqlCommand GetCommand()
        {
            string CS = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
            SqlConnection con = new SqlConnection(CS);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = con;
            return cmd;
        }

        public static string ExecuteNonQuery(SqlCommand cmd)
        {
            string str = null;
            try
            {
                cmd.Connection.Open();
                str = cmd.ExecuteNonQuery().ToString();
            }

            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Connection.Dispose();
            }
            return str;
        }
        [NonAction]
        private void SendmailtoFaild(Invoice obj)
        {
            try
            {
                //string mailBody = string.Empty, sBody = string.Empty;
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {

                    MailMessage mail = new MailMessage();


                    //  mail.To = "aditya.sharma@koenig-solutions.com";

                    DataTable dt = GetCCMAIL(obj.CustomerEmail);

                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["ccname"] != null)
                        {
                            if (dt.Rows[0]["ccname"].ToString().ToLower().Contains("@koenig-solutions.com"))
                            {
                                mail.To = dt.Rows[0]["ccname"].ToString();
                                mail.Cc = "vardaan.aggarwal@koenig-solutions.com";
                                mail.Bcc = "aditya.sharma@koenig-solutions.com";
                            }
                            else
                            {
                                mail.To = "info@koenig-solutions.com";
                                mail.Bcc = "aditya.sharma@koenig-solutions.com;vardaan.aggarwal@koenig-solutions.com";
                            }
                        }
                        else
                        {
                            mail.To = "info@koenig-solutions.com";
                            mail.Bcc = "aditya.sharma@koenig-solutions.com;vardaan.aggarwal@koenig-solutions.com";
                        }
                    }
                    else
                    {
                        mail.To = "info@koenig-solutions.com";
                        mail.Bcc = "aditya.sharma@koenig-solutions.com;vardaan.aggarwal@koenig-solutions.com";
                    }



                    mail.From = "sms@koenig-solutions.com";


                    mail.Subject = "Stripe Payment Failed of Amount " + obj.Currency.ToString() + " " + (obj.AmountDue / 100).ToString();

                    mail.Body = @"<html>
                                <body>
                                <br/>
                                &nbsp;&nbsp;&nbsp;&nbsp; Payment Failed of Amount " + (obj.AmountDue / 100).ToString() + @" Client " + obj.CustomerName + @" (" + obj.CustomerEmail + @").
                                <br/><b>Other Transaction Info:-</b>
                                Attempt Count:-" + obj.AttemptCount.ToString() + @"

                                </body>
                                </html>";
                    mail.BodyFormat = MailFormat.Html;
                    SmtpMail.Send(mail);




                }
                catch
                {

                }
            }
            catch
            {

            }
        }

        public static DataTable GetCCMAIL(string EmpID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = GetAdminConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = "getccname";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection.Open();
                        cmd.Parameters.AddWithValue("@EMail", EmpID);
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {

                            sda.Fill(dt);
                            cmd.Connection.Close();
                            return dt;

                        }
                    }
                }
            }
            catch
            {
                return dt;
            }
        }

        public static SqlConnection GetAdminConnection()
        {
            //  string constring = "Server=172.22.50.1;Database=SMSKOENIGDBV2;uid=sa;pwd=K0enig@$Pa$$w.rd@#$;";
            string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
            SqlConnection con = new SqlConnection(constring);
            return con;
        }
    }


}

using Koenig.Data;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Koenig.Web.Utility;
using Newtonsoft.Json;
using Stripe;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mail;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class PaymentController : BaseController
    {
        [HttpPost]
        [Obsolete]
        public ActionResult Charge(string stripeToken, string stripeEmail)
        {


            //Stripe.StripeConfiguration.SetApiKey("your Publishable key");
            //Stripe.StripeConfiguration.ApiKey = "your Secret key";
           // Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_TEST_PLACEHOLDER");
           // Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_TEST_PLACEHOLDER";

            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            var data = Request.Form["IsFromLET"];

            try
            {

                if (Session["StripPyment"] != null)
                {
                    _razorpayOrder = (RazorpayOrder)Session["StripPyment"];
                }

                string country = SelectHelper.GetCountryName();
                //var BankId = Koenig.Web.Helpers.clsCourseHelper.GetBankId(country);
                var BankId = Koenig.Web.Helpers.clsCourseHelper.GetBankId(_razorpayOrder.currency);
                int NewBankId = 57;
                if (BankId != null && !string.IsNullOrEmpty(BankId.BankName))
                {
                    NewBankId = BankId.BankId;
                    if (BankId.BankId == 67)
                    {

                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_DUBAI_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_DUBAI_PLACEHOLDER";//Stripe Dubai
                    }
                    else if (BankId.BankId == 60)
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_SINGAPORE_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_SINGAPORE_PLACEHOLDER"; //Stripe Singapore
                    }
                    else if (BankId.BankId == 57)
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_USA_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_USA_PLACEHOLDER";//Stripe USA Account
                    }
                    else if (BankId.BankId == 58)
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_UK_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_UK_PLACEHOLDER";//Stripe USA Account
                    }
                    else if (BankId.BankId == 62)
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_AUSTRALIA_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_AUSTRALIA_PLACEHOLDER";//Stripe USA Account

                    }
                    else
                    {
                        //Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_DUBAI_PLACEHOLDER");
                        //Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_DUBAI_PLACEHOLDER";//Stripe Dubai

                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_USA_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_USA_PLACEHOLDER";//Stripe USA Account
                    }
                }
                else
                {

                    if (_razorpayOrder.currency.ToLower() == "eur" || _razorpayOrder.currency.ToLower() == "gbp" || _razorpayOrder.currency.ToLower() == "aud" || _razorpayOrder.currency.ToLower() == "sgd" || _razorpayOrder.currency.ToLower() == "cad")
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_DUBAI_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_DUBAI_PLACEHOLDER";//Stripe Dubai

                    }
                    else if (_razorpayOrder.currency.ToLower() == "aed")
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_SINGAPORE_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_SINGAPORE_PLACEHOLDER"; //Stripe Singapore

                    }
                    else
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_USA_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_USA_PLACEHOLDER";//Stripe USA Account
                                                                                                                                                                          //Usa
                    }
                }


                var myCharge = new Stripe.ChargeCreateOptions();
                myCharge.Amount = _razorpayOrder.amount;
                myCharge.Currency = _razorpayOrder.currency;
                myCharge.ReceiptEmail = stripeEmail;
                myCharge.Description = "Koenig Solutions Pvt. Ltd.";
                myCharge.Source = stripeToken;
                myCharge.Capture = true;
                var chargeService = new Stripe.ChargeService();
                Charge stripeCharge = chargeService.Create(myCharge);


                if (stripeCharge.Status == "succeeded")
                {
                    TempData["BalanceTransactionId"] = stripeCharge.BalanceTransactionId;
                    TempData["TransactionId"] = stripeCharge.BalanceTransactionId;
                    TempData["OrderValue"] = Convert.ToString(stripeCharge.Amount);
                    if (Session["PaymentTransactionId"] != null)
                    {
                        var id = (int)Session["PaymentTransactionId"];
                        var PaymentTransaction = UnitOfWork.KoenigDB.tblPaymentTransactions.Where(x => x.Id == id).FirstOrDefault();

                        PaymentTransaction.RazorOrStripOrderId = "BalanceTransactionId=" + stripeCharge.BalanceTransactionId + ", Id" + stripeCharge.Id;


                        using (var context = new KoeingEntities())
                        {
                            clsEnquiry.UpdateFormType(PaymentTransaction.EnqueryId ?? 0);
                            var clientIdParameter = new SqlParameter("@Id", PaymentTransaction.EnqueryId);
                            var clientIdParameter1 = new SqlParameter("@RazorOrStripOrderId", PaymentTransaction.EnqueryId);
                            context.Database.ExecuteSqlCommand("exec UpdatePaymentTransaction @Id, @RazorOrStripOrderId", clientIdParameter, clientIdParameter1);

                        }

                    }

                    if (BankId != null && BankId.BankId > 0)
                    {

                        Stripe.Invoice invoice = new Invoice();
                        invoice.CustomerEmail = stripeEmail;
                        invoice.CustomerName = stripeEmail;
                        invoice.AmountPaid = stripeCharge.Amount;
                        invoice.Id = stripeCharge.Id;
                        invoice.Currency = stripeCharge.Currency;
                        StripeInDataBase(invoice, BankId.BankId);
                        SendmailtoCCC(invoice);
                    }
                    else
                    {
                        if (_razorpayOrder.currency.ToLower() == "eur" || _razorpayOrder.currency.ToLower() == "gbp" || _razorpayOrder.currency.ToLower() == "aud" || _razorpayOrder.currency.ToLower() == "sgd" || _razorpayOrder.currency.ToLower() == "cad")

                        {
                            Stripe.Invoice invoice = new Invoice();
                            invoice.CustomerEmail = stripeEmail;
                            invoice.CustomerName = stripeEmail;
                            invoice.AmountPaid = stripeCharge.Amount;
                            invoice.Id = stripeCharge.Id;
                            invoice.Currency = stripeCharge.Currency;
                            StripeInDataBase(invoice, 67);
                            SendmailtoCCC(invoice);
                        }
                        else if (_razorpayOrder.currency.ToLower() == "aed")
                        {
                            //singapore Key
                            Stripe.Invoice invoice = new Invoice();
                            invoice.CustomerEmail = stripeEmail;
                            invoice.CustomerName = stripeEmail;
                            invoice.AmountPaid = stripeCharge.Amount;
                            invoice.Id = stripeCharge.Id;
                            invoice.Currency = stripeCharge.Currency;
                            StripeInDataBase(invoice, 60);
                            SendmailtoCCC(invoice);
                        }
                        else
                        {
                            Stripe.Invoice invoice = new Invoice();
                            invoice.CustomerEmail = stripeEmail;
                            invoice.CustomerName = stripeEmail;
                            invoice.AmountPaid = stripeCharge.Amount;
                            invoice.Id = stripeCharge.Id;
                            invoice.Currency = stripeCharge.Currency;
                            StripeInDataBase(invoice, 57);
                            SendmailtoCCC(invoice);
                            //Usa
                        }
                    }


                    if (Session["BookNow"] != null)
                    {
                        try
                        {

                            object _model = (object)Session["BookNow"];
                            ThankYouModel model = PaymentModel.Format<ThankYouModel>(_model);
                            model.SId = _razorpayOrder.SId;
                            string City = Convert.ToString(Session["City"]);
                            string pageurl = Convert.ToString(Session["pageurl"]);
                            send_email_toinfo_forBuyNow(model, country, City, pageurl);
                            TempData["BookNow"] = model;
                            Session["BookNow"] = null;

                        }
                        catch (Exception)
                        {


                        }


                    }
                    if (Session["Schedule"] != null)
                    {
                        try
                        {
                            object _model = (object)Session["Schedule"];
                            ThankYouModel model = PaymentModel.Format<ThankYouModel>(_model);                       
                            string City = Convert.ToString(Session["City"]);
                            string pageurl = Convert.ToString(Session["pageurl"]);
                            //  send_email_toinfo(model, country, City, pageurl);
                            model.SId = _razorpayOrder.SId;
                            send_email_toinfo_forBuyNow(model, country, City, pageurl);
                            TempData["BookNow"] = model;
                            Session["Schedule"] = null;

                        }
                        catch (Exception ex)
                        {


                        }
                    }

                    send_email_PaymentConfirmation(stripeEmail, stripeCharge.ReceiptUrl);
                }
                else
                {
                    TempData["FailureMessage"] = stripeCharge.FailureMessage;
                    return RedirectToAction("Failure", "Payment");
                }
            }
            catch (Exception ex)
            {
                TempData["FailureCode"] = ex.Message;
                return RedirectToAction("Failure", "Payment");

            }
            TempData["Name"] = _razorpayOrder.name;
            TempData["PhonNo"] = _razorpayOrder.phone;
            if (data == "true")
            {
                return RedirectToAction("Index", "Student");
            }

            return RedirectToAction("Details", "Course", new { courseUrl = "thank-you-for-payment" });
        }
        public ActionResult Failure()
        {
            if (TempData["FailureCode"] != null)
            {
                ViewBag.FailureCode = Convert.ToString(TempData["FailureCode"]);
            }
            if (TempData["FailureMessage"] != null)
            {
                ViewBag.FailureMessage = Convert.ToString(TempData["FailureMessage"]);
            }
            return View();
        }
        public void send_email_PaymentConfirmation(string Email, string paymentreceipt)
        {
            try
            {
                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    MailMessage mail = new MailMessage();

                    mail.To = Email;
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Payment Confirmation!";
                    mail.Body = @"<html>
                                <body>
                                <br/>Your Transaction is successfull"
                              + @"<br/><br/>find your payment receipt:-" + paymentreceipt
                              + @"</body>
                                   </html>";
                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        [NonAction]
        private void StripeInDataBase(Invoice obj, int BankId)
        {
            try
            {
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
                try
                {
                    x = Convert.ToInt32(ExecuteNonQuery(cmd));
                }
                catch (Exception ex)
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
        public static SqlCommand GetCommand()
        {
            string CS = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
            SqlConnection con = new SqlConnection(CS);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = con;
            return cmd;
        }
        [NonAction]
        private void SendmailtoCCC(Invoice obj)
        {
            try
            {
               
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {

                    MailMessage mail = new MailMessage();
                     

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

                    try
                    {
                         

                        send_emailVoucher_toinfo(obj.CustomerEmail, (obj.AmountPaid / 100), obj.Currency);

                    }
                    catch (Exception)
                    {

                        // throw;
                    }


                    mail.From = "info@koenig-solutions.com";


                    mail.Subject = "From Stripe Payment Received of Amount  " + obj.Currency.ToString() + " " + (obj.AmountPaid / 100).ToString();

                    mail.Body = @"<html>
                                <body>
                                <br/>
                                &nbsp;&nbsp;&nbsp;&nbsp; We received payment of Amount " + obj.Currency.ToString() + " " + (obj.AmountPaid / 100).ToString() + @" from " + obj.CustomerName.ToString() + @" (" + obj.CustomerEmail.ToString() + @").
                                <b>Other Transaction Info:-</b>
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
                        mail.From = "info@koenig-solutions.com";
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
                        SmtpMail.Send(mail);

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
            //string constring = "Server=172.22.50.1;Database=SMSKOENIGDBV2;uid=sa;pwd=K0enig@$Pa$$w.rd@#$;";
            string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
            SqlConnection con = new SqlConnection(constring);
            return con;
        }

        [NonAction]
        //public void send_email_toinfo_forBuyNow(BuyNowModel model, String country, String City = null, string pageurl = null)
        public void send_email_toinfo_forBuyNow(ThankYouModel model, String country, String City = null, string pageurl = null)
        {
            try
            {
                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    MailMessage mail = new MailMessage();

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    //mail.To = "deepak.goel@koenig-solutions.com";
                    //mail.To = "rajpal.yadav@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //mail.Bcc = "rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name + " wants to buy course: " + model.CourseName;
                    mail.Subject = "Thanks for your booking!";

                    var TrainingMode = "";
                    var Duration = "";
                    var Payment = "";
                    string TrainingSchedule = "";
                    string TrainingHours = "";
                    string TrainingType = "";
                    string TimeZone = "";
                    string CourseName = "";
                    string lointo = "";
                    string PartiParticipantName = "";
                    string IsPaymentEmployer = "";
                    string participant = "";
                    string listOfPersons = "";
                    List<clsStudentDetails> st = new List<clsStudentDetails>();
                    if (!string.IsNullOrEmpty(model.StudentDetail))
                    {
                        st = string.IsNullOrEmpty(model.StudentDetail) ? new List<clsStudentDetails>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<clsStudentDetails>>(model.StudentDetail);
                    }
                    if (!string.IsNullOrEmpty(model.StudentDetail))
                    {
                        participant = @"<br/><br/><br/> Participant Detail";
                        foreach (var item in st)
                        {
                            string city = "";
                            if (!string.IsNullOrEmpty(item.StudentCity))
                            {
                                city = @"<br/>City:- " + item.StudentCity;
                            }
                            participant = participant + @"<br/><br/>Name:-" + item.StudentName
                                                     + @"<br/>Email:- " + item.StudentEmail
                                                       + @"<br/>City:- " + item.StudentPhone
                                                       + @"<br/>Country:- " + item.StudentCountry + city;                                                      
                        }
                        listOfPersons = string.Join(",", st.Select(p => p.StudentEmail));
                    }
                    if (model.SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:"
                                                + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                  + @"<br/>Login Id:- " + model.Email
                                                    + @"<br/>Password:- " + model.SId.ToString();
                    }
                    if (model.IsPaymentEmployer)
                    {
                        IsPaymentEmployer = @"<br/> I have to paid " + model.ChangeCurency + " " + model.PaymentEmployerAmount + " to block my seat. Remaining will be paid later.";
                    }
                    if (!string.IsNullOrEmpty(model.ParticipantName) && !string.IsNullOrEmpty(model.ParticipantEmail))
                    {
                        PartiParticipantName = @"<br/>Participant Name:- " + model.ParticipantName + "<br/>Participant Email:- " + model.ParticipantEmail;
                    }
                    if (!string.IsNullOrEmpty(model.PaymentType))
                    {
                        if (model.PaymentType1 == "SATV")
                        {
                            Payment = "Using SATV";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & SATV Details :- " + model.CLCDetail;
                            }
                        }
                        else if (model.PaymentType1 == "CLC")
                        {
                            Payment = "Using CLC";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & CLC Details :- " + model.CLCDetail;
                            }

                        }

                    }

                    if (model.Duration > 0)
                    {
                        if (model.DateType == "1")
                        {
                            Duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";
                        }
                        else
                        {
                            Duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";
                        }

                    }

                    if (!string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = @"<br/>Live Online:-" + model.TrainingType;
                        TrainingType = "Training Type: -" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End");
                    }                    
                    if (!string.IsNullOrEmpty(model.DateRange))
                    {
                        TrainingSchedule = "Training Schedule: -" + model.DateRange;
                    }
                    if (!string.IsNullOrEmpty(model.TrainingSheduleDate))
                    {
                        TrainingSchedule = "Training Schedule: -" + model.TrainingSheduleDate;
                    }

                    if (!string.IsNullOrEmpty(model.TimeZone))
                    {
                        TimeZone = "Time Zone:-" + model.TimeZone;
                    }
                    if (!string.IsNullOrEmpty(model.CourseName))
                    {
                        CourseName = "Course:-" + model.CourseName;
                    }

                    string remark = "";
                    if (!string.IsNullOrEmpty(model.ISPublicPrivate) && model.ISPublicPrivate == "IsPublic")
                    {
                        remark = remark + "<br/><b>User Selected 1-on-1 Public</b>";
                    }
                    else if (!string.IsNullOrEmpty(model.ISPublicPrivate) && model.ISPublicPrivate == "IsPrivate")
                    {
                        remark = remark + "<br/><b>User Selected 1-on-1 Private</b>";
                    }
                    if (country != null && country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>We have booked your course as follows:"
                                + @"<br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                 + @"<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>" + TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>" + CourseName
                                      + TrainingMode
                                      + @"<br/>" + TrainingType
                                      + Duration
                                      + @"<br/>" + TrainingHours
                                      + @"<br/><br/>" + TrainingSchedule + "<br/>" + Payment+ PartiParticipantName + IsPaymentEmployer+ remark+ participant + lointo
                                       + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries."

                                      + @"</body>
                                   </html>";
                    }
                    else
                    {
                         

                        mail.Body = @"<html>
                                <body>
                                <br/>We have booked your course as follows:"
                               + @"<br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                + @"<br/>Email:-" + model.Email
                                     + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                     + @"<br/>" + TimeZone
                                     + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>" + CourseName
                                     + TrainingMode
                                     + @"<br/>" + TrainingType
                                     + Duration
                                     + @"<br/>" + TrainingHours
                                     + @"<br/><br/>" + TrainingSchedule + "<br/>" + Payment+ PartiParticipantName+ IsPaymentEmployer+ remark + participant + lointo
                                      + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries."
                                     + @"</body>
                                   </html>";

                    }


                    MailUtility.Thanksbooking(mail.To, mail.Subject, mail.Body, listOfPersons);




                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        [NonAction]
        //public void send_email_toinfo(ReserveSetModel model, String country, String City = null, string pageurl = null)
        public void send_email_toinfo(ThankYouModel model, String country, String City = null, string pageurl = null)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    MailMessage mail = new MailMessage();
                    // mail.To = "aditya.sharma@koenig-solutions.com";
                    //mail.To = "info@koenig-solutions.com";

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = model.Name + " wants to book seat for course " + model.CourseName;


                    var TrainingMode = "";
                    var duration = "";
                    var DateRange = "";


                    if (!string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = @"<br/>Training Mode:-" + model.TrainingType;
                    }
                    if (!string.IsNullOrEmpty(model.DurationPerDay))
                    {
                        duration = @"<br/>Duration:-" + model.DurationPerDay;
                    }
                    if (!string.IsNullOrEmpty(model.ILTTVTFee) && !string.IsNullOrEmpty(model.ILTTVTFeeType) && !string.IsNullOrEmpty(model.ILTTVTFeeCountry))
                    {
                        if (model.ILTTVTFeeType == "1")
                        {
                            TrainingMode = @"<br/>Training Mode:-Physical Training";
                        }
                        else
                        {
                            TrainingMode = @"<br/>Training Mode:-Virtual Training";
                        }
                    }
                    else
                    {
                        DateRange = @"<br/>Date:-" + model.DateRange;
                    }

                    if (country != null && country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>
                                    <br/>We have Booked your course as follows:<br/>" +
                                    @"Name:-" + model.Name
                                  + "<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + country
                                      + @"<br/>City:-" + model.City
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      + DateRange + TrainingMode + duration
                                       + @"<br/>Page Name:-" + pageurl
                                      + @"</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                <br/>
                                <br/>We have Booked your course as follows:<br/>" +
                                    @"Name:-" + model.Name
                                  + "<br/> Email:-" + model.Email
                                      + @"<br/>Country:-" + country
                                      + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                     + DateRange + TrainingMode + duration
                                       + @"<br/>Page Name:-" + pageurl
                                      + @"</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        SmtpMail.Send(mail);
                    }

                    var _body = SelectHelper.returnnewClientMail();
                    MailMessage m = new MailMessage();
                    m.To = model.Email;
                    m.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    m.From = "info@koenig-solutions.com";
                    m.Subject = "Enquiry By : " + model.Name + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                    m.Body = _body;
                    m.BodyFormat = MailFormat.Html;
                    SmtpMail.Send(m);


                }
                catch
                {

                }

            }
            catch
            {

            }

        }



    }
}
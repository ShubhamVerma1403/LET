using Koenig.Data;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Koenig.Web.Utility;
using Stripe;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class QubitsTestController : BaseController
    {
        string MacIp = "";
        string IP = "";

        public QubitsTestController()
        {
            MacIp = SelectHelper.GetMacAddress();
            IP = SelectHelper.GetIP();
        }
        //[HttpGet, Route("qubits-test/{url}")]
        public async Task<ActionResult> IndexAsync(string url, string country)
        {

            string ContinentName = string.Empty;
            if (country == null)
            {
                country = await SelectHelper.GetCountryNameAsync();
                ContinentName = SelectHelper.GetContinentName(country);
            }
            if (country.ToLower() == "uk")
                country = "united kingdom";
            else if (country.ToLower() == "nz")
                country = "new zealand";
            else if (country.ToLower() == "us")
                country = "united states";
            else if (country.ToLower() == "usa")
                country = "united states";


            if (string.IsNullOrEmpty(ContinentName))
            {
                ContinentName = SelectHelper.GetContinentNamebyquery(country);
            }

            ViewBag.country = country;
            ViewBag.Continent = ContinentName;
            ViewBag.Url = url;

            QubitsTestViewModel model = new QubitsTestViewModel();
            SqlParameter[] param = {
                        new SqlParameter("@Country", country),
                             new SqlParameter("@url", url),

                    };
            model = Utility.clsExecuteReader<QubitsTestViewModel>.ExecuteReader("proc_GetQubitsTestDetail", param);
            if (model != null && !string.IsNullOrEmpty(model.CourseModule))
            {
                model.CourseModuleList = (from c in Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseModuleModel>>(model.CourseModule)
                                          group c by new
                                          {
                                              c.ChapteId,
                                              c.ChapterName,
                                              c.ChapterSequenceNumber
                                          } into gcs
                                          select new CourseModuleListModel()
                                          {
                                              ChapteId = gcs.Key.ChapteId,
                                              ChapterName = gcs.Key.ChapterName,
                                              ChapterSequenceNumber = gcs.Key.ChapterSequenceNumber,
                                              TopicList = gcs.Select(x => new CourseModuleModel
                                              {
                                                  TopicID = x.TopicID,
                                                  Topic = x.Topic,
                                                  TopicSequenceNumber = x.TopicSequenceNumber
                                              }).ToList()
                                          }).ToList();


            }

            return View("QubitsTestDetail", model);
        }

       // [OutputCache(Duration = 604800, VaryByParam = "Country")]
        public ActionResult GetIQubitsTestList(string Country)
        {
            List<QubitsTestViewModel> model = new List<QubitsTestViewModel>();
            try
            {
                SqlParameter[] param = {
                        new SqlParameter("@Country", Country),

                    };
                model = Utility.clsExecuteReader<QubitsTestViewModel>.ExecuteReaderList("proc_GetQubitsTestList", param);
            }
            catch (Exception ex)
            {


            }
            return PartialView(@"~\Views\QubitsTest\QubitsTestList.cshtml", model);

        }

        #region PaymentMethod     

        [HttpPost]
        public ActionResult EnqueryForm(string CName, int Cid, string Country, string Price, string Currency,int Mode)
        {
            var model = new QubitsTestRegisterModel();
            model.CourseName = CName;
            model.CourseId = Cid;
            model.Country = Country;
            model.Price = Price;
            model.Currency = Currency;
            model.NewCourseName = CName;
            model.Mode = Mode;
            //var result = Utility.clsExecuteReader<QubitsTestViewModel>.ExecuteReaderList("proc_GetQubitsTestList", null);
            //model.ddlCourse = new SelectList(result, "CName", "CName");
            return PartialView("pv_Registration", model);
        }
        [HttpPost]
       // [OutputCache(Duration = 604800)]       
        public ActionResult GetCourseList()
        {
            var result = Utility.clsExecuteReader<QubitsTestViewModel>.ExecuteReaderList("proc_GetQubitsTestCourseList", null);
            return Json(result, JsonRequestBehavior.AllowGet);
        }




        [HttpPost]
        public ActionResult getpaylink(int Price, string Currency)
        {
            var model = new StripPayModel();
            model.Amount = Price;
            model.Currency = Currency;
            return PartialView("pv_StripePay", model);
        }
        [HttpPost]
        public ActionResult IndiaEnqueryForm(string CName, int Cid, string Country, string Price, string Currency,int Mode)
        {
            var model = new QubitsTestRegisterModel();
            PaymentModel paymentModel = new PaymentModel();
            model.CourseName = CName;
            model.CourseId = Cid;
            model.Country = Country;
            model.Price = Price;
            model.Currency = Currency;
            model.Mode = Mode;
            string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
            int amount = (Convert.ToInt32(Price) * 100);
            model.OrderId = paymentModel.PassFelxiComplexData(Convert.ToDecimal(amount), Currency, odr).id;
            return PartialView("pv_IndiaRegistration", model);
        }
        [HttpPost]
        public ActionResult PostIndiaIloEnqueryForm(QubitsTestRegisterModel model)
        {


            string gclid = "";
            if (TempData["gclid"] != null)
            {
                gclid = "?" + Convert.ToString(TempData["gclid"]);
                TempData.Keep("gclid");
            }
            string gclid_Session = "";
            if (Session["gclid"] != null)
            {
                gclid_Session = " , " + Session["gclid"].ToString();
            }

            model.Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault().ToString();

            string pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
            //var Remark = model.Remark + " " + model.SelectedTextVal;
            var _result = clsEnquiry.InsertIntoEnquiry_Result2(model.Name, model.Email, model.Phone, model.Country, pageurl, "", "", 0, 0, model.CourseId, model.CountryId, 0, false, IP, "", model.FormId, "Qubits");

            if (model.Paymentstatus == "succeeded")
            {
                try
                {
                    TempData["TransactionId"] = model.Order_Id;

                    tblPaymentTransaction _tblPaymentTransaction = new tblPaymentTransaction();
                    _tblPaymentTransaction.EnqueryId = _result.Id;
                    _tblPaymentTransaction.KsOrderId = model.OrderId;
                    _tblPaymentTransaction.RazorOrStripOrderId = model.Order_Id;
                    _tblPaymentTransaction.PaymentSorce = "RazorePay";
                    _tblPaymentTransaction.PaymentStatus = "Completed";
                    _tblPaymentTransaction.EmailId = model.Email;
                    _tblPaymentTransaction.CreatedOn = DateTime.Now;
                    UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
                    UnitOfWork.KoenigDB.SaveChanges();
                    model.SId = _result.SId;
                    model.ClientType = "Domestic";
                    model.CurrecyId = UnitOfWork.KoenigDB.MST_CURRENCY.Where(x => x.csymbol == model.Currency).Select(x => x.CurrencyCode).FirstOrDefault();
                    clsEnquiry.UpdateFormType(_result.Id ?? 0, 35);
                    var result = clsEnquiry.QubitsCardEntry(model);
                    SelectHelper.QubitsSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.CourseName, (model.Currency + " " + model.Price), _result.SId, result.SCID, model.NewCourseName,model.Mode);
                }
                catch (Exception ex)
                {

                    MailUtility.ExceptionMail(ex);
                    TempData["FailureCode"] = ex.Message + " Please contact to account team for a refund if your amount deducted.";
                    return RedirectToAction("Failure", "Payment");
                }
            }
            else
            {
                TempData["FailureCode"] = " Please contact to account team for a refund if your amount deducted.";
                return RedirectToAction("Failure", "Payment");
            }
            TempData["PhonNo"] = model.Phone;
            TempData["Name"] = model.Name;

            return RedirectToAction("Details", "Course", new { courseUrl = "thank-you-for-payment" });
        }
        [HttpPost]
        [Obsolete]
        public ActionResult Payment(QubitsTestRegisterModel model, string stripeToken, string stripeEmail)
        {


            int amount = 0;
            string Currency = "";
            if (!string.IsNullOrEmpty(model.Price) && !string.IsNullOrWhiteSpace(model.Price))
            {
                int amt = 1000;
                int.TryParse(model.Price.Replace(",", ""), out amt);
                amount = amt;
                Currency = model.Currency;
            }

            string gclid = "";
            if (TempData["gclid"] != null)
            {
                gclid = "?" + Convert.ToString(TempData["gclid"]);
                TempData.Keep("gclid");
            }
            string gclid_Session = "";
            if (Session["gclid"] != null)
            {
                gclid_Session = " , " + Session["gclid"].ToString();
            }


            // Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_USA_PLACEHOLDER");
            // Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_USA_PLACEHOLDER";

            //Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_TEST_PLACEHOLDER");
            //Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_TEST_PLACEHOLDER";

            //string country = SelectHelper.GetCountryName();
            //var BankId = Koenig.Web.Helpers.clsCourseHelper.GetBankId(country);
            var BankId = Koenig.Web.Helpers.clsCourseHelper.GetBankId(model.Currency);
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
                else if (BankId.BankId == 62)
                {
                    Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_AUSTRALIA_PLACEHOLDER");
                    Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_AUSTRALIA_PLACEHOLDER";//Stripe USA Account

                }
                else if (BankId.BankId == 58)
                {
                    Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_UK_PLACEHOLDER");
                    Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_UK_PLACEHOLDER";//Stripe USA Account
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

                if (model.Currency.ToLower() == "eur" || model.Currency.ToLower() == "gbp" || model.Currency.ToLower() == "aud" || model.Currency.ToLower() == "sgd" || model.Currency.ToLower() == "cad")
                {
                    Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_DUBAI_PLACEHOLDER");
                    Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_DUBAI_PLACEHOLDER";//Stripe Dubai

                }
                else if (model.Currency.ToLower() == "aed")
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



            try
            {
                model.Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault().ToString();

                string pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                                                                                                     // var Remark = model.Remark + " " + model.SelectedTextVal;
                var _result = clsEnquiry.InsertIntoEnquiry_Result2(model.Name, model.Email, model.Phone, model.Country, pageurl, "", "", 0, 0, model.CourseId, model.CountryId, 0, false, IP, MacIp, model.FormId, "Qubits");
                if (_result.IsVerified)
                {
                    var myCharge = new Stripe.ChargeCreateOptions();
                    myCharge.Amount = (amount * 100);
                    myCharge.Currency = Currency;
                    myCharge.ReceiptEmail = stripeEmail;
                    myCharge.Description = "Koenig Solutions Pvt. Ltd.";
                    myCharge.Source = stripeToken;
                    myCharge.Capture = true;
                    var chargeService = new Stripe.ChargeService();
                    Charge stripeCharge = chargeService.Create(myCharge);
                    if (stripeCharge.Status == "succeeded")
                    {


                        try
                        {

                            Stripe.Invoice invoice = new Invoice();
                            invoice.CustomerEmail = stripeEmail;
                            invoice.CustomerName = model.Name;
                            invoice.AmountPaid = stripeCharge.Amount / 100;
                            invoice.Id = stripeCharge.Id;
                            invoice.Currency = stripeCharge.Currency;
                            invoice.CustomerPhone = model.Phone;
                            invoice.AccountCountry = model.Country;
                            invoice.AmountPaid = stripeCharge.Amount;

                            TempData["TransactionId"] = stripeCharge.BalanceTransactionId;

                            StripeInDataBase(invoice, NewBankId);

                            try
                            {
                                tblPaymentTransaction _tblPaymentTransaction = new tblPaymentTransaction();
                                _tblPaymentTransaction.EnqueryId = _result.Id;
                                _tblPaymentTransaction.KsOrderId = stripeCharge.TransferId;
                                _tblPaymentTransaction.RazorOrStripOrderId = stripeCharge.TransferId; ;
                                _tblPaymentTransaction.PaymentSorce = "Strip";
                                _tblPaymentTransaction.PaymentStatus = "Completed";
                                _tblPaymentTransaction.EmailId = model.Email;
                                UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
                                UnitOfWork.KoenigDB.SaveChanges();

                                using (var context = new KoeingEntities())
                                {
                                    clsEnquiry.UpdateFormType(_result.Id ?? 0, 35);
                                    var clientIdParameter = new SqlParameter("@Id", _result.Id);
                                    var clientIdParameter1 = new SqlParameter("@RazorOrStripOrderId", _result.Id);
                                    context.Database.ExecuteSqlCommand("exec UpdatePaymentTransaction @Id, @RazorOrStripOrderId", clientIdParameter, clientIdParameter1);
                                }

                            }
                            catch (Exception ex1)
                            {

                                MailUtility.ExceptionMail(ex1);
                            }


                            model.SId = _result.SId;
                            model.ClientType = "International";
                            model.CurrecyId = UnitOfWork.KoenigDB.MST_CURRENCY.Where(x => x.csymbol == model.Currency).Select(x => x.CurrencyCode).FirstOrDefault();
                            //var TotalNR = clsCourseHelper.GetFlexiConvertedPrice("USD", model.TotalNR.ToString(), "INR");
                            //if (!string.IsNullOrEmpty(TotalNR))
                            //{
                            //    model.TotalNR = Convert.ToDecimal(TotalNR.Replace(",", ""));
                            //}
                            model.TDays = 1;
                            model.TrainingDays = 1;
                            var result = clsEnquiry.QubitsCardEntry(model);
                            SelectHelper.QubitsSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.CourseName, (model.Currency + " " + model.Price), _result.SId, result.SCID, model.NewCourseName,model.Mode);
                            //SelectHelper.QubitsSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.CourseName, (model.Currency + " " + model.Price), _result.SId, 0);

                        }
                        catch (Exception ex)
                        {

                            MailUtility.ExceptionMail(ex);
                            TempData["FailureCode"] = ex.Message;
                            return RedirectToAction("Failure", "Payment");
                        }


                    }
                    TempData["PhonNo"] = model.Phone;
                    TempData["Name"] = model.Name;
                }
                else
                {

                    return RedirectToAction("Failure", "Payment");
                }
            }
            catch (Exception ex)
            {

                TempData["FailureCode"] = ex.Message;
                return RedirectToAction("Failure", "Payment");
            }

            return RedirectToAction("Details", "Course", new { courseUrl = "thank-you-for-payment" });
        }
        public ActionResult IndEnqueryForm(string CName, int Cid, string Country, string Price, string Currency,int type, int Mode)
        {
            var model = new QubitsTestRegisterModel();
            PaymentModel paymentModel = new PaymentModel();
            model.CourseName = CName;
            model.CourseId = Cid;
            model.Country = Country;
            model.Price = Price;
            model.Currency = Currency;
            model.NewCourseName = CName;
            model.Mode = Mode;
            string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
            int amount = (Convert.ToInt32(Price) * 100);
            model.OrderId = paymentModel.PassFelxiComplexData(Convert.ToDecimal(amount), Currency, odr).id;
            return PartialView("pv_IndRegistration", model);
        }

        [HttpPost]
        public ActionResult PostIndEnqueryForm(QubitsTestRegisterModel model)
        {


            string gclid = "";
            if (TempData["gclid"] != null)
            {
                gclid = "?" + Convert.ToString(TempData["gclid"]);
                TempData.Keep("gclid");
            }
            string gclid_Session = "";
            if (Session["gclid"] != null)
            {
                gclid_Session = " , " + Session["gclid"].ToString();
            }

            model.Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault().ToString();

            string pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
            //var Remark = model.Remark + " " + model.SelectedTextVal;
            var _result = clsEnquiry.InsertIntoEnquiry_Result2(model.Name, model.Email, model.Phone, model.Country, pageurl, "", "", 0, 0, model.CourseId, model.CountryId, 0, false, IP, "", model.FormId, "Qubits");

            if (model.Paymentstatus == "succeeded")
            {
                try
                {
                    TempData["TransactionId"] = model.Order_Id;

                    tblPaymentTransaction _tblPaymentTransaction = new tblPaymentTransaction();
                    _tblPaymentTransaction.EnqueryId = _result.Id;
                    _tblPaymentTransaction.KsOrderId = model.OrderId;
                    _tblPaymentTransaction.RazorOrStripOrderId = model.Order_Id;
                    _tblPaymentTransaction.PaymentSorce = "RazorePay";
                    _tblPaymentTransaction.PaymentStatus = "Completed";
                    _tblPaymentTransaction.EmailId = model.Email;
                    _tblPaymentTransaction.CreatedOn = DateTime.Now;
                    UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
                    UnitOfWork.KoenigDB.SaveChanges();
                    model.SId = _result.SId;
                    model.ClientType = "Domestic";
                    model.CurrecyId = UnitOfWork.KoenigDB.MST_CURRENCY.Where(x => x.csymbol == model.Currency).Select(x => x.CurrencyCode).FirstOrDefault();
                    clsEnquiry.UpdateFormType(_result.Id ?? 0, 35);
                    model.TDays = 1;
                    model.TrainingDays = 1;
                    var result = clsEnquiry.QubitsCardEntry(model);
                    SelectHelper.QubitsSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.CourseName, (model.Currency + " " + model.Price), _result.SId, result.SCID, model.NewCourseName,model.Mode);
                }
                catch (Exception ex)
                {

                    MailUtility.ExceptionMail(ex);
                    TempData["FailureCode"] = ex.Message + " Please contact to account team for a refund if your amount deducted.";
                    return RedirectToAction("Failure", "Payment");
                }
            }
            else
            {
                TempData["FailureCode"] = " Please contact to account team for a refund if your amount deducted.";
                return RedirectToAction("Failure", "Payment");
            }
            TempData["PhonNo"] = model.Phone;
            TempData["Name"] = model.Name;

            return RedirectToAction("Details", "Course", new { courseUrl = "thank-you-for-payment" });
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

        #endregion

    }
}
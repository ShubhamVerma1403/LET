using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.VariantTypes;
using Koenig.AppService;
using Koenig.Data;
using Koenig.Web.Filter;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Koenig.Web.Utility;
using Microsoft.Practices.Unity;
using Newtonsoft.Json;
using reCAPTCHA.MVC;
using Stripe;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mail;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{

    public class CommanController : BaseController
    {

        string MacIp = "";
        string IP = "";

        public CommanController()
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

        #region AllData


        public ActionResult GetILORecordingCourse(string Country)
        {
            List<ILORecordingCourseModel> model = new List<ILORecordingCourseModel>();
            try
            {
                model = GetCourseList(Country);
            }
            catch (Exception ex)
            {


            }
            return PartialView(@"~\Views\Comman\pv_ILORecordingCourseList.cshtml", model);

        }
        //[OutputCache(Duration = 604800,VaryByParam = "Country,url")]
        //public ActionResult GetILORecordingCourseNew(string Country, string url)
        [OutputCache(Duration = 86400, VaryByParam = "Country")]
        public ActionResult GetILORecordingCourseNew(string Country)
        {
            List<ILORecordingCourseModel> model = new List<ILORecordingCourseModel>();
            try
            {
                //ViewBag.PageUrl = url;
                //if (!string.IsNullOrEmpty(url))
                //{
                //    SqlParameter[] param = {
                //        new SqlParameter("@Country", Country),
                //            new SqlParameter("@Url", url)
                //    };
                //    model = Utility.clsExecuteReader<ILORecordingCourseModel>.ExecuteReaderList("proc_GetILORecordingCourseList_new", param);
                //}
                //else
                //{

                //    SqlParameter[] param = { new SqlParameter("@Country", Country) };
                //    model = Utility.clsExecuteReader<ILORecordingCourseModel>.ExecuteReaderList("proc_GetILORecordingCourseList_new", param);
                //}
                SqlParameter[] param = { new SqlParameter("@Country", Country) };
                model = Utility.clsExecuteReader<ILORecordingCourseModel>.ExecuteReaderList("proc_GetILORecordingCourseList_new", param);
            }
            catch (Exception ex)
            {


            }
            return PartialView(@"~\Views\Comman\pv_ILORecordingCourseList.cshtml", model);

        }
        public List<ILORecordingCourseModel> GetCourseList(string Country)
        {

            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Country",Country)
            };

            List<ILORecordingCourseModel> list = new List<ILORecordingCourseModel>();
            list = Utility.clsExecuteReader<ILORecordingCourseModel>.ExecuteReaderList("proc_GetILORecordingCourseList", param);
            return list;
        }
        public ActionResult GetILORecordingCourseResult(string Country, int PageIndex)
        {
            List<ILORecordingCourseModel> model = new List<ILORecordingCourseModel>();
            try
            {
                System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Country",Country),
                          new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex)
            };


                var _list = Utility.clsExecuteReader<ILORecordingCourseModel>.ExecuteReaderList("proc_GetILORecordingCourseList_new", param);
                if (_list != null && _list.Count > 0)
                {
                    model = _list;
                }
            }
            catch (Exception ex)
            {


            }

            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = model.Count() > 0 ? false : true;
            jsonmodel.HTMLString = renderPartialViewtostring("Flexi_Result_row", model);
            return Json(jsonmodel, JsonRequestBehavior.AllowGet);

        }
        public ActionResult GetILORecordingCourseList(string Country, int Type)
        {
            List<ILORecordingCourseModel> model = new List<ILORecordingCourseModel>();
            try
            {
                System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Country",Country),
                           new System.Data.SqlClient.SqlParameter("@Type",Type)
            };
                model = Utility.clsExecuteReader<ILORecordingCourseModel>.ExecuteReaderList("proc_GetILORecordingCourseList_Rare_Instant", param);

            }
            catch (Exception ex)
            {


            }
            return PartialView(@"~\Views\Comman\pv_ILORecordingCourseFilterList.cshtml", model);

        }
        public ActionResult GetILORecordingCourseListPage(string Country, int Type, int PageIndex)
        {
            List<ILORecordingCourseModel> model = new List<ILORecordingCourseModel>();
            try
            {
                System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Country",Country),
                           new System.Data.SqlClient.SqlParameter("@Type",Type),
                           new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex)
            };
                model = Utility.clsExecuteReader<ILORecordingCourseModel>.ExecuteReaderList("proc_GetILORecordingCourseList_Rare_Instant", param);

            }
            catch (Exception ex)
            {


            }
            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = model.Count() > 0 ? false : true;
            jsonmodel.HTMLString = renderPartialViewtostring("Flexi_Result_row", model);
            return Json(jsonmodel, JsonRequestBehavior.AllowGet);

        }

        #region AnualPlan
        [HttpPost]
        public ActionResult IndiaAnualPlanEnqueryForm(string CName, int Cid, string Country, string Price, string Currency, string VendorName, bool a, bool c, bool l)
        {
            var model = new Koenig.Web.Models.ILORecordingEnquireModel();
            PaymentModel paymentModel = new PaymentModel();
            model.CourseName = CName;
            model.CourseId = Cid;
            model.Country = Country;
            model.Price = "49999";
            model.Currency = "INR";
            model.VendorName = VendorName;
            model.isFlexi = a;
            model.IsLab = c;
            model.IsLab = l;
            string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
            int amount = (Convert.ToInt32(Price) * 100);
            model.OrderId = paymentModel.PassFelxiComplexData(Convert.ToDecimal(amount), Currency, odr).id;
            return PartialView(@"~\Views\Comman\pv_IndiaAnualPlan.cshtml", model);
        }

        [HttpPost]
        public ActionResult PostIndiaAnualPlanEnqueryForm(ILORecordingEnquireModel model)
        {
            try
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
                var Remark = model.Remark + " " + model.SelectedTextVal;
                proc_GetFlexiDetail_Result _model = new proc_GetFlexiDetail_Result();
                var _result = clsEnquiry.InsertIntoEnquiry_Result2(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, Remark, 0, 0, model.CourseId, model.CountryId, 0, false, IP, MacIp, model.FormId, "Flexi", model.AnualFlexi);
                if (model.Paymentstatus == "succeeded")
                {
                    try
                    {
                        TempData["TransactionId"] = model.Paymentid;
                        TempData["OrderValue"] = Convert.ToString(model.Price);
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

                        if (!model.CourseName.Contains(model.VendorName))
                        {
                            model.CourseName = model.VendorName + " " + model.CourseName;
                        }

                        var result = clsEnquiry.FlexiCardEntry(model);
                        string SCID = result.SCID.ToString();
                        SelectHelper.ILORecordingSendEnqurymailIndia(pageurl, model.Name, model.Email, model.Phone, model.Country, model.City, model.Remark, model.CourseName, (model.Currency + " " + model.Price), _result.SId, model.SelectedTextVal, model.AssignmentId, model.SelectedMailTextVal, 0, SCID, model.CourseId, "", "", model.AnualFlexi);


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
            }
            catch (Exception ex1)
            {
                MailUtility.ExceptionMail(ex1);
            }

            return RedirectToAction("Details", "Course", new { courseUrl = "thank-you-for-payment" });
        }

        [HttpPost]
        public ActionResult AnualPlanEnqueryForm(string CName, int Cid, string Country, string Price, string Currency, string VendorName)
        {
            var model = new Koenig.Web.Models.ILORecordingEnquireModel();
            model.CourseName = CName;
            model.CourseId = Cid;
            model.Country = Country;
            model.Price = Price;
            model.Currency = Currency;
            model.VendorName = VendorName;
            return PartialView(@"~\Views\Comman\pv_AnualPlanRecordingEnquery.cshtml", model);
        }

        [HttpPost]
        [Obsolete]
        public ActionResult AnualPlanPayment(ILORecordingEnquireModel model, string stripeToken, string stripeEmail)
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

            string country = SelectHelper.GetCountryName();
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
                var Remark = model.Remark + " " + model.SelectedTextVal;
                var _result = clsEnquiry.InsertIntoEnquiry_Result2(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, Remark, 0, 0, model.CourseId, model.CountryId, 0, false, IP, MacIp, model.FormId, "Flexi", model.AnualFlexi);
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
                            TempData["OrderValue"] = Convert.ToString(stripeCharge.Amount);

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
                                    clsEnquiry.UpdateFormType(_result.Id ?? 0);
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

                            var TotalNR = clsCourseHelper.GetFlexiConvertedPrice("USD", model.TotalNR.ToString(), "INR");
                            if (!string.IsNullOrEmpty(TotalNR))
                            {
                                model.TotalNR = Convert.ToDecimal(TotalNR.Replace(",", ""));
                            }

                            if (!model.CourseName.Contains(model.VendorName))
                            {
                                model.CourseName = model.VendorName + " " + model.CourseName;
                            }
                            string SCID = "";
                            var result = clsEnquiry.FlexiCardEntry(model);
                            SCID = result.SCID.ToString();
                            SelectHelper.ILORecordingSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.City, model.Remark, model.CourseName, (model.Currency + " " + model.Price), _result.SId, model.SelectedTextVal, model.AssignmentId, model.SelectedMailTextVal, result.SCID, SCID, model.CourseId, "", "", model.AnualFlexi);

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

        #endregion

        [HttpPost]
        public ActionResult IloEnqueryForm(string CName, int Cid, string Country, string Price, string Currency, string VendorName)
        {
            var model = new Koenig.Web.Models.ILORecordingEnquireModel();
            model.CourseName = CName;
            model.CourseId = Cid;
            model.Country = Country;
            model.Price = Price;
            model.Currency = Currency;
            model.VendorName = VendorName;
            return PartialView(@"~\Views\Comman\pv_ILORecordingEnquery.cshtml", model);
        }
        [HttpPost]
        public ActionResult IndiaIloEnqueryForm(string CName, int Cid, string Country, string Price, string Currency, string VendorName, bool a, bool c, bool l)
        {
            var model = new Koenig.Web.Models.ILORecordingEnquireModel();
            PaymentModel paymentModel = new PaymentModel();
            model.CourseName = CName;
            model.CourseId = Cid;
            model.Country = Country;
            model.Price = Price;
            model.Currency = Currency;
            model.VendorName = VendorName;
            model.isFlexi = a;
            model.IsLab = c;
            model.IsLab = l;
            string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
            int amount = (Convert.ToInt32(Price) * 100);
            model.OrderId = paymentModel.PassFelxiComplexData(Convert.ToDecimal(amount), Currency, odr).id;

            return PartialView(@"~\Views\Comman\pv_IndaiILORecordingEnquery.cshtml", model);
        }

        [HttpPost]
        public ActionResult GetOrderId(string Price, string Currency, bool a, bool c, bool l, int d)
        {
            proc_GetFlexiDetail_Result model = new proc_GetFlexiDetail_Result();
            int FlexiCost = 0;
            int Cost = 0;
            int RemotLabCost = 0;
            int _Price = 0;
            bool status = true;
            int TotalCost = 0;
            System.Data.SqlClient.SqlParameter[] param1 = {
                        new System.Data.SqlClient.SqlParameter("@CId",d),

                };
            model = Utility.clsExecuteReader<proc_GetFlexiDetail_Result>.ExecuteReader("proc_GetFlexiPrice", param1);
            string _FlexiCost = clsCourseHelper.GetFlexiConvertedPrice("USD", model.FlexiCost.ToString(), "INR");
            string _Cost = clsCourseHelper.GetFlexiConvertedPrice("USD", model.Cost.ToString(), "INR");
            string _RemotLabCost = clsCourseHelper.GetFlexiConvertedPrice("USD", model.RemotLabCost.ToString(), "INR");
            int.TryParse(_FlexiCost.Replace(",", ""), out FlexiCost);
            int.TryParse(_Cost.Replace(",", ""), out Cost);
            int.TryParse(_RemotLabCost.Replace(",", ""), out RemotLabCost);
            int.TryParse(_RemotLabCost.Replace(",", ""), out RemotLabCost);
            int.TryParse(Price.Replace(",", ""), out _Price);
            if (a)
            {
                TotalCost = FlexiCost;
            }
            if (c)
            {
                TotalCost = TotalCost + Cost;
            }
            if (l)
            {
                TotalCost = TotalCost + RemotLabCost;
            }
            //TotalCost = TotalCost + (TotalCost * 18 / 100);
            TotalCost = Convert.ToInt32(Math.Round(Convert.ToDecimal(TotalCost) + (Convert.ToDecimal(TotalCost) * 18 / 100)));

            PaymentModel paymentModel = new PaymentModel();
            string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
            int amount = (Convert.ToInt32(Price) * 100);
            var OrderId = paymentModel.PassFelxiComplexData(Convert.ToDecimal(amount), Currency, odr).id;
            if (_Price != TotalCost)
            {
                OrderId = "";
                status = false;
            }
            else
            {
                Session["_Price"] = _Price;

            }
            return Json(new { OrderId, status }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult PostIndiaIloEnqueryForm(ILORecordingEnquireModel model)
        {
            try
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
                var Remark = model.Remark + " " + model.SelectedTextVal;

                proc_GetFlexiDetail_Result _model = new proc_GetFlexiDetail_Result();
                //int FlexiCost = 0;
                //int Cost = 0;
                //int RemotLabCost = 0;
                //int _Price = 0;
                //int _Price2 = 0;

                //if (Session["_Price"] != null)
                //{
                //    string prce = Convert.ToString(Session["_Price"]);
                //    int.TryParse(prce, out _Price2);
                //}
                // int TotalCost = 0;
                //System.Data.SqlClient.SqlParameter[] param1 = {
                //        new System.Data.SqlClient.SqlParameter("@CId",model.CourseId),

                //};
                //_model = Utility.clsExecuteReader<proc_GetFlexiDetail_Result>.ExecuteReader("proc_GetFlexiPrice", param1);
                //string _FlexiCost = clsCourseHelper.GetFlexiConvertedPrice("USD", _model.FlexiCost.ToString(), "INR");
                //string _Cost = clsCourseHelper.GetFlexiConvertedPrice("USD", _model.Cost.ToString(), "INR");
                //string _RemotLabCost = clsCourseHelper.GetFlexiConvertedPrice("USD", _model.RemotLabCost.ToString(), "INR");
                //int.TryParse(_FlexiCost.Replace(",", ""), out FlexiCost);
                //int.TryParse(_Cost.Replace(",", ""), out Cost);
                //int.TryParse(_RemotLabCost.Replace(",", ""), out RemotLabCost);
                //int.TryParse(_RemotLabCost.Replace(",", ""), out RemotLabCost);
                //int.TryParse(model.Price.Replace(",", ""), out _Price);


                //if (model.isFlexi)
                //{
                //    TotalCost = FlexiCost;
                //}
                //if (model.IsCW)
                //{
                //    TotalCost = TotalCost + Cost;
                //}
                //if (model.IsLab)
                //{
                //    TotalCost = TotalCost + RemotLabCost;
                //}

                //TotalCost = Convert.ToInt32(Math.Round(Convert.ToDecimal(TotalCost) + (Convert.ToDecimal(TotalCost) * 18 / 100)));
                //if (_Price2 == _Price)
                //{
                var _result = clsEnquiry.InsertIntoEnquiry_Result2(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, Remark, 0, 0, model.CourseId, model.CountryId, 0, false, IP, MacIp, model.FormId, "Flexi", model.AnualFlexi);
                if (model.Paymentstatus == "succeeded")
                {
                    try
                    {
                        TempData["TransactionId"] = model.Paymentid;
                        TempData["OrderValue"] = Convert.ToString(model.Price);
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

                        if (!model.CourseName.Contains(model.VendorName))
                        {
                            model.CourseName = model.VendorName + " " + model.CourseName;
                        }

                        //if ((_Price2 - 10) < _Price && _Price < (_Price2 + 10))
                        //{
                        string SCID = "";
                        int _SCID = 0;
                        string CoursewareMsg = "";
                        string LabDetailsMsg = "";
                        if (model.Mode != 21)
                        {
                            var arr = model.ModeValue.Split(',');
                            var _resultLead = clsEnquiry.getLeadTimeToBook(model.CourseId);
                            foreach (var item in arr)
                            {
                                int _Mode = 0;
                                int.TryParse(item, out _Mode);
                                model.Mode = _Mode;
                                if (_Mode == 10)
                                {
                                    if (_resultLead.CWLeadTimeToBook > 0)
                                    {
                                        CoursewareMsg = "You will receive Courseware within " + (_resultLead.CWLeadTimeToBook * 24).ToString() + " hrs";
                                    }
                                    else
                                    {
                                        CoursewareMsg = "You will receive Courseware within 24hrs";
                                    }
                                }
                                if (_Mode == 18)
                                {
                                    if (_resultLead.DCLeadTimeToBook > 0)
                                    {
                                        LabDetailsMsg = "Lab details will be updated within " + (_resultLead.DCLeadTimeToBook * 24).ToString() + " hrs";
                                    }
                                    else
                                    {
                                        LabDetailsMsg = "Lab details will be updated within 24hrs ";
                                    }
                                }

                                var result = clsEnquiry.FlexiCardEntry(model);
                                _SCID = result.SCID;
                                if (!string.IsNullOrEmpty(SCID))
                                {
                                    SCID = SCID + "," + result.SCID.ToString();
                                }
                                else
                                {
                                    SCID = result.SCID.ToString();

                                }
                            }
                            SelectHelper.ILORecordingSendEnqurymailIndia(pageurl, model.Name, model.Email, model.Phone, model.Country, model.City, model.Remark, model.CourseName, (model.Currency + " " + model.Price), _result.SId, model.SelectedTextVal, model.AssignmentId, model.SelectedMailTextVal, _SCID, SCID, model.CourseId, CoursewareMsg, LabDetailsMsg, 0);

                        }
                        else
                        {
                            var result = clsEnquiry.FlexiCardEntry(model);
                            SCID = result.SCID.ToString();
                            SelectHelper.ILORecordingSendEnqurymailIndia(pageurl, model.Name, model.Email, model.Phone, model.Country, model.City, model.Remark, model.CourseName, (model.Currency + " " + model.Price), _result.SId, model.SelectedTextVal, model.AssignmentId, model.SelectedMailTextVal, result.SCID, SCID, model.CourseId, "", "", 0);
                        }
                        //}
                        //else
                        //{
                        //    string Message = " SC Not generated due to price mismatch, order price:" + _Price2.ToString() + " paid price:" + _Price.ToString();
                        //    MailUtility.SCNotgeneratedMail(Message);
                        //    TempData["FailureCode"] = Message + " Please contact to account team for a refund if your amount deducted.";
                        //    return RedirectToAction("Failure", "Payment");

                        //}
                        // var result = clsEnquiry.FlexiCardEntry(model);
                        // SelectHelper.ILORecordingSendEnqurymailIndia(pageurl, model.Name, model.Email, model.Phone, model.Country, model.City, model.Remark, model.CourseName, (model.Currency + " " + model.Price), _result.SId, model.SelectedTextVal, model.AssignmentId, model.SelectedMailTextVal, result.SCID);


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
                //}
                //else
                //{
                //    TempData["FailureCode"] = " Please contact to account team for a refund if your amount deducted.";
                //    return RedirectToAction("Failure", "Payment");
                //}
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
            }
            catch (Exception ex1)
            {
                MailUtility.ExceptionMail(ex1);
            }

            return RedirectToAction("Details", "Course", new { courseUrl = "thank-you-for-payment" });
        }


        [HttpPost]
        [Obsolete]
        public ActionResult Payment(ILORecordingEnquireModel model, string stripeToken, string stripeEmail)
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

            // Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_TEST_PLACEHOLDER");
            // Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_TEST_PLACEHOLDER";

            string country = SelectHelper.GetCountryName();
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
                var Remark = model.Remark + " " + model.SelectedTextVal;
                var _result = clsEnquiry.InsertIntoEnquiry_Result2(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, Remark, 0, 0, model.CourseId, model.CountryId, 0, false, IP, MacIp, model.FormId, "Flexi", model.AnualFlexi);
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
                            TempData["OrderValue"] = Convert.ToString(stripeCharge.Amount);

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
                                    clsEnquiry.UpdateFormType(_result.Id ?? 0);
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

                            var TotalNR = clsCourseHelper.GetFlexiConvertedPrice("USD", model.TotalNR.ToString(), "INR");
                            if (!string.IsNullOrEmpty(TotalNR))
                            {
                                model.TotalNR = Convert.ToDecimal(TotalNR.Replace(",", ""));
                            }

                            if (!model.CourseName.Contains(model.VendorName))
                            {
                                model.CourseName = model.VendorName + " " + model.CourseName;
                            }
                            string SCID = "";
                            int _SCID = 0;
                            string CoursewareMsg = "";
                            string LabDetailsMsg = "";
                            if (model.Mode != 21)
                            {
                                var arr = model.ModeValue.Split(',');
                                var _resultLead = clsEnquiry.getLeadTimeToBook(model.CourseId);
                                foreach (var item in arr)
                                {
                                    int _Mode = 0;
                                    int.TryParse(item, out _Mode);
                                    model.Mode = _Mode;
                                    var result = clsEnquiry.FlexiCardEntry(model);
                                    if (_resultLead != null)
                                    {
                                        if (_Mode == 10)
                                        {
                                            if (_resultLead.CWLeadTimeToBook > 0)
                                            {
                                                CoursewareMsg = "You will receive Courseware within " + (_resultLead.CWLeadTimeToBook * 24).ToString() + " hrs";
                                            }
                                            else
                                            {
                                                CoursewareMsg = "You will receive Courseware within 24hrs";
                                            }
                                        }
                                        if (_Mode == 18)
                                        {
                                            if (_resultLead.DCLeadTimeToBook > 0)
                                            {
                                                LabDetailsMsg = "Lab details will be updated within " + (_resultLead.DCLeadTimeToBook * 24).ToString() + " hrs";
                                            }
                                            else
                                            {
                                                LabDetailsMsg = "Lab details will be updated within 24hrs ";
                                            }
                                        }
                                    }
                                    _SCID = result.SCID;
                                    if (!string.IsNullOrEmpty(SCID))
                                    {
                                        SCID = SCID + "," + result.SCID.ToString();
                                    }
                                    else
                                    {
                                        SCID = result.SCID.ToString();

                                    }
                                }
                                SelectHelper.ILORecordingSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.City, model.Remark, model.CourseName, (model.Currency + " " + model.Price), _result.SId, model.SelectedTextVal, model.AssignmentId, model.SelectedMailTextVal, _SCID, SCID, model.CourseId, CoursewareMsg, LabDetailsMsg, 0);

                            }
                            else
                            {
                                var result = clsEnquiry.FlexiCardEntry(model);
                                SCID = result.SCID.ToString();
                                SelectHelper.ILORecordingSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.City, model.Remark, model.CourseName, (model.Currency + " " + model.Price), _result.SId, model.SelectedTextVal, model.AssignmentId, model.SelectedMailTextVal, result.SCID, SCID, model.CourseId, "", "", 0);
                            }

                            // var result = clsEnquiry.FlexiCardEntry(model);                           
                            //SelectHelper.ILORecordingSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.City, model.Remark, model.CourseName, (model.Currency + " " + model.Price), _result.SId, model.SelectedTextVal, model.AssignmentId, model.SelectedMailTextVal, result.SCID);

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
        #region enq

        [HttpPost]
        public ActionResult FlexiEnquery(string CName, int Cid, string Country, string Price, string Currency)
        {
            var model = new Koenig.Web.Models.ILORecordingEnquireModel();
            model.CourseName = CName;
            model.CourseId = Cid;
            model.Country = Country;
            model.Price = Price;
            model.Currency = Currency;
            return PartialView(@"~\Views\Comman\pv_FlexiEnquery.cshtml", model);
        }
        [HttpPost]
        public ActionResult IndiaFlexiEnquery(string CName, int Cid, string Country, string Price, string Currency)
        {
            var model = new Koenig.Web.Models.ILORecordingEnquireModel();
            model.CourseName = CName;
            model.CourseId = Cid;
            model.Country = Country;
            model.Price = Price;
            model.Currency = Currency;
            return PartialView(@"~\Views\Comman\pv_IndaiFlexiEnquery.cshtml", model);
        }
        [HttpPost]
        public ActionResult PostIndiaEnquery(ILORecordingEnquireModel model)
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
            var Remark = model.Remark + " " + model.SelectedTextVal + " Flexi Enquiry"; ;
            var _result = clsEnquiry.InsertIntoEnquiry_Result2(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, Remark, 0, 0, model.CourseId, model.CountryId, 0, false, IP, MacIp, model.FormId, "Flexi", model.AnualFlexi);

            if (_result.IsVerified)
            {
                try
                {
                    SelectHelper.FlexiRecordingSendEnqurymailIndia(pageurl, model.Name, model.Email, model.Phone, model.Country, model.City, model.Remark, model.CourseName, (model.Currency + " " + model.Price), _result.SId, model.SelectedTextVal);
                }
                catch (Exception ex)
                {
                    return RedirectToAction("Index", "Error");

                }
            }
            else
            {
                return RedirectToAction("Index", "Error");
            }

            TempData["PhonNo"] = model.Phone;
            TempData["Name"] = model.Name;
            return RedirectToAction("Details", "Course", new { courseUrl = "thank-you-for-payment" });
        }
        [HttpPost]
        public ActionResult PostFlexiEnquery(ILORecordingEnquireModel model)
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
            string country = SelectHelper.GetCountryName();
            try
            {
                model.Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault().ToString();

                string pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                var Remark = model.Remark + " " + model.SelectedTextVal + " Flexi Enquiry";
                var _result = clsEnquiry.InsertIntoEnquiry_Result2(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, Remark, 0, 0, model.CourseId, model.CountryId, 0, false, IP, MacIp, model.FormId, "Flexi", model.AnualFlexi);
                if (_result.IsVerified)
                {
                    SelectHelper.FlexiRecordingSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.City, model.Remark, model.CourseName, (model.Currency + " " + model.Price), _result.SId, model.SelectedTextVal);
                    TempData["PhonNo"] = model.Phone;
                    TempData["Name"] = model.Name;
                }
                else
                {

                    return RedirectToAction("Index", "Error");
                }
            }
            catch (Exception ex)
            {

                TempData["FailureCode"] = ex.Message;
                return RedirectToAction("Index", "Error");
            }
            TempData["PhonNo"] = model.Phone;
            TempData["Name"] = model.Name;
            return RedirectToAction("Thankyou", "Home");
        }
        #endregion

        protected string renderPartialViewtostring(string Viewname, object model)
        {
            if (string.IsNullOrEmpty(Viewname))

                Viewname = ControllerContext.RouteData.GetRequiredString("action");
            ViewData.Model = model;
            using (StringWriter sw = new StringWriter())
            {
                ViewEngineResult viewresult = ViewEngines.Engines.FindPartialView(ControllerContext, Viewname);
                ViewContext viewcontext = new ViewContext(ControllerContext, viewresult.View, ViewData, TempData, sw);
                viewresult.View.Render(viewcontext, sw);
                return sw.GetStringBuilder().ToString();
            }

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

        public ActionResult Getplustrainers(string country)
        {
            var result = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsDuplicate == false && x.IsDiscontinued == false && x.StDuration <= 5 && x.CourseURL != null && x.CourseURL != "" && x.CourseStatus == "standard").Select(x => new { x.CId, x.CName }).AsQueryable().ToList();
            PlusTrainersModel model = new PlusTrainersModel();
            model.Country = country;
            model.ddlCourse = new SelectList(result, "CId", "CName");
            return PartialView(@"~\Views\Comman\pvplustrainers.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        [reCAPTCHA.MVC.CaptchaValidator(
           ErrorMessage = "Invalid input captcha.",
           RequiredMessage = "The captcha field is required.")]
        public ActionResult Postplustrainers(PlusTrainersModel model, bool captchaValid)
        {
            if (captchaValid)
            {
                if (ModelState.IsValid)
                {
                    try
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

                        string Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault();
                        if (!string.IsNullOrEmpty(Country))
                        {
                            model.Country = Country;
                        }
                        var pageurl1 = Request.UrlReferrer.ToString() + gclid + gclid_Session;
                        var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl1, model.City, model.Remark, 0, 0, model.CourseId, model.CountryId, 0, false, IP, MacIp, 0);

                        if (a.IsVerified)
                        {

                            model.CourseName = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.CName).AsQueryable().FirstOrDefault();
                            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                            MailUtility.send_email_for_training_plus(model, pageurl);
                        }
                        TempData["PhonNo"] = model.Phone;
                        TempData["Name"] = model.Name;
                    }
                    catch (Exception ex)
                    {

                        // IsStatus = false;
                    }
                }

                return RedirectToAction("Thankyou", "Home", new { });
            }
            else
            {
                return RedirectToAction("Index", "Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public ActionResult PostAppleMyByte(AppleMybyteModel model)
        {

            if (ModelState.IsValid)
            {
                try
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
                    var pageurl1 = Request.UrlReferrer.ToString() + gclid + gclid_Session;
                    var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                    string _fileName = System.IO.Path.GetFileName(model.Files.FileName);
                    string Extention = System.IO.Path.GetExtension(model.Files.FileName);
                    string FileName = model.Name + DateTime.Now.ToString("dd_MM_hh_mm_ss") + Extention;
                    string _path = System.IO.Path.Combine(Server.MapPath("~/CourseContent/AppleMyByte/"), FileName);
                    if (!System.IO.File.Exists(_path))
                    {
                        model.Files.SaveAs(_path);

                        MailUtility.send_email_for_apple_my_Byte(model, pageurl, _path);

                    }


                    TempData["PhonNo"] = model.Phone;
                    TempData["Name"] = model.Name;
                }
                catch (Exception ex)
                {

                    // IsStatus = false;
                }
            }

            return RedirectToAction("Thankyou", "Home", new { });
        }

        #endregion
        #region WebRegForm

        public ActionResult Subscribe()
        {
            var model = new SubscribeModel();
            return PartialView(@"~\Views\Comman\pvSubscribe.cshtml", model);
        }
        [HttpPost]
        public ActionResult PostSubscribe(SubscribeModel model)
        {
            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
            MailUtility.SubscriptionEmail(model.Email, pageurl);
            return Json(new { IsStatus = true, Message = "Subscribed successfully!! " }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Formawsdiscovery(string country)
        {
            var model = new MicrosoftSecurityWorkhop();
            var CountryList = SelectHelper.ListCountry();
            var CountryId = CountryList.Where(x => x.Text.ToLower() == country.ToLower()).Select(x => x.Value).FirstOrDefault();
            if (!string.IsNullOrEmpty(CountryId))
            {
                model.CountryId = Convert.ToInt32(CountryId);
            }
            model.CountryName = country.ToLower();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.Id, x.TimeZoneAbbreviation }).ToList();
            model.ddlTimeZone = new SelectList(TimeZoneList, "Id", "TimeZoneAbbreviation");
            model.ZoneId = Zone.ZoneById;
            return PartialView(@"~\Views\Home\Partial\pvawsdiscovery.cshtml", model);
        }

        [AjaxChildActionOnly]
        [HttpPost]
        [reCAPTCHA.MVC.CaptchaValidator(
           ErrorMessage = "Invalid input captcha.",
           RequiredMessage = "The captcha field is required.")]
        public ActionResult WebReg(WebinarModel model, bool captchaValid)
        {
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }

            if (ModelState.IsValid)
            {
                if (captchaValid)
                {

                    int CityId = model.CityId;
                    String City = model.City;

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
                    if (model.CountryId != 93)
                    {
                        CityId = 0;
                        City = "";
                    }
                    var pageurl = Request.UrlReferrer.ToString();//.TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();

                    #region SendEmail
                    var studentDetaisl = UnitOfWork.KoenigDB.MST_STUDENTDETAILS.Where(x => x.Email == model.Email).FirstOrDefault();
                    if (studentDetaisl != null)
                    {
                        var Wr = UnitOfWork.KoenigDB.WebinarRegistrations.Where(x => x.ClientID == studentDetaisl.StdId && x.WebinarID == model.Id).FirstOrDefault();
                        if (Wr == null)
                        {
                            clsEnquiry.InsertIntoWebinar((int)studentDetaisl.StdId, model.Email, model.Name, model.Phone, model.CountryName, model.CountryId, pageurl, model.City, model.Remark, model.CityId, model.Id, model.Source);
                            send_webinar_email_toinfo(model);
                        }
                        else
                        {
                            return Json(new { IsStatus = false, Message = "Already registered in webinar!" }, JsonRequestBehavior.AllowGet);
                        }

                    }
                    else
                    {

                        clsEnquiry.InsertIntoWebinar(0, model.Email, model.Name, model.Phone, model.CountryName, model.CountryId, pageurl, model.City, model.Remark, model.CityId, model.Id, model.Source);
                        send_webinar_email_toinfo(model);

                    }

                    #endregion
                    TempData["WebSuccess"] = "success";
                    TempData["Name"] = model.Name;
                    TempData["WebinarRegistration"] = model;
                    return Json(new { IsStatus = true, Message = "success" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //ViewBag.ErrMessage = "Error: captcha is not valid.";
                    return Json(new { IsStatus = false, Message = "Error: captcha is not valid." }, JsonRequestBehavior.AllowGet);
                }

            }
            return Json(new { IsStatus = false, Message = "Error: captcha is required." }, JsonRequestBehavior.AllowGet);

        }
        [NonAction]
        public void send_webinar_email_toinfo(WebinarModel model)
        {


            try
            {
                var webinarDetails = UnitOfWork.KoenigDB.WebinarTables.Where(x => x.WebinarID == model.Id).FirstOrDefault();
                if (webinarDetails != null)
                {
                    var Convertdatetime = GetConvertDateTime_AWS_Discovery(webinarDetails.Date.GetValueOrDefault(), webinarDetails.Time, webinarDetails.TimeZone, model.CountryName);
                    var Convertime = Convert.ToDateTime(Convertdatetime.Time);
                    if (!string.IsNullOrEmpty(webinarDetails.WebinarUrl))
                    {
                        string _dur = string.Empty;
                        if (webinarDetails.Duration > 10)
                        {
                            _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                        }
                        else
                        {
                            if (webinarDetails.Duration == 1)
                            {
                                _dur = Convert.ToString(Convert.ToInt32(webinarDetails.Duration)) + " Hour";
                            }
                            else
                            {

                                _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                            }

                        }
                        int _Duration = 0;
                        if (webinarDetails.Duration > 0)
                        {
                            int.TryParse(webinarDetails.Duration.GetValueOrDefault().ToString().Split('.').FirstOrDefault(), out _Duration);
                        }

                        var todate = Convertime.AddHours(_Duration);
                        TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;



                        string Body = @"<html>
                                <body>
                                <br/><br/>Dear " + textInfo1.ToTitleCase(model.Name)
                                        + "<br/><br/>Thanks for the registration in the following Webinar."
                                        + "<br/><br/>Title : " + textInfo1.ToTitleCase(webinarDetails.Topic)
                                        + "<br/><br/>Date : " + Convertime.ToString("dd MMM yyyy")
                                        + "<br/><br/>Time : " + Convertime.ToString("hh tt") + " to " + todate.ToString("hh tt") + " " + Convertdatetime.TimeZone
                                        + "<br/><br/>Duration : " + _dur
                                        + "<br/><br/>Country : " + model.CountryName
                                        + "<br/><br/><a href=" + webinarDetails.WebinarUrl + ">Add to Calendar</a>"
                                          + "<br/><br/>Hoping to see you at the webinar. "
                                          + "<br/><br/>Thanks & Regards"
                                          + "<br/>Koenig Solutions"
                                      + @"</body>
                                   </html>";

                        MailUtility.WebinarEmail(model.Email, "Webinar Registration", Body);

                        var i = UnitOfWork.KoenigDB.WebSiteUpdateEmailStatus(null, Body, "Webinar Registration", model.Email, "enquiry@koenig-solutions.com", "info@koenig-solutions.com", "", "Website", "", 2149);
                    }
                    else
                    {

                        string _dur = string.Empty;
                        if (webinarDetails.Duration > 10)
                        {
                            _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                        }
                        else
                        {
                            if (webinarDetails.Duration == 1)
                            {
                                _dur = Convert.ToString(Convert.ToInt32(webinarDetails.Duration)) + " Hour";
                            }
                            else
                            {

                                _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                            }


                        }

                        int _Duration = 0;
                        if (webinarDetails.Duration > 0)
                        {
                            int.TryParse(webinarDetails.Duration.GetValueOrDefault().ToString().Split('.').FirstOrDefault(), out _Duration);
                        }

                        var todate = Convertime.AddHours(_Duration);
                        TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;

                        string Body = @"<html>
                                <body>
                                <br/><br/>Dear " + textInfo1.ToTitleCase(model.Name)
                                        + "<br/><br/>Thanks for the registration in the following Webinar."
                                        + "<br/><br/>Title : " + textInfo1.ToTitleCase(webinarDetails.Topic)
                                        + "<br/><br/>Date : " + Convertime.ToString("dd MMM yyyy")
                                      + "<br/><br/>Time : " + Convertime.ToString("hh tt") + " to " + todate.ToString("hh tt") + " " + Convertdatetime.TimeZone
                                         + "<br/><br/>Duration : " + _dur
                                         + "<br/><br/>Country : " + model.CountryName
                                          //+ "<br/><br/>The webinar is limited to max 100 attendant on first -come first-served basis."
                                          + "<br/><br/>Hoping to see you at the webinar. "
                                          + "<br/><br/>Thanks & Regards"
                                          + "<br/>Koenig Solutions"
                                      + @"</body>
                                   </html>";
                        MailUtility.WebinarEmail(model.Email, "Webinar Registration", Body);
                        var i = UnitOfWork.KoenigDB.WebSiteUpdateEmailStatus(null, Body, "Webinar Registration", model.Email, "enquiry@koenig-solutions.com", "info@koenig-solutions.com", "", "Website", "", 2149);
                    }
                }
            }
            catch
            {

            }
        }
        public WebinarTableModel GetConvertedTime(DateTime Date, string Time, string TimeZone, string Country)
        {
            WebinarTableModel _webinarTableModel = new WebinarTableModel();

            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@date",Date),
               new System.Data.SqlClient.SqlParameter("@time",Time),
               new System.Data.SqlClient.SqlParameter("@source_time_zone",TimeZone),
               new System.Data.SqlClient.SqlParameter("@Country",Country)
            };

            _webinarTableModel = Utility.clsExecuteReader<WebinarTableModel>.ExecuteReaderList("GetConvertDateTime", param).FirstOrDefault();

            return _webinarTableModel;
        }

        public WebinarTableModel GetConvertDateTime_AWS_Discovery(DateTime Date, string Time, string TimeZone, string Country)
        {
            WebinarTableModel _webinarTableModel = new WebinarTableModel();

            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@date",Date),
               new System.Data.SqlClient.SqlParameter("@time",Time),
               new System.Data.SqlClient.SqlParameter("@source_time_zone",TimeZone),
               new System.Data.SqlClient.SqlParameter("@Country",Country)
            };

            _webinarTableModel = Utility.clsExecuteReader<WebinarTableModel>.ExecuteReaderList("GetConvertDateTime_AWS_Discovery", param).FirstOrDefault();

            return _webinarTableModel;
        }
        #endregion

        #region Qbit     

        [HttpGet]
        public ActionResult InsertIntoAns(int stdid, int quesid, int cid, int a1, int a2, int a3, int a4, int time_taken, int paper_set)
        {

            bool status = false;

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "insert_qbit_answer2_Website";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@stdid", stdid);
                        cmd.Parameters.AddWithValue("@quesid", quesid);
                        cmd.Parameters.AddWithValue("@cid", cid);
                        cmd.Parameters.AddWithValue("@a1", a1);
                        cmd.Parameters.AddWithValue("@a2", a2);
                        cmd.Parameters.AddWithValue("@a3", a3);
                        cmd.Parameters.AddWithValue("@a4", a4);
                        cmd.Parameters.AddWithValue("@time_taken", time_taken);
                        cmd.Parameters.AddWithValue("@paper_set", paper_set);

                        var i = cmd.ExecuteNonQuery();
                        status = true;
                        con.Close();

                    }

                }

            }
            catch (Exception ex)
            {
                status = false;

            }
            return Json(new { status }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult getQbitRegistrationForm(int Id, int CId, int Paperset)
        {
            QubitsRegistrationModel qubitsRegistrationModel = new QubitsRegistrationModel();
            qubitsRegistrationModel.Id = Id;
            qubitsRegistrationModel.Cid = CId;
            qubitsRegistrationModel.Paperset = Paperset;
            qubitsRegistrationModel.CourseName = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == CId).Select(x => x.CName).FirstOrDefault();
            return PartialView("pv_QbitRegistrationForm", qubitsRegistrationModel);
        }
        [HttpPost]
        public ActionResult PostQbitRegistrationForm(QubitsRegistrationModel model)
        {
            bool status = false;
            if (ModelState.IsValid)
            {
                try
                {

                    using (SqlConnection con = GetSMSConnection())
                    {
                        using (SqlCommand cmd = new SqlCommand())
                        {


                            con.Open();
                            cmd.Connection = con;
                            cmd.CommandTimeout = 0;
                            cmd.CommandText = "updateStudenNameEmail";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@StdId", model.Id);
                            cmd.Parameters.AddWithValue("@Name", model.Name);
                            cmd.Parameters.AddWithValue("@Email", model.Email);
                            cmd.Parameters.AddWithValue("@Phone", model.Phone);
                            //var i = cmd.ExecuteNonQuery();
                            status = true;
                            int stid = 0;
                            int type = 0;
                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    stid = reader.GetInt32(0);
                                    type = reader.GetInt32(1);


                                }
                            }
                            con.Close();
                            if (type == 1)
                            {
                                update_client_id(stid.ToString(), model.Id.ToString());
                            }
                            TempData["Name"] = model.Name;
                            Session["Stid"] = stid;
                            Session["PaperSet"] = model.Paperset;
                            Session["cid"] = model.Cid;
                            string pageurl = Request.UrlReferrer.ToString();
                            string country = SelectHelper.GetCountryName();
                            var _result = clsEnquiry.InsertIntoEnquiryq_Result(model.Name, model.Email, model.Phone, country, pageurl, null, "From Qbits Url", 0, 0, model.Cid, 0, 0, false, IP, MacIp, 0);
                            MailUtility.send_email_for_QbitTest(model.Name, model.Email, model.Phone, pageurl, _result.SId, model.CourseName);
                        }

                    }

                }
                catch (Exception ex)
                {
                    status = false;

                }
            }
            //return Json(new { status }, JsonRequestBehavior.AllowGet);
            return Redirect("/qubits-test/thanks");
        }
        public void update_client_id(string Sid, string oldclient)
        {



            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://koshish.koenig-solutions.com");
                string url = string.Concat("/api/Nishant/FGTAPI/update_client_id?newclient=", Sid, "&oldclient=", oldclient);
                HttpResponseMessage responseMessage = client.GetAsync(url).GetAwaiter().GetResult();
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    //model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<QubitsAnswerStatus>>(responseData);
                }
            }
            catch (Exception ex)
            {
                //model = new List<QubitsAnswerStatus>();
            }

        }

        public ActionResult QubitsAnswerStatusAsync(string Sid, string PaperSet, string QId)
        {


            List<QubitsAnswerStatus> model = new List<QubitsAnswerStatus>();
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://koshish.koenig-solutions.com");
                string url = string.Concat("/api/Nishant/Qubits/GetAnswerStatus?ClientId=", Sid, "&Paperset=", PaperSet, "&QuesId=", QId);
                HttpResponseMessage responseMessage = client.GetAsync(url).GetAwaiter().GetResult();
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<QubitsAnswerStatus>>(responseData);
                }
            }
            catch (Exception ex)
            {
                model = new List<QubitsAnswerStatus>();
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getQubitsAnswerStatusAsync(string Sid, string PaperSet, string QId)
        {


            List<QubitsAnswerStatus> model = new List<QubitsAnswerStatus>();
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://koshish.koenig-solutions.com");
                string url = string.Concat("/api/Nishant/Qubits/GetAnswerStatus?ClientId=", Sid, "&Paperset=", PaperSet, "&QuesId=", QId);
                HttpResponseMessage responseMessage = client.GetAsync(url).GetAwaiter().GetResult();
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<QubitsAnswerStatus>>(responseData);
                }
            }
            catch (Exception ex)
            {
                model = new List<QubitsAnswerStatus>();
            }
            return PartialView("QubitsAnswerStatus", model);
        }
        public ActionResult getwaralQubitsAnswerStatusAsync(string Sid, string PaperSet, string QId, string ans)
        {


            List<QubitsAnswerStatus> model = new List<QubitsAnswerStatus>();
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://koshish.koenig-solutions.com");
                string url = string.Concat("/api/Nishant/Qubits/GetAnswerStatus?ClientId=", Sid, "&Paperset=", PaperSet, "&QuesId=", QId);
                HttpResponseMessage responseMessage = client.GetAsync(url).GetAwaiter().GetResult();
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<QubitsAnswerStatus>>(responseData);
                }
            }
            catch (Exception ex)
            {
                model = new List<QubitsAnswerStatus>();
            }
            ViewBag.ans = ans;
            return PartialView("QubitsAnswerStatus", model);
        }

        public ActionResult QubitsShare(string Cname, int Qid, int Paperset)
        {
            QubitsShareModel qubitsShareModel = new QubitsShareModel();
            qubitsShareModel.CourseName = Cname;
            qubitsShareModel.Paperset = Paperset;
            qubitsShareModel.QId = Qid;

            return PartialView("pv_QSCourseenquery", qubitsShareModel);
        }
        public ActionResult PostQubitsShare(QubitsShareModel model)
        {
            bool status = false;
            try
            {

                if (ModelState.IsValid)
                {
                    QubitsAnswerStatus obj = GetAnswerStatusAsync(model.Id.ToString(), model.Paperset.ToString(), model.QId.ToString()).FirstOrDefault();
                    MailBody(model, obj);
                }

            }
            catch (Exception)
            {


            }
            return Json(new { status }, JsonRequestBehavior.AllowGet);
        }

        public List<QubitsAnswerStatus> GetAnswerStatusAsync(string Sid, string PaperSet, string QId)
        {


            List<QubitsAnswerStatus> model = new List<QubitsAnswerStatus>();
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://koshish.koenig-solutions.com");
                string url = string.Concat("/api/Nishant/Qubits/GetAnswerStatus?ClientId=", Sid, "&Paperset=", PaperSet, "&QuesId=", QId);
                HttpResponseMessage responseMessage = client.GetAsync(url).GetAwaiter().GetResult();
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<QubitsAnswerStatus>>(responseData);
                }
            }
            catch (Exception ex)
            {
                model = new List<QubitsAnswerStatus>();
            }
            return model;
        }

        [HttpPost]
        public async Task<ActionResult> GetQubitsStats(int QId, int Paperset)
        {

            QubitsStatsMedel model = new QubitsStatsMedel();


            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://koshish.koenig-solutions.com");
                string url = string.Concat("/api/Nishant/Qubits/GetQubitsStats?QId=", QId, "&Paperset=", Paperset);
                HttpResponseMessage responseMessage = await client.GetAsync(url);
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<QubitsStatsMedel>>(responseData).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                //  PaperSet = "0";


            }
            return PartialView("pv_QubitsStats", model);
        }

        [HttpPost]
        public ActionResult WordalInsertAns(int stdid, int quesid, int cid, int a1, int a2, int a3, int a4, int time_taken, int paper_set, string ans)
        {

            bool status = false;

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "insert_qbit_answer2";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@stdid", stdid);
                        cmd.Parameters.AddWithValue("@Type", 1);
                        cmd.Parameters.AddWithValue("@Answer", ans);
                        cmd.Parameters.AddWithValue("@quesid", quesid);
                        cmd.Parameters.AddWithValue("@cid", cid);
                        cmd.Parameters.AddWithValue("@a1", a1);
                        cmd.Parameters.AddWithValue("@a2", a2);
                        cmd.Parameters.AddWithValue("@a3", a3);
                        cmd.Parameters.AddWithValue("@a4", a4);
                        cmd.Parameters.AddWithValue("@time_taken", time_taken);
                        cmd.Parameters.AddWithValue("@paper_set", paper_set);

                        var i = cmd.ExecuteNonQuery();
                        status = true;
                        con.Close();

                    }

                }

            }
            catch (Exception ex)
            {
                status = false;

            }
            return Json(new { status }, JsonRequestBehavior.AllowGet);
        }

        public void MailBody(QubitsShareModel model, QubitsAnswerStatus obj)
        {
            var AllAnswer = obj.AllAnswer.Replace("*", "").Split('$');

            string Body = @"<html>
                                <body> <br/> Hi <br/>"
                                         + @"<br/>Paperset: " + Convert.ToString(model.Paperset)
                                         + @"<br/>Shared To:" + model.Email
                                         + @"<br/>Course:-" + model.CourseName
                                         + @"<br/>Question Detail: "
                                          + @"<br/>Question:" + "<b>" + obj.Question + "</b>"
                                          + @"<br/>Options: <br/><br/>"
                                          + @"<br/>" + AllAnswer[0]
                                          + @"<br/>" + AllAnswer[1]
                                          + @"<br/>" + AllAnswer[2]
                                          + @"<br/>" + AllAnswer[3]
                                         + @"</body>
                                   </html>";
            try
            {
                MailUtility.QubitsShareMail(model.Email, "Qubits42 question Shared by " + model.Name, Body);
            }
            catch (Exception)
            {


            }


        }
        #endregion

        #region GetsecuredGetcertifie
        public ActionResult GetReserveYourFreeSeatNow(string CourseName)
        {
            GetsecuredGetcertifiedModel model = new GetsecuredGetcertifiedModel();
            model.CourseName = CourseName;
            return PartialView("pv_ReserveYourFreeSeatNow", model);
        }
        public ActionResult GetRegisterNow()
        {
            GetsecuredGetcertifiedModel model = new GetsecuredGetcertifiedModel();

            return PartialView("pv_RegisterNow", model);
        }
        public ActionResult GetmsRegisterNow()
        {
            GetsecuredGetcertifiedModel model = new GetsecuredGetcertifiedModel();

            return PartialView("pv_MsRegisterNow", model);
        }
        public ActionResult GetScheduleRegisterNow(string CourseName, string Date, string Time, string Hours)
        {
            GetsecuredGetcertifiedModel model = new GetsecuredGetcertifiedModel();
            model.CourseName = CourseName;
            model.Schedule = Date;
            model.Time = Time;
            model.Hours = Hours;
            return PartialView("pv_ScheduleRegisterNow", model);
        }
        public ActionResult GetScheduleMSRegisterNow(string CourseName, string Date, string Time, string Hours)
        {
            GetsecuredGetcertifiedModel model = new GetsecuredGetcertifiedModel();
            model.CourseName = CourseName;
            model.Schedule = Date;
            model.Time = Time;
            model.Hours = Hours;
            return PartialView("pv_ScheduleMSRegisterNow", model);
        }
        public ActionResult GetSchedule(string CourseName)
        {
            if (CourseName == "SC-200")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                //data.Add(new GetsecuredGetcertifiedModel { Schedule = "6-9 Dec" });
                data.Add(new GetsecuredGetcertifiedModel { Schedule = "10-13 Oct" });
                return Json(data, JsonRequestBehavior.AllowGet);

            }
            else if (CourseName == "SC-300")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                //data.Add(new GetsecuredGetcertifiedModel { Schedule = "8-11 Nov" });
                // data.Add(new GetsecuredGetcertifiedModel { Schedule = "6-9 Dec" });
                data.Add(new GetsecuredGetcertifiedModel { Schedule = "15-18 Nov " });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (CourseName == "SC-400")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                //  data.Add(new GetsecuredGetcertifiedModel { Schedule = "6-7 Dec" });
                data.Add(new GetsecuredGetcertifiedModel { Schedule = "21–22 Feb" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (CourseName == "SC-900")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                //  data.Add(new GetsecuredGetcertifiedModel { Schedule = "6-7 Dec" });
                data.Add(new GetsecuredGetcertifiedModel { Schedule = "7 Oct" });
                data.Add(new GetsecuredGetcertifiedModel { Schedule = "7 Nov" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return null;
            }
        }
        public ActionResult GetScheduleTime(string Date)
        {
            if (Date == "6-9 Dec")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "9 AM to 5 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "7-10 Feb")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "9 AM to 5 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "8-11 Nov")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "1:30 PM to 9:30 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "6-9 Dec")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "1:30 PM to 9:30 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "10-13 Jan")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "9:30 AM to 5:30 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "6-7 Dec")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "9 AM to 5 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "21–22 Feb")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "9 AM to 5 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return null;
            }
        }
        public ActionResult GetScheduleTime2(string Date)
        {
            if (Date == "11-12 Nov")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "1 PM to 5 PM IST", Hours = "4 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "25 Nov")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "10:30 AM to 6:30 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "4-5 Dec")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "1 PM to 5 PM IST", Hours = "4 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "18 Dec")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "10 AM to 6 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "29 Dec")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "9 AM to 5 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "6-7 Dec")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "9 AM to 5 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else if (Date == "21–22 Feb")
            {
                List<GetsecuredGetcertifiedModel> data = new List<GetsecuredGetcertifiedModel>();
                data.Add(new GetsecuredGetcertifiedModel { Time = "9 AM to 5 PM IST", Hours = "8 hours" });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return null;
            }
        }
        public ActionResult PostReserveYourFreeSeatNow(GetsecuredGetcertifiedModel model)
        {
            if (ModelState.IsValid)
            {
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                string pageurl = Request.UrlReferrer.ToString();
                string country = SelectHelper.GetCountryName();
                string remark = "Date:-" + model.Schedule;
                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, null, remark, 0, 0, 0, 0, 0, false, IP, MacIp, 0);
                if (_result.IsVerified)
                {
                    NewMailBody(model, pageurl);
                }

            }
            return this.RedirectToAction("Thankyou", "Home", null);
        }
        public void NewMailBody(GetsecuredGetcertifiedModel model, string pageurl)
        {


            string Body = @"<html>
                                <body> <br/> Your Details  <br/>"
                                         + @"<br/>Name :- " + model.Name
                                         + @"<br/>Email :- " + model.Email
                                         + @"<br/>Contact Number :- " + model.Phone
                                         + @"<br/>Course :-" + model.CourseName
                                         + @"<br/>Date :- " + model.Schedule
                                          + @"<br/>Time :- " + model.Time
                                           + @"<br/>Hours :- " + model.Hours
                                           + @"<br/>Url :- " + pageurl.Split('?').FirstOrDefault()
                                         + @"</body>
                                   </html>";
            try
            {
                MailUtility.MailSecuredGetcertifie(model.Email, "Enquiry By: " + model.Name, Body);
            }
            catch (Exception)
            {


            }


        }
        public ActionResult PostReserveYourFreeSeatNowPay(GetsecuredGetcertifiedModel model)
        {
            if (ModelState.IsValid)
            {
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                string pageurl = Request.UrlReferrer.ToString();
                string country = SelectHelper.GetCountryName();
                string remark = "Date:-" + model.Schedule + " Course Name :- " + model.CourseName;
                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, null, remark, 0, 0, 0, 0, 0, false, IP, MacIp, 0);
                if (_result.IsVerified)
                {
                    NewMailBody(model, pageurl);
                }

            }
            return this.RedirectToAction("Thankyou", "Home", null);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult PayNow(GetsecuredGetcertifiedModel model)
        {

            string country = SelectHelper.GetCountryName();

            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            PaymentModel paymentModel = new PaymentModel();
            _razorpayOrder.IsVerified = true;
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

            #region Empltement_New_Changes


            int amount = 0;
            string Currency = "";
            if (!string.IsNullOrEmpty(model.Amount) && !string.IsNullOrWhiteSpace(model.Amount))
            {
                int amt = 1000;
                int.TryParse(model.Amount.Replace(",", ""), out amt);
                amount = amt;
                Currency = model.Currency;
            }

            #endregion


            if (ModelState.IsValid)
            {
                var obj = new OtherDetails
                {
                    customer = new customers
                    {
                        name = model.Name,
                        email = model.Email,
                    },
                    type = "link",
                    view_less = 1,
                    amount = (Convert.ToInt32(amount) * 100),
                    currency = Currency,
                    description = model.Name + model.Email
                };

                try
                {
                    //obj.amount = obj.amount+ (obj.amount * 18 / 100);
                    string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                    _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                    _razorpayOrder.PaymentType = "Rozor";
                    _razorpayOrder.name = model.Name;
                    _razorpayOrder.email = model.Email;
                    _razorpayOrder.IsStatus = true;
                    _razorpayOrder.phone = model.Phone;
                }
                catch (Exception ex)
                {


                }
                string remark = "Date:-" + model.Schedule + " Course Name :- " + model.CourseName;
                string pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, null, remark, 0, 0, 0, 0, 0, false, IP, MacIp, 0);

                if (_result.IsVerified)
                {
                    #region SendEmail
                    try
                    {
                        NewMailBody(model, pageurl);
                    }
                    catch
                    {

                    }
                    #endregion

                    tblPaymentTransaction _tblPaymentTransaction = new tblPaymentTransaction();
                    _tblPaymentTransaction.EnqueryId = _result.Id;
                    _tblPaymentTransaction.KsOrderId = _razorpayOrder.receipt;
                    _tblPaymentTransaction.RazorOrStripOrderId = _razorpayOrder.id;
                    _tblPaymentTransaction.PaymentSorce = _razorpayOrder.PaymentType;
                    _tblPaymentTransaction.PaymentStatus = "Pending";
                    _tblPaymentTransaction.EmailId = model.Email;
                    UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
                    UnitOfWork.KoenigDB.SaveChanges();
                    Session["PaymentTransaction"] = _razorpayOrder;
                    Session["PaymentTransactionId"] = _tblPaymentTransaction.Id;
                    TempData["Name"] = model.Name;
                    _razorpayOrder.IsVerified = true;

                    return Json(new { _razorpayOrder }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    _razorpayOrder.IsVerified = false;
                }

            }

            return Json(new { _razorpayOrder }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public static SqlConnection GetSMSConnection()
        {

            string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;

            SqlConnection con = new SqlConnection(constring);
            return con;
        }

        #region TechSkillingInitiative
        public ActionResult PostTechSkillingInitiative(TechSkillingInitiativeModel model)
        {
            if (ModelState.IsValid)
            {
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.FirstName + " " + model.LastName;
                string pageurl = Request.UrlReferrer.ToString().Split('?').FirstOrDefault();
                string remark = "Date:-" + model.Schedule + "_" + pageurl;
                int i = InsertIntoEnquiry(model.FirstName + " " + model.LastName, model.Email, model.Phone, model.CourseId, model.CourseName, remark);
                if (i > 0)
                {
                    NewMailBodyTechSkillingInitiative(model, pageurl);
                }

            }
            return this.RedirectToAction("Thankyou", "Home", null);
        }
        public int InsertIntoEnquiry(string name, string emailid, string phone, int Cid, string CourseName, string remarks)
        {
            int i = 0;

            try
            {
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "InsertIntoDomainEnquiry";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@emailid", emailid);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@Cid", Cid);
                        cmd.Parameters.AddWithValue("@CourseName", CourseName);
                        cmd.Parameters.AddWithValue("@remarks", remarks);
                        i = cmd.ExecuteNonQuery();
                        con.Close();
                    }

                }


            }
            catch (Exception ex)
            {
                i = 0;

            }
            return i;
        }
        public void NewMailBodyTechSkillingInitiative(TechSkillingInitiativeModel model, string pageurl)
        {


            string Body = @"<html>
                                <body> <br/> Your Details  <br/>"
                                         + @"<br/>First Name :- " + model.FirstName
                                         + @"<br/>Last Name :- " + model.LastName
                                         + @"<br/>Email :- " + model.Email
                                         + @"<br/>Contact Number :- " + model.Phone
                                         + @"<br/>Course :-" + model.CourseName
                                         + @"<br/>" + model.Schedule
                                           + @"<br/>Url :- " + pageurl.Split('?').FirstOrDefault()
                                         + @"</body>
                                   </html>";
            try
            {
                MailUtility.MailTechSkillingInitiative(model.Email, "Enquiry By: " + model.FirstName + " " + model.LastName, Body);
            }
            catch (Exception)
            {


            }


        }

        #endregion

        #region microsoft-certification-careers
        public ActionResult WebRegForm(string country, int WebId, string Date)
        {
            var model = new WebinarModel();
            var CountryList = SelectHelper.ListCountry();
            var CountryId = CountryList.Where(x => x.Text.ToLower() == country.ToLower()).Select(x => x.Value).FirstOrDefault();
            if (!string.IsNullOrEmpty(CountryId))
            {
                model.CountryId = Convert.ToInt32(CountryId);
            }
            model.CountryName = country.ToLower();


            model.Id = WebId;
            model.Date = Convert.ToDateTime(Date);

            return PartialView(@"~\Views\Comman\frmmicrosoftcertificationcareers.cshtml", model);
        }

        [HttpPost]
        public ActionResult WebRegForm(WebinarModel model)
        {
            this.ModelState.Remove("CityId");

            if (ModelState.IsValid)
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

                var pageurl = Request.UrlReferrer.ToString();//.TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();

                #region SendEmail
                var studentDetaisl = UnitOfWork.KoenigDB.MST_STUDENTDETAILS.Where(x => x.Email == model.Email).FirstOrDefault();
                if (studentDetaisl != null)
                {
                    var Wr = UnitOfWork.KoenigDB.WebinarRegistrations.Where(x => x.ClientID == studentDetaisl.StdId && x.WebinarID == model.Id).FirstOrDefault();
                    if (Wr == null)
                    {


                        clsEnquiry.InsertIntoWebinar((int)studentDetaisl.StdId, model.Email, model.Name, model.Phone, model.CountryName, model.CountryId, pageurl, model.City, model.Remark, model.CityId, model.Id, model.Source);


                        send_webinar_email_toinfo_2(model);
                    }
                    else
                    {
                        return Json(new { IsStatus = false, Message = "Already registered in webinar!" }, JsonRequestBehavior.AllowGet);
                    }

                }
                else
                {

                    clsEnquiry.InsertIntoWebinar(0, model.Email, model.Name, model.Phone, model.CountryName, model.CountryId, pageurl, model.City, model.Remark, model.CityId, model.Id, model.Source);



                    send_webinar_email_toinfo_2(model);

                }

                #endregion
                TempData["WebSuccess"] = "success";
                TempData["Name"] = model.Name;
                TempData["WebinarRegistration"] = model;
                return Json(new { IsStatus = true, Message = "success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                //ViewBag.ErrMessage = "Error: captcha is not valid.";
                return Json(new { IsStatus = false, Message = "Error: captcha is not valid." }, JsonRequestBehavior.AllowGet);
            }


            return Json(new { IsStatus = false, Message = "Error: captcha is required." }, JsonRequestBehavior.AllowGet);

        }

        public void send_webinar_email_toinfo_2(WebinarModel model)
        {

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                var webinarDetails = UnitOfWork.KoenigDB.WebinarTables.Where(x => x.WebinarID == model.Id).FirstOrDefault();
                if (webinarDetails != null)
                {
                    var Convertdatetime = GetConvertedTime(webinarDetails.Date.GetValueOrDefault(), webinarDetails.Time, webinarDetails.TimeZone, model.CountryName);
                    var Convertime = Convert.ToDateTime(Convertdatetime.Time);


                    string CertificationName = "";

                    if (!string.IsNullOrEmpty(model.CertificationName))
                    {
                        CertificationName = "<br/><br/>Certification Name : " + model.CertificationName;
                    }

                    if (!string.IsNullOrEmpty(webinarDetails.WebinarUrl))
                    {
                        string _dur = string.Empty;
                        if (webinarDetails.Duration > 10)
                        {
                            _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                        }
                        else
                        {
                            if (webinarDetails.Duration == 1)
                            {
                                _dur = Convert.ToString(Convert.ToInt32(webinarDetails.Duration)) + " Hour";
                            }
                            else
                            {

                                _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                            }

                        }
                        MailMessage mail = new MailMessage();
                        TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                        mail.To = model.Email;
                        //mail.Cc = "info@koenig-solutions.com";
                        mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                        mail.From = "info@koenig-solutions.com";
                        mail.Subject = "Webinar Registration";
                        mail.Body = @"<html>
                                <body>
                                <br/><br/>Dear " + textInfo1.ToTitleCase(model.Name)
                                        + "<br/><br/>Thanks for the registration in the following Webinar."
                                        + "<br/><br/>Title : " + textInfo1.ToTitleCase(webinarDetails.Topic)
                                        + "<br/><br/>Date : " + Convertime.ToString("dd MMM yyyy")
                                        + "<br/><br/>Time : " + Convertime.ToString("hh:mm tt") + " " + Convertdatetime.TimeZone
                                        + "<br/><br/>Duration : " + _dur
                                        + "<br/><br/>Country : " + model.CountryName + CertificationName
                                        //+ "<br/><br/>Webinar Link : <a href=" + webinarDetails.WebinarUrl + ">Webinar Link</a>"
                                        + "<br/><br/><a href=" + webinarDetails.WebinarUrl + ">Add to Calendar</a>"
                                          //+ "<br/><br/>The webinar is limited to max 100 attendant on first -come first-served basis."
                                          + "<br/><br/>Hoping to see you at the webinar. "
                                          + "<br/><br/>Thanks & Regards"
                                          + "<br/>Koenig Solutions"
                                      + @"</body>
                                   </html>";
                        mail.BodyFormat = MailFormat.Html;
                        // SmtpMail.Send(mail);
                        MailUtility.WebinarEmail(mail.To, mail.Subject, mail.Body);

                        var i = UnitOfWork.KoenigDB.WebSiteUpdateEmailStatus(null, mail.Body, mail.Subject, mail.To, mail.From, mail.Cc, mail.Bcc, "Website", "", 2149);
                    }
                    else
                    {

                        string _dur = string.Empty;
                        if (webinarDetails.Duration > 10)
                        {
                            _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                        }
                        else
                        {
                            if (webinarDetails.Duration == 1)
                            {
                                _dur = Convert.ToString(Convert.ToInt32(webinarDetails.Duration)) + " Hour";
                            }
                            else
                            {

                                _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                            }


                        }

                        MailMessage mail = new MailMessage();
                        TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                        mail.To = model.Email;
                        //mail.Cc = "info@koenig-solutions.com";
                        mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                        mail.From = "info@koenig-solutions.com";
                        mail.Subject = "Webinar Registration";
                        mail.Body = @"<html>
                                <body>
                                <br/><br/>Dear " + textInfo1.ToTitleCase(model.Name)
                                        + "<br/><br/>Thanks for the registration in the following Webinar."
                                        + "<br/><br/>Title : " + textInfo1.ToTitleCase(webinarDetails.Topic)
                                        + "<br/><br/>Date : " + Convertime.ToString("dd MMM yyyy")
                                        + "<br/><br/>Time : " + Convertime.ToString("hh:mm tt") + " " + Convertdatetime.TimeZone
                                         + "<br/><br/>Duration : " + _dur
                                         + "<br/><br/>Country : " + model.CountryName + CertificationName
                                          //+ "<br/><br/>The webinar is limited to max 100 attendant on first -come first-served basis."
                                          + "<br/><br/>Hoping to see you at the webinar. "
                                          + "<br/><br/>Thanks & Regards"
                                          + "<br/>Koenig Solutions"
                                      + @"</body>
                                   </html>";
                        mail.BodyFormat = MailFormat.Html;
                        //SmtpMail.Send(mail);
                        MailUtility.WebinarEmail(mail.To, mail.Subject, mail.Body);
                        var i = UnitOfWork.KoenigDB.WebSiteUpdateEmailStatus(null, mail.Body, mail.Subject, mail.To, mail.From, mail.Cc, mail.Bcc, "Website", "", 2149);
                    }
                }
            }
            catch
            {

            }
        }

        public ActionResult ExamPrepOfferRegForm(string country)
        {
            var model = new WebinarModel();
            var CountryList = SelectHelper.ListCountry();
            var CountryId = CountryList.Where(x => x.Text.ToLower() == country.ToLower()).Select(x => x.Value).FirstOrDefault();
            if (!string.IsNullOrEmpty(CountryId))
            {
                model.CountryId = Convert.ToInt32(CountryId);
            }
            model.CountryName = country.ToLower();


            return PartialView(@"~\Views\Comman\pvExamPrepOffer.cshtml", model);
        }
        [HttpPost]
        public ActionResult ExamPrepOfferRegForm(WebinarModel model)
        {
            bool IsStatus = false;
            bool IsVefied = false;

            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
            if (ModelState.IsValid)
            {

                int CityId = model.CityId;
                String City = model.City;

                if (model.CountryId != 93)
                {
                    CityId = 0;
                    City = "";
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

                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();

                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.CountryName, pageurl, City, model.Remark, 0, 0, 0, model.CountryId, CityId, false, IP, MacIp, 99);
                IsVefied = _result.IsVerified;
                if (IsVefied)
                {
                    #region SendEmail
                    try
                    {

                        pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                        MailBodyExamPrepOffer(model, pageurl);

                        IsStatus = true;
                        TempData["PhonNo"] = model.Phone;
                        TempData["Name"] = model.Name;
                    }
                    catch (Exception ex)
                    {
                        IsStatus = false;
                    }
                    #endregion
                }
                ModelState.Clear();
                if (IsVefied)
                {
                    return RedirectToAction("Thankyou", "Home");
                }
                else
                {
                    TempData["Error1"] = "1";
                    return RedirectToAction("Index", "Error");
                }
            }
            else
            {

                IsStatus = false;
                TempData["Error1"] = "1";
                return RedirectToAction("Index", "Error");

            }
        }
        public void MailBodyExamPrepOffer(WebinarModel model, string pageurl)
        {

            string CertificationName = "";

            if (!string.IsNullOrEmpty(model.CertificationName))
            {
                CertificationName = "<br/>Certification Name : " + model.CertificationName;
            }
            string Body = @"<html>
                                <body> <br/> Your Details  <br/>"
                                         + @"<br/>First Name :- " + model.Name
                                         + @"<br/>Email :- " + model.Email
                                         + @"<br/>Contact Number :- " + model.Phone
                                         + CertificationName
                                         + @"<br/> Date:- " + model.Date.ToString("MM/dd/yyyy")
                                           + @"<br/>Url :- " + pageurl.Split('?').FirstOrDefault()
                                         + @"</body>
                                   </html>";
            try
            {
                MailUtility.MailExamPrepOffer(model.Email, "Enquiry for Exam Prep Offer: Attend a 4 hour Live Session with Instructor (1-to-1) + Access to Practice tests + Exam Voucher: " + model.Name, Body);
            }
            catch (Exception)
            {


            }


        }
        #endregion


        #region RegAwsWeekEventFormIndia
        public ActionResult RegAwsWeekEventindiaForm(string country, int Id, string startDate, string endDate, string CName, string price, string Date)
        {
            var model = new AwsWeekEventIndiaModel();
            var CountryList = SelectHelper.ListCountry();
            var CountryId = CountryList.Where(x => x.Text.ToLower() == country.ToLower()).Select(x => x.Value).FirstOrDefault();
            if (!string.IsNullOrEmpty(CountryId))
            {
                model.CountryId = Convert.ToInt32(CountryId);
            }
            model.Country = country.ToLower();
            model.CourseId = Id;
            model.startDate = startDate;
            model.endDate = endDate;
            model.Date = Date;
            model.Price = price;
            model.CourseName = CName;

            return PartialView(@"~\Views\Comman\pv_RegAwsWeekEventIndia.cshtml", model);
        }

        [HttpPost]
        public ActionResult RegAwsWeekEventindiaForm(AwsWeekEventIndiaModel model)
        {

            if (ModelState.IsValid)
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

                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                int vid = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
                var Remark = model.Remark + " Date:" + model.Date;
                var _result = clsEnquiry.InsertEventIndiaIntoEnquery(model.Name, model.Email, model.Phone, Remark, model.CourseName, model.CourseId, Convert.ToDateTime(model.startDate), Convert.ToDateTime(model.endDate));
                if (_result.IsVerified)
                {
                    send_email_toinfo_AwsWeekEventIndia(model, pageurl);
                    TempData["PhonNo"] = model.Phone;
                    TempData["Name"] = model.Name;
                    return RedirectToAction("Thankyou", "Home");
                }
                else
                {
                    TempData["Error1"] = "1";
                    return RedirectToAction("Index", "Error");
                }
            }
            else
            {
                TempData["Error1"] = "1";
                return RedirectToAction("Index", "Error");

            }
        }

        public void send_email_toinfo_AwsWeekEventIndia(AwsWeekEventIndiaModel model, string pageurl)
        {
            try
            {
                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }

                    MailMessage mail = new MailMessage();

                    string Designation = "";
                    string Remark = "";

                    if (!string.IsNullOrEmpty(model.Designation))
                    {
                        Designation = "<br/>Current Work Role:- " + model.Designation;

                    }
                    if (!string.IsNullOrEmpty(model.Remark))
                    {
                        Remark = "<br/>Remark:- " + model.Remark;

                    }

                    mail.To = model.Email;
                    mail.Subject = "Enquiry for" + model.CourseName + " of AWS Week Event";
                    mail.Body = @"<html>
                                <body>
                                <br/>Your Details <br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                                    + @"<br/>Email:-" + model.Email
                                                         + @"<br/>Country:- " + textInfo1.ToTitleCase(model.Country)
                                                         + @"<br/>Contact Number:- " + model.Phone + Designation
                                                            + @"<br/>Course:- " + model.CourseName
                                                              + @"<br/>Price:- " + model.Price
                                                                + @"<br/>Date:- " + model.Date + Remark
                                                                 + @"<br/><br/>Url:- " + pageurl
                                                         + @"</body>
                                   </html>";

                    MailUtility.AwsWeekIndiaEventSendEmail(mail.To, mail.Subject, mail.Body);

                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        #endregion


        #region AWS Week Landing page
        public ActionResult RegAwsWeekEventForm(string country, int Id, string Date, string CName)
        {
            var model = new AwsWeekEventModel();
            var CountryList = SelectHelper.ListCountry();
            var CountryId = CountryList.Where(x => x.Text.ToLower() == country.ToLower()).Select(x => x.Value).FirstOrDefault();
            if (!string.IsNullOrEmpty(CountryId))
            {
                model.CountryId = Convert.ToInt32(CountryId);
            }
            model.Country = country.ToLower();
            model.CourseId = Id;
            model.Date = Date;
            model.CourseName = CName;

            return PartialView(@"~\Views\Comman\pv_RegAwsWeekEvent.cshtml", model);
        }

        [HttpPost]
        public ActionResult RegAwsWeekEventForm(AwsWeekEventModel model)
        {
            bool IsVefied = false;
            int SId = 0;
            if (ModelState.IsValid)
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

                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                int vid = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
                var Remark = model.Remark + " Date:" + model.Date;
                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, "", Remark, vid, 0, model.CourseId, model.CountryId, 0, false, IP, MacIp, 100);
                if (_result.IsVerified)
                {
                    send_email_toinfo_AwsWeekEvent(model, pageurl, _result.SId);
                    TempData["PhonNo"] = model.Phone;
                    TempData["Name"] = model.Name;
                    return RedirectToAction("Thankyou", "Home");
                }
                else
                {
                    TempData["Error1"] = "1";
                    return RedirectToAction("Index", "Error");
                }
            }
            else
            {
                TempData["Error1"] = "1";
                return RedirectToAction("Index", "Error");

            }
        }

        public void send_email_toinfo_AwsWeekEvent(AwsWeekEventModel model, string pageurl, int SId)
        {
            try
            {
                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }

                    MailMessage mail = new MailMessage();
                    string lointo = "";
                    string Designation = "";
                    string Remark = "";
                    if (SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:"
                                                + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                  + @"<br/>Login Id:- " + model.Email
                                                    + @"<br/>Password:- " + SId.ToString();
                    }
                    if (!string.IsNullOrEmpty(model.Designation))
                    {
                        Designation = "<br/>Current Work Role:- " + model.Designation;

                    }
                    if (!string.IsNullOrEmpty(model.Remark))
                    {
                        Remark = "<br/>Remark:- " + model.Remark;

                    }

                    mail.To = model.Email;
                    mail.Subject = "Enquiry for" + model.CourseName + " of AWS Week Event";
                    mail.Body = @"<html>
                                <body>
                                <br/>Your Details <br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                                    + @"<br/>Email:-" + model.Email
                                                         + @"<br/>Country:- " + textInfo1.ToTitleCase(model.Country)
                                                         + @"<br/>Contact Number:- " + model.Phone + Designation
                                                          + @"<br/>Country:- " + textInfo1.ToTitleCase(model.Country)
                                                            + @"<br/>Course:- " + model.CourseName
                                                              + @"<br/>Date:- " + model.Date + Remark
                                                                 + @"<br/><br/>Url:- " + pageurl + lointo
                                                         + @"</body>
                                   </html>";

                    MailUtility.AwsWeekEventSendEmail(mail.To, mail.Subject, mail.Body);

                }
                catch
                {

                }

            }
            catch
            {

            }

        }


        #endregion
        public async Task<ActionResult> GetYoutubeView(string vurl)
        {
            TempData["vurl"] = vurl;
            return PartialView("_pvyoutube");
        }

        #region BannerClickCount
        public async Task<ActionResult> AddBannerClickCount(int Id)
        {

            try
            {
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "AddBannerClickCount";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", Id);
                        cmd.Parameters.AddWithValue("@IPAdress", IP);
                        int i = cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {


            }
            return null;
        }
        #endregion

        #region TBT
        public ActionResult GetSearchTBTCourseModule(string prefix)
        {
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@prefix",prefix)
            };
            var result = Utility.clsExecuteReader<SearchTBTCourseModuleModel>.ExecuteReaderList("proc_SearchTBTCourseModule", param);
            return Json(result, JsonRequestBehavior.AllowGet);


        }
        [AjaxChildActionOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BottomEnquiry(TBTEnquireModel model)
        {
            bool IsVerified = true;
            int id = 0;
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
            if (ModelState.IsValid)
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

                int CityId = model.CityId;
                String City = model.City;

                if (model.CountryId != 93)
                {
                    CityId = 0;
                    City = "";
                }


                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session; ;//GetCurrentUrl();
                string Remark = model.Remark + " Topic: " + model.Topic;
                var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, Remark, 0, 0, 0, model.CountryId, CityId, model.IsCallBack, IP, MacIp, model.FormId);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.TBTSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, model.IsCallBack, id, model.Topic);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                return RedirectToAction("Thankyou", "Home");

            }
            else
            {
                return RedirectToAction("Index", "Error");
            }


        }
        #endregion

        #region InfoGCLReference

        public ActionResult InfoGCLReference(string ReferenceNumber, string GCLId)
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
                gclid_Session = Session["gclid"].ToString();
            }
            /*var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') +","+ gclid_Session + gclid;*///GetCurrentUrl();
            var pageurl = gclid_Session + gclid;
            //clsEnquiry.InfoGCLReference(ReferenceNumber, GCLId);
            clsEnquiry.InfoGCLReference(ReferenceNumber, pageurl);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public ActionResult WhatsappReference(string ReferenceNumber)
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
                gclid_Session = Session["gclid"].ToString();
            }

            if (Session["gclid"] == null)
            {
                if (Session["IsNotGclid"] != null)
                {
                    gclid = gclid + " , " + Convert.ToString(Session["IsNotGclid"]);
                }
            }
            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid_Session + gclid;
            clsEnquiry.WhatsappReference(ReferenceNumber, pageurl);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public ActionResult FAQClickTrack(int PageId, string PageType, int PageTypeId, string FAQId)
        {
            string country = SelectHelper.GetCountryName();
            clsEnquiry.FAQClickTrack(PageId, PageType, PageTypeId, FAQId, IP, country, "", "");
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AutoFAQClickTrack(FAQTrackModel _model)
        {
            string country = SelectHelper.GetCountryName();
            clsEnquiry.FAQClickTrack(_model.PageId, _model.PageType, _model.PageTypeId, _model.FAQId, IP, country, _model.Question, _model.Answer, _model.FAQType);
            return Json(true, JsonRequestBehavior.AllowGet);
        }


        public ActionResult AzureWhatsappReference(string ReferenceNumber)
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
                gclid_Session = Session["gclid"].ToString();
            }
            var pageurl = gclid_Session + gclid;
            clsEnquiry.AzureWhatsappReference(ReferenceNumber, pageurl);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion



        #region NewsLetter

        public ActionResult NewsLetter(NewsletterModel model)
        {
            bool IsStatus = false;
            if (ModelState.IsValid)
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

                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                var country = SelectHelper.GetCountryName();
                var _result = clsEnquiry.InsertIntoEnquiryNewsLetter(model.Email, country, pageurl, IP);
                ModelState.Clear();
                IsStatus = _result.IsVerified;
                if (_result.IsVerified)
                {

                    // return RedirectToAction("Thankyou", "Home");
                }
                else
                {
                    TempData["Error1"] = "1";
                    // return RedirectToAction("Index", "Error");
                }
            }
            else
            {

                TempData["Error1"] = "1";
                //  return RedirectToAction("Index", "Error");

            }
            return Json(IsStatus, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region WebRegForm
        [AjaxChildActionOnly]
        [HttpPost]
        public ActionResult KokoWebRegForm(string country, int WebId)
        {
            var model = new WebinarModel();

            var CountryList = SelectHelper.ListCountry();
            var CountryId = CountryList.Where(x => x.Text.ToLower() == country.ToLower()).Select(x => x.Value).FirstOrDefault();
            if (!string.IsNullOrEmpty(CountryId))
            {

                model.CountryId = Convert.ToInt32(CountryId);
            }
            model.CountryName = country.ToLower();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.Id, x.TimeZoneAbbreviation }).ToList();
            model.ddlTimeZone = new SelectList(TimeZoneList, "Id", "TimeZoneAbbreviation");
            model.ZoneId = Zone.ZoneById;
            model.Id = WebId;

            return PartialView("pvwebinorKOKORegistraion", model);
        }

        [AjaxChildActionOnly]
        [HttpPost]
        public ActionResult WebMoreDetails(string country, int WebId)
        {
            var model = new WebinarModel();

            var CountryList = SelectHelper.ListCountry();
            var CountryId = CountryList.Where(x => x.Text.ToLower() == country.ToLower()).Select(x => x.Value).FirstOrDefault();
            if (!string.IsNullOrEmpty(CountryId))
            {

                model.CountryId = Convert.ToInt32(CountryId);
            }

            model.Id = WebId;

            return PartialView(@"~\Views\Home\Partial\pvwebinarMoredetails.cshtml", model);
        }

        [AjaxChildActionOnly]
        [HttpPost]
        [CaptchaValidator(
           ErrorMessage = "Invalid input captcha.",
           RequiredMessage = "The captcha field is required.")]
        public ActionResult KokoWebReg(WebinarModel model, bool captchaValid)
        {
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }

            if (ModelState.IsValid)
            {
                if (captchaValid)
                {

                    int CityId = model.CityId;
                    String City = model.City;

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
                    if (model.CountryId != 93)
                    {
                        CityId = 0;
                        City = "";
                    }
                    var pageurl = Request.UrlReferrer.ToString();//.TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();

                    #region SendEmail
                    var studentDetaisl = UnitOfWork.KoenigDB.MST_STUDENTDETAILS.Where(x => x.Email == model.Email).FirstOrDefault();
                    if (studentDetaisl != null)
                    {
                        var Wr = UnitOfWork.KoenigDB.WebinarRegistrations.Where(x => x.ClientID == studentDetaisl.StdId && x.WebinarID == model.Id).FirstOrDefault();
                        if (Wr == null)
                        {

                            model.STId = clsEnquiry.InsertIntoWebinar((int)studentDetaisl.StdId, model.Email, model.Name, model.Phone, model.CountryName, model.CountryId, pageurl, model.City, model.Remark, model.CityId, model.Id, model.Source);
                            send_webinar_Koko_email_toinfo(model);
                        }
                        else
                        {
                            return Json(new { IsStatus = false, Message = "Already registered in webinar!" }, JsonRequestBehavior.AllowGet);
                        }

                    }
                    else
                    {

                        model.STId = clsEnquiry.InsertIntoWebinar(0, model.Email, model.Name, model.Phone, model.CountryName, model.CountryId, pageurl, model.City, model.Remark, model.CityId, model.Id, model.Source);
                        send_webinar_Koko_email_toinfo(model);

                    }

                    #endregion
                    TempData["WebSuccess"] = "success";
                    TempData["Name"] = model.Name;
                    TempData["WebinarRegistration"] = model;
                    return Json(new { IsStatus = true, Message = "success" }, JsonRequestBehavior.AllowGet);
                }
                else
                {

                    return Json(new { IsStatus = false, Message = "Error: captcha is not valid." }, JsonRequestBehavior.AllowGet);
                }

            }
            return Json(new { IsStatus = false, Message = "Error: captcha is required." }, JsonRequestBehavior.AllowGet);

        }
        [NonAction]
        public void send_webinar_Koko_email_toinfo(WebinarModel model)
        {

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                string lointo = "";

                if (model.STId > 0)
                {
                    lointo = @"<br/><br/><br/>Please Log into LET (Learning Enhancement Tool), for meeting link for the webinar:"
                                            + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                              + @"<br/>Login Id:- " + model.Email
                                                + @"<br/>Password:- " + model.STId.ToString();
                }

                var webinarDetails = UnitOfWork.KoenigDB.WebinarTables.Where(x => x.WebinarID == model.Id).FirstOrDefault();
                if (webinarDetails != null)
                {
                    var Convertdatetime = GetConvertedTime(webinarDetails.Date.GetValueOrDefault(), webinarDetails.Time, webinarDetails.TimeZone, model.CountryName);
                    var Convertime = Convert.ToDateTime(Convertdatetime.Time);
                    if (!string.IsNullOrEmpty(webinarDetails.WebinarUrl))
                    {
                        string _dur = string.Empty;
                        if (webinarDetails.Duration > 10)
                        {
                            _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                        }
                        else
                        {
                            if (webinarDetails.Duration == 1)
                            {
                                _dur = Convert.ToString(Convert.ToInt32(webinarDetails.Duration)) + " Hour";
                            }
                            else
                            {

                                _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                            }

                        }


                        MailMessage mail = new MailMessage();
                        TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                        mail.To = model.Email;
                        //mail.Cc = "info@koenig-solutions.com";
                        mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                        mail.From = "info@koenig-solutions.com";
                        mail.Subject = "Koko Session Registration";
                        mail.Body = @"<html>
                                <body>
                                <br/><br/>Dear " + textInfo1.ToTitleCase(model.Name)
                                        + "<br/><br/>Thanks for the registration in the following koko session."
                                        + "<br/><br/>Title : " + textInfo1.ToTitleCase(webinarDetails.Topic)
                                        + "<br/><br/>Date : " + Convertime.ToString("dd MMM yyyy")
                                        + "<br/><br/>Time : " + Convertime.ToString("hh:mm tt") + " " + Convertdatetime.TimeZone
                                        + "<br/><br/>Duration : " + _dur
                                        + "<br/><br/>Country : " + model.CountryName
                                        //+ "<br/><br/>Webinar Link : <a href=" + webinarDetails.WebinarUrl + ">Webinar Link</a>"
                                        + "<br/><br/><a href=" + webinarDetails.WebinarUrl + ">Add to Calendar</a>"
                                           //+ "<br/><br/>The webinar is limited to max 100 attendant on first -come first-served basis."
                                           //+ "<br/><br/>Hoping to see you at the webinar. "
                                           + lointo
                                           + "<br/><br/>Looking forward to see you at the koko session. "
                                          + "<br/><br/>Thanks & Regards"
                                          + "<br/>Koenig Solutions"
                                      + @"</body>
                                   </html>";
                        mail.BodyFormat = MailFormat.Html;
                        // SmtpMail.Send(mail);
                        MailUtility.WebinarEmail(mail.To, mail.Subject, mail.Body);

                        var i = UnitOfWork.KoenigDB.WebSiteUpdateEmailStatus(null, mail.Body, mail.Subject, mail.To, mail.From, mail.Cc, mail.Bcc, "Website", "", 2149);
                    }
                    else
                    {

                        string _dur = string.Empty;
                        if (webinarDetails.Duration > 10)
                        {
                            _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                        }
                        else
                        {
                            if (webinarDetails.Duration == 1)
                            {
                                _dur = Convert.ToString(Convert.ToInt32(webinarDetails.Duration)) + " Hour";
                            }
                            else
                            {

                                _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
                            }


                        }

                        MailMessage mail = new MailMessage();
                        TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                        mail.To = model.Email;
                        //mail.Cc = "info@koenig-solutions.com";
                        mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                        mail.From = "info@koenig-solutions.com";
                        mail.Subject = "Koko Session Registration";
                        mail.Body = @"<html>
                                <body>
                                <br/><br/>Dear " + textInfo1.ToTitleCase(model.Name)
                                        + "<br/><br/>Thanks for the registration in the following koko session."
                                        + "<br/><br/>Title : " + textInfo1.ToTitleCase(webinarDetails.Topic)
                                        + "<br/><br/>Date : " + Convertime.ToString("dd MMM yyyy")
                                        + "<br/><br/>Time : " + Convertime.ToString("hh:mm tt") + " " + Convertdatetime.TimeZone
                                         + "<br/><br/>Duration : " + _dur
                                         + "<br/><br/>Country : " + model.CountryName
                                         //+ "<br/><br/>The webinar is limited to max 100 attendant on first -come first-served basis."
                                         // + "<br/><br/>Hoping to see you at the webinar. "
                                         + lointo
                                         + "<br/><br/>Looking forward to see you at the koko session. "
                                          + "<br/><br/>Thanks & Regards"
                                          + "<br/>Koenig Solutions"
                                      + @"</body>
                                   </html>";
                        mail.BodyFormat = MailFormat.Html;
                        //SmtpMail.Send(mail);
                        MailUtility.WebinarEmail(mail.To, mail.Subject, mail.Body);
                        var i = UnitOfWork.KoenigDB.WebSiteUpdateEmailStatus(null, mail.Body, mail.Subject, mail.To, mail.From, mail.Cc, mail.Bcc, "Website", "", 2149);
                    }
                }
            }
            catch
            {

            }
        }

        #endregion

        #region ultrafasttrack
        public ActionResult getUltraFastTrackEnquery(int CourseId, string CourseName, int VendorId, string Country)
        {
            UltraFastEnquireModel model = new UltraFastEnquireModel();
            model.CourseId = CourseId;
            model.CourseName = CourseName;
            model.VendorId = VendorId;
            model.Country = Country;
            return PartialView("pv_UltraFastTrackEnquery", model);

        }
        [AjaxChildActionOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CaptchaValidator(
        ErrorMessage = "Invalid input captcha.",
        RequiredMessage = "The captcha field is required.")]
        public ActionResult PostUltraFastTrackEnquery(UltraFastEnquireModel model, bool captchaValid = true)
        {
            bool IsVerified = true;
            int id = 0;
            if (!captchaValid)
            {
                TempData["Message"] = "Error: captcha is not verifed";
                return RedirectToAction("Index", "Error");
            }
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
            if (ModelState.IsValid)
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


                string fee = "";
                string _fee = "";
                if (string.IsNullOrEmpty(model.RequestType))
                {
                    model.RequestType = "Ultra-Fast Track";
                }

                if (!string.IsNullOrEmpty(model.Amount))
                {
                    fee = model.Currency + " " + model.Amount;
                    _fee = " " + model.RequestType + " Fee Only: " + fee;
                }

                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session; //GetCurrentUrl();
                string Remark = model.Remark + _fee;
                var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, "", Remark, 0, 0, 0, model.CountryId, 0, false, IP, MacIp, 555);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {

                        SelectHelper.UltraFastSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.CourseName, model.Remark, id, fee, model.RequestType);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                return RedirectToAction("Thankyou", "Home");

            }
            else
            {
                return RedirectToAction("Index", "Error");
            }


        }
        #endregion

        #region MyRegion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PostMSBusinessEnquery(MSBizEnquireModel model)
        {
            bool IsVerified = true;
            int id = 0;
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
            if (ModelState.IsValid)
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




                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;
                //model.Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault();
                string Remark = model.Remark;// + ", CompanyName:" + model.CompanyName+" ,TrackName"+model.TrackName;                
                var a = clsEnquiry.InsertMicrosoftBusinessApplication(model.Name, model.Email, model.Phone, model.Country, model.CompanyName, model.TrackName, Remark);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.MSBusinessSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.CompanyName, model.TrackName, model.Remark, id);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                return RedirectToAction("Thankyou", "Home");

            }
            else
            {
                return RedirectToAction("Index", "Error");
            }


        }
        #endregion

        #region Fee On Request
        public ActionResult getFeeOnRequestEnquery(int CourseId, string CourseName, int VendorId, string Country)
        {
            FeeOnRequestEnquireModel model = new FeeOnRequestEnquireModel();
            model.CourseId = CourseId;
            model.CourseName = CourseName;
            model.VendorId = VendorId;
            model.Country = Country;
            return PartialView("pv_FeeOnRequestEnquery", model);

        }
        [AjaxChildActionOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PostFeeOnRequestEnquery(FeeOnRequestEnquireModel model)
        {
            bool IsVerified = true;
            int id = 0;
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
            if (ModelState.IsValid)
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




                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session; ;//GetCurrentUrl();
                string Remark = model.Remark;
                var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, "", Remark, 0, 0, 0, model.CountryId, 0, false, IP, MacIp, 555);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.FeeOnRequestSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.CourseName, model.Remark, id, model.VendorName);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                return RedirectToAction("Thankyou", "Home");

            }
            else
            {
                return RedirectToAction("Index", "Error");
            }


        }
        #endregion


        #region Fee On Request
        public ActionResult getDateOnRequestEnquery(int CourseId, string CourseName, int VendorId, string Country)
        {
            DateOnRequestEnquireModel model = new DateOnRequestEnquireModel();
            model.CourseId = CourseId;
            model.CourseName = CourseName;
            model.VendorId = VendorId;
            model.Country = Country;
            return PartialView("pv_DateOnRequestEnquery", model);

        }
        [AjaxChildActionOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CaptchaValidator(
        ErrorMessage = "Invalid input captcha.",
        RequiredMessage = "The captcha field is required.")]
        public ActionResult PostDateOnRequestEnquery(DateOnRequestEnquireModel model, bool captchaValid = true)
        {
            bool IsVerified = true;
            int id = 0;
            if (!captchaValid)
            {
                TempData["Message"] = "Error: captcha is not verifed";
                return RedirectToAction("Index", "Error");
            }
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
            if (ModelState.IsValid)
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




                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session; ;//GetCurrentUrl();
                string Remark = model.Remark + " Requested Date :" + model.RequestDate;
                var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, "", Remark, 0, 0, 0, model.CountryId, 0, false, IP, MacIp, 555);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.DateOnRequestSendEnqurymail(pageurl, model.RequestDate, model.Name, model.Email, model.Phone, model.Country, model.CourseName, model.Remark, id, model.VendorName);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                return RedirectToAction("Thankyou", "Home");

            }
            else
            {
                return RedirectToAction("Index", "Error");
            }


        }
        #endregion


        #region EOFY
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PostRegOfferEventForm(AwsEOFYModel model)
        {
            bool IsVerified = true;
            int id = 0;

            if (ModelState.IsValid)
            {




                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                string Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault();
                string Remark = model.Remark;
                var a = clsEnquiry.InsertEOFYData(model.Name, model.Email, model.Phone, Country, model.Offer, Remark);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.EOFYSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.Offer, model.Remark);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                //return RedirectToAction("Thankyou", "Home");
                return Redirect("/eofy-aws-offer/thanks");
            }
            else
            {
                return RedirectToAction("Index", "Error");
            }


        }
        [HttpGet, Route("eofy-aws-offer/thanks")]
        public ActionResult Thanks()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PostAWSWinterRegOfferEvent(AwsEOFYModel model)
        {
            bool IsVerified = true;
            int id = 0;

            if (ModelState.IsValid)
            {




                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                string Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault();
                string Remark = model.Remark;
                var a = clsEnquiry.Insertawswinterpricefreeze(model.Name, model.Email, model.Phone, Country, model.Offer, Remark);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.awswinterpricefreezeEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.Offer, model.Remark);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                //return RedirectToAction("Thankyou", "Home");
                return Redirect("/aws-winter-price-freeze/thanks");
            }
            else
            {
                return RedirectToAction("Index", "Error");
            }


        }
        [HttpGet, Route("aws-winter-price-freeze/thanks")]
        public ActionResult Thank()
        {
            return View("Thanks");
        }

        public ActionResult getEOFYFormEnquery(int Id, string Country)
        {
            EOFYModel model = new EOFYModel();
            model.Id = Id;
            model.Country = Country;
            return PartialView("pv_EOFYForm", model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PostRegEOFYForm(EOFYModel model)
        {
            bool IsVerified = true;
            int id = 0;

            if (ModelState.IsValid)
            {
                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                // string Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault();
                string Remark = model.Remark;
                var a = clsEnquiry.InsertEOFY(model.Id, model.Name, model.Email, model.Phone, model.Country, Remark);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.EOFYSendmail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.Remark);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                //return RedirectToAction("Thankyou", "Home");
                return Redirect("/eofy/thanks");
            }
            else
            {
                return RedirectToAction("Index", "Error");
            }


        }

        [HttpGet, Route("eofy/thanks")]
        public ActionResult EofyThanks()
        {
            return View("Thanks");
        }
        #endregion

        #region SearchQubitsResult

        public ActionResult SearchQubitsResult(string prefix)
        {
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@SearchText",prefix)
            };

            List<Proc_SearchQubits_Result> list = new List<Proc_SearchQubits_Result>();
            list = Utility.clsExecuteReader<Proc_SearchQubits_Result>.ExecuteReaderList("Proc_SearchQubits", param);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public ActionResult InsertSearchTrack(string tag = "", int? SelectType = 0, int? type = 0, int? QuestionId = 0)
        {
            clsEnquiry.InsertSearchTrack(tag, SelectType ?? 0, type ?? 0, QuestionId ?? 0, IP);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetSearchQubitsResult(string prefix, int PageIndex)
        {
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@SearchText",prefix),
                          new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex)
            };

            List<Proc_SearchQubits_Result> list = new List<Proc_SearchQubits_Result>();
            var _list = Utility.clsExecuteReader<Proc_SearchQubits_Result>.ExecuteReaderList("Proc_SearchQubits", param);
            if (_list != null && _list.Count > 0)
            {
                list = _list.Select(q1 => new Proc_SearchQubits_Result
                {

                    QuesId = q1.QuesId,
                    Question = q1.Question,
                    Ans1 = q1.Ans1,
                    Ans2 = q1.Ans2,
                    Ans3 = q1.Ans3,
                    Ans4 = q1.Ans4,
                    Ans5 = q1.Ans5,
                    Tag1 = q1.Tag1,
                    Tag2 = q1.Tag2,
                    Tag3 = q1.Tag3,
                    Tag4 = q1.Tag4,
                    Tag5 = q1.Tag5,
                    CourseList = string.IsNullOrEmpty(q1.CourseDetail) ? new List<Proc_SearchQubitsCourseDetail_Result>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<Proc_SearchQubitsCourseDetail_Result>>(q1.CourseDetail)

                }).ToList();

                //list = _list;
            }
            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = list.Count() > 0 ? false : true;
            jsonmodel.HTMLString = renderPartialViewtostring("Qubits_Search_row", list);
            return Json(jsonmodel, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetSearchQuizResult(string prefix, int PageIndex, string searchKey)
        {
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Url",prefix),
                          new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex),
                          new System.Data.SqlClient.SqlParameter("@SearchKey",searchKey)
            };

            List<Proc_SearchQubits_Result> list = new List<Proc_SearchQubits_Result>();
            var _list = Utility.clsExecuteReader<Proc_SearchQubits_Result>.ExecuteReaderList("Proc_SearchQuiz", param);
            if (_list != null && _list.Count > 0)
            {
                list = _list;
            }
            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = list.Count() > 0 ? false : true;
            jsonmodel.HTMLString = renderPartialViewtostring("Qubits_Search_row", list);
            return Json(jsonmodel, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AllowAWS(string country)
        {
            bool IsStatus = true;
            if (UnitOfWork.KoenigDB.tblAllowAWSPages.Where(x => x.CountryName == country).Any())
            {
                IsStatus = false;
            }
            else
            {
                IsStatus = true;
            }

            return Json(IsStatus, JsonRequestBehavior.AllowGet);
        }
        public ActionResult TrackMenuclick(int CourseId, int Type)
        {
            clsEnquiry.InsertMenuTrack(CourseId, Type, IP);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region ILT Fee On Request
        public ActionResult getILTFeeRequestEnquery(int CourseId, string CourseName, int VendorId, string Country)
        {
            ILTFeeOnRequestEnquireModel model = new ILTFeeOnRequestEnquireModel();
            model.CourseId = CourseId;
            model.CourseName = CourseName;
            model.VendorId = VendorId;
            model.Country = Country;
            return PartialView("pv_ILTFeeRequestEnquery", model);

        }
        [AjaxChildActionOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PostILTFeeRequestEnquery(ILTFeeOnRequestEnquireModel model)
        {
            bool IsVerified = true;
            int id = 0;
            //if (model.CountryId != 93)
            //{
            //    this.ModelState.Remove("CityId");
            //}
            this.ModelState.Remove("CityId");
            if (ModelState.IsValid)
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


                string Remark = "";
                model.Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault();
                //model.City = SelectHelper.ListCity().Where(x => x.Value == model.CityId.ToString()).Select(x => x.Text).FirstOrDefault();
                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session; ;//GetCurrentUrl();
                Remark = model.Remark + "ILT Fee Request";
                if (model.IsTravel)
                {
                    Remark = Remark + " I am willing to travel to an alternate city for the training.";
                }
                else
                {
                    Remark = Remark + " Customer not willing to travel to an alternate city.";

                }

                var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, "", Remark, 0, 0, 0, model.CountryId, model.CityId, false, IP, MacIp, 555);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.ILTFeeRequestSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, model.CourseName, model.Remark, id, model.City, model.IsTravel, model.VendorName);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                return RedirectToAction("Thankyou", "Home");

            }
            else
            {
                return RedirectToAction("Index", "Error");
            }


        }
        #endregion

        #region ILT Fee On Request
        public ActionResult GetIntoxicatingFB(int index)
        {
            List<IntoxicatingFBModel> model = new List<IntoxicatingFBModel>();
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@index",index)
            };
            model = Utility.clsExecuteReader<IntoxicatingFBModel>.ExecuteReaderList("proc_GetIntoxicatingFB", param);
            return PartialView("pv_Intoxicating", model);

        }

        #endregion
        #region ILT Fee On Request
        [HttpPost]
        public ActionResult CondidateRegister(EEDSModel model)
        {
            string str1 = string.Empty;
            string str4 = string.Empty;
            if (this.ModelState.IsValid)
            {
                string str2 = string.Empty;
                if (model.Resume != null && model.Resume.ContentLength > 0)
                {
                    Path.GetFileName(model.Resume.FileName);
                    string extension = Path.GetExtension(model.Resume.FileName);
                    string str3 = string.Empty;
                    if (!string.IsNullOrEmpty(model.Name))
                        str3 = model.Name.Replace(" ", "");
                    str1 = str3 + DateTime.Now.ToString("dd_MM") + extension;
                    str4 = Path.Combine(this.Server.MapPath("~/CourseContent/EEdsCandidateResume/"), str1);

                    if (!System.IO.File.Exists(str4))
                        model.Resume.SaveAs(str4);

                }
                try
                {
                    var pageurl = Request.UrlReferrer.ToString();
                    var result = clsEnquiry.InsertEEDSHiring(model.Name, model.Email, model.Phone, model.Country, model.City, model.QualificationSkills, str1, model.BatchNo, pageurl);
                    SendCondidateRegisterEmail(model, str4,result.SId);
                }
                catch (Exception)
                {


                }

            }
            return Redirect("/eeds/thanks");
        }
        [HttpGet, Route("eeds/thanks")]
        public ActionResult EedsThank()
        {
            return View("Thanks");
        }
        [NonAction]
        public void SendCondidateRegisterEmail(EEDSModel vm, string FileName,int Pass)
        {
            string empty = string.Empty;
            string name = vm.Name;
            string email = vm.Email;
            string country = vm.Country;
            string city = vm.City;
            string phone = vm.Phone;
            string qualification = vm.QualificationSkills;
            string BatchNo = vm.BatchNo;
            string let = "";
            if (Pass > 0)
            {

                let = let + "<tr><td colspan='2'><font class=td1>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:</font></td></tr>";
                let = let + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                let = let + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
                let = let + "<td><font class=td2><div align=justify>" + email + "</div></font></td></tr>";
                let = let + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
                let = let + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }
            string str = empty + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>" + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>"
                + "<tr><td width='35%'><font class=td1>Name</font></td>" + "<td><font class=td2><div align=justify>" + name + "</div></font></td></tr>"
                + "<tr><td width='35%'><font class=td1>Email</font></td>" + "<td><font class=td2><div align=justify>" + email + "</div></font></td></tr>"
                + "<tr><td width='35%'><font class=td1>Phone</font></td>" + "<td><font class=td2><div align=justify>" + phone + "</div></font></td></tr>"
                + "<tr><td width='35%'><font class=td1>Country</font></td>" + "<td><font class=td2><div align=justify>" + country + "</div></font></td></tr>"
                + "<tr><td width='35%'><font class=td1>City</font></td>" + "<td><font class=td2><div align=justify>" + city + "</div></font></td></tr>"
                + "<tr><td width='35%'><font class=td1>Skills</font></td>"
                + "<td><font class=td2><div align=justify>" + qualification + "</div></font></td></tr>"
                + "<tr><td width='35%'><font class=td1>BatchNo</font></td>"
                + "<td><font class=td2><div align=justify>" + vm.BatchNo + "</div></font></td></tr>" + "<tr><td colspan=2>&nbsp;</td></tr>"+ let
                + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {

                MailUtility.SendCondidateRegisterEmail(email, "Registration for " + vm.BatchNo, str, FileName);
            }
            catch
            {
            }

        }

        #endregion

        
        public ActionResult GettechnicalCourseListPage(int PageIndex, string SearchText)
        {
            List<TechnicalQuestionsAnswersMedel> model = new List<TechnicalQuestionsAnswersMedel>();
            try
            {
                System.Data.SqlClient.SqlParameter[] param = {

                          new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex),
                           new System.Data.SqlClient.SqlParameter("@SearchText",SearchText)
            };


                var _list = Utility.clsExecuteReader<TechnicalQuestionsAnswersMedel>.ExecuteReaderList("proc_GetTechnicalQuestionsAnswers", param);
                if (_list != null && _list.Count > 0)
                {
                    model = _list;
                }
            }
            catch (Exception ex)
            {


            }

            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = model.Count() > 0 ? false : true;
            jsonmodel.HTMLString = renderPartialViewtostring("TechnicalQuestionsAnswers_Result_row", model);
            return Json(jsonmodel, JsonRequestBehavior.AllowGet);

        }
        public ActionResult GetILTCity(string country)
        {
            string ContinentName = SelectHelper.GetContinentNamebyquery(country);
            if (ContinentName.ToLower().Contains("Middle East".ToLower()) || ContinentName.ToLower().Contains("africa".ToLower()))
            {

                var list = new List<SelectListItem>    {
                                            new SelectListItem{ Text="Dubai", Value = "Dubai" },
                                        new SelectListItem{ Text="Delhi", Value = "Delhi" },
                                        new SelectListItem{ Text="Goa", Value = "Goa" },
                                        new SelectListItem{ Text="Bangalore", Value = "Bangalore" },
                                        new SelectListItem{ Text="Chennai", Value = "Chennai" },
                                        new SelectListItem{ Text="London", Value = "London" },
                                        new SelectListItem{ Text="New York", Value = "New York" },
                                        new SelectListItem{ Text="Singapore", Value = "Singapore" },
                                        new SelectListItem{ Text="Sydney", Value = "Sydney" }
                                    };
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            else if (country.ToLower() == "united kingdom")
            {

                var list = new List<SelectListItem>    {
                                           new SelectListItem{ Text="Dubai", Value = "Dubai" },
                                        new SelectListItem{ Text="Delhi", Value = "Delhi" },
                                        new SelectListItem{ Text="Goa", Value = "Goa" },
                                        new SelectListItem{ Text="Bangalore", Value = "Bangalore" },
                                        new SelectListItem{ Text="Chennai", Value = "Chennai" },
                                        new SelectListItem{ Text="New York", Value = "New York" },
                                        new SelectListItem{ Text="Singapore", Value = "Singapore" },
                                        new SelectListItem{ Text="Sydney", Value = "Sydney" },
                                    };
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            else if (country.ToLower() == "united states")
            {

                var list = new List<SelectListItem>    {
                                         new SelectListItem{ Text="Dubai", Value = "Dubai" },
                                       new SelectListItem{ Text="Delhi", Value = "Delhi" },
                                       new SelectListItem{ Text="Goa", Value = "Goa" },
                                       new SelectListItem{ Text="Bangalore", Value = "Bangalore" },
                                       new SelectListItem{ Text="Chennai", Value = "Chennai" },
                                       new SelectListItem{ Text="London", Value = "London" },
                                       new SelectListItem{ Text="Singapore", Value = "Singapore" },
                                       new SelectListItem{ Text="Sydney", Value = "Sydney" },
                                    };
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            else if (country.ToLower() == "singapore")
            {

                var list = new List<SelectListItem>    {
                                         new SelectListItem{ Text="Dubai", Value = "Dubai" },
                                        new SelectListItem{ Text="Delhi", Value = "Delhi" },
                                        new SelectListItem{ Text="Goa", Value = "Goa" },
                                        new SelectListItem{ Text="Bangalore", Value = "Bangalore" },
                                        new SelectListItem{ Text="Chennai", Value = "Chennai" },
                                        new SelectListItem{ Text="London", Value = "London" },
                                        new SelectListItem{ Text="New York", Value = "New York" },
                                        new SelectListItem{ Text="Sydney", Value = "Sydney" },
                                    };
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            else if (country.ToLower() == "australia")
            {

                var list = new List<SelectListItem>    {
                                         new SelectListItem{ Text="Dubai", Value = "Dubai" },
                                        new SelectListItem{ Text="Delhi", Value = "Delhi" },
                                        new SelectListItem{ Text="Goa", Value = "Goa" },
                                        new SelectListItem{ Text="Bangalore", Value = "Bangalore" },
                                        new SelectListItem{ Text="Chennai", Value = "Chennai" },
                                        new SelectListItem{ Text="London", Value = "London" },
                                        new SelectListItem{ Text="New York", Value = "New York" },
                                        new SelectListItem{ Text="Sydney", Value = "Sydney" },
                                    };
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var list = new List<SelectListItem>    {
                                          new SelectListItem{ Text="Dubai", Value = "Dubai" },
                                      new SelectListItem{ Text="Delhi", Value = "Delhi" },
                                      new SelectListItem{ Text="Goa", Value = "Goa" },
                                      new SelectListItem{ Text="Bangalore", Value = "Bangalore" },
                                      new SelectListItem{ Text="Chennai", Value = "Chennai" },
                                      new SelectListItem{ Text="London", Value = "London" },
                                      new SelectListItem{ Text="New York", Value = "New York" },
                                      new SelectListItem{ Text="Singapore", Value = "Singapore" },
                                      new SelectListItem{ Text="Sydney", Value = "Sydney" }
                                    };
                return Json(list, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult PostWebPayment(WebPaymentModel model)
        {
            //var Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault().ToString();

            if (model.Paymentstatus == "succeeded")
            {
                try
                {
                    TempData["TransactionId"] = model.Paymentid;
                    TempData["OrderValue"] = "10";
                    string city = SelectHelper.ListCity().Where(x => x.Value == model.CityId.ToString()).Select(x => x.Text).FirstOrDefault();
                    SelectHelper.WebPaymentEmail(model.Name, model.Email, model.Phone, model.Country, city);
                    tblPaymentTransaction _tblPaymentTransaction = new tblPaymentTransaction();
                    // _tblPaymentTransaction.EnqueryId = _result.Id;
                    _tblPaymentTransaction.KsOrderId = model.OrderId;
                    _tblPaymentTransaction.RazorOrStripOrderId = model.Order_Id;
                    _tblPaymentTransaction.PaymentSorce = "RazorePay";
                    _tblPaymentTransaction.PaymentStatus = "Completed";
                    _tblPaymentTransaction.EmailId = model.Email;
                    _tblPaymentTransaction.CreatedOn = DateTime.Now;
                    UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
                    UnitOfWork.KoenigDB.SaveChanges();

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
            TempData["Email"] = model.Email;
            return RedirectToAction("Details", "Course", new { courseUrl = "thank-you-for-payment" });
        }

        #region EnquireNow   

        [HttpGet]
        public ActionResult GroupTrainigEnquire(int courseId, string country, string type, string TrainingType, string ChangeCurrency = "", int Duration = 0)
        {
            country = country.Replace("_", " ");
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();
            GroupTrainingBuyNowModel model = new GroupTrainingBuyNowModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
            model.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
            model.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);
            int VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == courseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
            model = new GroupTrainingBuyNowModel()
            {
                CourseId = courseId,
                CourseName = vm.cname,
                Country = country,
                CourseURL = vm.CourseURL,
                TrainingType = TrainingType,
                UploadFilePath = vm.UploadFilePath,
                Type = type,
                TimeZone = Zone.StandardName,
                CountryId = CountryList.Where(x => x.CountryName.ToLower() == country.ToLower()).Select(x => x.CountryId).FirstOrDefault(),
                ddlTimeZone = model.ddlTimeZone,
                ddlCountry = model.ddlCountry,
                ZoneId = Zone.ZoneById,
                Duration = Duration,
                VendorId = VendorId,
            };
            return PartialView("pvGroupTrainigEnquire", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CaptchaValidator(
        ErrorMessage = "Invalid input captcha.",
        RequiredMessage = "The captcha field is required.")]
        public ActionResult PostGroupTrainingEnquire(GroupTrainingBuyNowModel model, bool captchaValid = true)
        {

            String country = "india";
            String City = null;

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

            if (!captchaValid)
            {
                TempData["Message"] = "Error: captcha is not verifed";
                return RedirectToAction("Index", "Error");
            }

            #region Empltement_New_Changes

            if (model.Country != null)
                country = model.Country;
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = model.City;
            }



            #endregion


            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
            //if (ModelState.IsValid)
            //{
            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
            string remark = "";
            remark = remark + "Date:-" + model.DateRange;
            if (model.IsPaymentEmployer)
            {
                remark = remark + ", I want to pay " + model.ChangeCurency + " " + model.PaymentEmployerAmount + " to block my seat. Remaining will be paid later.";
            }
            if (!string.IsNullOrEmpty(model.ParticipantName) && !string.IsNullOrEmpty(model.ParticipantEmail))
            {
                remark = remark + " Participant Name :" + model.ParticipantName + " Participant Email :" + model.ParticipantEmail;
            }


            var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
            var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, City, remark, VendorId, null, model.CourseId, model.CountryId, model.CityId, false, IP, (MacIp + "_AR"), model.FormId);
            if (_result.IsVerified)
            {


                TempData["Name"] = model.Name;
                Session["Schedule"] = model;
                Session["country"] = country;
                Session["City"] = City;
                Session["pageurl"] = pageurl;
                pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                MailUtility.send_Mail_GroupTrainingEnquire(model, country, City, pageurl, _result.Id.GetValueOrDefault(), _result.SId);
                TempData["Name"] = model.Name;
                TempData["Email"] = model.Email;
                TempData["Phone"] = model.Phone;

            }

            // }

            return RedirectToAction("Thankyou", "Home");

        }

        [HttpGet]
        public ActionResult BookNowEnquire(int courseId, String country, String type, string TrainingType, string ChangeCurrency = "", int Duration = 0)
        {
            country = country.Replace("_", " ");
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();
            BookNowModel model = new BookNowModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
            model.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
            model.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);
            int VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == courseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
            model = new BookNowModel()
            {

                CourseId = courseId,
                CourseName = vm.cname,
                Country = country,
                CourseURL = vm.CourseURL,
                TrainingType = TrainingType,
                UploadFilePath = vm.UploadFilePath,
                Type = type,
                TimeZone = Zone.StandardName,
                CountryId = CountryList.Where(x => x.CountryName.ToLower() == country.ToLower()).Select(x => x.CountryId).FirstOrDefault(),
                ddlTimeZone = model.ddlTimeZone,
                ddlCountry = model.ddlCountry,
                ZoneId = Zone.ZoneById,
                Duration = Duration,
                VendorId = VendorId,
            };
            model.ChangeCurency = ChangeCurrency;
            return PartialView("pvBookNowABEnquire", model);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        [CaptchaValidator(
        ErrorMessage = "Invalid input captcha.",
        RequiredMessage = "The captcha field is required.")]
        public ActionResult PostNewBookNowABEnquire(BookNowModel model, bool captchaValid = true)
        {

            String country = "india";
            String City = null;


            var _pageurl = Request.UrlReferrer.ToString().TrimEnd('?');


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
            if (!captchaValid)
            {
                TempData["Message"] = "Error: captcha is not verifed";
                return RedirectToAction("Index", "Error");
            }
            #region Empltement_New_Changes

            if (model.Country != null)
                country = model.Country;
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = model.City;
            }

            #endregion


            //if (model.CountryId != 93)
            //{
            //    this.ModelState.Remove("CityId");
            //}
            //if (ModelState.IsValid)
            //{



            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;
            var remark = "Date:-" + model.DateRange + " Booking Date " + model.TrainingSheduleDate;// + " AB Test Form Id " + Convert.ToString(model.FormId);
            if (!string.IsNullOrEmpty(model.EmployerName) && !string.IsNullOrEmpty(model.EmployerEmail))
            {
                remark = remark + " Bill by Employer, EmployerName:-" + model.EmployerName + " EmployerEmail:-" + model.EmployerEmail;
            }
            if (!string.IsNullOrEmpty(model.ISPublicPrivate) && model.ISPublicPrivate == "IsPublic")
            {
                remark = remark + " User Selected 1-on-1 Public";
            }
            else if (!string.IsNullOrEmpty(model.ISPublicPrivate) && model.ISPublicPrivate == "IsPrivate")
            {
                remark = remark + " User Selected 1-on-1 Private";
            }

            var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
            var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, City, remark, VendorId, null, model.CourseId, model.CountryId, model.CityId, false, IP, (MacIp + "_AR"), model.FormId);
            if (_result.IsVerified)
            {


                MailUtility.send_Mail_BookNowEnquire(model, country, City, pageurl, _result.Id.GetValueOrDefault(), _result.SId);
                TempData["Name"] = model.Name;

            }


            // }

            return RedirectToAction("Thankyou", "Home");
        }
        #endregion


        #region Courseenq

        [HttpPost]
        public ActionResult CourseFlexiEnquery(string CName, int Cid, string Country)
        {
            var model = new Koenig.Web.Models.FlexiEnquireModel();
            model.CourseName = CName;
            model.CourseId = Cid;
            model.Country = Country;
            return PartialView(@"~\Views\Comman\pv_CourseFlexiEnquire.cshtml", model);
        }

        [HttpPost]
        public ActionResult PostCourseFlexiEnquery(FlexiEnquireModel model)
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
            string country = SelectHelper.GetCountryName();
            try
            {
                model.Country = SelectHelper.ListCountry().Where(x => x.Value == model.CountryId.ToString()).Select(x => x.Text).FirstOrDefault().ToString();

                string pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                var Remark = model.Remark;// + " " + model.SelectedTextVal + "Flexi Enquiry from Course";
                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, "", Remark, 0, 0, model.CourseId, model.CountryId, 0, false, IP, MacIp, 0);
                if (_result.IsVerified)
                {
                    SelectHelper.CourseFlexiRecordingSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, "", model.Remark, model.CourseName, "", _result.SId, "");
                    TempData["PhonNo"] = model.Phone;
                    TempData["Name"] = model.Name;
                }
                else
                {

                    return RedirectToAction("Index", "Error");
                }
            }
            catch (Exception ex)
            {

                TempData["FailureCode"] = ex.Message;
                return RedirectToAction("Index", "Error");
            }
            TempData["PhonNo"] = model.Phone;
            TempData["Name"] = model.Name;
            return RedirectToAction("Thankyou", "Home");
        }
        #endregion
        #region course-advice-desk
        public async Task<ActionResult> GetNewButtomEnquery(string Country, bool isEnquiry = false)
        {
            //vpcourseadvicedesk
            ButtomEnquireModel model = new ButtomEnquireModel();
            model.Country = Country;
            ViewBag.IsEnquiryLogin = isEnquiry;
            return PartialView("vpcourseadvicedesk", model);
        }
        #endregion
        #region microsoft-mcpp
        public async Task<ActionResult> Getmicrosoftmcpp(string Country)
        {
            //vpcourseadvicedesk
            MicrosoftmcppModel model = new MicrosoftmcppModel();
            ViewBag.Country = Country;
            return PartialView("pv_microsoftmcppreg", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Postmicrosoftmcpp(MicrosoftmcppModel model)
        {
            bool IsVerified = true;
            int id = 0;

            if (ModelState.IsValid)
            {
                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                string country = SelectHelper.GetCountryName();
                string Remark = model.Remark;
                var a = clsEnquiry.Insertmicrosoftmcpp(model.Name, model.Email, model.Phone, Remark, model.Competency, model.Participants, country);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.microsoftmcppEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Remark, model.Competency, model.Participants, country);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                //return RedirectToAction("Thankyou", "Home");
                //return Redirect("/microsoft-mcpp/thanks");
                Session["Name"] = model.Name;
                Session["Phone"] = model.Phone;
                Session["EmailId"] = model.Email;
                return RedirectToAction("Thankyou", "Home");
            }
            else
            {
                return RedirectToAction("Index", "Error");
            }


        }

        [HttpGet, Route("microsoft-mcpp/thanks")]
        public ActionResult microsoftThank()
        {
            return View("Thanks");
        }
        [HttpGet, Route("microsoft-cloud-partner-program-koenig-uk/thanks")]
        public ActionResult microsoftukThank()
        {
            return View("Thanks");
        }
        public async Task<ActionResult> Getmicrosoftmcppuk(string Country)
        {
            //vpcourseadvicedesk
            MicrosoftmcppModel model = new MicrosoftmcppModel();
            ViewBag.Country = Country;
            return PartialView("pv_microsoftmcppreguk", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Postmicrosoftmcppuk(MicrosoftmcppModel model)
        {
            bool IsVerified = true;
            int id = 0;

            if (ModelState.IsValid)
            {
                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                string country = SelectHelper.GetCountryName();
                string Remark = model.Remark;
                var a = clsEnquiry.Insertmicrosoftmcppuk(model.Name, model.Email, model.Phone, Remark, model.Competency, model.Participants, country, 24);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.microsoftmcppEnqurymailuk(pageurl, model.Name, model.Email, model.Phone, model.Remark, model.Competency, model.Participants, country);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                //return RedirectToAction("Thankyou", "Home");
                //return Redirect("/microsoft-mcpp/thanks");
                Session["Name"] = model.Name;
                Session["Phone"] = model.Phone;
                Session["EmailId"] = model.Email;
                return Redirect("/microsoft-cloud-partner-program-koenig-uk/thanks");
            }
            else
            {
                return Redirect("/microsoft-cloud-partner-program-koenig-uk/thanks");
            }


        }
        [HttpGet, Route("microsoft-cloud-partner-program-koenig-africa/thanks")]
        public ActionResult microsoftafricaThank()
        {
            return View("Thanks");
        }
        public async Task<ActionResult> Getmicrosoftmcppafrica(string Country)
        {
            //vpcourseadvicedesk
            MicrosoftmcppModel model = new MicrosoftmcppModel();
            ViewBag.Country = Country;
            return PartialView("pv_microsoftmcppregafrica", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Postmicrosoftmcppafrica(MicrosoftmcppModel model)
        {
            bool IsVerified = true;
            int id = 0;

            if (ModelState.IsValid)
            {
                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                string country = SelectHelper.GetCountryName();
                string Remark = model.Remark;
                var a = clsEnquiry.Insertmicrosoftmcppuk(model.Name, model.Email, model.Phone, Remark, model.Competency, model.Participants, country, 25);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.microsoftmcppEnqurymailafrica(pageurl, model.Name, model.Email, model.Phone, model.Remark, model.Competency, model.Participants, country);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                //return RedirectToAction("Thankyou", "Home");
                //return Redirect("/microsoft-mcpp/thanks");
                Session["Name"] = model.Name;
                Session["Phone"] = model.Phone;
                Session["EmailId"] = model.Email;
                return Redirect("/microsoft-cloud-partner-program-koenig-africa/thanks");
            }
            else
            {
                return Redirect("/microsoft-cloud-partner-program-koenig-africa/thanks");
            }


        }
        [HttpGet, Route("microsoft-cloud-partner-program-koenig-middle-east/thanks")]
        public ActionResult microsoftmeThank()
        {
            return View("Thanks");
        }
        public async Task<ActionResult> Getmicrosoftmcppme(string Country)
        {
            //vpcourseadvicedesk
            MicrosoftmcppModel model = new MicrosoftmcppModel();
            ViewBag.Country = Country;
            return PartialView("pv_microsoftmcppregme", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Postmicrosoftmcppme(MicrosoftmcppModel model)
        {
            bool IsVerified = true;
            int id = 0;

            if (ModelState.IsValid)
            {
                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                string country = SelectHelper.GetCountryName();
                string Remark = model.Remark;
                var a = clsEnquiry.Insertmicrosoftmcppuk(model.Name, model.Email, model.Phone, Remark, model.Competency, model.Participants, country, 26);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.microsoftmcppEnqurymailme(pageurl, model.Name, model.Email, model.Phone, model.Remark, model.Competency, model.Participants, country);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                //return RedirectToAction("Thankyou", "Home");
                //return Redirect("/microsoft-mcpp/thanks");
                Session["Name"] = model.Name;
                Session["Phone"] = model.Phone;
                Session["EmailId"] = model.Email;
                return Redirect("/microsoft-cloud-partner-program-koenig-middle-east/thanks");
            }
            else
            {
                return Redirect("/microsoft-cloud-partner-program-koenig-middle-east/thanks");
            }


        }

        #endregion

        #region TechCallData
        public ActionResult GetTechCallData()
        {
            List<TechCallDataModel> model = new List<TechCallDataModel>();
            // List<TechCallDataResult> model = new List<TechCallDataResult>();
            try
            {
                // model = Utility.clsExecuteReader<TechCallDataResult>.ExecuteReaderList("GetTechCallData", null);
                var _model = Utility.clsExecuteReader<TechCallDataResult>.ExecuteReaderList("GetTechCallData", null);
                if (_model != null && _model.Count > 0)
                {
                    model = (from c in _model
                             group c by new
                             {
                                 c.Tech_Call_Id,
                                 c.TECHID,
                                 c.TECHNAME,
                                 c.CId,
                                 c.CName,
                                 c.SCStartDate,
                                 c.EndDate,
                                 c.CourseType
                             } into gcs
                             select new TechCallDataModel()
                             {
                                 Tech_Call_Id = gcs.Key.Tech_Call_Id,
                                 TECHID = gcs.Key.TECHID,
                                 TECHNAME = gcs.Key.TECHNAME,
                                 CId = gcs.Key.CId,
                                 CName = gcs.Key.CName,
                                 SCStartDate = gcs.Key.SCStartDate,
                                 EndDate = gcs.Key.EndDate,
                                 CourseType = gcs.Key.CourseType,
                                 TechData = gcs.Select(x => new TechCallDataResult
                                 {
                                     CourseType = x.CourseType,
                                     Tech_Call_Id = x.Tech_Call_Id,
                                     TECHID = x.TECHID,
                                     TECHNAME = x.TECHNAME,
                                     CId = x.CId,
                                     CName = x.CName,
                                     SCStartDate = x.SCStartDate,
                                     EndDate = x.EndDate,
                                     QUESTION = x.QUESTION,
                                     ANSWER = x.ANSWER,
                                     Question_Id = x.Question_Id
                                 }).ToList()
                             }).ToList();
                }
            }
            catch (Exception ex)
            { }

            return PartialView("pv_TechCallData", model);
        }
        public ActionResult GetStartTestResult(int? Vid = 0, int Rid = 0)
        {
            clsCourseadviceStartTestModel model = new clsCourseadviceStartTestModel();
            model.ddlvendor = new SelectList(UnitOfWork.CourseMasterDB.MST_VENDOR.Where(x => x.IsActive == true && x.IsAuthorised != 2).Select(x => new { x.VId, x.VName }).ToList(), "VId", "VName");
            model.VendorId = Vid ?? 0;
            if (Rid > 0)
            {
                SqlParameter[] param = { new SqlParameter("@PaperSet", Rid) };
                model.CourseList = Utility.clsExecuteReader<clsCourseQubitsResultModel>.RMSExecuteReaderList("ProcgetCADQubits", param);
            }
            return PartialView("pv_CourseadviceDeskQubits", model);
        }
        public ActionResult GetTechCallCommentBox(int id, int QuestionId)
        {
            clsCommentModel model = new clsCommentModel();
            model.TechCallId = id;
            model.QuestionId = QuestionId;
            return PartialView("pv_TechCallCommentBox", model);
        }
        public ActionResult PostTechCallCommentBox(clsCommentModel model)
        {
            var result = clsEnquiry.InsertTechCallComment(model);
            SendTechCallMail(model, result.Id ?? 0);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public void SendTechCallMail(clsCommentModel model, int Id)
        {
            string EmailTemplate = "";
            EmailTemplate = EmailTemplate + "Tech call comment:  " + model.Comment + ".<br/><br/>";
            EmailTemplate = EmailTemplate + "kindly revert: <a href='https://www.koenig-solutions.com/course-advice-desk?cad=" + Id.ToString() + "#" + model.TechCallId.ToString() + "'>Click</a>.<br/><br/>";
            EmailTemplate = EmailTemplate + "Thanks & Regards<br/><br/>";
            MailUtility.CommanSendEmail("Shipra.Jain@koenig-solutions.com", "Tech Call Comment", EmailTemplate);
        }
        public ActionResult GetTechCallComment(int id)
        {
            SqlParameter[] param = { new SqlParameter("@QuestionId", id) };
            var model = Utility.clsExecuteReader<clsCommentResultModel>.RMSExecuteReaderList("GetTechCallComment", param);
            return PartialView("pv_TechCallCommentResult", model);
        }

        public ActionResult PostTechCallCommentReply(clsReplyCommentModel model)
        {
            var result = clsEnquiry.UpdateTechCallComment(model);

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GettechCallCommentReply(int id)
        {
            var model = new clsReplyCommentModel();
            model.QuestionId = id;
            return PartialView("pv_ReplyComment", model);
        }
        #endregion


        #region AddParticipant
        public async Task<ActionResult> AddParticipant(string Country)
        {
            //vpcourseadvicedesk
            clsStudentDetails model = new clsStudentDetails();
            ViewBag.Country = Country;
            return PartialView("pv_AddParticipant", model);
        }
        #endregion

        #region Select Exam Code
        public ActionResult GetExamCode(string prefix)
        {

            System.Data.SqlClient.SqlParameter[] param = {
                          new System.Data.SqlClient.SqlParameter("@ExamCode",prefix),
            };
            var result = Utility.clsExecuteReader<ExamCodeViewModel>.ExecuteReaderList("proc_GetExamCode", param);
            if (result == null)
            {
                result = new List<ExamCodeViewModel>();
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetExamCodeWithCourse(int ExamId)
        {
            List<ExamCodeViewModel> model = new List<ExamCodeViewModel>();

            System.Data.SqlClient.SqlParameter[] param = {
                          new System.Data.SqlClient.SqlParameter("@ExamId",ExamId),
            };
            model = Utility.clsExecuteReader<ExamCodeViewModel>.ExecuteReaderList("proc_GetExamCodeWithCourse", param);

            return PartialView("pv_ExamCodeWithCourse", model);
        }

        public ActionResult AddEmail(string Name, string Email, string Phone, string id1, string id2, string id3)
        {
            string Message = "Name: " + Name + " , Email: " + Email + " , Phone: " + Phone + " , razorpay_order_id: " + id1 + " , razorpay_payment_id: " + id2 + " , razorpay_signature: " + id3;
            MailUtility.RazorMail(Message);

            return Json(true, JsonRequestBehavior.AllowGet);
        }

        #endregion
        #region VelocityDay
        public ActionResult GetVelocityDay(string Country)
        {
            //vpcourseadvicedesk
            VelocityDayModel model = new VelocityDayModel();
            model.Country = Country;
            return PartialView("pv_velocitydayEnquery", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PostVelocityDay(VelocityDayModel model)
        {
            bool IsVerified = true;
            int id = 0;

            if (ModelState.IsValid)
            {
                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                string country = SelectHelper.GetCountryName();
                string Remark = model.Remark;
                var a = clsEnquiry.InsertVelocityDay(model.Name, model.Email, model.Phone, Remark, country);
                IsVerified = a.IsVerified;
                id = a.SId;
                #region SendEmail
                if (IsVerified)
                {
                    try
                    {
                        SelectHelper.VelocityDay(pageurl, model.Name, model.Email, model.Phone, model.Remark, country);
                    }
                    catch
                    {

                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                }
                #endregion
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                Session["Name"] = model.Name;
                Session["Phone"] = model.Phone;
                Session["EmailId"] = model.Email;
                return Redirect("/velocity-day/thanks");
            }
            else
            {
                return Redirect("/velocity-day/thanks");
            }


        }
        [HttpGet, Route("velocity-day/thanks")]
        public ActionResult velocityday()
        {
            return View("Thanks");
        }
        #endregion

        [HttpPost]
        [Obsolete]
        public ActionResult StripeCharge(string stripeToken, string email,string currency,  string name, string amount, int sttempId)
        {

            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            int _amount = 0;
            //string currency = "";
            int tempid = 0;
            try
            {
                string _tempid = sttempId.ToString();// Convert.ToString(Request.Form["sttempid"]);
                //int tempid = 0;

                if (!string.IsNullOrEmpty(_tempid))
                {
                    int.TryParse(_tempid, out tempid);
                }
                if (tempid == 0)
                {
                    return Json(new { status = "Failure", Message="Something went wrong. Please try again later !!!" }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception)
            {
                return Json(new { status = "Failure", Message = "Something went wrong. Please try again later !!!" }, JsonRequestBehavior.AllowGet);
            }


            try
            {

                //currency = Convert.ToString(Request.Form["currency"]);
               // string amount = Convert.ToString(Request.Form["amount"]);

                if (Session["StripPyment"] != null)
                {
                    _razorpayOrder = (RazorpayOrder)Session["StripPyment"];
                }



                string country = SelectHelper.GetCountryName();


                if (string.IsNullOrEmpty(email))
                {
                    return Redirect("/");
                }

                if (string.IsNullOrEmpty(currency))
                {
                    currency = _razorpayOrder.currency;
                }
                var BankId = Koenig.Web.Helpers.clsCourseHelper.GetBankId(currency);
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
                    else if (BankId.BankId == 91)
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_DMCC_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_DMCC_PLACEHOLDER";//Stripe DMCC

                    }
                    else if (BankId.BankId == 97)
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_NZ_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_NZ_PLACEHOLDER";//Stripe New Zealand

                    }
                    else if (BankId.BankId == 98)
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_NZ2_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_NZ2_PLACEHOLDER";//Stripe New Zealand

                    }
                    else
                    {

                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_USA_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_USA_PLACEHOLDER";//Stripe USA Account
                    }

                    //Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_TEST_PLACEHOLDER");
                    //Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_TEST_PLACEHOLDER";

                }
                else
                {
                    return Json(new { status="Failure", Message= "Please contact to account team for a refund if your amount deducted." }, JsonRequestBehavior.AllowGet);
                }
                int.TryParse(amount, out _amount);
                if (_razorpayOrder.amount == 0 && _amount > 0)
                {
                    _razorpayOrder.amount = _amount;
                }
                var myCharge = new Stripe.ChargeCreateOptions();
                myCharge.Amount = (long)(Convert.ToDecimal(_razorpayOrder.amount) * 100);
                myCharge.Currency = currency;
                myCharge.ReceiptEmail = email;
                myCharge.Description = "Koenig Solutions Pvt. Ltd.";
                myCharge.Source = stripeToken;
                myCharge.Capture = true;
                var chargeService = new Stripe.ChargeService();
                Charge stripeCharge = chargeService.Create(myCharge);

                if (stripeCharge.Status == "succeeded")
                {
                    try
                    {
                        TempData["BalanceTransactionId"] = stripeCharge.BalanceTransactionId;
                        TempData["TransactionId"] = stripeCharge.BalanceTransactionId;
                        TempData["OrderValue"] = Convert.ToString(stripeCharge.Amount);
                        if (tempid >0)
                        {
                            UpdatePayment(tempid.ToString(), "Completed", string.Empty);
                        }

                        if (BankId != null && BankId.BankId > 0)
                        {

                            Stripe.Invoice invoice = new Invoice();
                            invoice.CustomerEmail = email;
                            invoice.CustomerName = name;
                            invoice.AmountPaid = stripeCharge.Amount;
                            invoice.Id = stripeCharge.Id;
                            invoice.Currency = stripeCharge.Currency;
                            StripeInDataBase(invoice, BankId.BankId);
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                else
                {
                    UpdatePayment(tempid.ToString(), "Failed", stripeCharge.FailureMessage);
                    return Json(new { status = "Failure", Message = stripeCharge.FailureMessage });
                }
            }
            catch (Exception ex)
            {
                TempData["FailureCode"] = ex.Message;
                string expmg = "Client Email: " + email + "<br/>" + "Message " + ex.Message + "<br/>  StackTrace" + ex.StackTrace + "<br/> InnerException" + ex.InnerException + "<br/> Data" + ex.Data;
                MailUtility.PaymentSendEmailException("maitri.rana@koenig-solutions.com", "Payment Failure Message", expmg);

            }
            TempData["Name"] = _razorpayOrder.name;
            TempData["PhonNo"] = _razorpayOrder.phone;


            return Json(new { status = "success", Message = "" }, JsonRequestBehavior.AllowGet);
        }

        private void UpdatePayment(string Id, string paymentStatus, string remarks)
        {
            DataTable dt = new DataTable();
            string constringList = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
            SqlConnection conList = new SqlConnection(constringList);
            SqlCommand cmdList = new SqlCommand();
            cmdList.Connection = conList;
            cmdList.CommandType = CommandType.StoredProcedure;
            cmdList.CommandText = "proc_LETWebinarPayment"; // "Proc_Get_StudentAssignmen_Web_V6"; //
            cmdList.Parameters.AddWithValue("@type", 2);
            cmdList.Parameters.AddWithValue("@Id", Id);
            cmdList.Parameters.AddWithValue("@Status", paymentStatus);
            cmdList.Parameters.AddWithValue("@Remarks", remarks);
            cmdList.CommandTimeout = 0;
            SqlDataAdapter adpList = new SqlDataAdapter(cmdList);
            adpList.Fill(dt);
            conList.Close();
        }
    }

}



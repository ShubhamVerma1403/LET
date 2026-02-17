using Koenig.Web.Controllers;
using Koenig.Web.Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Razorpay.Api;
using Stripe;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mail;
using System.Web.Script.Serialization;

namespace Koenig.Web.Utility
{
    public class PaymentModel
    {
        public String PassComplexData(string Url, object obj)
        {
            string ResponseString = "";
            HttpWebResponse response = null;
            try
            {

                var request = (HttpWebRequest)WebRequest.Create(Url);
                request.Accept = "application/json"; //"application/xml";
                request.Method = "POST";

                //String username = "rzp_live_0dHmzdWwAJRpnr";
                //String password = "oOZFzkokGo6Xen85Ya9Wvysy";

                String username = "rzp_live_0dHmzdWwAJRpnr";
                String password = "oOZFzkokGo6Xen85Ya9Wvysy";


                String encoded = System.Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(username + ":" + password));
                request.Headers.Add("Authorization", "Basic " + encoded);

                // Employee obj = new Employee() { Name = "Rahul", Age = 30 };
                JavaScriptSerializer jss = new JavaScriptSerializer();
                // serialize into json string
                var myContent = jss.Serialize(obj);

                var data = Encoding.ASCII.GetBytes(myContent);

                request.ContentType = "application/json";
                request.ContentLength = data.Length;

                using (var stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                response = (HttpWebResponse)request.GetResponse();

                ResponseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                String Res_Adi = ResponseString;
                if (response.StatusCode.ToString() == "OK")
                {
                    JObject joResponse = JObject.Parse(ResponseString);
                    //JObject ojObject = (JObject)joResponse["response"];
                    //JArray array = (JArray)ojObject["chats"];

                    //ResponseString = "Payment Url:- " + joResponse["short_url"].ToString() + " This payment url sent to the user.";
                    String id = joResponse["id"].ToString();
                    //String SCID = txtscid.Text.Trim();
                    ResponseString = joResponse["short_url"].ToString();

                }


            }
            catch (WebException ex)
            {
                if (ex.Status == WebExceptionStatus.ProtocolError)
                {
                    response = (HttpWebResponse)ex.Response;
                    ResponseString = "Some error occured: " + response.StatusCode.ToString();
                }
                else
                {
                    ResponseString = "Some error occured: " + ex.Status.ToString();
                }
            }
            return ResponseString;
        }
        public string Stript_Api_call(String Clientname, String Email, int amount, String Currency)
        {

            var obj = new customerInfo
            {
                Clientname = Clientname,
                EmailId = Email,
                contact = "NA",
                Amount = amount,
                Currency = Currency.ToUpper(),
                Courename = "Online Training Fee from Koenig",
                Remark = "Online Training Fee from Koenig",
                other1 = "NA",
                other2 = "NA"



            };

            String ResponseString = null;


            try
            {
                //using (var client = new HttpClient())
                //{

                //    var json = JsonConvert.SerializeObject(obj);
                //    var data = new StringContent(json, Encoding.UTF8, "application/json");

                //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "c6FwahJuheqLuC5b4CYXebfmd5JB6lYR");
                //    var requestUri = "https://www.koenig-solutions.com/api/Payment/GenrateInvoice";
                //    var result = client.PostAsync(requestUri, data).Result;

                //    ResponseString = result.Content.ReadAsStringAsync().Result;

                //    ResponseString = ResponseString.Replace("\"", string.Empty).Trim();
                //}
                ResponseString = GenrateInvoice(obj);
                ResponseString = ResponseString.Replace("\"", string.Empty).Trim();

            }
            catch (Exception ex)
            {

                var err = ex.Message;
                ResponseString = ex.Message;
            }


            return ResponseString;
        }
        public String GenrateInvoice(customerInfo obj)
        {

            //Aditya
            String ret_value = "";
            try
            {

                //Set your secret key. Remember to switch to your live secret key in production!


                //Live
                //Publish Key: STRIPE_PK_UK_PLACEHOLDER
                //Secret Key: STRIPE_SK_UK_PLACEHOLDER

                //Test
                //Publish Key: STRIPE_PK_TEST_PLACEHOLDER
                //Secret Key: STRIPE_SK_TEST_PLACEHOLDER

                String Key_ = "";
                if (obj.Currency.ToLower() == "aed")
                {
                    return null;
                }
                else if (obj.Currency.ToLower() == "inr")
                {
                    return null;
                }
                if (obj.Currency.ToLower() == "cad")
                {
                    Key_ = "STRIPE_SK_CANADA_PLACEHOLDER"; //CAD
                }
                else if (obj.Currency.ToLower() == "sgd" || obj.Currency.ToLower() == "gbp")
                {
                    Key_ = "STRIPE_SK_SINGAPORE_PLACEHOLDER";
                }
                else if (obj.Currency.ToLower() == "aud")
                {
                    Key_ = "STRIPE_SK_AUSTRALIA_PLACEHOLDER";
                }
                else if (obj.Currency.ToLower() == "eur")
                {
                    Key_ = "STRIPE_SK_UK_PLACEHOLDER";
                }
                else
                {
                    Key_ = "STRIPE_SK_USA_PLACEHOLDER";
                }
                //else if (obj.Currency.ToLower() == "usd")
                //{
                //    Key_ = "STRIPE_SK_USA_PLACEHOLDER";
                //}
                //else
                //{
                //    Key_ = "STRIPE_SK_UK_PLACEHOLDER";
                //}

                StripeConfiguration.ApiKey = Key_;




                var options = new CustomerCreateOptions
                {
                    Name = obj.Clientname,
                    Email = obj.EmailId,
                    Description = "Koenig Client",
                };

                var service = new CustomerService();
                var customer = service.Create(options);

                ret_value = Genrate_Invoice(customer.Id, Key_, obj.Clientname, obj.EmailId, obj.contact, obj.Amount, obj.Currency, obj.Courename, obj.Remark);

                //Genrate_Invoice("cus_HIznl69CMmKOPH", Key_);
            }
            catch (Exception ex)
            {
                ret_value = "Error";
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    MailMessage mail = new MailMessage();
                    mail.To = "aditya.sharma@koenig-solutions.com";
                    mail.Bcc = "rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Stripe Payment API Error";
                    mail.Body = ex.ToString() + "<br/><br/>Type:-<br/>Generating Customer  Client Name:-" + obj.Clientname + "<br/> Email:-" + obj.EmailId + "<br/> Currency:-" + obj.Currency + "<br/> Amount:-" + obj.Amount.ToString();
                    mail.BodyFormat = MailFormat.Html;
                    SmtpMail.Send(mail);
                }
                catch
                {

                }
            }

            return ret_value;
        }
        private String Genrate_Invoice(String CustomerId, String Apikey, String ClientName, String Email, String contact, long Amount, String Currency, String Courename, String Remark)
        {
            String ret_value = "";

            try
            {

                StripeConfiguration.ApiKey = Apikey;

                InvoiceItemCreateOptions options = null;
                if (Currency == "¥" || Currency == "JPY")
                {
                    options = new InvoiceItemCreateOptions
                    {
                        Customer = CustomerId,
                        Amount = Amount,
                        Currency = Currency,
                        Description = Remark//"Online Training Fee from Koenig" //Remark
                    };
                }
                else
                {
                    options = new InvoiceItemCreateOptions
                    {
                        Customer = CustomerId,
                        Amount = Amount * 100,
                        Currency = Currency,
                        Description = Remark//"Online Training Fee from Koenig" //Remark
                    };
                }



                var service = new InvoiceItemService();
                service.Create(options);

                var invoiceOptions = new InvoiceCreateOptions
                {
                    Customer = CustomerId,
                    CollectionMethod = "send_invoice",
                    DaysUntilDue = 10,
                    AutoAdvance = false

                };
                var invoiceService = new InvoiceService();
                var invoicedata = invoiceService.Create(invoiceOptions);


                var FinalizeInvoice = invoiceService.FinalizeInvoice(invoicedata.Id);


                ret_value = FinalizeInvoice.HostedInvoiceUrl.ToString();
                var SendInvoice = invoiceService.SendInvoice(invoicedata.Id);

            }
            catch (Exception ex)
            {
                ret_value = "Error";
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    MailMessage mail = new MailMessage();
                    mail.To = "aditya.sharma@koenig-solutions.com";
                    mail.Bcc = "rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Stripe Payment API Error";
                    mail.Body = ex.ToString() + "<br/><br/> Client Name:-" + ClientName + "<br/> Email:-" + Email + "<br/> Currency:-" + Currency + "<br/> Amount:-" + Amount.ToString();
                    mail.BodyFormat = MailFormat.Html;
                    SmtpMail.Send(mail);
                }
                catch
                {

                }

            }

            return ret_value;

        }

        public RazorpayOrder PassComplexData(decimal Amount, string Currency, string OrdrId)
        {

            try
            {
                string username = "rzp_live_0dHmzdWwAJRpnr";
                string password = "oOZFzkokGo6Xen85Ya9Wvysy";

                //string username = "rzp_test_1LVkYlVdJrSlcG";
                //string password = "tA45QGfTb5WiRD9eCrwHu16L";

                RazorpayClient client = new RazorpayClient(username, password);
                Dictionary<string, object> options = new Dictionary<string, object>();
                options.Add("amount", Amount); // amount in the smallest currency unit
                options.Add("receipt", "order_rcptid_" + OrdrId);
                options.Add("currency", Currency);

                var order = client.Order.Create(options);
                // Razorpay.Api.Order order = client.Order.Create(options);

                var Root = Convert.ToString(order.Attributes);
                var myDetails = JsonConvert.DeserializeObject<RazorpayOrder>(Root);
                return myDetails;

            }
            catch (Exception ex)
            {

                return null;
            }


        }

        public RazorpayOrder PassFelxiComplexData(decimal Amount, string Currency, string OrdrId)
        {

            try
            {
               // string username = "rzp_live_kCLzn7RMcYoZ1W";
               // string password = "VcD8butcHzp2U0tUFuBPYTMq";
                SessionHelper _sessionHelper = new SessionHelper();
                string username = _sessionHelper.AppSetting("flexirazorepayUserName");
                string password = _sessionHelper.AppSetting("flexirazorepayPass");
                //string username = "rzp_test_1LVkYlVdJrSlcG";
                //string password = "tA45QGfTb5WiRD9eCrwHu16L";

                RazorpayClient client = new RazorpayClient(username, password);
                Dictionary<string, object> options = new Dictionary<string, object>();
                options.Add("amount", Amount); // amount in the smallest currency unit
                options.Add("receipt", "order_rcptid_" + OrdrId);
                options.Add("currency", Currency);

                var order = client.Order.Create(options);
                // Razorpay.Api.Order order = client.Order.Create(options);

                var Root = Convert.ToString(order.Attributes);
                var myDetails = JsonConvert.DeserializeObject<RazorpayOrder>(Root);
                return myDetails;

            }
            catch (Exception ex)
            {

                return null;
            }


        }

        public static T Format<T>(Object obj)
        {
            var json = new JavaScriptSerializer().Serialize(obj);
            var _obj = JsonConvert.DeserializeObject<T>(json);
            return _obj;
        }




    }



    public class RazorpayOrder
    {
        public string id { get; set; }
        public string entity { get; set; }
        public int amount { get; set; }
        public int amount_paid { get; set; }
        public int amount_due { get; set; }
        public string currency { get; set; }
        public string receipt { get; set; }
        public List<string> offers { get; set; }
        public string status { get; set; }
        public int attempts { get; set; }
        public List<object> notes { get; set; }
        public int created_at { get; set; }
        public string Paymenturl { get; set; }
        public string PaymentType { get; set; }
        public string message { get; set; }
        public bool IsStatus { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string country { get; set; }
        public string phone { get; set; }
        public string StripHTMLString { get; set; }
        public bool IsVerified { get; set; } = true;
        public int SId { get; set; }
        public string StudentDetail { get; set; }
        public int tempid { get; set; }
        public int WebinarId { get; set; }
    }
}
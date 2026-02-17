using Koenig.Web.ControllerFactory;
using Koenig.Web.Filter;
using Koenig.Web.Helpers;
using Newtonsoft.Json;
using Stripe;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Mail;
using System.Web.Script.Serialization;

namespace Koenig.Web.Controllers
{
    [BasicAuthorization]
    [RoutePrefix("api/Payment")]
    public class StripePaymentController : ApiController
    {
        [HttpPost]
        [Route("GenrateInvoice")]
        public String GenrateInvoice(customerInfo obj)
        {
            //obj = new customerInfo();
            //obj.Clientname = "William Pearson";
            //obj.EmailId = "william.pearson@pxd.com";
            //obj.contact = "NA";
            //obj.Amount = 200;
            //obj.Currency = "USD";
            //obj.Courename = "Online Training Fee from Koenig";
            //obj.Remark = "Online Training Fee from Koenig";
            //obj.other1 = "58";
            //obj.other2 = "NA";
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
                //if (obj.Currency.ToLower() == "aed")
                //{
                //    return null;
                //}
                if (obj.Currency.ToLower() == "inr")
                {
                    return null;
                }
                //if (obj.Currency.ToLower() =="cad")
                //{
                //    Key_ = "STRIPE_SK_CANADA_PLACEHOLDER"; //CAD
                //}
                //else if (obj.Currency.ToLower() == "sgd")
                //{
                // Key_ = "STRIPE_SK_SINGAPORE_PLACEHOLDER";
                //}
                //else if (obj.Currency.ToLower() == "aud" || obj.Currency.ToLower() == "gbp" )
                //{
                //    Key_ = "STRIPE_SK_AUSTRALIA_PLACEHOLDER"; //Australia key
                //}
                //else if (obj.Currency.ToLower() == "eur")
                //{
                //    Key_ = "STRIPE_SK_UK_PLACEHOLDER";
                //}
                //else
                //{
                //    Key_ = "STRIPE_SK_USA_PLACEHOLDER";
                //}
                if (obj.other1.ToLower() != "na")
                {

                    if (obj.other1 == "58")
                    {
                        Key_ = "STRIPE_SK_UK_PLACEHOLDER"; //Stripe Uk
                    }
                    if (obj.other1 == "67")
                    {
                        Key_ = "STRIPE_SK_DUBAI_PLACEHOLDER"; //Stripe Dubai
                    }
                    else if (obj.other1 == "60")
                    {
                        Key_ = "STRIPE_SK_SINGAPORE_PLACEHOLDER"; //Stripe Singapore
                    }
                    else if (obj.other1 == "57")
                    {
                        Key_ = "STRIPE_SK_USA_PLACEHOLDER"; //Stripe USA Account
                    }
                    else if (obj.other1 == "62")
                    {
                        Key_ = "STRIPE_SK_AUSTRALIA_PLACEHOLDER"; //Australia key
                    }
                }
                else if (obj.Currency.ToLower() == "eur" || obj.Currency.ToLower() == "gbp" || obj.Currency.ToLower() == "aed" )
                {
                    Key_ = "STRIPE_SK_UK_PLACEHOLDER"; //Stripe uk
                }
                else if (obj.Currency.ToLower() == "eur" || obj.Currency.ToLower() == "gbp" || obj.Currency.ToLower() == "aud" || obj.Currency.ToLower() == "sgd" || obj.Currency.ToLower() == "cad")
                {
                    Key_ = "STRIPE_SK_DUBAI_PLACEHOLDER"; //Stripe Dubai
                }
                else if (obj.Currency.ToLower() == "aed")
                {
                    Key_ = "STRIPE_SK_SINGAPORE_PLACEHOLDER"; //Stripe Singapore
                }
                else if (obj.Currency.ToLower() == "usd")
                {
                    Key_ = "STRIPE_SK_USA_PLACEHOLDER"; //Stripe USA Account
                }
                else
                {
                    Key_ = "STRIPE_SK_USA_PLACEHOLDER";//Stripe USA Account
                }
                //else if (obj.Currency.ToLower() == "gbp")
                //{
                //  Key_ = "STRIPE_SK_CANADA_PLACEHOLDER"; //Stripe Canada account
                //}


                //Key_ = "STRIPE_SK_CANADA_PLACEHOLDER";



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
                    mail.From = "sms@koenig-solutions.com";
                    mail.Subject = "Stripe Payment API Error";
                    mail.Body = ex.ToString() + "<br/><br/>Type:-<br/>Generating Customer  Client Name:-" + obj.Clientname + "<br/> Email:-" + obj.EmailId + "<br/> Currency:-" + obj.Currency + "<br/> Amount:-" + obj.Amount.ToString();
                    mail.BodyFormat = MailFormat.Html;
                    // SmtpMail.Send(mail);
                    MailUtility.PaymentSendEmailException(mail.To, mail.Subject, mail.Body);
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


                var options = new InvoiceItemCreateOptions
                {
                    Customer = CustomerId,
                    Amount = Currency.ToUpper()=="JPY"? Amount: Amount * 100,
                    Currency = Currency,
                    Description = Remark//"Online Training Fee from Koenig" //Remark
                };
                var service = new InvoiceItemService();
                service.Create(options);

                var invoiceOptions = new InvoiceCreateOptions
                {
                    Customer = CustomerId,
                    CollectionMethod = "send_invoice",
                    DaysUntilDue = 10,
                    AutoAdvance = false,
                    PendingInvoiceItemsBehavior="include"

                };
                var invoiceService = new InvoiceService();
                var invoicedata = invoiceService.Create(invoiceOptions);


                var FinalizeInvoice = invoiceService.FinalizeInvoice(invoicedata.Id);


                ret_value = FinalizeInvoice.HostedInvoiceUrl.ToString();
                // var SendInvoice = invoiceService.SendInvoice(invoicedata.Id);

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
                    mail.From = "sms@koenig-solutions.com";
                    mail.Subject = "Stripe Payment API Error";
                    mail.Body = ex.ToString() + "<br/><br/> Client Name:-" + ClientName + "<br/> Email:-" + Email + "<br/> Currency:-" + Currency + "<br/> Amount:-" + Amount.ToString();
                    mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);
                    MailUtility.PaymentSendEmailException(mail.To, mail.Subject, mail.Body);
                }
                catch
                {

                }

            }

            return ret_value;

        }


    }



    public class customerInfo
    {
        public string Clientname { get; set; }
        public string EmailId { get; set; }
        public string contact { get; set; }
        public string Currency { get; set; }
        public long Amount { get; set; }
        public string Courename { get; set; }
        public String Remark { get; set; }
        public String other1 { get; set; }
        public String other2 { get; set; }


    }

    public partial class Customer
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("object")]
        public string Object { get; set; }

        [JsonProperty("address")]
        public object Address { get; set; }

        [JsonProperty("balance")]
        public long Balance { get; set; }

        [JsonProperty("created")]
        public long Created { get; set; }

        [JsonProperty("currency")]
        public object Currency { get; set; }

        [JsonProperty("default_source")]
        public object DefaultSource { get; set; }

        [JsonProperty("default_source_type")]
        public object DefaultSourceType { get; set; }

        [JsonProperty("delinquent")]
        public bool Delinquent { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("discount")]
        public object Discount { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("invoice_prefix")]
        public string InvoicePrefix { get; set; }

        [JsonProperty("invoice_settings")]
        public InvoiceSettings InvoiceSettings { get; set; }

        [JsonProperty("livemode")]
        public bool Livemode { get; set; }

        [JsonProperty("metadata")]
        public Metadata Metadata { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("next_invoice_sequence")]
        public long NextInvoiceSequence { get; set; }

        [JsonProperty("phone")]
        public object Phone { get; set; }

        [JsonProperty("preferred_locales")]
        public object[] PreferredLocales { get; set; }

        [JsonProperty("shipping")]
        public object Shipping { get; set; }

        [JsonProperty("sources")]
        public Sources Sources { get; set; }

        [JsonProperty("subscriptions")]
        public Sources Subscriptions { get; set; }

        [JsonProperty("tax_exempt")]
        public string TaxExempt { get; set; }

        [JsonProperty("tax_ids")]
        public Sources TaxIds { get; set; }
    }

    public partial class InvoiceSettings
    {
        [JsonProperty("custom_fields")]
        public object CustomFields { get; set; }

        [JsonProperty("default_payment_method")]
        public object DefaultPaymentMethod { get; set; }

        [JsonProperty("footer")]
        public object Footer { get; set; }
    }

    public partial class Metadata
    {
    }

    public partial class Sources
    {
        [JsonProperty("object")]
        public string Object { get; set; }

        [JsonProperty("data")]
        public object[] Data { get; set; }

        [JsonProperty("has_more")]
        public bool HasMore { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }
    }


}

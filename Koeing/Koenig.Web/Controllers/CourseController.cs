using CCA.Util;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using Koenig.AppService;
using Koenig.Dal;
using Koenig.Data;
using Koenig.Web.Filter;
using Koenig.Web.Helpers;
using Koenig.Web.Mapping;
using Koenig.Web.Models;
using Koenig.Web.RepositoryModel;
using Koenig.Web.Utility;
using Microsoft.Practices.Unity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mail;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace Koenig.Web.Controllers
{
    public class CourseController : BaseController
    {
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


        string MacIp = "";
        string IP = "";

        public CourseController()
        {
            MacIp = SelectHelper.GetMacAddress();
            IP = SelectHelper.GetIP();
        }
        // GET: Course
        [HttpGet]
        public ActionResult Index()
        {
            var courseDetail = CourseService.GetCourseListByVenderId(1);

            List<CourseViewModel> courseList = courseDetail.Select(x => new CourseViewModel()
            {
                CId = x.CId,
                CCode = x.CCode,
                CName = x.CName,
                CourseURL = x.CourseURL.Replace(".aspx", "")
            }).ToList();

            return View(courseList);
        }

        //[OutputCache(Duration = 3000, VaryByParam = "courseUrl")]
        //[OutputCache(Duration = 10, VaryByParam = "none")]


        [HttpGet, Route("{courseUrl}")]
        public async Task<ActionResult> Details(string courseUrl, string uid, string country, string keyword, string tag, string SearchId, string offering, string msVisitorId, string region, string jobId, string Prmflexi, string q, string isGTR, string aw, string wb, string vid, string rid, string source, string cad, string bid)
        {
            // SessionHelper _SessionHelper = new SessionHelper();
            try
            {

                if (courseUrl.ToLower() == "azureaibootcamp")
                {
                    return View(@"~\Views\Home\womentech.cshtml");
                    //return View(@"~\Views\Home\aws-acceleration-program.cshtml");
                }
                else
                {
                    return RedirectToAction("login", "account");
                }
                //    return Redirect("/Account/Login");
                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                courseUrl = courseUrl.Replace(".aspx", "");
                Session["BookNow"] = null;
                Session["Schedule"] = null;
                Session["THXCountryName"] = "";
                string ContinentName = string.Empty;
                bool Display_Fee_From_SS3 = false;
                bool FourEyes = false;

                if (country == null)
                {
                    country = await SelectHelper.GetCountryNameAsync();
                    ContinentName = SelectHelper.GetContinentName(country);
                    Display_Fee_From_SS3 = SelectHelper.GetDisplay_Fee_From_SS3();
                    FourEyes = SelectHelper.GetFourEyes();
                }
                else
                {
                    country = country.Replace("%20", " ");

                    if (country.ToLower() == "uk")
                        country = "united kingdom";
                    else if (country.ToLower() == "nz")
                        country = "new zealand";
                    else if (country.ToLower() == "us")
                        country = "united states";
                    else if (country.ToLower() == "usa")
                        country = "united states";

                    FourEyes = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.country_name == country).Select(x => x.FourEyes).FirstOrDefault() ?? false;
                }

                Session["THXCountryName"] = country;

                if (country == null)
                    country = "india";
                //if (new string[] { "bangladesh", "bhutan", "burma (myanmar)", "burma", "sri lanka", "nepal", "myanmar", "india" }.Contains(country.ToLower()))
                //{
                //    country = "india";
                //}
                //if (new string[] { "bangladesh", "bhutan", "burma (myanmar)", "burma", "sri lanka", "myanmar", "india" }.Contains(country.ToLower()))
                //{
                //    country = "india";
                //}

                country = country.Replace("%20", " ");

                if (country.ToLower() == "uk")
                    country = "united kingdom";
                else if (country.ToLower() == "nz")
                    country = "new zealand";
                else if (country.ToLower() == "us")
                    country = "united states";
                else if (country.ToLower() == "usa")
                    country = "united states";



                if (Request.QueryString != null && Request.QueryString["country"] != null)
                {
                    Display_Fee_From_SS3 = SelectHelper.GeturCountryNameAsync(country);
                }
                if (Request.QueryString != null)
                {
                    string _courseUrl = Request.QueryString.ToString();
                    if (_courseUrl.Contains("gclid"))
                    {
                        TempData["gclid"] = _courseUrl;
                    }
                }


                if (TempData["gclid"] != null)
                {
                    var _gclid = "?" + Convert.ToString(TempData["gclid"]);
                    TempData.Keep("gclid");

                    if (Session["gclid"] != null)
                    {
                        string Sessiongclid = Session["gclid"].ToString();
                        if (!Sessiongclid.ToLower().Contains(courseUrl.ToLower()))
                        {
                            Sessiongclid = string.Concat(string.Concat("https://www.koenig-solutions.com/", courseUrl), " , ", Sessiongclid);
                            Session["gclid"] = Sessiongclid;
                        }
                    }
                    else
                    {

                        Session["gclid"] = string.Concat("https://www.koenig-solutions.com/", courseUrl);

                    }
                }
                else
                {
                    if (Session["IsNotGclid"] == null)
                    {
                        Session["IsNotGclid"] = string.Concat("https://www.koenig-solutions.com/", courseUrl);

                    }
                    else
                    {
                        string Sessiongclid = Convert.ToString(Session["IsNotGclid"]);
                        Sessiongclid = string.Concat(string.Concat("https://www.koenig-solutions.com/", courseUrl), " , ", Sessiongclid);
                        Session["IsNotGclid"] = Sessiongclid;
                    }

                }




                if (!string.IsNullOrEmpty(SearchId))
                {
                    var _url = courseUrl.TrimEnd('?');
                    int _SearchId = 0;
                    int.TryParse(SearchId, out _SearchId);
                    UpdateSearchValue(_SearchId, _url);
                }
                if (string.IsNullOrEmpty(ContinentName))
                {
                    ContinentName = SelectHelper.GetContinentNamebyquery(country);
                }

                ViewBag.country = country;
                ViewBag.Continent = ContinentName;
                ViewBag.Display_Fee_From_SS3 = Display_Fee_From_SS3;
                ViewBag.FourEyes = FourEyes;
                if (string.IsNullOrEmpty(region))
                {

                    region = SelectHelper.GetRegionName();
                    TempData["Region"] = region;
                }
                else
                {
                    TempData["Region"] = region;
                }
                //if (courseUrl.ToLower() == "googlebca0fd68b77025d2" || courseUrl.ToLower() == "googlebca0fd68b77025d2.html")
                //{
                //    return new FilePathResult(@"~\Views\home\googlebca0fd68b77025d2.html", "text/html");
                //}
                if (courseUrl.ToLower() == "niche-courses")
                {
                    return Redirect("/rare-courses");
                }
                if (courseUrl.ToLower() == "technical-questions-and-answers")
                {
                    List<TechnicalQuestionsAnswersMedel> qbitsListModei = new List<TechnicalQuestionsAnswersMedel>();
                    qbitsListModei = Utility.clsExecuteReader<TechnicalQuestionsAnswersMedel>.ExecuteReaderList("proc_GetTechnicalQuestionsAnswers", null);
                    return View(@"~\Views\home\technicalquestionsanswers.cshtml", qbitsListModei);
                }
                if (courseUrl.ToLower() == "aws-cloud-awareness-initiative")
                {
                    ViewBag.aw = aw;
                    return View(@"~\Views\WebpageESIIndia\AWSCloudWeekContent.cshtml");
                }
                if (courseUrl.ToLower() == "hire-microsoft-trainer")
                {                    
                    return View(@"~\Views\home\Hire-Microsoft-Certified-Trainers.cshtml");
                }
                if (courseUrl.ToLower() == "aws-acceleration-program")
                {
                    ViewBag.aw = aw;
                    return View(@"~\Views\Home\aws-acceleration-program.cshtml");
                }
                if (courseUrl.ToLower() == "beyond-the-book")
                {
                    int btbid = 0;
                    if (!string.IsNullOrEmpty(bid))
                    {
                        int.TryParse(bid.Replace("b", "").Trim(), out btbid);
                    }
                    ViewBag.btbid = btbid;
                    return View(@"~\Views\Home\beyond-the-book.cshtml");
                }

                if (courseUrl.ToLower() == "eocy-nl")
                {

                    return View(@"~\Views\Home\eocy-nl.cshtml");
                }
                if (courseUrl.ToLower().Contains("-quiz-questions-answers"))
                {
                    List<Proc_SearchQubits_Result> SearchQubits_Result = new List<Proc_SearchQubits_Result>();
                    System.Data.SqlClient.SqlParameter[] param = {
                                new System.Data.SqlClient.SqlParameter("@Url",courseUrl)
                    };
                    SearchQubits_Result = Utility.clsExecuteReader<Proc_SearchQubits_Result>.ExecuteReaderList("Proc_SearchQuiz", param);
                    ViewBag.QuizUrl = courseUrl;
                    if (SearchQubits_Result == null)
                    {
                        return Redirect("/error");

                    }
                    return View(@"~\Views\Qubits\QuizQuestionsAnswers.cshtml", SearchQubits_Result);
                    // return View(@"~\Views\home\technicalquestionsanswers.cshtml", qbitsListModei);
                }
                //if (courseUrl.ToLower() == "gift-of-education")
                //{
                //    return View(@"~\Views\home\Gift-of-Education.cshtml");
                //}
                if (courseUrl.ToLower() == "microsoft-mcpp")
                {
                    return Redirect("/microsoft-cloud-partner-program-koenig");

                }
                if (courseUrl.ToLower() == "microsoft-cloud-partner-program-koenig")
                {
                    return View(@"~\Views\home\microsoft-mcpp.cshtml");
                }
                if (courseUrl.ToLower() == "velocity-day")
                {
                    return View(@"~\Views\home\velocity-day.cshtml");
                }
                if (courseUrl.ToLower() == "new-zealand")
                {
                    return View(@"~\Views\home\new-zealand.cshtml");
                }
                if (courseUrl.ToLower() == "ms-new-zealand")
                {
                    return View(@"~\Views\home\Kia-Ora.cshtml");
                }
                if (courseUrl.ToLower() == "koenig-australia")
                {
                    return View(@"~\Views\home\koenig-australia.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-cloud-partner-program-koenig-uk")
                {
                    return View(@"~\Views\home\microsoft-mcpp-uk.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-cloud-partner-program-koenig-africa")
                {
                    return View(@"~\Views\home\microsoft-mcpp-africa.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-cloud-partner-program-koenig-middle-east")
                {
                    return View(@"~\Views\home\microsoft-mcpp-middle-east.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-cloud-partner-program")
                {
                    return View(@"~\Views\home\g-mcpp.cshtml");
                }
                if (courseUrl.ToLower() == "web-payment")
                {
                    WebPaymentModel _webPaymentModel = new WebPaymentModel();
                    int amount = (10 * 100);
                    PaymentModel _paymentModel = new PaymentModel();
                    string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                    _webPaymentModel.OrderId = _paymentModel.PassFelxiComplexData(Convert.ToDecimal(amount), "INR", odr).id;
                    return View(@"~\Views\home\webpayment.cshtml", _webPaymentModel);
                }
                if (courseUrl.ToLower() == "aws-empower-scholarship-program")
                {
                    return View(@"~\Views\home\aws-empower-program.cshtml");
                }
                if (courseUrl.ToLower() == "course-advice-desk")
                {
                    int vendorid = 0;
                    int Rndmid = 0;
                    int cadId = 0;
                    int TechId = 0;
                    int.TryParse(vid, out vendorid);
                    int.TryParse(rid, out Rndmid);
                    int.TryParse(cad, out cadId);
                   // int.TryParse(techcallid, out TechId);
                    ViewBag.vendorid = vendorid;
                    ViewBag.Rndmid = Rndmid;
                    ViewBag.cadId = cadId;
                    ViewBag.TechId = TechId;
                    return View(@"~\Views\home\course-advice-desk.cshtml");
                }
                if (courseUrl.ToLower() == "certification-desk")
                {
                    return View(@"~\Views\home\Certification-Desk.cshtml");
                }
                if (courseUrl.ToLower() == "qubits-test")
                {
                    return View(@"~\Views\QubitsTest\pv_index.cshtml");
                }
                if (courseUrl.ToLower() == "aws-week-event-india")
                {
                    return View(@"~\Views\home\aws-week-event-India.cshtml");
                }
                if (courseUrl.ToLower() == "employment-exchange-digital-skills")
                {
                    return View(@"~\Views\home\employment-exchange-digital-skills.cshtml");
                }
                if (courseUrl.ToLower() == "intoxicating-feedback")
                {
                    return View(@"~\Views\home\intoxicatingfeedback.cshtml");
                }
                if (courseUrl.ToLower() == "rare-courses")
                {
                    return View(@"~\Views\Vendor\niche-courses.cshtml");
                }
                if (courseUrl.ToLower() == "aws-winter-price-freeze")
                {
                    return View(@"~\Views\home\AWS-Winter-Price.cshtml");
                }
                if (courseUrl.ToLower() == "vmware-on-demand-trainings")
                {
                    return View(@"~\Views\home\vmware-page.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-business-application-training-program")
                {
                    return View(@"~\Views\home\MS-Biz.cshtml");
                }
                if (courseUrl.ToLower() == "ultra-fast")
                {
                    return View(@"~\Views\home\ultra-fast.cshtml");
                }
                if (courseUrl.ToLower() == "agile-consultancy")
                {
                    return Redirect("/agile-consulting");
                }
                if (courseUrl.ToLower() == "agile-consulting")
                {
                    return View(@"~\Views\home\Agile-Consultancy.cshtml");
                }
                if (courseUrl.ToLower() == "eofy-aws-offer")
                {
                    return View(@"~\Views\home\EOFY-AWS-Offer.cshtml");
                }
                if (courseUrl.ToLower() == "text-page-for-chat")
                {
                    return View(@"~\Views\home\TextPageForChat.cshtml");
                }
                if (courseUrl.ToLower() == "apple-my-byte")
                {
                    return View(@"~\Views\home\My-Byte.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-certification-australia-offer")
                {
                    return View(@"~\Views\home\microsoft-certification-australia-offer.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-certification-value-pack")
                {
                    return View(@"~\Views\home\Microsoft-certification-value-pack.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-azure-fundamentals-training-faculty")
                {
                    return View(@"~\Views\WebpageESIIndia\microsoft-page.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-azure-ai-fundamentals-training-faculty")
                {
                    return View(@"~\Views\MicrosoftAzurefundamental\microsoftpageai.cshtml");
                }
                if (courseUrl.ToLower() == "ai-training-faculty")
                {
                    return View(@"~\Views\MicrosoftAzurefundamental\aitrainingfaculty.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-azure-data-fundamentals-training-faculty")
                {
                    return View(@"~\Views\MicrosoftAzurefundamental\microsoftpagedata.cshtml");
                }
                if (courseUrl.ToLower() == "data-training-faculty")
                {
                    return View(@"~\Views\MicrosoftAzurefundamental\datatrainingfaculty.cshtml");
                }
                if (courseUrl.ToLower() == "training-faculty")
                {
                    return View(@"~\Views\WebpageESIIndia\CourseDetail.cshtml");
                }
                if (courseUrl.ToLower() == "ai-900-microsoft-australia")
                {
                    return View(@"~\Views\home\ai900aus.cshtml");
                }
                if (courseUrl.ToLower() == "koenig-environmental-policy")
                {
                    return View(@"~\Views\home\KoenigEnvironmentalPolicy.cshtml");
                }
                if (courseUrl.ToLower() == "aws-week-event")
                {
                    return View(@"~\Views\home\aws-week-event.cshtml");
                }
                if (courseUrl.ToLower() == "ms-fundamentals")
                {
                    return View(@"~\Views\home\ms-fundamentals.cshtml");
                }
                if (courseUrl.ToLower() == "environmental-policy")
                {
                    return View(@"~\Views\home\ENVIRONMENT POLICY.cshtml");
                }
                if (courseUrl.ToLower() == "login")
                {
                    SessionHelper _SessionHelper = new SessionHelper();

                    if (!string.IsNullOrEmpty(_SessionHelper.UserId))
                    {
                        return Redirect("/student/index");
                    }
                    LoginViewModel _model = new LoginViewModel();
                    _model.RememberMe = CustomCookies.IsRemembered;
                    _model.Email = CustomCookies.UserName;
                    _model.Password = CustomCookies.UserPassword;

                    return View(@"~\Views\Account\login.cshtml", _model);
                }

                if (courseUrl.ToLower() == "funding-for-training")
                {
                    return View(@"~\Views\home\funding-for-training.cshtml");
                }
                //if (courseUrl.ToLower() == "ms-security-advanced")
                //{
                //    return View(@"~\Views\home\Getsecured-next-courses.cshtml");
                //}
                //if (courseUrl.ToLower() == "getsecured-getcertified")
                //{
                //    return View(@"~\Views\home\Getsecured.cshtml");
                //}
                if (courseUrl.ToLower() == "bolivia")
                {
                    return View(@"~\Views\home\skill-up.cshtml");
                }
                if (courseUrl.ToLower() == "training-plus")
                {

                    return Redirect("/destination-training");
                }
                if (courseUrl.ToLower() == "destination-training")
                {
                    return View(@"~\Views\home\training-plus.cshtml");
                }
                if (courseUrl.ToLower() == "creative-learning-solutions")
                {
                    return View(@"~\Views\home\CREATIVE_LEARNING_SOLUTIONS.cshtml");
                }
                if (courseUrl.ToLower() == "possible-training-solutions")
                {
                    return Redirect("/creative-learning-solutions");
                }
                if (courseUrl.ToLower() == "aws-discovery")
                {
                    int[] WebinarID = { 813, 815, 817, 819, 821 };
                    List<WebinarTableModel> Listmodel = new List<WebinarTableModel>();
                    Listmodel = UnitOfWork.KoenigDB.procGetWebinar().Where(x => WebinarID.Contains(x.WebinarID))
                        .Select(x => new WebinarTableModel
                        {
                            WebinarID = x.WebinarID,
                            TrainerID = x.TrainerID,
                            KeyPoint = x.KeyPoint,
                            WebinarUrl = x.WebinarUrl,
                            CountryID = x.CountryID,
                            CityID = x.CityID,
                            WebsiteHtml = x.WebsiteHtml,
                            Date = x.Date,
                            CName = x.CName,
                            CourseURL = x.CourseURL,
                            RecordedVideoLink = x.RecordedVideoLink,
                            Time = x.Time,
                            TimeZone = x.TimeZone,
                            TrainerName = x.TrainerName,
                            EmpId = x.EmpId ?? 0,
                            CId = x.CId,
                            Type = x.Type,
                            Topic = x.Topic,
                            Duration = x.Duration
                        }).OrderBy(x => x.Date).ToList();
                    return View(@"~\Views\home\aws-discovery.cshtml", Listmodel);
                }
                if (courseUrl.ToLower() == "global-security")
                {
                    return View(@"~\Views\home\global-security.cshtml");
                }
                if (courseUrl.ToLower() == "seven-days-or-free")
                {
                    return View(@"~\Views\home\seven-day-or-free.cshtml");
                }

                if (courseUrl.ToLower() == "consultative-training")
                {
                    return View(@"~\Views\home\consultative-training.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-certification-careers")
                {
                    int[] WebinarID = { 846, 848, 851, 854, 856 };
                    List<WebinarTableModel> Listmodel = new List<WebinarTableModel>();
                    Listmodel = UnitOfWork.KoenigDB.procGetWebinar().Where(x => WebinarID.Contains(x.WebinarID))
                        .Select(x => new WebinarTableModel
                        {
                            WebinarID = x.WebinarID,
                            TrainerID = x.TrainerID,
                            KeyPoint = x.KeyPoint,
                            WebinarUrl = x.WebinarUrl,
                            CountryID = x.CountryID,
                            CityID = x.CityID,
                            WebsiteHtml = x.WebsiteHtml,
                            Date = x.Date,
                            CName = x.CName,
                            CourseURL = x.CourseURL,
                            RecordedVideoLink = x.RecordedVideoLink,
                            Time = x.Time,
                            TimeZone = x.TimeZone,
                            TrainerName = x.TrainerName,
                            EmpId = x.EmpId ?? 0,
                            CId = x.CId,
                            Type = x.Type,
                            Topic = x.Topic,
                            Duration = x.Duration
                        }).OrderBy(x => x.Date).ToList();

                    return View(@"~\Views\home\microsoft-advance-certificate.cshtml", Listmodel);
                }
                if (courseUrl.ToLower() == "forms-power-platform-functional-consultant-associate" || courseUrl.ToLower() == "forms-dynamics-365-fundamentals-crm" || courseUrl.ToLower() == "forms-dynamics-365-fundamentals-erp" || courseUrl.ToLower() == "forms-power-platform-app-maker-associate")
                {
                    int _id = courseUrl.ToLower() == "forms-power-platform-functional-consultant-associate" ? 9349 : courseUrl.ToLower() == "forms-dynamics-365-fundamentals-crm" ? 9626 : courseUrl.ToLower() == "forms-dynamics-365-fundamentals-erp" ? 9627 : courseUrl.ToLower() == "forms-power-platform-app-maker-associate" ? 9303 : 00;
                    CourseDetailViewModel _model = new CourseDetailViewModel();
                    SqlParameter[] param = { new SqlParameter("@Id", _id) };
                    _model = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReader("GetCourseByUrlPlus_V18", param);
                    if (_model != null)
                    {
                        if (!string.IsNullOrEmpty(_model.CourseModule))
                        {
                            _model.CourseModuleList = (from c in Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseModuleModel>>(_model.CourseModule)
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
                    }

                    return View(@"~\Views\Course\TechSkillingInitiative.cshtml", _model);
                }
                if (courseUrl.ToLower() == "red-hat")
                {
                    return View(@"~\Views\home\red-hat.cshtml");
                }
                if (courseUrl.ToLower() == "international-hiring")
                {
                    return View(@"~\Views\home\international-hiring.cshtml");
                }
                if (courseUrl.ToLower() == "recording-of-live-online-training")
                {
                    return Redirect("/flexi");
                }
                if (courseUrl.ToLower() == "flexi")
                {
                    if (!string.IsNullOrEmpty(Prmflexi))
                    {
                        string flexiCName = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CourseURL == Prmflexi && x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseStatus == "Standard").Select(x => x.CName).FirstOrDefault();
                        TempData["Prmflexi"] = flexiCName;
                    }


                    System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Id",1),
                        new System.Data.SqlClient.SqlParameter("@type",4)

            }; ViewBag.FlexiFAQ = Utility.clsExecuteReader<AutoFAQModelView>.ExecuteReaderList("PorcGetAutoFAQVT", param);

                    return View(@"~\Views\home\recording-of-live-online-training.cshtml");
                }

                if (courseUrl.ToLower() == "freelancer-trainer")
                {
                    return Redirect("/freelancer-trainers");
                }
                if (courseUrl.ToLower() == "eocy")
                {
                    ViewBag.jobId = jobId;
                    return View(@"~\Views\home\eocy.cshtml");
                }
                if (courseUrl.ToLower() == "eocy-microsoft")
                {
                    ViewBag.jobId = jobId;
                    return View(@"~\Views\home\eocy-microsoft.cshtml");
                }
                if (courseUrl.ToLower() == "freelancer-trainers")
                {
                    ViewBag.jobId = jobId;
                    return View(@"~\Views\home\freelancetrainer.cshtml");
                }
                if (courseUrl.ToLower() == "microsoft-security-workshop")
                {
                    int[] WebinarID = { 790, 784, 782, 780, 792, 795, 797, 799 };
                    List<WebinarTableModel> Listmodel = new List<WebinarTableModel>();
                    Listmodel = UnitOfWork.KoenigDB.procGetWebinar().Where(x => WebinarID.Contains(x.WebinarID))
                        .Select(x => new WebinarTableModel
                        {
                            WebinarID = x.WebinarID,
                            TrainerID = x.TrainerID,
                            KeyPoint = x.KeyPoint,
                            WebinarUrl = x.WebinarUrl,
                            CountryID = x.CountryID,
                            CityID = x.CityID,
                            WebsiteHtml = x.WebsiteHtml,
                            Date = x.Date,
                            CName = x.CName,
                            CourseURL = x.CourseURL,
                            RecordedVideoLink = x.RecordedVideoLink,
                            Time = x.Time,
                            TimeZone = x.TimeZone,
                            TrainerName = x.TrainerName,
                            EmpId = x.EmpId ?? 0,
                            CId = x.CId,
                            Type = x.Type,
                            Topic = x.Topic,
                            Duration = x.Duration
                        }).OrderBy(x => x.Date).ToList();


                    return View(@"~\Views\home\MicrosoftSecurityWorkhop.cshtml", Listmodel);
                }
                if (courseUrl.ToLower() == "valued-clients")
                {
                    return View(@"~\Views\home\ValuedClients.cshtml");
                }
                if (courseUrl.ToLower() == "australia-microsoft-fundamentals")
                    return View(@"~\Views\MicrosoftFundamentalsESI\WesternAustralian.cshtml");

                if (courseUrl.ToLower() == "it-trainers")
                    return View(@"~\Views\home\it-trainers.cshtml");
                if (courseUrl.ToLower() == "aws")
                    return View(@"~\Views\home\awsqubits.cshtml");
                if (courseUrl.ToLower() == "html-sitemap")
                    return View(@"~\Views\HTMLSiteMap\SiteMap.cshtml");
                if (courseUrl.ToLower() == "our-partners")
                    return View(@"~\Views\Home\ourpartners.cshtml");
                if (courseUrl.ToLower() == "training-vouchers-credits")
                    return View(@"~\Views\Home\Trainingvoucherscredits.cshtml");
                if (courseUrl.ToLower().ToLower() == "thank-you-for-payment")
                    return View(@"~\Views\Home\thankyouforpayment.cshtml");
                else if (courseUrl == "hire-koenig-trainers")
                    return View(@"~\Views\Home\hirekoenig.cshtml");
                else if (courseUrl.ToLower() == "one-on-one-training".ToLower())
                    return View(@"~\Views\Home\oneononetrainingnew.cshtml");
                else if (courseUrl == "our-clients")
                    return View(@"~\Views\Home\ourclients.cshtml");
                else if (courseUrl == "story-of-koenig-solutions")
                    return View(@"~\Views\Home\storyofkoenig.cshtml");
                else if (courseUrl == "koenig-ethos")
                    return View(@"~\Views\Home\koenigethos.cshtml");
                else if (courseUrl == "vancouver")
                    return View(@"~\Views\Home\vancouver.cshtml");
                //else if (courseUrl == "social-media")//Koenig
                else if (courseUrl.ToLower() == "koenig")
                    return View(@"~\Views\Home\socialmedialp.cshtml");
                else if (courseUrl == "corporate-it-training-certification-courses-online")
                    return View(@"~\Views\Home\corptraining.cshtml");
                else if (courseUrl.ToLower() == "classroomtraining".ToLower())
                    return View(@"~\Views\Home\ClassRoomTraining.cshtml");
                //else if (courseUrl.ToLower() == "LiveVirtualClassroom".ToLower())
                else if (courseUrl.ToLower() == "live-virtual-class-room".ToLower())
                {
                    List<LiveVrtuaClassRoomModel> _LiveVrtuaClassRoomModelMoel = new List<LiveVrtuaClassRoomModel>();
                    _LiveVrtuaClassRoomModelMoel = Utility.clsExecuteReader<LiveVrtuaClassRoomModel>.ExecuteReaderList("GetLiveVrtuaClassRoomLike", null);
                    if (_LiveVrtuaClassRoomModelMoel == null)
                        _LiveVrtuaClassRoomModelMoel = new List<LiveVrtuaClassRoomModel>();

                    return View(@"~\Views\Home\LiveVirtualClassroom.cshtml", _LiveVrtuaClassRoomModelMoel);
                }
                else if (courseUrl.ToLower() == "fly-me-a-trainer".ToLower())
                    return View(@"~\Views\Home\FlyMeaTrainer.cshtml");
                else if (courseUrl.ToLower() == "one-on-one-training".ToLower())
                    return View(@"~\Views\Home\OneOnOneTraining.cshtml");
                else if (courseUrl.ToLower() == "theatre-experience".ToLower())
                    return View(@"~\Views\Home\TheatreExperience.cshtml");
                else if (courseUrl.ToLower() == "topic-based-training-course".ToLower())
                    return View(@"~\Views\Home\TopicBasedTrainingCourse.cshtml");
                else if (courseUrl.ToLower() == "moc-on-demand-training".ToLower())
                    return View(@"~\Views\Home\MocOnDemandTraining.cshtml");
                else if (courseUrl.ToLower() == "on-demand".ToLower())
                    return View(@"~\Views\Home\OnDemand.cshtml");
                else if (courseUrl.ToLower() == "simulated-internship".ToLower())
                    return View(@"~\Views\Home\SimulatedInternship.cshtml");
                else if (courseUrl.ToLower() == "customised-bootcamp".ToLower())
                    return View(@"~\Views\Home\CustomisedBootCamp.cshtml");
                else if (courseUrl.ToLower() == "Video".ToLower())
                    return View(@"~\Views\Home\Video.cshtml");
                else if (courseUrl.ToLower() == "Dubai".ToLower())
                    return View(@"~\Views\Home\Dubai.cshtml");
                else if (courseUrl.ToLower() == "it-boot-camp-delhi".ToLower())
                    return View(@"~\Views\Home\ItBootCampDelhi.cshtml");
                else if (courseUrl.ToLower() == "it-boot-camp-bangalore".ToLower())
                    return View(@"~\Views\Home\ItBootCampBangalore.cshtml");
                else if (courseUrl.ToLower() == "it-boot-camp-chennai".ToLower())
                    return View(@"~\Views\Home\ItBootCampChennai.cshtml");
                else if (courseUrl.ToLower() == "it-boot-camp-goa".ToLower())
                    return View(@"~\Views\Home\ItBootCampGoa.cshtml");
                else if (courseUrl.ToLower() == "Dehradun".ToLower())
                    return View(@"~\Views\Home\Dehradun.cshtml");
                else if (courseUrl.ToLower() == "Faq".ToLower())
                    return View(@"~\Views\Home\Faq.cshtml");
                else if (courseUrl == "microsoft-campaign")
                    return View(@"~\Views\Home\microsoftcampaign.cshtml");
                else if (courseUrl == "thanks")
                    return View(@"~\Views\Home\thanks.cshtml");
                else if (courseUrl.ToLower() == "affiliate-program".ToLower())
                {
                    return Redirect("/ambassadors");
                }
                else if (courseUrl.ToLower() == "ambassadors".ToLower())
                {
                    return View(@"~\Views\Home\affiliate-program.cshtml");
                }
                else if (courseUrl.ToLower() == "koenig-crafted-course".ToLower())
                {

                    return View(@"~\Views\Course\KoenigCraftedCourse.cshtml");
                }
                else if (courseUrl == "enquiry-form")
                {
                    EnquireFormModel _EnquireModel = new EnquireFormModel();
                    _EnquireModel.Country = country;
                    return View(@"~\Views\Home\EnquiryForm.cshtml", _EnquireModel);
                }
                else if (courseUrl == "scholarship")
                {
                    ScholarshipModel _scholarshipModel = new ScholarshipModel();
                    _scholarshipModel.CountryName = country;
                    return View(@"~\Views\Home\scholarship.cshtml", _scholarshipModel);
                }
                else if (courseUrl.ToLower() == "checkout")
                {
                    CheckoutModel _CheckoutModel = new CheckoutModel();
                    var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
                    _CheckoutModel.ddlCoutry = new SelectList(CountryList, "CountryId", "CountryName");
                    var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.Id, x.TimeZoneAbbreviation }).ToList();
                    _CheckoutModel.ddlTimeZone = new SelectList(TimeZoneList, "Id", "TimeZoneAbbreviation");


                    if (string.IsNullOrEmpty(offering))
                    {
                        _CheckoutModel.CourseName = "";
                        return View(@"~\Views\Home\Checkout.cshtml", _CheckoutModel);
                    }

                    var data = new CheckoutModel();
                    System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@offering_id",offering),
               new System.Data.SqlClient.SqlParameter("@type",1)
            };
                    data = clsExecuteReader<CheckoutModel>.ExecuteReader("usp_microsoft_learn_operations_Azure", param);
                    _CheckoutModel.EventId = data.EventId;
                    _CheckoutModel.TimeZone = Convert.ToString(data.start_time) + " - " + Convert.ToString(data.end_time) + " (" + data.TimeZone + ")";

                    if (!string.IsNullOrEmpty(data.CourseName) && !string.IsNullOrEmpty(msVisitorId))
                    {
                        _CheckoutModel.CourseName = data.CourseName;
                        _CheckoutModel.Price = data.Price;
                        _CheckoutModel.newPrice = data.Price * 100;
                        _CheckoutModel.Currency = data.Currency;
                        _CheckoutModel.DeliveryFormat = data.DeliveryFormat;
                        _CheckoutModel.Location = data.Location;
                        _CheckoutModel.Quantity = data.Quantity;
                        _CheckoutModel.OfferingId = offering;
                        _CheckoutModel.VisitorId = msVisitorId;
                        _CheckoutModel.Dates = data.StartDate.ToString() + " - " + data.EndDate.ToString();
                        _CheckoutModel.StartDate = data.StartDate;
                        _CheckoutModel.EventId = data.EventId;
                        _CheckoutModel.BankId = data.BankId;
                        if (_CheckoutModel.Currency == "INR")
                        {
                            PaymentModel paymentModel = new PaymentModel();
                            string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                            int amount = _CheckoutModel.newPrice;
                            _CheckoutModel.OrderId = paymentModel.PassFelxiComplexData(Convert.ToDecimal(amount), _CheckoutModel.Currency, odr).id;
                        }

                    }
                    else
                    {
                        _CheckoutModel.CourseName = "";
                    }



                    return View(@"~\Views\Home\Checkout.cshtml", _CheckoutModel);


                }
                else if (courseUrl == "microsoft-exam-voucher")
                {
                    StudentBuyExam model1 = new StudentBuyExam();
                    SessionHelper _SessionHelper = new SessionHelper();
                    var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName, x.currencyid_for_website }).ToList();
                    model1.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
                    model1.VendorId = 1;
                    var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres");
                    model1.ddlCurrency = new SelectList(UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres").Select(x => new { Name = x.csymbol }).ToList(), "Name", "Name");
                    return View(@"~\Views\Home\MicrosoftExamVoucher.cshtml", model1);
                }
                else if (courseUrl.ToLower() == "Search".ToLower())
                {
                    string _referrer = "";
                    if (Request.UrlReferrer != null)
                    {
                        if (Request.UrlReferrer.AbsoluteUri != null)
                        {
                            _referrer = Request.UrlReferrer.AbsoluteUri.ToString();
                        }
                    }

                    ViewBag.Tag = tag;

                    if (q == "1")
                    {
                        clsEnquiry.InsertSearchTrack(tag, 1, 1, 0, IP, _referrer);
                        if (!string.IsNullOrEmpty(tag) && !string.IsNullOrWhiteSpace(tag))
                        {
                            var IP = SelectHelper.GetIP();
                            tblWebSiteSearchKey _tblWebSiteSearchKey = new tblWebSiteSearchKey();
                            _tblWebSiteSearchKey.SearchKey = tag;
                            _tblWebSiteSearchKey.IPAddress = IP;
                            _tblWebSiteSearchKey.IsActive = true;
                            _tblWebSiteSearchKey.Status = 1;
                            _tblWebSiteSearchKey.CreatedOn = DateTime.Now;
                            UnitOfWork.KoenigDB.tblWebSiteSearchKeys.Add(_tblWebSiteSearchKey);
                            UnitOfWork.KoenigDB.SaveChanges();
                            ViewBag.SearchId = _tblWebSiteSearchKey.Id;
                        }
                    }
                    else
                    {
                        clsEnquiry.InsertSearchTrack(tag, 2, 1, 0, IP, _referrer);
                        //if (tag.Length > 50)
                        //{
                        //    tag = tag.Substring(0, 49);
                        //}


                        List<Proc_SearchQubits_Result> SearchQubits_Result = new List<Proc_SearchQubits_Result>();
                        System.Data.SqlClient.SqlParameter[] param = {
                                new System.Data.SqlClient.SqlParameter("@SearchText",tag)
                    };
                        var _SearchQubits_Result = Utility.clsExecuteReader<Proc_SearchQubits_Result>.ExecuteReaderList("Proc_SearchQubits", param);
                        if (_SearchQubits_Result != null && _SearchQubits_Result.Count > 0)
                        {
                            SearchQubits_Result = _SearchQubits_Result.Select(q1 => new Proc_SearchQubits_Result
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
                        }

                        return View(@"~\Views\Home\QubitsSearch.cshtml", SearchQubits_Result);
                    }


                    return View(@"~\Views\Home\Search.cshtml");
                }
                else if (courseUrl.ToLower() == "payment-methods".ToLower())
                {
                    ViewBag.HtmlContent = UnitOfWork.KoenigDB.Mst_StaticEMail.Where(x => x.Id == 133).Select(x => x.HtmlContent).FirstOrDefault();
                    return View(@"~\Views\Home\PaymentMethods.cshtml");
                }
                else if (courseUrl.ToLower() == "whats-new".ToLower())
                {
                    List<WhatsNewModel> WhatsNewmodel = new List<WhatsNewModel>();
                    CourseMasterDBEntities db = new CourseMasterDBEntities();
                    var CourseList =
                        (from x in db.MST_Course
                         join y in db.MST_VENDOR on x.VendorId equals y.VId
                         where x.IsActive == true && x.CourseStatus == "Standard" && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != "" && x.CourseURL != null && x.CreatedOn != null && y.IsAuthorised != 2 && y.IsActive == true
                         select new { x.CId, x.CName, x.CCode, x.CourseURL, x.CreatedOn, x.OldCId }
                         ).AsQueryable().OrderByDescending(x => x.CreatedOn).ToList();
                    WhatsNewmodel = (from c in CourseList
                                     group c by new
                                     {
                                         c.CreatedOn.GetValueOrDefault().Month,
                                         c.CreatedOn.GetValueOrDefault().Year
                                     } into gcs
                                     select new WhatsNewModel()
                                     {
                                         CreatedOn = Convert.ToDateTime(string.Format("{0}/{1}", gcs.Key.Month, gcs.Key.Year)),
                                         whatsNewList = gcs.Select(y => new WhatsNewListModel
                                         {
                                             CCode = y.CCode,
                                             CName = y.CName,
                                             CourseURL = y.CourseURL,
                                             CId = y.CId,
                                             CreatedOn = y.CreatedOn,
                                             NewVersion = y.OldCId ?? 0,
                                             NewVersionUrl = y.OldCId > 0 ? db.MST_Course.Where(x => x.IsActive == true && x.CourseStatus == "Standard" && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != "" && x.CourseURL != null && x.CreatedOn != null && x.CId == y.OldCId).Select(x => x.CourseURL).FirstOrDefault() : null

                                         }).ToList()
                                     }).ToList();

                    return View(@"~\Views\Home\WhatsNew.cshtml", WhatsNewmodel);
                }

                else if (courseUrl == "payment-link")
                {
                    PaymentLinkModel paymentLinkModel = new PaymentLinkModel();

                    if (Request.QueryString != null)
                    {
                        paymentLinkModel.Currency = Request.QueryString["currency"] == null ? "USD" : Request.QueryString["currency"];

                        var _amt = Request.QueryString["amount"];
                        decimal amt_ = 0;
                        decimal.TryParse(_amt, out amt_);
                        paymentLinkModel.Amount = amt_;
                    }
                    else
                    {
                        paymentLinkModel.Currency = "USD";
                    }
                    return View(@"~\Views\Home\paymentlink.cshtml", paymentLinkModel);
                }



                if (!string.IsNullOrEmpty(keyword))
                {
                    ViewBag.keyword = textInfo1.ToTitleCase(keyword);
                }

                courseUrl = courseUrl.Replace(".aspx", "");

                if (courseUrl == "contact")
                {
                    ContactUsModel ContactModel = new ContactUsModel();
                    var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
                    ContactModel.ddlCoutry = new SelectList(CountryList, "CountryId", "CountryName");
                    var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
                    var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.Id, x.TimeZoneAbbreviation }).ToList();
                    ContactModel.ddlTimeZone = new SelectList(TimeZoneList, "Id", "TimeZoneAbbreviation");
                    ContactModel.ZoneId = Zone.ZoneById;
                    var PreferLang = Utility.clsExecuteReader<LanguageDetail>.ExecuteReaderList("ProcGetLanguageDetail", null);
                    if (PreferLang != null)
                    {
                        ContactModel.ddlLang = new SelectList(PreferLang, "Id", "Name");
                    }

                    return View(@"~\Views\Home\contact.cshtml", ContactModel);
                }
                else if (courseUrl == "locations")
                    return View(@"~\Views\Home\Locations.cshtml");
                else if (courseUrl == "microsoft-webinar")
                    return View(@"~\Views\Home\microsoftwebinar.cshtml");
                else if (courseUrl == "learning-options")
                    return View(@"~\Views\Home\LearningMethods.cshtml");
                else if (courseUrl == "it-boot-camp-training-courses")
                    return View(@"~\Views\Home\itbootcamptrainingcourses.cshtml");
                else if (courseUrl == "az-900-London")
                    return View(@"~\Views\Home\az900london.cshtml");
                else if (courseUrl.ToLower() == "user-feedback".ToLower())
                    return View(@"~\Views\Home\UserFeedback.cshtml");
                else if (courseUrl == "Oracle-promotional-batch")
                    return View(@"~\Views\Home\Oraclepromotionalbatch.cshtml");
                else if (courseUrl == "about-koenig")
                {
                    return View(@"~\Views\Home\aboutusnew.cshtml");
                }
                else if (courseUrl == "koenig-awards")
                    return View(@"~\Views\Home\KoenigAwards.cshtml");
                else if (courseUrl == "media-report")
                    return View(@"~\Views\Home\MediaReport.cshtml");
                else if (courseUrl.ToLower() == "leadership")
                    return View(@"~\Views\Home\Management.cshtml");
                else if (courseUrl == "happiness")
                    return View(@"~\Views\Home\Happiness.cshtml");
                else if (courseUrl == "placements")
                    return View(@"~\Views\Home\placements.cshtml");
                else if (courseUrl == "az-900-cad")
                    return View(@"~\Views\Home\az900cad.cshtml");

                else if (courseUrl == "az-900-uk")
                    return View(@"~\Views\Home\az900uk.cshtml");
                else if (courseUrl.ToLower() == "filo")
                {
                    var cname = SelectHelper.GetCountryName();
                    UnlimitedTrainingModel _UnlimitedTrainingModel = new UnlimitedTrainingModel();
                    var countryList = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.TimeZoneName != null && x.TimeZoneName != "").Select(x => new { x.CountryId, x.CountryName, x.TimeZoneName }).ToList();
                    var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();

                    var Cid = countryList.Where(x => x.CountryName.ToLower() == cname.ToLower()).Select(x => x.CountryId).FirstOrDefault();
                    var ZoneId = TimeZoneList.Where(x => x.CountryId == Cid).FirstOrDefault();
                    _UnlimitedTrainingModel.CountryId = Cid;
                    _UnlimitedTrainingModel.EnCountryId = Cid;
                    _UnlimitedTrainingModel.ddlCountry = new SelectList(countryList, "CountryId", "CountryName", Cid);
                    if (ZoneId != null)
                    {
                        _UnlimitedTrainingModel.TimeZoneId = ZoneId.Id;
                        _UnlimitedTrainingModel.TimeZone = ZoneId.TimeZoneAbbreviation;

                    }
                    else
                    {

                        var lst = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.ToList();
                        char[] _TimeZoneName = cname.ToCharArray();
                        if (_TimeZoneName.Length > 0)
                        {
                            string searchKey = string.Empty;

                            for (int i = 0; i < _TimeZoneName.Length - 1; i++)
                            {
                                searchKey = searchKey + Convert.ToString(_TimeZoneName[i]);
                                var TimeZoneAbbreviations1 = TimeZoneList.Where(x => x.TimeZoneAbbreviation.StartsWith(searchKey)).FirstOrDefault();
                                if (TimeZoneAbbreviations1 != null)
                                {
                                    _UnlimitedTrainingModel.TimeZoneId = TimeZoneAbbreviations1.Id;
                                    _UnlimitedTrainingModel.TimeZone = TimeZoneAbbreviations1.TimeZoneAbbreviation;

                                }
                            }
                            if (string.IsNullOrEmpty(_UnlimitedTrainingModel.TimeZone))
                            {
                                var _TimeZone = lst.Select(x => new TimeZoneAbbreviationModel { TimeZoneAbbreviation = x.TimeZoneAbbreviation, Id = x.Id }).OrderBy(qu => Guid.NewGuid()).FirstOrDefault();

                                _UnlimitedTrainingModel.TimeZoneId = _TimeZone.Id;
                                _UnlimitedTrainingModel.TimeZone = _TimeZone.TimeZoneAbbreviation;
                            }
                        }
                    }

                    _UnlimitedTrainingModel.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", ZoneId);
                    _UnlimitedTrainingModel.Country = cname;


                    if (TempData["vm"] != null)
                    {
                        UnlimitedTrainingModel _vm = (UnlimitedTrainingModel)TempData["vm"];
                        if (TempData["Message"] != null)
                        {
                            ViewBag.Message = TempData["Message"];
                        }
                        if (TempData["ErrMessage"] != null)
                        {
                            ViewBag.ErrMessage = TempData["ErrMessage"];
                        }

                        _UnlimitedTrainingModel.Name = _vm.Name;
                        _UnlimitedTrainingModel.Email = _vm.Email;
                        _UnlimitedTrainingModel.Message = _vm.Message;
                        _UnlimitedTrainingModel.Subject = _vm.Subject;
                        _UnlimitedTrainingModel.EnCountryId = _vm.EnCountryId;
                    }

                    return View(@"~\Views\Widget\UnlimitedTraining.cshtml", _UnlimitedTrainingModel);
                }

                else if (courseUrl == "az-900-aus")
                    return View(@"~\Views\Home\az900aus.cshtml");

                else if (courseUrl == "ceo")
                    return View(@"~\Views\Home\quotes.cshtml");

                else if (courseUrl == "social-responsibility")
                {

                    SocialResponsibility socialResponsibility = new SocialResponsibility();
                    List<LiveCSRModel> liveCSR = new List<LiveCSRModel>();



                    socialResponsibility.LiveCSRList = (from c in UnitOfWork.KoenigDB.procGetLiveCSR().ToList()
                                                        group c by new
                                                        {
                                                            c.classId,
                                                            c.className,
                                                            c.StudentEnroll
                                                        } into gcs
                                                        select new LiveCSRModel()
                                                        {
                                                            classId = gcs.Key.classId,
                                                            className = gcs.Key.className,
                                                            StudentEnroll = gcs.Key.StudentEnroll,
                                                            subjectName = string.Join(", ", gcs.Select(x => x.subjectName).ToList())
                                                        }).ToList();

                    socialResponsibility.VocationalProjectList = UnitOfWork.KoenigDB.procGetVocationalProject().Select(x => new VocationalProjectModel { StudentEnroll = x.StudentEnroll, StudentPlacement = x.StudentPlacement }).ToList();
                    socialResponsibility.VocationalProjectDetailList = UnitOfWork.KoenigDB.procGetVocationalProjectDetail().Select(X => new VocationalProjectDetailModel
                    {
                        CorperateId = X.CorperateId,
                        CorporateName = X.CorporateName,
                        DateOfJoining = X.DateOfJoining,
                        Name = X.Name,
                        StartingSalary = X.StartingSalary
                    }).ToList();




                    return View(@"~\Views\Home\SocialResponsibility.cshtml", socialResponsibility);
                }





                else if (courseUrl.ToLower() == "oracle-exam-voucher")
                {
                    StudentBuyExam model1 = new StudentBuyExam();
                    SessionHelper _SessionHelper = new SessionHelper();
                    var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName, x.currencyid_for_website }).ToList();
                    model1.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
                    model1.VendorId = 3;
                    var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres");
                    model1.ddlCurrency = new SelectList(UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres").Select(x => new { Name = x.csymbol }).ToList(), "Name", "Name");
                    return View(@"~\Views\Home\OracleExamVoucher.cshtml", model1);
                }
                else if (courseUrl == "vmware-exam-voucher")
                    return View(@"~\Views\Home\VmwareExamVoucher.cshtml");

                else if (courseUrl == "microsoft-exam-voucher")
                    return View(@"~\Views\Home\MicrosoftExamVoucher.cshtml");

                else if (courseUrl == "comptia-exam-voucher")
                    return View(@"~\Views\Home\ComptiaExamVoucher.cshtml");

                else if (courseUrl == "class-room-training")
                    return View(@"~\Views\Home\ClassRoomTraining.cshtml");
                else if (courseUrl == "blog")
                    return View(@"~\Views\Blogs\Index.cshtml", GetBlogCategoryList());
                else if (courseUrl == "blogs")
                    return Redirect("/blog");

                else if (courseUrl.ToLower() == "technology-courses")
                {
                    List<TechnologyModel> AllTechmodel = new List<TechnologyModel>();
                    var AllTeachnology = UnitOfWork.KoenigDB.Proc_GetAllTeachnology(1).ToList();
                    Parallel.ForEach(AllTeachnology, tech =>
                    {
                        TechnologyModel _model = new TechnologyModel();
                        _model.CourseCount = !string.IsNullOrEmpty(tech.CourseCount) ? tech.CourseCount.Split('_')[0] : "";
                        _model.VendorId = !string.IsNullOrEmpty(tech.CourseCount) ? tech.CourseCount.Split('_')[1] : "";
                        _model.VendorName = !string.IsNullOrEmpty(tech.CourseCount) ? tech.CourseCount.Split('_')[2] : "";
                        _model.VendorIdList = _model.VendorId.Split(',').ToList();
                        _model.TECHNAME = tech.TECHNAME;
                        _model.Url = tech.Url;
                        _model.TECHID = tech.TECHID ?? 0;
                        AllTechmodel.Add(_model);
                    });

                    return View(@"~\Views\Technology\AllTechnology.cshtml", AllTechmodel);
                }
                else if (courseUrl.ToLower() == "career")
                {
                    EmployeeTestimonialModel TestimonialModel = new EmployeeTestimonialModel();
                    TestimonialModel.JobList = GetJobList();
                    TestimonialModel.EmployeeTestimonialList = UnitOfWork.KoenigDB.ProcGetEmployeeTestimonial().Select(
                        x => new EmployeeTestimonialListModel
                        {
                            Date = x.Date,
                            Designation = x.Designation,
                            DesignationId = x.DesignationId,
                            EMPId = x.EMPId,
                            FeedBack = x.FeedBack,
                            FirstName = x.FirstName,
                            Id = x.Id,
                            LastName = x.LastName,
                            PhotoPath1 = x.PhotoPath1,
                            PhotoPath2 = x.PhotoPath2
                        }).ToList();

                    return View(@"~\Views\Home\Career.cshtml", TestimonialModel);
                }


                else if (courseUrl == "yoga-classes")
                    return View(@"~\Views\Home\YogaClasses.cshtml");

                else if (courseUrl == "job-opening")
                {
                    return Redirect("/career");
                }
                else if (courseUrl.ToLower() == "upcoming-webinars".ToLower())
                {
                    if (source == "koenig1" && (country.ToLower()== "new zealand"|| country.ToLower() == "australia"))
                    {
                        return Redirect("/new-zealand");
                    }

                    int Wid = 0;
                    if (!string.IsNullOrEmpty(wb))
                    {
                        int.TryParse(wb.Replace("ier", "").Replace("arew", "").Trim(), out Wid);
                    }


                    ViewBag.Wid = Wid;
                    ViewBag.Source = source;
                    List<WebinarTableModel> Listmodel = new List<WebinarTableModel>();
                    Listmodel = UnitOfWork.KoenigDB.procGetWebinar()
                        .Select(x => new WebinarTableModel
                        {
                            WebinarID = x.WebinarID,
                            TrainerID = x.TrainerID,
                            KeyPoint = x.KeyPoint,
                            WebinarUrl = x.WebinarUrl,
                            CountryID = x.CountryID,
                            CityID = x.CityID,
                            WebsiteHtml = x.WebsiteHtml,
                            Date = x.Date,
                            CName = x.CName,
                            CourseURL = x.CourseURL,
                            RecordedVideoLink = x.RecordedVideoLink,
                            Time = x.Time,
                            TimeZone = x.TimeZone,
                            TrainerName = x.TrainerName,
                            EmpId = x.EmpId ?? 0,
                            CId = x.CId,
                            Type = x.Type,
                            Topic = x.Topic,
                            Duration = x.Duration,
                            VendorId = x.VendorId ?? 0
                        }).ToList();

                    return View(@"~\Views\Home\UpcomingWebinars.cshtml", Listmodel);
                }
                else if (courseUrl.ToLower() == "microsoft-webinars".ToLower())
                {

                    List<WebinarTableModel> Listmodel = new List<WebinarTableModel>();
                    Listmodel = UnitOfWork.KoenigDB.procGetMicrosoftWebinar()
                        .Select(x => new WebinarTableModel
                        {
                            WebinarID = x.WebinarID,
                            TrainerID = x.TrainerID,
                            KeyPoint = x.KeyPoint,
                            WebinarUrl = x.WebinarUrl,
                            CountryID = x.CountryID,
                            CityID = x.CityID,
                            WebsiteHtml = x.WebsiteHtml,
                            Date = x.Date,
                            CName = x.CName,
                            CourseURL = x.CourseURL,
                            RecordedVideoLink = x.RecordedVideoLink,
                            Time = x.Time,
                            TimeZone = x.TimeZone,
                            TrainerName = x.TrainerName,
                            EmpId = x.EmpId ?? 0,
                            CId = x.CId,
                            Type = x.Type,
                            Topic = x.Topic,
                            Duration = x.Duration,
                            VendorId = x.VendorId ?? 0
                        }).ToList();

                    return View(@"~\Views\Home\UpcomingMicrosoftWebinars.cshtml", Listmodel);
                }
                else if (courseUrl.ToLower() == "free-microsoft-workshops")
                {

                    List<WebinarTableModel> Listmodel = new List<WebinarTableModel>();
                    Listmodel = UnitOfWork.KoenigDB.procGetWebinar()
                        .Select(x => new WebinarTableModel
                        {
                            WebinarID = x.WebinarID,
                            TrainerID = x.TrainerID,
                            KeyPoint = x.KeyPoint,
                            WebinarUrl = x.WebinarUrl,
                            CountryID = x.CountryID,
                            CityID = x.CityID,
                            WebsiteHtml = x.WebsiteHtml,
                            Date = x.Date,
                            CName = x.CName,
                            CourseURL = x.CourseURL,
                            RecordedVideoLink = x.RecordedVideoLink,
                            Time = x.Time,
                            TimeZone = x.TimeZone,
                            TrainerName = x.TrainerName,
                            EmpId = x.EmpId ?? 0,
                            CId = x.CId,
                            Type = x.Type,
                            Topic = x.Topic,
                            Duration = x.Duration
                        }).ToList();

                    return View(@"~\Views\Home\MsUpcomingWebinars.cshtml", Listmodel);
                }



                else if (courseUrl == "system-and-application-hacking")
                    return View(@"~\Views\Home\systemandapplicationhacking.cshtml");

                else if (courseUrl == "superior-ilt")
                    return View(@"~\Views\Home\Superiorilt.cshtml");

                else if (courseUrl == "privacy-policy")
                    return View(@"~\Views\Home\PrivacyPolicy.cshtml");

                else if (courseUrl == "sitemap")
                    return Redirect("sitemap.xml");
                else if (courseUrl == "tos")
                    return View(@"~\Views\Home\tos.cshtml");
                else if (courseUrl == "designing-and-implementing-a-data-science-solution-on-azure-training")
                    return View(@"~\Views\Home\webinarDP100T01.cshtml");
                else if (courseUrl == "superior-ilt")
                    return View(@"~\Views\Home\Superiorilt.cshtml");
                else if (courseUrl.ToLower() == "feedback".ToLower())
                    return View(@"~\Views\Feedback\Index.cshtml");
                else if (courseUrl == "corporate-it-training-courses")
                {
                    ViewBag.Country = country;
                    ViewBag.Url = courseUrl;
                    ViewBag.isGTR = isGTR;
                    //  return View(@"~\Views\AllCourse\Corporate_IT_Training_Courses.cshtml");
                    // return View(@"~\Views\Vendor\Corporate_IT_Training_Courses.cshtml");

                    if (TempData["AllCourseFormat"] != null && Convert.ToString(TempData["AllCourseFormat"]) == "NewFormat")
                    {
                        TempData["AllCourseFormat"] = "NewFormat";
                        return View(@"~\Views\AllCourse\Corporate_IT_Training_Courses.cshtml");
                    }
                    else if (TempData["AllCourseFormat"] != null && Convert.ToString(TempData["AllCourseFormat"]) == "OldFormat")
                    {
                        TempData["AllCourseFormat"] = "OldFormat";
                        return View(@"~\Views\Vendor\Corporate_IT_Training_Courses.cshtml");
                    }
                    else
                    {
                        return View(@"~\Views\Vendor\Corporate_IT_Training_Courses.cshtml");
                    }


                }
                else if (courseUrl == "london")
                    return View(@"~\Views\Home\london.cshtml");

                else if (courseUrl == "sydney")
                    return View(@"~\Views\Home\Sydneycenter.cshtml");
                else if (courseUrl == "exam-prep")
                    return View(@"~\Views\Home\ExamPrep.cshtml");
                else if (courseUrl == "az-900-usa")
                    return View(@"~\Views\Home\az900usa.cshtml");
                else if (courseUrl == "free-course-advice")
                    return View(@"~\Views\Home\freecourseadvice.cshtml");

                else if (courseUrl == "msc")
                    return View(@"~\Views\Course\CoursePage.cshtml", GetCourse("microsoft-azure-fundamentals-training", country));


                var allDataModel = UnitOfWork.KoenigDB.tblLocal_Page.Where(x => x.URL == courseUrl.ToLower() && x.IsActive == true).Select(x => x.Type).FirstOrDefault();
                if (allDataModel != null)
                {
                    if (allDataModel == 1)
                    {
                        return View(@"~\Views\Vendor\LocalVendorPage.cshtml", await GetVendorCourse_v2(courseUrl, country));
                    }
                    else if (allDataModel == 2)
                    {
                        return View(@"~\Views\Technology\TechnologyLocalPage.cshtml", await GetTechnologyCourseViewV1(courseUrl, country));
                    }
                    else if (allDataModel == 3)
                    {

                        CourseDetailViewModel Localmodel = new CourseDetailViewModel();

                        Localmodel = await GetCourseDetailLocalPageAsync(courseUrl, country);
                        if (Localmodel != null && Localmodel.CourseId == 0)
                        {
                            string newUrl404 = string.Empty;
                            string rootUr404l = Convert.ToString(WebConfigurationManager.AppSettings["rootUrl"]);
                            string Str_404 = SelectHelper.return404();
                            newUrl404 = string.Concat(rootUr404l, "Error404.html");
                            Response.StatusCode = (int)HttpStatusCode.NotFound;
                            Response.Status = "404 NotFound";
                            Response.AppendHeader("Location", newUrl404);
                            Response.TrySkipIisCustomErrors = true;
                            return View("Error404");
                        }

                        return View(@"~\Views\Course\LocalDetailPage.cshtml", Localmodel);
                    }
                }

                var RedirctionData = await GetTypeByURL(courseUrl, country);

                if (RedirctionData.Type != "Course")
                {
                    if (RedirctionData.Type == "Vendor")
                    {

                        //string PageName = "VendorPage.cshtml";
                        string PageName = "CourseList.cshtml";
                        if (Session["VendorFormatPage"] != null && Session["VendorFormatPage"].ToString().ToLower() == "VendorPage.cshtml".ToLower())
                        {
                            PageName = Session["VendorFormatPage"].ToString();
                            return View(@"~\Views\Vendor\" + PageName, await GetVendorCourse_v1(courseUrl, "Vendor", country));
                        }
                        else if (Session["VendorFormatPage"] != null && Session["VendorFormatPage"].ToString().ToLower() == "CourseList.cshtml".ToLower())
                        {
                            PageName = Session["VendorFormatPage"].ToString();
                            return View(@"~\Views\Vendor\" + PageName, await GetVendorCourse(courseUrl, "Vendor", country));
                        }
                        else
                        {
                            return View(@"~\Views\Vendor\" + PageName, await GetVendorCourse_v1(courseUrl, "Vendor", country));
                        }

                    }

                    else if (RedirctionData.Type == "Technology")
                    {
                        //string PageName = "TechnologyPage.cshtml";
                        string PageName = "TechnologyDeatils.cshtml";
                        if (Session["TechFormatPage"] != null)
                        {
                            PageName = Session["TechFormatPage"].ToString();
                        }

                        return View(@"~\Views\Technology\" + PageName, await GetTechnologyCourseView(RedirctionData.url, country));
                    }
                    else if (RedirctionData.Type == "Certification")
                    {
                        var certmodel = GetCertificationView(RedirctionData.url, country, region);
                        if (certmodel == null)
                        {
                            //if (country.ToLower() == "canada")
                            if (region.ToLower() == "British Columbia".ToLower())
                            {
                                string newUrl404 = string.Empty;
                                string rootUr404l = Convert.ToString(WebConfigurationManager.AppSettings["rootUrl"]);
                                string Str_404 = SelectHelper.return404();
                                newUrl404 = string.Concat(rootUr404l, "Error404.html");
                                Response.StatusCode = (int)HttpStatusCode.NotFound;
                                Response.Status = "404 NotFound";
                                Response.AppendHeader("Location", newUrl404);
                                Response.TrySkipIisCustomErrors = true;
                                return View("Error404");
                            }
                        }

                        return View(@"~\Views\Course\CertDetails.cshtml", certmodel);
                    }
                    //return RedirectToAction("CertDetails", "Course", new { courseUrl = courseUrl });
                    else if (RedirctionData.Type == "Chapter")
                        return View(@"~\Views\Topic\Index.cshtml", GetTopicView(RedirctionData.url));
                    else
                    {


                        //if (Utility.UrlsToRedirect.GetAll().Where(x => x.OldUrl.ToLower() == courseUrl.ToLower()).Any())
                        //{
                        if (Response.StatusCode != 301)
                        {
                            string rootUrl = Convert.ToString(WebConfigurationManager.AppSettings["rootUrl"]);
                            string newUrl = string.Empty;
                            var Redirection_301 = UnitOfWork.CourseMasterDB.tblCourseUrl301.Where(x => x.CurrentURL == courseUrl).FirstOrDefault();
                            if (Redirection_301 != null)
                            {
                                newUrl = string.Concat(rootUrl, Redirection_301.NewURL);
                                Response.StatusCode = 301;
                                Response.Status = "301 Moved Permanently";
                                Response.AppendHeader("Location", newUrl);
                                //return RedirectPermanent(Redirection_301.NewURL);
                                return RedirectPermanent(newUrl);
                            }
                            else
                            {

                                System.Data.SqlClient.SqlParameter[] param404 = {
                            new System.Data.SqlClient.SqlParameter("@url",courseUrl)};
                                var _list = Utility.clsExecuteReader<VendorCertCourModel>.ExecuteReaderList("GetTypeByURL_404", param404);
                                if (_list != null && _list.Any())
                                {
                                    string Str_410 = SelectHelper.return410();
                                    newUrl = string.Concat(rootUrl, "Error410.html");
                                    Response.StatusCode = (int)HttpStatusCode.Gone;
                                    Response.Status = "410 Gone";
                                    Response.AppendHeader("Location", newUrl);
                                    Response.TrySkipIisCustomErrors = true;
                                    return View("Error410");

                                }
                                else
                                {

                                    var coursedetal = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CourseURL == courseUrl).Any();
                                    var TechVend = UnitOfWork.CourseMasterDB.MST_CATEGOTY_LIST.Where(x => x.CUrl == courseUrl).Any();
                                    if (!coursedetal && !TechVend)
                                    {
                                        string Str_410 = SelectHelper.return410();
                                        newUrl = string.Concat(rootUrl, "Error404.html");
                                        Response.StatusCode = (int)HttpStatusCode.NotFound;
                                        Response.Status = "404 NotFound";
                                        Response.AppendHeader("Location", newUrl);
                                        Response.TrySkipIisCustomErrors = true;
                                        return View(@"~\Views\Course\Error404.cshtml");
                                    }
                                    else
                                    {
                                        return RedirectToActionPermanent("Index", "Home");
                                    }


                                }

                            }


                        }


                    }
                }
                courseUrl = RedirctionData.url;
                string connStr = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;

                CourseDetailViewModel model = new CourseDetailViewModel();

                var vm = await GetCourseDetailAsync(courseUrl, country, region);
                if (vm != null && vm.CourseId > 0)
                {
                    //string[] Carr = { "india", "mexico", "africa", "nepal" };
                    //  string[] Carr = { "india", "mexico", "africa" };
                    model = vm;

                    //if ((Carr.Contains(country.ToLower()) == true || Carr.Contains(ContinentName.ToLower()) == true))
                    //if (Display_Fee_From_SS3)
                    //{
                    //    if (model.VendorId == 7)
                    //    {
                    //        Parallel.Invoke(async () =>
                    //        {
                    //            var _date = await GetGetOnlineScheduleAsync(model.CourseId, country, model.StDuration ?? 0, model.VendorId ?? 0);
                    //            model.SsTable3 = _date.SsTable3;
                    //            model.WeekEndDate = _date.WeekEndDate;
                    //        }

                    //        );

                    //    }

                    //}
                    //else
                    //{
                    //    if (model.VendorId == 7)
                    //    {
                    //        Parallel.Invoke(async () =>
                    //        {
                    //            var _date = await GetGetOnlineScheduleAsync(model.CourseId, country, model.StDuration ?? 0, model.VendorId ?? 0);
                    //            model.SsTable3 = _date.SsTable3;
                    //            model.WeekEndDate = _date.WeekEndDate;
                    //        }

                    //        );

                    //    }

                    //}




                }
                else
                {
                    // if (country.ToLower() == "canada")
                    if (region.ToLower() == "British Columbia".ToLower())
                    {

                        string newUrl404 = string.Empty;
                        string rootUr404l = Convert.ToString(WebConfigurationManager.AppSettings["rootUrl"]);
                        string Str_404 = SelectHelper.return404();
                        newUrl404 = string.Concat(rootUr404l, "Error404.html");
                        Response.StatusCode = (int)HttpStatusCode.NotFound;
                        Response.Status = "404 NotFound";
                        Response.AppendHeader("Location", newUrl404);
                        Response.TrySkipIisCustomErrors = true;
                        return View("Error404");
                    }


                    return RedirectToActionPermanent("Index", "Home");
                }

                if (model.TypeOfCourse == 5)
                {
                    return View("PrepCoursePage", model);
                }
                else
                {

                    return View("Details", model);
                }


            }
            catch (Exception ex)
            {
                if (Session["Error"] == null)
                {
                    Session["Error"] = 1;
                    MailUtility.ExptionMail(ex, courseUrl);
                    return RedirectPermanent(courseUrl);
                }
                else
                {
                    return Redirect("/CustomError/NotFound");
                }

            }

        }



        [HttpPost]
        public ActionResult SubmitData(string StdName, string StdEmail, string StdDesignation,string CompanyName)
        {
            try
            {
                //var StdName = Request.Form["Std-Name"];
                //var StdEmail = Request.Form["Std-Email"];
                //var StdDesignation = Request.Form["Std-Des"];

                DataSet ds = new DataSet();
                string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Proc_InsertDataForAzureAIBootcamp";
                cmd.Parameters.AddWithValue("@Name", StdName);
                cmd.Parameters.AddWithValue("@Email", StdEmail);
                cmd.Parameters.AddWithValue("@Designation", StdDesignation);
                cmd.Parameters.AddWithValue("@Company", CompanyName);


                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                con.Close();

                var isSuccess = true;
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        isSuccess = Convert.ToString(ds.Tables[0].Rows[0]["Result"]) == "1";
                    }
                }
                if (isSuccess)
                {
                    DateTime date = DateTime.Now;
                    string formattedDate = $"{date.Day}{(date.Day % 10 == 1 && date.Day != 11 ? "st" : date.Day % 10 == 2 && date.Day != 12 ? "nd" : date.Day % 10 == 3 && date.Day != 13 ? "rd" : "th")} {date:MMM yyyy}";
                    RegionInfo region = new RegionInfo(CultureInfo.CurrentCulture.Name);
                    string body = "";

                    body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
                    body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
                    body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
                    body = body + "<td><font class=td2><div align=justify>" + StdName + "</div></font></td></tr>";
                    body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
                    body = body + "<td><font class=td2><div align=justify>" + StdEmail + "</div></font></td></tr>";


                    if (!string.IsNullOrEmpty(StdDesignation))
                    {
                        body = body + "<tr><td width='35%'><font class=td1>Designation</font></td>";
                        body = body + "<td><font class=td2><div align=justify>" + StdDesignation + "</div></font></td></tr>";
                    }
                    if (!string.IsNullOrEmpty(CompanyName))
                    {
                        body = body + "<tr><td width='35%'><font class=td1>Company Name</font></td>";
                        body = body + "<td><font class=td2><div align=justify>" + CompanyName + "</div></font></td></tr>";
                    }


                    body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

                    try { SmtpMail.SmtpServer = "LOCALHOST"; }
                    catch { }
                    try
                    {

                        var toEmail = StdEmail;
                        var cc = "ajay.kapoor@koenig-solutions.com;kunal.singh@koenig-solutions.com";
                        var bcc = "maitri.rana@koenig-solutions.com";
                        //cc = "";

                        String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                        String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                        using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                        {
                            if (!String.IsNullOrEmpty(toEmail))
                            {
                                if (toEmail.Contains(";"))
                                {
                                    string[] strrr = toEmail.Split(';');

                                    for (int i = 0; i < strrr.Count(); i++)
                                    {
                                        mail.To.Add(new System.Net.Mail.MailAddress(strrr[i].ToString()));
                                    }

                                }
                                else
                                {
                                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                                }
                            }
                            if (!String.IsNullOrEmpty(cc))
                            {
                                if (cc.Contains(";"))
                                {
                                    string[] strrr = cc.Split(';');

                                    for (int i = 0; i < strrr.Count(); i++)
                                    {
                                        mail.CC.Add(new System.Net.Mail.MailAddress(strrr[i].ToString()));
                                    }

                                }
                                else
                                {
                                    mail.CC.Add(new System.Net.Mail.MailAddress(cc));
                                }
                            }

                            if (!String.IsNullOrEmpty(bcc))
                            {
                                if (bcc.Contains(";"))
                                {
                                    string[] strrr = bcc.Split(';');

                                    for (int i = 0; i < strrr.Count(); i++)
                                    {
                                        mail.Bcc.Add(new System.Net.Mail.MailAddress(strrr[i].ToString()));
                                    }

                                }
                                else
                                {
                                    mail.Bcc.Add(new System.Net.Mail.MailAddress(bcc));
                                }
                            }

                            mail.From = new System.Net.Mail.MailAddress(userName);
                            mail.Subject = "Exclusive Education K-12 Bootcamp";
                            mail.Body = body;
                            mail.IsBodyHtml = true;
                            System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                            client.Host = "smtp.office365.com";
                            client.Credentials = new System.Net.NetworkCredential(userName, password);
                            client.Port = 587;
                            client.EnableSsl = true;
                            try
                            {
                                client.Send(mail);
                            }
                            catch (Exception ex)
                            {

                            }
                        }

                    }
                    catch { }
                    return Json(new { response = "success" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { response = "fail" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch { return Json(new { response = "fail" }, JsonRequestBehavior.AllowGet); }
        }



        #region GetDataUsingApi

        public void EnrollVisitor(string offeringId, string visitorId)
        {
            var jsonContent = Newtonsoft.Json.JsonConvert.SerializeObject(
                   new
                   {
                       visitorId = visitorId,
                       offeringId = offeringId,
                       initialEnrollmentDate = DateTime.Now.Date.ToString("yyyy-MM-dd"),
                       status = 1
                   });
            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT header
                client.DefaultRequestHeaders.Add("x-api-version", "v1");
                client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", "c8621c108dd44d2c87ed96681b4b93a5");
                client.DefaultRequestHeaders.Add("Ocp-Apim-Trace", "true");
                var httpRequestMessage = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri("https://wwliltbvtcore-apimgmt.azure-api.net/manage-enrollments/enrollments"),
                    Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
                };
                var offeringResponse = client.SendAsync(httpRequestMessage);
                var success = offeringResponse.Result.StatusCode;
                if (Convert.ToInt32(success) >= 200 && Convert.ToInt32(success) <= 206)
                {
                    SqlParameter[] enrollmentParameter = {
                    new SqlParameter("@type",8),
                    new SqlParameter("@visitor_id",visitorId),
                    new SqlParameter("@offering_id",offeringId),
                    new SqlParameter("@name","Enrolled")
                };
                    var checkEnrollment = clsExecuteReader<Enrollment>.ExecuteReader("usp_microsoft_learn_operations_Azure", enrollmentParameter);
                }

                {

                }
            }
            catch (Exception ex)
            {

            }
        }
        public async Task<GetTypeByURL_Result> GetTypeByURL(string courseUrl, string country)
        {
            GetTypeByURL_Result _modle = new GetTypeByURL_Result();
            _modle = UnitOfWork.KoenigDB.GetTypeByURL(courseUrl, country).FirstOrDefault();
            return _modle;
        }
        public async Task<CourseDetailViewModel> GetCourseDetailLocalPageAsync(string courseUrl, string country)
        {
            string APIUrl = SessionHelper.AppSettingUrl("apirootUrl");

            CourseDetailViewModel model = new CourseDetailViewModel();
            try
            {

                using (var db = new KoeingEntities())
                {
                    var vm = await Task.Run(() => db.GetCourseByUrlPlus_V6(courseUrl, country).FirstOrDefault());
                    if (vm != null)
                    {
                        #region new Code ModifiedDate_15_07_2020
                        #region New Changes
                        clsEntityModel clsEntityModel = new clsEntityModel();
                        var _newversion = clsEntityModel.GetNewCourseVersion(vm.CourseId);

                        #endregion

                        try
                        {


                            model = new CourseDetailViewModel()
                            {
                                AssignmentIDForVideo = vm.Assignment_ID_For_Video ?? 0,
                                OfficialCoursewar = vm.OfficialCoursewar,
                                IsFreelancerShowFee = vm.IsFreelancerShowFee ?? false,
                                QubitsPaperSet = vm.QubitsPaperSet ?? 0,
                                TypeOfCourse = vm.TypeOfCourse,
                                IsShowFree = vm.IsShowFree ?? false,
                                IsFourHoursShow = vm.IsFourHoursshow ?? false,
                                IsILORecording = vm.IsILORecording ?? false,
                                og_image_path = vm.og_image_path,
                                ExpiryDate = vm.ExpiryDate,
                                IsNoIndexNofollow = vm.NoIndex ?? false,
                                IsFreelancer = vm.IsFreelancer ?? false,
                                CurrencyId = SelectHelper.GetCurency(country),
                                CourseCode = vm.CCode != null ? vm.CCode : "",
                                VendorName = vm.VName != null ? vm.VName : "",
                                NewVersionCourseName = _newversion.CourseName,
                                NewVersionCourseURL = string.IsNullOrEmpty(_newversion.CourseURL) == true ? "" : _newversion.CourseURL.Replace(".aspx", "").Trim(),
                                CourseId = vm.CourseId,
                                CourseName = vm.CourseName,
                                CourseURL = vm.URL,
                                MetaTitle = vm.MetaTitle,
                                MetaKeyword = vm.MetaKeyword,
                                MetaDescription = vm.MetaDescription,
                                CourseIntro = vm.CourseIntro,
                                CouseAudience = vm.CouseAudience,
                                CoursePreRequisites = vm.CoursePreRequisites,
                                UploadFilePath = (vm.UploadFilePath == null ? "" : vm.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/")),
                                StDuration = vm.StDuration,
                                ExamCode = vm.ExamCode,
                                country = country,
                                QuestionCount = vm.QuestionCount,
                                VendorId = vm.VendorId,
                                Heading = vm.Heading,
                                CourseModuleList = String.IsNullOrEmpty(vm.CourseModule) ? new List<CourseModuleListModel>() :
                            (from c in Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseModuleModel>>(vm.CourseModule)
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
                             }).ToList(),
                                CourseBreadCrumbs = string.IsNullOrEmpty(vm.BreadCrumbs) ? new List<CourseBreadCrumbs>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseBreadCrumbs>>(vm.BreadCrumbs),
                                similarCourse = string.IsNullOrEmpty(vm.SimilarCourse) ? new SimilarCourseModel() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<SimilarCourseModel>>(vm.SimilarCourse).FirstOrDefault(),
                                CurrenyWithDisplyFromSS3 = string.IsNullOrEmpty(vm.CurrenyWithDisplyFromSS3) ? new CurrenyWithDisplyFromSS3Model() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CurrenyWithDisplyFromSS3Model>>(vm.CurrenyWithDisplyFromSS3).FirstOrDefault()
                            };
                            model.GetBaner = await GetBaner(model.CourseId);
                            model.VendorName = vm.VName != null ? vm.VName : "";
                            model.country = country;
                            model.QuestionCount = vm.QuestionCount;
                            model.Summary = vm.Summary;
                            model.OverViewHeading = vm.OverViewHeading;
                            model.IsShowFaq = vm.IsShowFaq ?? false;
                            model.IsShowfeedback = vm.IsShowfeedback ?? false;
                        }
                        catch (Exception e)
                        {

                            var ss = e;
                        }

                        if (model.CurrenyWithDisplyFromSS3.Display_Fee_From_SS3 == true)
                        {

                            if (!model.IsFreelancer)
                            {
                                var AutoFeeForSS3 = clsCourseHelper.GetautoFeeForSS3(model.CourseId, model.CurrenyWithDisplyFromSS3.CountryId);
                                var ttFee = clsCourseHelper.GetautoFeeForSS3(model.CourseId, 209);
                                model.BaseAutoFeeForSS3 = AutoFeeForSS3;
                                if (AutoFeeForSS3.Show_domestic_or_international == "Domestic")
                                {
                                    if (model.CurrenyWithDisplyFromSS3.Currency == "INR" && model.country == "india")
                                    {
                                        model.AutoFeeForSS3 = AutoFeeForSS3;
                                    }
                                    else
                                    {
                                        model.AutoFeeForSS3.Ps_Fee_Domestic_GT = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_Domestic_GT), model.CurrenyWithDisplyFromSS3.Currency));
                                        model.AutoFeeForSS3.Ps_Fee_1On1_Domestic = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_1On1_Domestic), model.CurrenyWithDisplyFromSS3.Currency));
                                        model.AutoFeeForSS3.Show_domestic_or_international = AutoFeeForSS3.Show_domestic_or_international;
                                    }
                                    if (AutoFeeForSS3 != null && AutoFeeForSS3.CourseWare_CostIndiaCWType != null && AutoFeeForSS3.CourseWare_CostIndiaCWType.ToLower().Contains("w/exam"))
                                    {
                                        model.AutoFeeForSS3.ExamInclude = "(Include Exam)";
                                    }
                                    model.AutoFeeForSS3.ILTIndiaUSD = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILTIndiaUSD), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.ILTIDubaiUSD = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILTIDubaiUSD), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.TTFee = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(ttFee.ILO_Fee_1On1), model.CurrenyWithDisplyFromSS3.Currency));

                                }
                                else
                                {

                                    model.AutoFeeForSS3.ILO_Fee_GT = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_GT), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.ILO_Fee_1On1 = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_1On1), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.Show_domestic_or_international = AutoFeeForSS3.Show_domestic_or_international;
                                    if (AutoFeeForSS3 != null && AutoFeeForSS3.MaxCWCostForILOCWType != null && AutoFeeForSS3.MaxCWCostForILOCWType.ToLower().Contains("w/exam"))
                                    {
                                        model.AutoFeeForSS3.ExamInclude = "(Include Exam)";
                                    }
                                    model.AutoFeeForSS3.ILTIndiaUSD = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILTIndiaUSD), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.ILTIDubaiUSD = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILTIDubaiUSD), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.TTFee = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(ttFee.ILO_Fee_1On1), model.CurrenyWithDisplyFromSS3.Currency));
                                }
                            }
                            else
                            {
                                int CourseId = model.CourseId;
                                if (!model.IsFreelancerShowFee)
                                {
                                    CourseId = 0;
                                }

                                var AutoFeeForSS3 = clsCourseHelper.GetautoFLFeeForSS3(CourseId, model.CurrenyWithDisplyFromSS3.CountryId);
                                model.BaseAutoFeeForSS3 = AutoFeeForSS3;
                                if (AutoFeeForSS3.Show_domestic_or_international == "Domestic")
                                {
                                    if (model.CurrenyWithDisplyFromSS3.Currency == "INR" && model.country == "india")
                                    {
                                        model.AutoFeeForSS3 = AutoFeeForSS3;
                                    }
                                    else
                                    {
                                        model.AutoFeeForSS3.Ps_Fee_Domestic_GT = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_Domestic_GT), model.CurrenyWithDisplyFromSS3.Currency));
                                        model.AutoFeeForSS3.Ps_Fee_1On1_Domestic = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_1On1_Domestic), model.CurrenyWithDisplyFromSS3.Currency));
                                        model.AutoFeeForSS3.Show_domestic_or_international = AutoFeeForSS3.Show_domestic_or_international;
                                    }
                                    if (AutoFeeForSS3 != null && AutoFeeForSS3.CourseWare_CostIndiaCWType != null && AutoFeeForSS3.CourseWare_CostIndiaCWType.ToLower().Contains("w/exam"))
                                    {
                                        model.AutoFeeForSS3.ExamInclude = "(Include Exam)";
                                    }
                                }
                                else
                                {

                                    model.AutoFeeForSS3.ILO_Fee_GT = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_GT), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.ILO_Fee_1On1 = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_1On1), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.Show_domestic_or_international = AutoFeeForSS3.Show_domestic_or_international;
                                    if (AutoFeeForSS3 != null && AutoFeeForSS3.MaxCWCostForILOCWType != null && AutoFeeForSS3.MaxCWCostForILOCWType.ToLower().Contains("w/exam"))
                                    {
                                        model.AutoFeeForSS3.ExamInclude = "(Include Exam)";
                                    }
                                }
                            }
                        }

                        #endregion


                    }
                }
            }
            catch (Exception ex)
            { }


            return model;
        }
        public async Task<CourseDetailViewModel> GetCourseDetailAsync(string courseUrl, string country, string region)
        {
            string APIUrl = SessionHelper.AppSettingUrl("apirootUrl");

            CourseDetailViewModel model = new CourseDetailViewModel();
            try
            {

                model = await GetCourseDetailFromCacheAsync(courseUrl, country, region);
            }
            catch (Exception ex)
            { }


            return model;
        }
        public async Task<CourseDetailViewModel> GetCourseDetailFromCacheAsync(string courseUrl, string country, string region)
        {
            string APIUrl = SessionHelper.AppSettingUrl("apirootUrl");

            CourseDetailViewModel model = new CourseDetailViewModel();

            using (var db = new KoeingEntities())
            {
                var vm = await Task.Run(() => db.GetCourseByUrlPlus_V17(courseUrl, country, region).FirstOrDefault());
                if (vm != null)
                {
                    #region new Code ModifiedDate_15_07_2020
                    #region New Changes
                    clsEntityModel clsEntityModel = new clsEntityModel();
                    var _newversion = clsEntityModel.GetNewCourseVersion(vm.CourseId);
                    var Currency = string.IsNullOrEmpty(vm.Online_fee) == true ? "" : vm.Online_fee.Split(' ').FirstOrDefault();

                    #endregion

                    try
                    {


                        model = new CourseDetailViewModel()
                        {
                            ExternalLink = vm.ExternalLink,
                            RemoteLabCost = vm.RemoteLabCost ?? 0,
                            AssignmentIDForVideo = vm.Assignment_ID_For_Video ?? 0,
                            OfficialCoursewar = vm.OfficialCoursewar,
                            IsFreelancerShowFee = vm.IsFreelancerShowFee ?? false,
                            FlexiSampleUrl = vm.flexi_sample_url,
                            QubitsPaperSet = vm.QubitsPaperSet ?? 0,
                            TypeOfCourse = vm.TypeOfCourse,
                            IsShowFree = vm.IsShowFree ?? false,
                            IsFourHoursShow = vm.IsFourHoursshow ?? false,
                            IsILORecording = vm.IsILORecording ?? false,
                            og_image_path = vm.og_image_path,
                            ExpiryDate = vm.ExpiryDate,
                            IsNoIndexNofollow = vm.NoIndex ?? false,
                            TECHID = vm.TechId ?? 0,
                            IsFreelancer = vm.IsFreelancer ?? false,
                            CurrencyId = Currency,
                            CourseCode = vm.CCode != null ? vm.CCode : "",
                            VendorName = vm.VName != null ? vm.VName : "",
                            NewVersionCourseName = _newversion.CourseName,
                            NewVersionCourseURL = string.IsNullOrEmpty(_newversion.CourseURL) == true ? "" : _newversion.CourseURL.Replace(".aspx", "").Trim(),
                            CourseId = vm.CourseId,
                            CourseName = vm.CourseName,
                            CourseURL = vm.CourseURL,
                            MetaTitle = vm.MetaTitle,
                            MetaKeyword = vm.MetaKeyword,
                            MetaDescription = vm.MetaDescription,
                            CourseIntro = vm.CourseIntro,
                            CouseAudience = vm.CouseAudience,
                            CoursePreRequisites = vm.CoursePreRequisites,
                            UploadFilePath = (vm.UploadFilePath == null ? "" : vm.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/")),
                            StDuration = vm.StDuration,
                            ExamCode = vm.ExamCode,
                            country = country,
                            QuestionCount = vm.QuestionCount,
                            CountryType = vm.CountryType,
                            IsAuthorized = vm.IsAuthorized,
                            IsAuthorizedDubai = vm.IsAuthorizedDubai,
                            Online_fee = vm.Online_fee,
                            VendorId = vm.VendorId,
                            Heading = vm.Heading,
                            TotalNR = vm.TotalNR,
                            TotalNRForPs_Fee = vm.TotalNRForPs_Fee,
                            PSFeeAsPerFormula = vm.PSFeeAsPerFormula,
                            ExamCost = vm.ExamCost,
                            CertificateLink = vm.CertificateLink,
                            LogoPath = vm.LogoPath,
                            CertificateLogo = vm.CertificateLogo,
                            CourseBreadCrumbs = string.IsNullOrEmpty(vm.BreadCrumbs) ? new List<CourseBreadCrumbs>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseBreadCrumbs>>(vm.BreadCrumbs),
                            similarCourse = string.IsNullOrEmpty(vm.SimilarCourse) ? new SimilarCourseModel() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<SimilarCourseModel>>(vm.SimilarCourse).FirstOrDefault(),
                            KoenigCraftedList = string.IsNullOrEmpty(vm.KoenigCraftedCourses) ? new List<KoenigCraftedCoursesModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<KoenigCraftedCoursesModel>>(vm.KoenigCraftedCourses),
                            CourseModuleList = String.IsNullOrEmpty(vm.CourseModule) ? new List<CourseModuleListModel>() :
                            (from c in Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseModuleModel>>(vm.CourseModule)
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
                             }).ToList(),
                            CurrenyWithDisplyFromSS3 = string.IsNullOrEmpty(vm.CurrenyWithDisplyFromSS3) ? new CurrenyWithDisplyFromSS3Model() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CurrenyWithDisplyFromSS3Model>>(vm.CurrenyWithDisplyFromSS3).FirstOrDefault()
                        };
                        model.GetBaner = await GetBaner(model.CourseId);
                        model.WebinarTable = string.IsNullOrEmpty(vm.WebinarTable) ? new List<clsWebinarTable>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<clsWebinarTable>>(vm.WebinarTable);
                        model.BeforeAfterList = string.IsNullOrEmpty(vm.BeforeAfterCourse) ? new List<AutoFAQBeforeAfterModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<AutoFAQBeforeAfterModel>>(vm.BeforeAfterCourse);
                        model.RealatedCourselist = string.IsNullOrEmpty(vm.RelatedCourse) ? new List<clsRealatedCourseModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<clsRealatedCourseModel>>(vm.RelatedCourse);

                    }
                    catch (Exception e)
                    {

                        var ss = e;
                    }

                    if (model.CurrenyWithDisplyFromSS3.Display_Fee_From_SS3 == true)
                    {

                        if (!model.IsFreelancer)
                        {
                            var AutoFeeForSS3 = clsCourseHelper.GetautoFeeForSS3(model.CourseId, model.CurrenyWithDisplyFromSS3.CountryId);
                            var ttFee = clsCourseHelper.GetautoFeeForSS3(model.CourseId, 209);
                            model.BaseAutoFeeForSS3 = AutoFeeForSS3;
                            if (AutoFeeForSS3.Show_domestic_or_international == "Domestic")
                            {
                                if (model.CurrenyWithDisplyFromSS3.Currency == "INR" && model.country == "india")
                                {
                                    model.AutoFeeForSS3 = AutoFeeForSS3;// GetautoFeeForSS3(model.CourseId, model.CurrenyWithDisplyFromSS3.CountryId);
                                }
                                else
                                {
                                    model.AutoFeeForSS3.Ps_Fee_Domestic_GT = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_Domestic_GT), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.Ps_Fee_1On1_Domestic = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_1On1_Domestic), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.Show_domestic_or_international = AutoFeeForSS3.Show_domestic_or_international;
                                }
                                if (AutoFeeForSS3 != null && AutoFeeForSS3.CourseWare_CostIndiaCWType != null && AutoFeeForSS3.CourseWare_CostIndiaCWType.ToLower().Contains("w/exam"))
                                {
                                    model.AutoFeeForSS3.ExamInclude = "(Include Exam)";
                                }
                                model.AutoFeeForSS3.ILTIndiaUSD = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILTIndiaUSD), model.CurrenyWithDisplyFromSS3.Currency));
                                model.AutoFeeForSS3.ILTIDubaiUSD = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILTIDubaiUSD), model.CurrenyWithDisplyFromSS3.Currency));
                                model.AutoFeeForSS3.TTFee = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(ttFee.ILO_Fee_1On1), model.CurrenyWithDisplyFromSS3.Currency));

                            }
                            else
                            {

                                model.AutoFeeForSS3.ILO_Fee_GT = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_GT), model.CurrenyWithDisplyFromSS3.Currency));
                                model.AutoFeeForSS3.ILO_Fee_1On1 = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_1On1), model.CurrenyWithDisplyFromSS3.Currency));
                                model.AutoFeeForSS3.Show_domestic_or_international = AutoFeeForSS3.Show_domestic_or_international;
                                if (AutoFeeForSS3 != null && AutoFeeForSS3.MaxCWCostForILOCWType != null && AutoFeeForSS3.MaxCWCostForILOCWType.ToLower().Contains("w/exam"))
                                {
                                    model.AutoFeeForSS3.ExamInclude = "(Include Exam)";
                                }
                                model.AutoFeeForSS3.ILTIndiaUSD = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILTIndiaUSD), model.CurrenyWithDisplyFromSS3.Currency));
                                model.AutoFeeForSS3.ILTIDubaiUSD = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILTIDubaiUSD), model.CurrenyWithDisplyFromSS3.Currency));
                                model.AutoFeeForSS3.TTFee = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(ttFee.ILO_Fee_1On1), model.CurrenyWithDisplyFromSS3.Currency));
                            }
                        }
                        else
                        {


                            var AutoFeeForSS3 = clsCourseHelper.GetautoFLFeeForSS3(model.CourseId, model.CurrenyWithDisplyFromSS3.CountryId);
                            model.BaseAutoFeeForSS3 = AutoFeeForSS3;
                            if (AutoFeeForSS3.Show_domestic_or_international == "Domestic")
                            {
                                if (model.CurrenyWithDisplyFromSS3.Currency == "INR" && model.country == "india")
                                {
                                    model.AutoFeeForSS3 = AutoFeeForSS3;// GetautoFeeForSS3(model.CourseId, model.CurrenyWithDisplyFromSS3.CountryId);
                                }
                                else
                                {
                                    model.AutoFeeForSS3.Ps_Fee_Domestic_GT = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_Domestic_GT), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.Ps_Fee_1On1_Domestic = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_1On1_Domestic), model.CurrenyWithDisplyFromSS3.Currency));
                                    model.AutoFeeForSS3.Show_domestic_or_international = AutoFeeForSS3.Show_domestic_or_international;
                                }
                                if (AutoFeeForSS3 != null && AutoFeeForSS3.CourseWare_CostIndiaCWType != null && AutoFeeForSS3.CourseWare_CostIndiaCWType.ToLower().Contains("w/exam"))
                                {
                                    model.AutoFeeForSS3.ExamInclude = "(Include Exam)";
                                }
                            }
                            else
                            {

                                model.AutoFeeForSS3.ILO_Fee_GT = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_GT), model.CurrenyWithDisplyFromSS3.Currency));
                                model.AutoFeeForSS3.ILO_Fee_1On1 = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_1On1), model.CurrenyWithDisplyFromSS3.Currency));
                                model.AutoFeeForSS3.Show_domestic_or_international = AutoFeeForSS3.Show_domestic_or_international;
                                if (AutoFeeForSS3 != null && AutoFeeForSS3.MaxCWCostForILOCWType != null && AutoFeeForSS3.MaxCWCostForILOCWType.ToLower().Contains("w/exam"))
                                {
                                    model.AutoFeeForSS3.ExamInclude = "(Include Exam)";
                                }
                            }
                        }
                    }

                    #endregion


                }
            }
            return model;
        }

        public async Task<List<proc_GetBaner_Result>> GetBaner(int Id)
        {
            List<proc_GetBaner_Result> GetBaner = new List<proc_GetBaner_Result>();
            try
            {

                System.Data.SqlClient.SqlParameter[] param = {
                new System.Data.SqlClient.SqlParameter("@Id",Id),
                new System.Data.SqlClient.SqlParameter("@Type",1)
            };
                var _GetBaner = Utility.clsExecuteReader<proc_GetBaner_Result>.ExecuteReaderList("proc_GetBaner_Azure", param);
                if (_GetBaner != null)
                {
                    GetBaner = _GetBaner;
                }
            }
            catch (Exception)
            {


            }


            return GetBaner;
        }

        public async Task<List<GroupTrainingAssignmentModel>> GetGroupTrainingAssignmentAsync(int courseId, string country, string region)
        {
            string APIUrl = SessionHelper.AppSettingUrl("apirootUrl");
            List<GroupTrainingAssignmentModel> model = new List<GroupTrainingAssignmentModel>();
            try
            {


                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(APIUrl);
                //string url = string.Concat("/api/CourseApi/GetGroupTrainingAssignment?CourseId=", Convert.ToString(courseId), "&country=", country, "&region=", region);
                string url = string.Concat("/api/CourseApi/GetGroupTrainingAssignmentv1?CourseId=", Convert.ToString(courseId), "&country=", country, "&region=", region);
                HttpResponseMessage responseMessage = client.GetAsync(url).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<GroupTrainingAssignmentModel>>(responseData);
                }
            }
            catch (Exception ex)
            {



            }


            return model;
        }
        public async Task<CourseDetailViewModel> GetFaqAsync(int courseId, string country)
        {
            string APIUrl = SessionHelper.AppSettingUrl("apirootUrl");

            CourseDetailViewModel model = new CourseDetailViewModel();
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(APIUrl);
                string url = string.Concat("/api/CourseApi/GetCourseFAQ?CourseId=", Convert.ToString(courseId), "&country=", country);// " / api/CourseApi/GetCourseDetail?courseUrl=microsoft-azure-administrator-training&country=india&region=delhi";

                HttpResponseMessage responseMessage = client.GetAsync(url).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    model = Newtonsoft.Json.JsonConvert.DeserializeObject<CourseDetailViewModel>(responseData);
                }
            }
            catch (Exception ex)
            {



            }


            return model;
        }
        public async Task<CourseDetailViewModel> GetGetOnlineScheduleAsync(int CourseId, string country, int Duration, int VendorId = 0)
        {
            string APIUrl = SessionHelper.AppSettingUrl("apirootUrl");

            CourseDetailViewModel model = new CourseDetailViewModel();
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(APIUrl);
                string url = string.Concat("/api/CourseApi/GetGroupTrainingAssignment?CourseId=", Convert.ToString(CourseId), "&country=", country, "&Duration=", Convert.ToString(Duration), "&VendorId=", Convert.ToString(VendorId));// " / api/CourseApi/GetCourseDetail?courseUrl=microsoft-azure-administrator-training&country=india&region=delhi";
                                                                                                                                                                                                                                        //HttpResponseMessage responseMessage = client.GetAsync(url).GetAwaiter().GetResult();
                HttpResponseMessage responseMessage = client.GetAsync(url).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    model = Newtonsoft.Json.JsonConvert.DeserializeObject<CourseDetailViewModel>(responseData);
                }
            }
            catch (Exception ex)
            {



            }


            return model;
        }
        public async Task<List<ClientFeedBack>> GetfromcachCourseFeedback(int CourseId, String Type, string Country = "")
        {
            List<ClientFeedBack> model = new List<ClientFeedBack>();
            ICache _cache = new InMemoryCache();
            string Feedback = "";
            Feedback = _cache.GetOrSetVendor(() => CourseFeedbackList(CourseId, Type, Country), new { CourseStudentFeedbackId = CourseId }, new TimeSpan(24, 0, 0));

            if (!string.IsNullOrEmpty(Feedback))
            {
                model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ClientFeedBack>>(Feedback);

            }
            else
            {
                model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ClientFeedBack>>(Feedback);
            }
            return model;
        }
        public string CourseFeedbackList(int CourseId, String Type, string Country = "")
        {

            List<ClientFeedBack> feedbackList = new List<ClientFeedBack>();
            var feedback = string.Empty;


            feedback = Newtonsoft.Json.JsonConvert.SerializeObject(feedbackList);
            SqlParameter[] param1 = {
               new SqlParameter("@CourseId",CourseId),
               new SqlParameter("@FeedBack",feedback),
            };

            var _Feedback = Utility.clsExecuteReader<ClientFeedbackModel>.ExecuteReader("AddUpdateCourseFeedBack", param1);
            if (_Feedback != null)
            {
                feedback = _Feedback.FeedBack;
            }

            if (string.IsNullOrEmpty(feedback))
            {
                if (!string.IsNullOrEmpty(Country))
                {
                    List<ClientFeedBack> feedbackTop = new List<ClientFeedBack>();
                    List<ClientFeedBack> feedbackMeddil = new List<ClientFeedBack>();
                    List<ClientFeedBack> feedbackListButtom = new List<ClientFeedBack>();
                    var model = GetFeedbackAsync(CourseId, Type);
                    feedbackTop = model.Where(x => x.CountryName.ToLower() == Country.ToLower())
                       .Select(x => new ClientFeedBack
                       {
                           SrNo = 1,
                           CountryName = x.CountryName,
                           CourseSDate = x.CourseSDate,
                           Month = x.Month,
                           StdId = x.StdId,
                           StudentName = x.StudentName,
                           TextAnswer = x.TextAnswer
                       }).ToList();

                    var Continent = (from c1 in UnitOfWork.KoenigDB.MST_COUNTRY
                                     join c2 in UnitOfWork.KoenigDB.MST_COUNTRY on c1.Continent equals c2.Continent
                                     where c1.country_name == Country && c2.country_name != ""
                                     select c2.CountryName.ToLower()

                                      ).Distinct().ToList();


                    feedbackMeddil = model.Where(x => Continent.Contains(x.CountryName.ToLower()) && x.CountryName.ToLower() != Country.ToLower())
                        .Select(x => new ClientFeedBack
                        {
                            SrNo = 2,
                            CountryName = x.CountryName,
                            CourseSDate = x.CourseSDate,
                            Month = x.Month,
                            StdId = x.StdId,
                            StudentName = x.StudentName,
                            TextAnswer = x.TextAnswer
                        }).ToList();

                    feedbackListButtom = model.Where(x => !Continent.Contains(x.CountryName.ToLower()) && x.CountryName.ToLower() != Country.ToLower()).Select(x => new ClientFeedBack
                    {
                        SrNo = 3,
                        CountryName = x.CountryName,
                        CourseSDate = x.CourseSDate,
                        Month = x.Month,
                        StdId = x.StdId,
                        StudentName = x.StudentName,
                        TextAnswer = x.TextAnswer
                    }).ToList();
                    feedbackList.AddRange(feedbackTop);
                    feedbackList.AddRange(feedbackMeddil);
                    feedbackList.AddRange(feedbackListButtom);
                }
                else
                {
                    var model = GetFeedbackAsync(CourseId, Type);
                    feedbackList = model;
                }


                feedback = Newtonsoft.Json.JsonConvert.SerializeObject(feedbackList);
                SqlParameter[] param = {
               new SqlParameter("@CourseId",CourseId),
               new SqlParameter("@FeedBack",feedback),
               new SqlParameter("@Mode",1),

            };

                var amt = Utility.clsExecuteReader<ClientFeedbackModel>.ExecuteReader("AddUpdateCourseFeedBack", param);

            }
            //return feedbackList;
            return feedback;
        }
        public List<ClientFeedBack> GetFeedbackAsync(int CourseId, String Type)
        {
            DataTable feedDt = CourseDetails.GetClientFeedbacksWithoutCheckStatus(CourseId, Type);

            List<ClientFeedBack> model = (from DataRow dr in feedDt.Rows
                                          select new ClientFeedBack()
                                          {
                                              StdId = Convert.ToInt32(dr["StdId"]),
                                              StudentName = dr["StudentName"].ToString(),
                                              CountryName = dr["CountryName"].ToString(),
                                              Month = dr["Month"].ToString(),
                                              CourseSDate = dr["CourseSDate"].ToString(),
                                              TextAnswer = dr["TextAnswer"].ToString()
                                          }).ToList();

            return model;
        }
        public List<GroupTrainingAssignmentModel> GetGroupTrainingAssignment(int courseId, string country)
        {
            string APIUrl = SessionHelper.AppSettingUrl("apirootUrl");
            List<GroupTrainingAssignmentModel> model = new List<GroupTrainingAssignmentModel>();


            try
            {
                System.Data.SqlClient.SqlParameter[] param2 = {
                            new System.Data.SqlClient.SqlParameter("@CourseId",courseId),
                            new System.Data.SqlClient.SqlParameter("@Country",country),

                };


                var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV3_Azure", param2);
                if (SheduleDate != null && SheduleDate.Count > 0)
                {

                    foreach (var item1 in SheduleDate)
                    {
                        var _CourseSsTable1 = new GroupTrainingAssignmentModel();

                        _CourseSsTable1.StartDate = item1.StartDate ?? DateTime.Now;
                        _CourseSsTable1.EndDate = item1.EndDate ?? DateTime.Now;
                        _CourseSsTable1.StartTime = item1.StartTime.GetValueOrDefault().ToString("hh:mm tt");
                        _CourseSsTable1.EndTime = item1.EndTime.GetValueOrDefault().ToString("hh:mm tt");
                        _CourseSsTable1.SCStatus = item1.Type == "NotTentative" ? "GTR" : "";
                        model.Add(_CourseSsTable1);
                    }

                }
            }
            catch (Exception)
            {


            }

            return model;
        }
        #endregion
        //[HttpGet, ActionName("CertDetails")]
        public ActionResult CertDetails(string courseUrl)
        {
            String country = null;
            if (country == null)
                country = SelectHelper.GetCountryName().ToLower();

            if (country == null)
                country = "india";

            CertDetailsModel model = new CertDetailsModel();
            var CertData = UnitOfWork.KoenigDB.GetCertificationComboByCourseUrl(courseUrl + ".aspx").FirstOrDefault();
            bool IsILONotShow = false;
            bool IsDubaiNotShow = false;


            if (CertData != null)
            {
                DataTable feedDt = CourseDetails.GetClientFeedback(CertData.CertifID, "Certification");
                IsILONotShow = Technology.proc_CheckGeAuthForVendor(CertData.CertifID, 2, country);
                IsDubaiNotShow = Technology.proc_CheckGeAuthForVendor(CertData.CertifID, 2, "United Arab Emirates");
                model = new CertDetailsModel()
                {
                    country = country,
                    CertifID = CertData.CertifID,
                    NAME = CertData.NAME,
                    Summary = CertData.Summary,
                    Prerequisites = CertData.Prerequisites,
                    CType = CertData.CType,
                    ISACTIVE = CertData.ISACTIVE,
                    CourseOverview = CertData.CourseOverview,
                    CourseExam = CertData.CourseExam,
                    CourseURL = CertData.CourseURL,
                    CoursePrerequisites = CertData.CoursePrerequisites,
                    MetaKeyword = CertData.MetaKeyword,
                    MetaDescription = CertData.MetaDescription,
                    MetaTitle = CertData.MetaTitle,
                    CouseAudience = CertData.CouseAudience,
                    Frequency = CertData.Frequency,
                    CourseType = CertData.CourseType,
                    IsILONotShow = IsILONotShow,
                    IsDubaiNotShow = IsDubaiNotShow,

                    //GetConsistCourses_Result = UnitOfWork.KoenigDB.GetConsistCourses_Updated(CertData.CertifID).Select(z => new GetConsistCourses_Result()
                    GetConsistCourses_Result = UnitOfWork.KoenigDB.GetConsistCourses_Updated(CertData.CertifID).Select(z => new GetConsistCoursesModel()
                    {
                        CCode = z.CCode,
                        CName = z.CName,
                        Code = z.Code,
                        EName = z.EName,
                        StDuration = z.StDuration,
                        Duration1 = z.Duration1,
                        Duration2 = z.Duration2,
                        cntEName = z.cntEName,
                        cntCCode = z.cntCCode,
                        CourseId = z.CourseId,
                        CourseOrder = z.CourseOrder,
                        CourseURL = z.CourseURL,
                        CourseIntro = z.CourseIntro,
                        UploadFilePath = z.UploadFilePath
                    }).ToList(),

                    //CertCertificateDate = UnitOfWork.KoenigDB.GetCourse_Cert_Dates(1, CertData.CertifID, "ce").Select(t => new CertCertificateDate()
                    //{
                    //    Location = t.Location,
                    //    StartDate = t.SDate ?? DateTime.Now,
                    //    EndDate = t.EDate ?? DateTime.Now,
                    //}).ToList(),

                    CertPrice = UnitOfWork.KoenigDB.GetCourse_CertDurationAndPrices(CertData.CertifID, "ce").Select(w => new CertPrice()
                    {
                        Course_id = w.Course_id,
                        Duraion = w.Duraion,
                        PS_Fee = w.PS_Fee,
                        Dubai_Fee = w.Dubai_Fee,
                        ILO_Fee = w.ILO_Fee,
                        India_Fee = w.India_Fee,

                    }).ToList(),

                    //CertClientFeedBack = (from DataRow dr in feedDt.Rows
                    //                      select new CertClientFeedBack()
                    //                      {
                    //                          StdId = Convert.ToInt32(dr["StdId"]),
                    //                          StudentName = dr["StudentName"].ToString(),
                    //                          CountryName = dr["CountryName"].ToString(),
                    //                          Month = dr["Month"].ToString(),
                    //                          CourseSDate = dr["CourseSDate"].ToString(),
                    //                          TextAnswer = dr["TextAnswer"].ToString()
                    //                      }).ToList(),

                    //CertFAQ = UnitOfWork.KoenigDB.GetFAQById("Certification", CertData.CertifID).Select(r => new CertFAQ()
                    //{
                    //    QuestionId = r.QuestionId,
                    //    Question = r.Question,
                    //    Answer = r.Answer
                    //}).ToList(),

                };
            }


            return View("CertDetails", model);
        }
        [OutputCache(Duration = 5000, VaryByParam = "id;country", Location = OutputCacheLocation.Client)]
        [HttpGet]
        [AjaxChildActionOnly]
        public ActionResult BookYourSet(int id, String country)
        {
            var vm = CourseService.GetCourseByCourseId(id);

            ReserveSetModel model = new ReserveSetModel()
            {
                CourseId = vm.CId,
                CourseName = vm.CName,
                Country = "India",
                Type = "co",

                DateList = UnitOfWork.KoenigDB.GetCourse_Cert_Dates(country == "india" ? 1 : 2, vm.CId, "co").Select(z => new CourseSsTbl()
                {
                    Location = z.Location,
                    StartDate = z.SDate ?? DateTime.Now,
                    EndDate = z.EDate ?? DateTime.Now,
                }).ToList()
            };
            return PartialView(@"~\Views\Course\Partial\_ReserveYourSeat.cshtml", model);
        }
        // [OutputCache(Duration = 3000, VaryByParam = "courseId;country;type", Location = OutputCacheLocation.Client)]
        [HttpGet]
        [AjaxChildActionOnly]
        public ActionResult ScheduleBookYourSet(int courseId, String country, String type, string TrainingType, string ChangeCurrency = "", bool IsChangeCurrency = false, string PageName = "", string Amount = "", int? VendorId = 0)
        {
            country = country.Replace("_", " ");
            // var vm = CourseService.GetCourseByCourseId(courseId);
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();

            ReserveSetModel model = new ReserveSetModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();

            var _TimeZoneList = (from c in TimeZoneList
                                 orderby c.TimeZoneAbbreviation
                                 select c).GroupBy(g => g.TimeZoneAbbreviation).Select(x => x.FirstOrDefault()).ToList();

            if (type.ToLower() == "co")
            {
                model = new ReserveSetModel()
                {
                    PageName = PageName,
                    ActuallCountry = country,
                    CourseId = courseId,
                    CourseName = vm.cname,
                    Country = country,
                    Type = type,
                    CourseURL = vm.CourseURL,
                    UploadFilePath = vm.UploadFilePath,
                    TrainingType = TrainingType,
                    ZoneId = Zone.ZoneById,
                    Amount = Amount,
                    ddlTimeZone = new SelectList(_TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById),
                    DateList = UnitOfWork.KoenigDB.GetWeekDateWebCountry(courseId, country).Select(z => new CourseSsTbl()
                    {
                        Location = z.Location,
                        StartDate = z.SDate ?? DateTime.Now,
                        EndDate = z.EDate ?? DateTime.Now,
                        Datewithfromat = z.DateVal
                    }).ToList(),

                    otherDates = UnitOfWork.KoenigDB.GetWeekDateWebOtherDate_Plus_Add(courseId, country).Select(z => new GetWeekDateWebOtherDate()
                    {
                        Location = z.Location,
                        StartDate = z.SDate ?? DateTime.Now,
                        EndDate = z.EDate ?? DateTime.Now,
                        Datewithfromat = z.DateVal
                    }).ToList()



                };

            }
            else
            {
                model = new ReserveSetModel()
                {
                    PageName = PageName,
                    CourseId = courseId,
                    CourseName = vm.cname,
                    Country = country,
                    Type = type,
                    CourseURL = vm.CourseURL,
                    UploadFilePath = vm.UploadFilePath,
                    TrainingType = TrainingType,
                    ZoneId = Zone.ZoneById,
                    Amount = Amount,
                    ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById),
                    DateList = UnitOfWork.KoenigDB.GetCertficateDateWeb3(courseId, country).Select(z => new CourseSsTbl()
                    {
                        Location = z.Location,
                        StartDate = z.SDate ?? DateTime.Now,
                        EndDate = z.EDate ?? DateTime.Now,
                        Datewithfromat = z.DateVal
                    }).ToList(),

                    otherDates = UnitOfWork.KoenigDB.GetWeekDateWebOtherDate_Plus_Add(0, country).Select(z => new GetWeekDateWebOtherDate()
                    {
                        Location = z.Location,
                        StartDate = z.SDate ?? DateTime.Now,
                        EndDate = z.EDate ?? DateTime.Now,
                        Datewithfromat = z.DateVal
                    }).ToList()

                };
            }
            #region OldCode            
            //string PhoneNumber = string.Empty;
            //var continent = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryName.Contains(country)).Select(x => x.Continent).FirstOrDefault();
            //if (continent == "Asia" && country == "india")
            //{
            //    PhoneNumber = "+91-8095073333";
            //}
            //else if (continent == "Asia" && country == "United Arab Emirates")
            //{
            //    PhoneNumber = "+971524856717";
            //}
            //else if (continent == "Europe")
            //{
            //    PhoneNumber = "+447786378779";
            //}
            //else if (continent == "Oceania")
            //{
            //    PhoneNumber = "+61478075980";
            //}
            //else if (continent == "North America")
            //{
            //    PhoneNumber = "+1(604)8251567";
            //}
            //else if (country.ToLower() == "Dubai".ToLower())
            //{
            //    PhoneNumber = "+971524856717";
            //}
            //else
            //{
            //    PhoneNumber = "+91-8095073333";
            //}

            //model.ContinentPhone = PhoneNumber;
            #endregion
            model.ContinentName = SelectHelper.GetContinentName(country);
            model.ChangeCurency = ChangeCurrency;
            model.IsChangeCurency = IsChangeCurrency;
            model.VendorId = VendorId ?? 0;

            return PartialView(@"~\Views\Course\Partial\_ScheduleBookYourSet.cshtml", model);
        }
        [HttpGet]
        [AjaxChildActionOnly]
        public ActionResult ClassRoomScheduleBookYourSet(int courseId, String country, String type, string TrainingType, string ChangeCurrency = "", bool IsChangeCurrency = false, string PageName = "", string Amount = "")
        {
            country = country.Replace("_", " ");
            // var vm = CourseService.GetCourseByCourseId(courseId);
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();

            ReserveSetModel model = new ReserveSetModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();



            if (type.ToLower() == "co")
            {
                model = new ReserveSetModel()
                {
                    PageName = PageName,
                    ActuallCountry = country,
                    CourseId = courseId,
                    CourseName = vm.cname,
                    Country = country,
                    Type = type,
                    CourseURL = vm.CourseURL,
                    UploadFilePath = vm.UploadFilePath,
                    TrainingType = TrainingType,
                    ZoneId = Zone.ZoneById,
                    Amount = Amount,
                    ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById),

                };

            }
            else
            {
                model = new ReserveSetModel()
                {
                    PageName = PageName,
                    CourseId = courseId,
                    CourseName = vm.cname,
                    Country = country,
                    Type = type,
                    CourseURL = vm.CourseURL,
                    UploadFilePath = vm.UploadFilePath,
                    TrainingType = TrainingType,
                    ZoneId = Zone.ZoneById,
                    Amount = Amount,
                    ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById),

                };
            }


            model.ContinentName = SelectHelper.GetContinentName(country);
            model.ChangeCurency = ChangeCurrency;
            model.IsChangeCurency = IsChangeCurrency;

            return PartialView(@"~\Views\Course\Partial\pvClassRoomTraining.cshtml", model);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ScheduleBookYourSet(ReserveSetModel model)
        {
            String Paymenturl = "";
            String country = "india";
            String City = null;
            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            PaymentModel paymentModel = new PaymentModel();
            string gclid = "";

            _razorpayOrder.IsVerified = true;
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
            if (model.Country != null)
                country = model.Country;
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = model.City;
            }
            int amount = 0;
            string Currency = "";

            if (!string.IsNullOrEmpty(model.ILTTVTFee) && !string.IsNullOrEmpty(model.ILTTVTFeeType) && !string.IsNullOrEmpty(model.ILTTVTFeeCountry))
            {
                int amt = 1000;
                var iltamt = model.ILTTVTFee.Split(' ').LastOrDefault();
                int.TryParse(iltamt.Replace(",", ""), out amt);
                amount = amt;
                Currency = model.ILTTVTFee.Split(' ').FirstOrDefault();
            }
            else
            {
                if (!string.IsNullOrEmpty(model.Amount) && !string.IsNullOrWhiteSpace(model.Amount))
                {
                    int amt = 1000;
                    int.TryParse(model.Amount.Replace(",", ""), out amt);
                    amount = amt;
                    Currency = model.ChangeCurency;
                }
                else if (model.IsChangeCurency)
                {
                    var _amt = UnitOfWork.KoenigDB.proc_GetChangeCurrency(model.CourseId, model.ChangeCurency, model.Country).FirstOrDefault();

                    if (_amt != null)
                    {

                        if (!string.IsNullOrEmpty(_amt.CalculatedPrice))
                        {
                            int amt = 1000;
                            int.TryParse(_amt.CalculatedPrice.Replace(",", ""), out amt);
                            amount = amt;
                            Currency = model.ChangeCurency;
                        }
                    }
                    else
                    {
                        var Amount = UnitOfWork.KoenigDB.get_fee_cour_f_Book_Online(model.CourseId, 1, country).FirstOrDefault();
                        if (Amount != null)
                        {

                            if (!string.IsNullOrEmpty(Amount.Price))
                            {
                                int amt = 1000;
                                int.TryParse(Amount.Price.Replace(",", ""), out amt);
                                amount = amt;
                                Currency = Amount.CSymbol;
                            }


                        }


                    }
                }
                else
                {
                    if (UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId && x.VendorId == 7).Any() == false)
                    {

                        var Amount = UnitOfWork.KoenigDB.get_fee_cour_f_Book_Online(model.CourseId, 1, country).FirstOrDefault();
                        if (Amount != null)
                        {

                            if (!string.IsNullOrEmpty(Amount.Price))
                            {
                                int amt = 1000;
                                int.TryParse(Amount.Price.Replace(",", ""), out amt);
                                amount = amt;
                                Currency = Amount.CSymbol;
                            }

                        }
                    }

                }

            }

            #endregion


            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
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
                    if (amount > 0)
                    {
                        //if (Currency.ToUpper() == "INR")
                        //{
                        //    obj.amount = obj.amount + (obj.amount * 18 / 100);
                        //    Paymenturl = PassComplexData("https://api.razorpay.com/v1/invoices/", obj);
                        //}
                        //else
                        //{
                        //    Paymenturl = Stript_Api_call(model.Name, model.Email, Convert.ToInt32(amount), Currency.ToUpper());
                        //}

                        if (obj.currency.ToUpper() == "INR")
                        {
                            obj.amount = obj.amount + (obj.amount * 18 / 100);
                            string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                            _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                            _razorpayOrder.PaymentType = "Rozor";
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.email = model.Email;
                            _razorpayOrder.IsStatus = true;
                            _razorpayOrder.phone = model.Phone;
                        }
                        else
                        {
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.currency = obj.currency;
                            _razorpayOrder.amount = (int)obj.amount;
                            _razorpayOrder.country = model.Country;
                            _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvStripPayment.cshtml", _razorpayOrder);
                            //_razorpayOrder.Paymenturl = Stript_Api_call(model.Name, model.Email, Convert.ToInt32(amount), Currency.ToUpper());
                            _razorpayOrder.PaymentType = "Strip";
                            Session["StripPyment"] = _razorpayOrder;
                            _razorpayOrder.IsStatus = true;

                        }
                    }
                }
                catch (Exception ex)
                {
                    _razorpayOrder.message = ex.Message;

                }


                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                string remark = "";

                if (!string.IsNullOrEmpty(model.ILTTVTFee) && !string.IsNullOrEmpty(model.ILTTVTFeeType) && !string.IsNullOrEmpty(model.ILTTVTFeeCountry))
                {
                    if (model.ILTTVTFeeType == "1")
                    {
                        remark = "Training Mode:-Physical Training";
                    }
                    else
                    {
                        remark = "Training Mode:-Virtual Training";
                    }
                }
                else
                {
                    remark = "Date:-" + model.DateRange;
                }



                var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();

                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, City, remark, VendorId, null, model.CourseId, model.CountryId, model.CityId, false, IP, (MacIp + "_AR"), model.FormId);
                if (_result.IsVerified)
                {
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
                    Session["Schedule"] = model;
                    Session["country"] = country;
                    Session["City"] = City;
                    Session["pageurl"] = pageurl;
                    MailUtility.send_Mail_ScheduleBookYour(model, country, City, pageurl, _result.Id.GetValueOrDefault());
                    //send_email_toinfo(model, country, City, pageurl);
                    TempData["Name"] = model.Name;
                    if (amount > 0)
                    {

                        if (_razorpayOrder.PaymentType == "Rozor")
                        {
                            _razorpayOrder.IsStatus = true;
                            return Json(_razorpayOrder);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(_razorpayOrder.StripHTMLString))//.Paymenturl.ToLower().Contains("http"))
                            {

                                _razorpayOrder.IsStatus = true;
                                return Json(_razorpayOrder);
                            }
                            else
                            {
                                _razorpayOrder.IsStatus = false;
                                return Json(_razorpayOrder);
                            }
                        }

                    }
                    else
                    {
                        //  model.PaymentUrl = Paymenturl;
                        _razorpayOrder.IsStatus = false;
                        return Json(_razorpayOrder);

                    }

                }
                else
                {
                    _razorpayOrder.IsVerified = false;
                }

            }

            return Json(_razorpayOrder);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult BookYourSet(ReserveSetModel model)
        {
            String Paymenturl = "";
            String country = "india";
            String City = null;
            #region New changes_20_April_2020
            //var CData = UnitOfWork.KoenigDB.GetCountryNameByIdWith(Convert.ToInt32(model.CountryId)).SingleOrDefault();
            //if (CData != null)
            //    country = CData.CountryName.ToLower();
            //if (model.Country != null)
            //    country = model.Country;
            //if (model.City != null)
            //{
            //    if (model.CountryId == 93)
            //        City = model.City;
            //}

            //int amount;
            //String Currency;

            //int Inrfee = 10000;
            //try
            //{

            //    var feeDetaials = UnitOfWork.KoenigDB.GetCourse_CertDurationAndPrices(model.CourseId, "co").SingleOrDefault();

            //    if (feeDetaials != null)
            //    {


            //        if (feeDetaials.PS_Fee != null)
            //        {
            //            if (feeDetaials.PS_Fee > 0)
            //            {
            //                Inrfee = Convert.ToInt32(feeDetaials.PS_Fee) + Convert.ToInt32(((feeDetaials.PS_Fee * 18) / 100));
            //            }
            //        }
            //    }
            //}
            //catch
            //{

            //}


            //if (country == "india")
            //{
            //    amount = Inrfee;
            //    Currency = "INR";
            //}
            //else
            //{
            //    amount = 1000;
            //    Currency = "USD";
            //}

            #endregion
            #region Empltement_New_Changes

            if (model.Country != null)
                country = model.Country;
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = model.City;
            }
            int amount;
            String Currency;
            var Amount = UnitOfWork.KoenigDB.get_fee_cour_f_Book_Online(model.CourseId, 1, country).FirstOrDefault();
            if (Amount != null)
            {
                int amt = 1000;
                int.TryParse(Amount.Price.Replace(",", ""), out amt);
                amount = amt;
                Currency = Amount.CSymbol;
            }
            else
            {
                amount = 1000;
                Currency = "USD";
            }
            #endregion

            ReserveSetModel vm = new ReserveSetModel()
            {
                CourseId = model.CourseId,
                CourseName = model.CourseName,
                DateList = UnitOfWork.KoenigDB.GetCourse_Cert_Dates(country == "india" ? 1 : 2, model.CourseId, "co").Select(z => new CourseSsTbl()
                {
                    Location = z.Location,
                    StartDate = z.SDate ?? DateTime.Now,
                    EndDate = z.EDate ?? DateTime.Now,
                }).ToList()
            };
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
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

                if (Currency.ToUpper() == "INR")
                {
                    Paymenturl = PassComplexData("https://api.razorpay.com/v1/invoices/", obj);
                }
                else
                {
                    Paymenturl = Stript_Api_call(model.Name, model.Email, Convert.ToInt32(amount), Currency.ToUpper());
                }


                if (Paymenturl.ToLower().Contains("http"))
                {
                    send_email_toinfo(model, country);

                    var pageurl = Request.UrlReferrer.ToString();//GetCurrentUrl();

                    var remark = "Date:-" + model.DateRange;
                    var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, City, remark, null, null, model.CourseId, model.CountryId, model.CityId, false, IP, MacIp, model.FormId);


                    model.PaymentUrl = Paymenturl;
                    return Json(model);
                }
            }

            return PartialView(@"~\Views\Course\Partial\_ReserveYourSeat.cshtml", vm);

        }

        [NonAction]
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
        [NonAction]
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
        [NonAction]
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
                    Key_ = "STRIPE_SK_DUBAI_PLACEHOLDER";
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
        [NonAction]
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
        #region oldCode


        //private String Genrate_Invoice(String CustomerId, String Apikey, String ClientName, String Email, String contact, long Amount, String Currency, String Courename, String Remark)
        //{
        //    String ret_value = "";

        //    try
        //    {

        //        StripeConfiguration.ApiKey = Apikey;


        //        var options = new InvoiceItemCreateOptions
        //        {
        //            Customer = CustomerId,
        //            Amount = Amount * 100,
        //            Currency = Currency,
        //            Description = Remark//"Online Training Fee from Koenig" //Remark
        //        };
        //        var service = new InvoiceItemService();
        //        service.Create(options);

        //        var invoiceOptions = new InvoiceCreateOptions
        //        {
        //            Customer = CustomerId,
        //            CollectionMethod = "send_invoice",
        //            DaysUntilDue = 10,
        //            AutoAdvance = false

        //        };
        //        var invoiceService = new InvoiceService();
        //        var invoicedata = invoiceService.Create(invoiceOptions);


        //        var FinalizeInvoice = invoiceService.FinalizeInvoice(invoicedata.Id);


        //        ret_value = FinalizeInvoice.HostedInvoiceUrl.ToString();
        //        var SendInvoice = invoiceService.SendInvoice(invoicedata.Id);

        //    }
        //    catch (Exception ex)
        //    {
        //        ret_value = "Error";
        //        try { SmtpMail.SmtpServer = "LOCALHOST"; }
        //        catch { }
        //        try
        //        {
        //            MailMessage mail = new MailMessage();
        //            mail.To = "aditya.sharma@koenig-solutions.com";
        //            mail.From = "sms@koenig-solutions.com";
        //            mail.Subject = "Stripe Payment API Error";
        //            mail.Body = ex.ToString() + "<br/><br/> Client Name:-" + ClientName + "<br/> Email:-" + Email + "<br/> Currency:-" + Currency + "<br/> Amount:-" + Amount.ToString();
        //            mail.BodyFormat = MailFormat.Html;
        //            SmtpMail.Send(mail);
        //        }
        //        catch
        //        {

        //        }

        //    }

        //    return ret_value;

        //}
        #endregion
        [NonAction]
        public void send_email_toinfo(ReserveSetModel model, String country, String City = null, string pageurl = null)
        {
            try
            {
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
                    // mail.To = "aditya.sharma@koenig-solutions.com";
                    //mail.To = "info@koenig-solutions.com";

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    // mail.From = "sms@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = model.Name + " wants to book seat for course " + model.CourseName;
                    //mail.Subject = "Your interest in " + model.CourseName;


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
                    //<br/>We have recorded your interest in following:                                
                    if (model.City != null)
                    {
                        mail.Body = @"<html>
                                <body>
                                
                                  <br/>Name:-" + model.Name
                                  + "<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + country

                                      + @"<br/>City:-" + model.City
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      + DateRange + TrainingMode + duration
                                       + @"<br/>Page Name:-" + pageurl
                                      + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with any queries.</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                
                                
                                  <br/><br/>Name:-" + model.Name
                                  + "<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + country
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                   + DateRange + TrainingMode + duration
                                     + @"<br/>Page Name:-" + pageurl
                                    + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with any queries.</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        SmtpMail.Send(mail);
                    }

                    //var _body = SelectHelper.returnnewClientMail();
                    //MailMessage m = new MailMessage();
                    //m.To = model.Email;
                    //m.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //m.From = "info@koenig-solutions.com";
                    //m.Subject = "Enquiry By : " + model.Name + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                    //m.Body = _body;
                    //m.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(m);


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
        [OutputCache(Duration = 5600, VaryByParam = "Feedback_ALL", Location = OutputCacheLocation.Server)]
        public List<FeedbackModel> Feedback_ALL()
        {
            List<FeedbackModel> model = UnitOfWork.KoenigDB.get_FeedBack_All().Select(x => new FeedbackModel()
            {
                StdId = x.StdId,
                StudentName = x.StudentName,
                CountryName = x.CountryName,
                TextAnswer = x.TextAnswer,
                CourseSDate = x.CourseSDate,
                CName = x.CName,
                displaydate = x.displaydate,
                CreatedOn = x.CreatedOn,
                star = x.star
            }).ToList();

            return model;
        }

        [NonAction]
        public async Task<VendorCourseViewModel> GetVendorCourse(string vendorUrl, string vname, String country)
        {

            VendorCourseViewModel model = new VendorCourseViewModel();
            if (country == null)
                country = "india";
            else
                country = country.ToLower();
            // var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Select(x => new { Name = x.csymbol }).ToList();
            var vm = UnitOfWork.KoenigDB.GetVendorDetailsByUrl_V2(vendorUrl).FirstOrDefault();
            if (vm != null)
            {

                model = new VendorCourseViewModel()
                {
                    // ddlCurrency = new SelectList(currencyList, "Name", "Name"),
                    VendorId = vm.VId,
                    TopText = vm.TopText,
                    Headline = vm.VendorName,
                    MetaDescription = vm.MetaDescription,
                    MetaTitle = vm.MetaTitle,
                    MetaKeywords = vm.MetaKeywords,
                    BottomText = vm.BottomText,
                    country = country,
                    CUrl = vm.VendorUrl,
                    CertificateLogo = vm.CertificateLogo,
                    CertificateLink = vm.CertificateLink,
                    VLogoPath = vm.LogoPath


                    //VendorCertCourModel = UnitOfWork.KoenigDB.GetCourCertByVendorIdAlldateCountry(vm.VId,1,Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]),country).Select(cl => new VendorCertCourModel()
                    //{
                    //    courseId = cl.courseId,
                    //    CName = cl.CName,
                    //    CourseURL = cl.CourseURL,
                    //    Frequency = cl.Frequency,
                    //    UploadFilePath = cl.UploadFilePath,
                    //    cType = cl.cType,
                    //    Duraion = cl.Duraion,
                    //    PS_Fee = cl.PS_Fee,
                    //    Dubai_Fee = cl.Dubai_Fee,
                    //    ILO_Fee = cl.ILO_Fee,
                    //    India_Fee = cl.India_Fee,
                    //    PS_Exam = cl.PS_Exam,
                    //    London_Fee = cl.London_Fee,
                    //    Country = country

                    //}).ToList(),


                    //vTechnologyFAQ = UnitOfWork.KoenigDB.GetFAQById("Category", vm.VId).Select(r => new vTechnologyFAQ()
                    //{
                    //    QuestionId = r.QuestionId,
                    //    Question = r.Question,
                    //    Answer = r.Answer
                    //}).ToList()



                };
            }

            return model;
        }

        [NonAction]
        public async Task<VendorCourseViewModel> GetVendorCourse_v1(string vendorUrl, string vname, String country)
        {

            VendorCourseViewModel model = new VendorCourseViewModel();

            if (country == null)
                country = "india";
            else
                country = country.ToLower();

            //var vm = UnitOfWork.KoenigDB.GetVendorDetailsByUrl_V3(vendorUrl).FirstOrDefault();
            var vm = UnitOfWork.KoenigDB.GetVendorDetailsByUrl_V5(vendorUrl).FirstOrDefault();
            if (vm != null)
            {

                model = new VendorCourseViewModel()
                {
                    VendorId = vm.VId,
                    TopText = vm.TopText,
                    Headline = vm.Headline,
                    VendorName = vm.VendorName,
                    MetaDescription = vm.MetaDescription,
                    MetaTitle = vm.MetaTitle,
                    MetaKeywords = vm.MetaKeywords,
                    BottomText = vm.BottomText,
                    country = country,
                    CUrl = vm.VendorUrl,
                    BenefitsContent = vm.BenefitsContent,
                    MiddleContent = vm.MiddleContent,
                    RoadmapHeading = vm.RoadmapHeading,
                    RoadmapImage = vm.RoadmapImage,
                    VLogoPath = vm.VLogoPath,
                    CertificateLogo = vm.CertificateLogo,
                    CertificateLink = vm.CertificateLink
                };
                model.WebinarTable = string.IsNullOrEmpty(vm.WebinarTable) ? new List<clsWebinarTable>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<clsWebinarTable>>(vm.WebinarTable);
            }

            return model;
        }

        [NonAction]
        public async Task<VendorCourseViewModel> GetVendorCourse_v2(string vendorUrl, String country)
        {

            VendorCourseViewModel model = new VendorCourseViewModel();

            if (country == null)
                country = "india";
            else
                country = country.ToLower();

            var vm = UnitOfWork.KoenigDB.GetVendorDetailsByUrl_V4(vendorUrl).FirstOrDefault();
            if (vm != null)
            {

                model = new VendorCourseViewModel()
                {
                    VendorId = vm.VId,
                    TopText = vm.TopText,
                    Headline = vm.Heading,
                    //VendorName = vm.VendorName,
                    MetaDescription = vm.MetaDescription,
                    MetaTitle = vm.MetaTitle,
                    //MetaKeywords = vm.MetaKeywords,
                    BottomText = vm.BottomText,
                    country = country,
                    CUrl = vm.VendorUrl,
                    VLogoPath = vm.VLogoPath
                };
            }

            return model;
        }

        [NonAction]
        public CourseDetailViewModel GetCourse(string Url, String country)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();
            clsEntityModel clsEntityModel = new clsEntityModel();
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@url",Url),
                        new System.Data.SqlClient.SqlParameter("@country",country)
                   };
            model = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReader("GetCourseByUrlPlus_V4", param);
            if (model != null)
            {
                model.CourseBreadCrumbs = UnitOfWork.KoenigDB.GetBreadCrumbs(model.CourseId).Select(q => new CourseBreadCrumbs()
                {
                    url = q.url,
                    name = q.name,
                    level = q.level,
                    Type = q.Type

                }).ToList();
                model.country = country;
                model.AutoFQAList = clsEntityModel.GetBeforAfterFAQ(model.CourseId).Select(x => new FaqQusAns { AfterName = x.AfterName, BeforeCourseURL = x.BeforeCourseURL, BeforeName = x.BeforeName, AfterCourseURL = x.AfterCourseURL }).ToList();

            }
            #region New Changes
            //var vm = UnitOfWork.KoenigDB.GetCourseByUrlPlus_V2(Url, country).FirstOrDefault();
            //if (vm != null)
            //{

            //    clsEntityModel clsEntityModel = new clsEntityModel();
            //    var _newversion = clsEntityModel.GetNewCourseVersion(vm.CourseId);
            //    var Currency = string.IsNullOrEmpty(vm.Online_fee) == true ? "" : vm.Online_fee.Split(' ').FirstOrDefault();


            //    model = new CourseDetailViewModel()
            //    {
            //        IsFreelancer = vm.IsFreelancer ?? false,
            //        CurrencyId = Currency,
            //        CourseCode = vm.CCode != null ? vm.CCode : "",
            //        VendorName = vm.VName != null ? vm.VName : "",
            //        NewVersionCourseName = _newversion.CourseName,
            //        NewVersionCourseURL = string.IsNullOrEmpty(_newversion.CourseURL) == true ? "" : _newversion.CourseURL.Replace(".aspx", "").Trim(),
            //        CourseId = vm.CourseId,
            //        CourseName = vm.CourseName,
            //        CourseURL = vm.CourseURL,
            //        MetaTitle = vm.MetaTitle,
            //        MetaKeyword = vm.MetaKeyword,
            //        MetaDescription = vm.MetaDescription,
            //        CourseIntro = vm.CourseIntro,
            //        CouseAudience = vm.CouseAudience,
            //        CoursePreRequisites = vm.CoursePreRequisites,
            //        UploadFilePath = (vm.UploadFilePath == null ? "" : vm.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/")),
            //        StDuration = vm.StDuration,
            //        ExamCode = vm.ExamCode,
            //        country = country,
            //        QuestionCount = vm.QuestionCount,
            //        CountryType = vm.CountryType,
            //        IsAuthorized = vm.IsAuthorized,
            //        IsAuthorizedDubai = vm.IsAuthorizedDubai,
            //        Online_fee = vm.Online_fee,
            //        VendorId = vm.VendorId,
            //        Heading = vm.Heading,
            //        CourseBreadCrumbs = UnitOfWork.KoenigDB.GetBreadCrumbs(vm.CourseId).Select(q => new CourseBreadCrumbs()
            //        {
            //            url = q.url,
            //            name = q.name,
            //            level = q.level,
            //            Type = q.Type

            //        }).ToList()


            //    };
            //}
            #endregion
            return model;
        }

        [NonAction]
        public VendorCourseViewModel AllPage(string vendorUrl, string vname, String country)
        {
            if (country == null)
                country = "india";
            else
                country = country.ToLower();

            VendorCourseViewModel model = new VendorCourseViewModel();

            //var vm = UnitOfWork.KoenigDB.GetVendorDetailsByUrl(vendorUrl + ".aspx").FirstOrDefault();


            model = new VendorCourseViewModel()
            {
                //VendorId = vm.VId,
                //TopText = vm.TopText,
                //Headline = vm.VendorName,
                //MetaDescription = vm.MetaDescription,
                //MetaTitle = vm.MetaTitle,
                //MetaKeywords = vm.MetaKeywords,
                //BottomText = vm.BottomText,
                //country = country,




                //VendorCertCourModel = UnitOfWork.KoenigDB.GetCourCertByVendorIdAlldateCountry(0, 1, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country).Select(cl => new VendorCertCourModel()
                //{
                //    courseId = cl.courseId,
                //    CName = cl.CName,
                //    CourseURL = cl.CourseURL,
                //    Frequency = cl.Frequency,
                //    UploadFilePath = cl.UploadFilePath,
                //    cType = cl.cType,
                //    Duraion = cl.Duraion,
                //    PS_Fee = cl.PS_Fee,
                //    Dubai_Fee = cl.Dubai_Fee,
                //    ILO_Fee = cl.ILO_Fee,
                //    India_Fee = cl.India_Fee,
                //    PS_Exam = cl.PS_Exam,
                //    London_Fee = cl.London_Fee,
                //    Country = country

                //}).ToList(),






            };


            return model;
        }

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

        [ChildActionOnly]
        public ActionResult Vendor_table_row(List<VendorCertCourModel> Model)
        {
            return PartialView(Model);
        }

        [HttpGet]
        public ActionResult Vendor_table_rowPart2(List<VendorCertCourModel> Model)
        {
            return PartialView(Model);
        }

        //[OutputCache(Duration = 7000, VaryByParam = "pageindex;vid;country")]
        //[OutputCache(Duration = 5600, VaryByParam = "pageindex;vid;country", Location = System.Web.UI.OutputCacheLocation.Client)]
        //[OutputCache(Duration = 7000, VaryByParam = "pageindex;vid;country")]

        [HttpPost]
        [Compress]
        [OutputCache(Duration = 5600, Location = OutputCacheLocation.Client, VaryByParam = "pageindex;vid;country;ChangeCurrency", NoStore = true)]
        public ActionResult InfiniteScroll(int pageindex, int vid, String country, string ChangeCurrency = null)
        {
            //System.Threading.Thread.Sleep(1000);

            int pagesize = Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]);

            //var tbrow = UnitOfWork.KoenigDB.GetCourCertByVendorIdAlldateCountry(vid, pageindex, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country);


            //System.Data.SqlClient.SqlParameter[] param = {new System.Data.SqlClient.SqlParameter("@Vid",vid),
            //            new System.Data.SqlClient.SqlParameter("@PageIndex",1),
            //            new System.Data.SqlClient.SqlParameter("@PageSize",10),
            //             new System.Data.SqlClient.SqlParameter("@country",country),
            //             new System.Data.SqlClient.SqlParameter("@ChangeCurrency",ChangeCurrency),

            //            };
            //var ss = Utility.clsExecuteReader<VendorCertCourModel>.ExecuteReaderList("GetAllCourCertByVendorId_after_change_one_GTR2", param);
            List<VendorCertCourModel> VendorList = UnitOfWork.KoenigDB.GetAllCourCertByVendorId_after_change_one_GTR2(vid, pageindex, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country, ChangeCurrency).Select(cl => new VendorCertCourModel()
            {
                courseId = cl.courseId,
                CName = cl.CName,
                CourseURL = cl.CourseURL,
                Frequency = cl.Frequency,
                UploadFilePath = cl.UploadFilePath,
                cType = cl.cType,
                Duraion = cl.Duraion,
                PS_Fee = cl.PS_Fee,
                Dubai_Fee = cl.Dubai_Fee,
                ILO_Fee = cl.ILO_Fee,
                India_Fee = cl.India_Fee,
                PS_Exam = cl.PS_Exam,
                London_Fee = cl.London_Fee,
                Country = cl.Country,
                australia_ILO_Fee = cl.australia_ILO_Fee,
                UK_ILO_Fee = cl.UK_ILO_Fee,
                CountryType = cl.CountryType,
                IsAuthorized = cl.IsAuthorized,
                IsAuthorizedDubai = cl.IsAuthorizedDubai,
                Australia_Fee = cl.Australia_Fee,
                Formated_fee = cl.Formated_fee

            }).ToList();
            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = VendorList.Count() < pagesize;
            jsonmodel.HTMLString = renderPartialViewtostring("Vendor_table_row", VendorList);
            return Json(jsonmodel);
        }

        [HttpPost]
        [Compress]
        [OutputCache(Duration = 5600, Location = OutputCacheLocation.Server, VaryByParam = "pageindex;country")]
        //public ActionResult InfiniteScrollAll(int pageindex, String country)
        public ActionResult InfiniteScrollAll(int pageindex, String country, string ChangeCurrency = "")
        {
            //System.Threading.Thread.Sleep(1000);

            int pagesize = Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]);

            //var tbrow = UnitOfWork.KoenigDB.GetCourCertByVendorIdAlldateCountry(vid, pageindex, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country);


            //List<VendorCertCourModel> VendorList = UnitOfWork.KoenigDB.create_all_course_cert_After_Change(pageindex, 250, country).Select(cl => new VendorCertCourModel()
            List<VendorCertCourModel> VendorList = UnitOfWork.KoenigDB.create_all_course_cert_V1(pageindex, 250, country, ChangeCurrency).Select(cl => new VendorCertCourModel()
            {
                courseId = cl.courseId,
                CName = cl.CName,
                CourseURL = cl.CourseURL,
                Frequency = cl.Frequency,
                UploadFilePath = cl.UploadFilePath,
                cType = cl.cType,
                Duraion = cl.Duraion,
                PS_Fee = cl.PS_Fee,
                Dubai_Fee = cl.Dubai_Fee,
                ILO_Fee = cl.ILO_Fee,
                India_Fee = cl.India_Fee,
                PS_Exam = cl.PS_Exam,
                London_Fee = cl.London_Fee,
                Country = country,
                australia_ILO_Fee = cl.australia_ILO_Fee,
                UK_ILO_Fee = cl.UK_ILO_Fee,
                CountryType = cl.CountryType,
                IsAuthorized = cl.IsAuthorized,
                IsAuthorizedDubai = cl.IsAuthorizedDubai,
                Australia_Fee = cl.Australia_Fee,
                Formated_fee = cl.Formated_fee,





            }).ToList();

            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = VendorList.Count() < pagesize;
            //jsonmodel.HTMLString = renderPartialViewtostring("Vendor_table_row", VendorList);
            jsonmodel.HTMLString = renderPartialViewtostring("New_Vendor_table_row", VendorList);
            return Json(jsonmodel);
        }

        [HttpPost]
        [Compress]
        [OutputCache(Duration = 5600, Location = OutputCacheLocation.Client, VaryByParam = "pageindex;TECHID;country;ChangeCurrency", NoStore = true)]
        public ActionResult InfiniteScroll_Technology(int pageindex, int TECHID, String country, string ChangeCurrency = null)
        {
            //System.Threading.Thread.Sleep(1000);
            int pagesize = Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]);
            //var tbrow = UnitOfWork.KoenigDB.GetCourCertByVendorIdAlldateCountry(vid, pageindex, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country);


            List<VendorCertCourModel> VendorList = UnitOfWork.KoenigDB.GetAllCourCertByTechId_Ver_After_change(TECHID, pageindex, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country, ChangeCurrency).Select(cl => new VendorCertCourModel()
            {
                courseId = cl.courseId,
                CName = cl.CName,
                CourseURL = cl.CourseURL,
                Frequency = cl.Frequency,
                UploadFilePath = cl.UploadFilePath,
                cType = cl.cType,
                Duraion = cl.Duraion,
                PS_Fee = cl.PS_Fee,
                Dubai_Fee = cl.Dubai_Fee,
                ILO_Fee = cl.ILO_Fee,
                India_Fee = cl.India_Fee,
                PS_Exam = cl.PS_Exam,
                London_Fee = cl.London_Fee,
                Country = country,
                australia_ILO_Fee = cl.australia_ILO_Fee,
                UK_ILO_Fee = cl.UK_ILO_Fee,
                CountryType = cl.CountryType,
                IsAuthorized = cl.IsAuthorized,
                IsAuthorizedDubai = cl.IsAuthorizedDubai,
                Australia_Fee = cl.Australia_Fee,
                Formated_fee = cl.Formated_fee,
            }).ToList();

            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = VendorList.Count() < pagesize;
            jsonmodel.HTMLString = renderPartialViewtostring("Vendor_table_row", VendorList);
            return Json(jsonmodel);
        }

        [NonAction]
        public async Task<TechnologyDetailViewModel> GetTechnologyCourseView(string techUrl, string country)
        {
            if (country == null)
                country = "other";
            else
                country = country.ToLower();
            TechnologyDetailViewModel model = new TechnologyDetailViewModel();
            //var TechData = UnitOfWork.KoenigDB.GetTechnologyDetailsByTechUrl(techUrl + ".aspx").FirstOrDefault();
            var TechData = UnitOfWork.KoenigDB.GetTechnologyDetailsByTechUrl_V2(techUrl + ".aspx", country).FirstOrDefault();

            //  var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Select(x => new { Name = x.csymbol }).ToList();
            // DataTable feedDt = CourseDetails.GetClientFeedback(TechData.TECHID, "SubCategory");

            model = new TechnologyDetailViewModel
            {
                // ddlCurrency = new SelectList(currencyList, "Name", "Name"),
                TECHID = TechData.TECHID,//TechData.TECHID,
                TechName = TechData.TechName,
                TopText = TechData.TopText,
                BottomText = TechData.BottomText,
                country = country,
                MetaTitle = TechData.MetaTitle,
                MetaKeywords = TechData.MetaKeywords,
                MetaDescription = TechData.MetaDescription,
                TechUrl = techUrl,
                PEP = TechData.PEP,


                //TechnologyClientFeedBack = (from DataRow dr in feedDt.Rows
                //        select new TechnologyClientFeedBack()
                //        {
                //            StdId = Convert.ToInt32(dr["StdId"]),
                //            StudentName = dr["StudentName"].ToString(),
                //            CountryName = dr["CountryName"].ToString(),
                //            Month = dr["Month"].ToString(),
                //            CourseSDate = dr["CourseSDate"].ToString(),
                //            TextAnswer = dr["TextAnswer"].ToString()
                //        }).ToList(),

                TechnologyFAQ = UnitOfWork.KoenigDB.GetFAQById("SubCategory", TechData.TECHID).Select(r => new TechnologyFAQ()
                {
                    QuestionId = r.QuestionId,
                    Question = r.Question,
                    Answer = r.Answer
                }).ToList(),


                //VendorCertCourModel = UnitOfWork.KoenigDB.GetCourCertByTechnology(TechData.TECHID, 1, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country).Select(cl => new VendorCertCourModel()
                //{
                //    courseId = cl.courseId,
                //    CName = cl.CName,
                //    CourseURL = cl.CourseURL,
                //    Frequency = cl.Frequency,
                //    UploadFilePath = cl.UploadFilePath,
                //    cType = cl.cType,
                //    Duraion = cl.Duraion,
                //    PS_Fee = cl.PS_Fee,
                //    Dubai_Fee = cl.Dubai_Fee,
                //    ILO_Fee = cl.ILO_Fee,
                //    India_Fee = cl.India_Fee,
                //    PS_Exam = cl.PS_Exam,
                //    London_Fee = cl.London_Fee,
                //    Country = country

                //}).ToList(),


                //TechSertificationList = UnitOfWork.KoenigDB.GetCourseListWithoutCategory(TechData.TECHID).Select(t => new TechnologyCourseSertification()
                //{
                //    Id = t.CourseId,
                //    Ctype = t.Type,
                //    Name = t.CourseName,
                //    Frequency = t.Frequency
                //}).ToList(),

            };
            model.WebinarTable = string.IsNullOrEmpty(TechData.WebinarTable) ? new List<clsWebinarTable>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<clsWebinarTable>>(TechData.WebinarTable);
            // List<TechnologyViewIndexModel> TechList = new List<TechnologyViewIndexModel>();
            model.LinkAutoFAQList = GetTechAutoFAQ(model.TECHID);
            if (model.LinkAutoFAQList == null)
            {
                model.LinkAutoFAQList = new List<AutoFAQModelView>();
            }
            return model;

        }
        public List<AutoFAQModelView> GetTechAutoFAQ(int Id)
        {
            List<AutoFAQModelView> model = new List<AutoFAQModelView>();


            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Id",Id),
                        new System.Data.SqlClient.SqlParameter("@type",2)

            }; model = Utility.clsExecuteReader<AutoFAQModelView>.ExecuteReaderList("PorcGetAutoFAQVT", param);


            return model;

        }

        [NonAction]
        public async Task<TechnologyDetailViewModel> GetTechnologyCourseViewV1(string techUrl, string country)
        {
            if (country == null)
                country = "other";
            else
                country = country.ToLower();
            TechnologyDetailViewModel model = new TechnologyDetailViewModel();
            var TechData = UnitOfWork.KoenigDB.GetTechnologyDetailsByTechUrl_V1(techUrl).FirstOrDefault();

            //  var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Select(x => new { Name = x.csymbol }).ToList();
            // DataTable feedDt = CourseDetails.GetClientFeedback(TechData.TECHID, "SubCategory");

            model = new TechnologyDetailViewModel
            {
                // ddlCurrency = new SelectList(currencyList, "Name", "Name"),
                TECHID = TechData.TECHID,//TechData.TECHID,
                TechName = TechData.TechName,
                TopText = TechData.TopText,
                BottomText = TechData.BottomText,
                country = country,
                MetaTitle = TechData.MetaTitle,
                MetaDescription = TechData.MetaDescription,
                TechUrl = techUrl,

                TechnologyFAQ = UnitOfWork.KoenigDB.GetFAQById("SubCategory", TechData.TECHID).Select(r => new TechnologyFAQ()
                {
                    QuestionId = r.QuestionId,
                    Question = r.Question,
                    Answer = r.Answer
                }).ToList(),


            };


            return model;

        }

        [NonAction]
        public CertDetailsModel GetCertificationView(string courseUrl, string country, string region = null)
        {
            CertDetailsModel model = null;
            //var CertData = UnitOfWork.KoenigDB.GetDetailsbycertUrl(courseUrl + ".aspx", country).FirstOrDefault();
            //var CertData = UnitOfWork.KoenigDB.GetDetailsbycertUrl_V1(courseUrl + ".aspx", country).FirstOrDefault();
            //var CertData = UnitOfWork.KoenigDB.GetDetailsbycertUrl_V4(courseUrl + ".aspx", country, region).FirstOrDefault();
            var CertData = UnitOfWork.KoenigDB.GetDetailsbycertUrl_V5(courseUrl + ".aspx", country, region).FirstOrDefault();
            //  country = "United Arab Emirates";
            if (CertData != null)
            {

                //bool IsILONotShow = false;
                //bool IsDubaiNotShow = false;

                //DataTable feedDt = CourseDetails.GetClientFeedback(CertData.CertifID, "Certification");

                //IsILONotShow = Technology.proc_CheckGeAuthForVendor(CertData.CertifID, 2, country);
                //IsDubaiNotShow = Technology.proc_CheckGeAuthForVendor(CertData.CertifID, 2, "United Arab Emirates");

                // var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Select(x => new { Name = x.csymbol }).ToList();
                var Currency = string.IsNullOrEmpty(CertData.Online_fee) == true ? "" : CertData.Online_fee.Split(' ').FirstOrDefault();
                #region New Changes
                //clsEntityModel clsEntityModel = new clsEntityModel();
                //var _fee = clsEntityModel.GetCourseCerFee(CertData.CertifID, 2, country);
                #endregion

                model = new CertDetailsModel()
                {
                    //ddlCurrency = new SelectList(currencyList, "Name", "Name"),
                    CurrencyId = Currency,
                    CertifID = CertData.CertifID,
                    NAME = CertData.NAME,
                    Summary = CertData.Summary,
                    Prerequisites = CertData.Prerequisites,
                    CType = CertData.CType,
                    ISACTIVE = CertData.ISACTIVE,
                    CourseOverview = CertData.CourseOverview,
                    CourseExam = CertData.CourseExam,
                    CourseURL = CertData.CourseURL,
                    CoursePrerequisites = CertData.CoursePrerequisites,
                    MetaKeyword = CertData.MetaKeyword,
                    MetaDescription = CertData.MetaDescription,
                    MetaTitle = CertData.MetaTitle,
                    CouseAudience = CertData.CouseAudience,
                    Frequency = CertData.Frequency,
                    //CourseType = CertData.CourseType,
                    country = country,
                    //IsILONotShow=IsILONotShow,
                    //IsDubaiNotShow=IsDubaiNotShow,
                    CountryType = CertData.CountryType,
                    IsAuthorized = CertData.IsAuthorized,
                    IsAuthorizedDubai = CertData.IsAuthorizedDubai,
                    Formated_fee = CertData.Formated_fee,
                    //Formated_fee = _fee.Formated_fee,
                    Online_fee = CertData.Online_fee,
                    VUrl = CertData.VUrl,
                    Vname = CertData.Vname,
                    IsNoIndexNofollow = CertData.NoIndex ?? false,

                    //GetConsistCourses_Result = UnitOfWork.KoenigDB.GetConsistCourses_Updated(CertData.CertifID).Select(z => new GetConsistCourses_Result()
                    GetConsistCourses_Result = UnitOfWork.KoenigDB.GetConsistCourses_Updated(CertData.CertifID).Select(z => new GetConsistCoursesModel()
                    {
                        CCode = z.CCode,
                        CName = z.CName,
                        Code = z.Code,
                        EName = z.EName,
                        StDuration = z.StDuration,
                        Duration1 = z.Duration1,
                        Duration2 = z.Duration2,
                        cntEName = z.cntEName,
                        cntCCode = z.cntCCode,
                        CourseId = z.CourseId,
                        CourseOrder = z.CourseOrder,
                        CourseURL = z.CourseURL,
                        CourseIntro = z.CourseIntro,
                        UploadFilePath = z.UploadFilePath
                    }).ToList(),

                    //CertCertificateDate = UnitOfWork.KoenigDB.GetCertficateDateWeb3(CertData.CertifID, country).Select(t => new CertCertificateDate()
                    //{
                    //    Location = t.Location,
                    //    StartDate = t.SDate ?? DateTime.Now,
                    //    EndDate = t.EDate ?? DateTime.Now,
                    //}).ToList(),

                    //CertPrice = UnitOfWork.KoenigDB.GetCourse_CertDurationAndPrices(CertData.CertifID, "ce").Select(w => new CertPrice()
                    //{
                    //    Course_id = w.Course_id,
                    //    Duraion = w.Duraion,
                    //    PS_Fee = w.PS_Fee,
                    //    Dubai_Fee = w.Dubai_Fee,
                    //    ILO_Fee = w.ILO_Fee,
                    //    India_Fee = w.India_Fee,

                    //}).ToList(),

                    //CertClientFeedBack = (from DataRow dr in feedDt.Rows
                    //                      select new CertClientFeedBack()
                    //                      {
                    //                          StdId = Convert.ToInt32(dr["StdId"]),
                    //                          StudentName = dr["StudentName"].ToString(),
                    //                          CountryName = dr["CountryName"].ToString(),
                    //                          Month = dr["Month"].ToString(),
                    //                          CourseSDate = dr["CourseSDate"].ToString(),
                    //                          TextAnswer = dr["TextAnswer"].ToString()
                    //                      }).ToList(),

                    CertFAQ = UnitOfWork.KoenigDB.GetFAQById("Certification", CertData.CertifID).Select(r => new CertFAQ()
                    {
                        QuestionId = r.QuestionId,
                        Question = r.Question,
                        Answer = r.Answer
                    }).ToList(),


                    CertFeeModel = UnitOfWork.KoenigDB.GetPriceOfCertification(CertData.CertifID, country).Select(w => new CertFeeModel()
                    {
                        Id = w.Id,
                        Course_id = w.Course_id,
                        Certificate_id = w.Certificate_id,
                        Duraion = w.Duraion,
                        PS_Fee = w.PS_Fee,
                        Dubai_Fee = w.Dubai_Fee,
                        ILO_Fee = w.ILO_Fee,
                        India_Fee = w.India_Fee,
                        London_Fee = w.London_Fee,
                        PS_Exam = w.PS_Exam,
                        ExamIncluded = w.ExamIncluded,
                        Remarks = w.Remarks,
                        Dubai_Exam = w.Dubai_Exam,
                        ILO_Exam = w.ILO_Exam,
                        India_Exam = w.India_Exam,
                        fee = w.fee,
                        Createdate = w.Createdate,
                        IsILOCountryPrice = w.IsILOCountryPrice,
                        ILO_ME = w.ILO_ME,
                        ILO_Africa = w.ILO_Africa,
                        ILO_Asia = w.ILO_Asia,
                        australia_ILO_Fee = w.australia_ILO_Fee,
                        UK_ILO_Fee = w.UK_ILO_Fee,
                        Australia_Fee = w.Australia_Fee
                    }).ToList(),
                    CurrenyWithDisplyFromSS3 = string.IsNullOrEmpty(CertData.CurrenyWithDisplyFromSS3) ? new CurrenyWithDisplyFromSS3Model() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CurrenyWithDisplyFromSS3Model>>(CertData.CurrenyWithDisplyFromSS3).FirstOrDefault()

                };
                model.BaseAutoFeeForSS3 = GetautoFeeForSS3_Certification(model.CertifID, country);
                if (model.BaseAutoFeeForSS3.Show_domestic_or_international == "Domestic")
                {
                    if (model.CurrenyWithDisplyFromSS3.Currency == "INR" && model.country == "india")
                    {
                        model.AutoFeeForSS3 = model.BaseAutoFeeForSS3;
                    }
                    else
                    {
                        model.AutoFeeForSS3.Ps_Fee_Domestic_GT = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_Domestic_GT), model.CurrenyWithDisplyFromSS3.Currency));
                        model.AutoFeeForSS3.Ps_Fee_1On1_Domestic = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_1On1_Domestic), model.CurrenyWithDisplyFromSS3.Currency));
                        model.AutoFeeForSS3.Show_domestic_or_international = model.BaseAutoFeeForSS3.Show_domestic_or_international;
                    }
                }
                else
                {

                    model.AutoFeeForSS3.ILO_Fee_GT = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_GT), model.CurrenyWithDisplyFromSS3.Currency));
                    model.AutoFeeForSS3.ILO_Fee_1On1 = Convert.ToDecimal(clsCourseHelper.GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_1On1), model.CurrenyWithDisplyFromSS3.Currency));
                    model.AutoFeeForSS3.Show_domestic_or_international = model.BaseAutoFeeForSS3.Show_domestic_or_international;
                }

            }


            return model;
        }


        public AutoFeeForSS3Model GetautoFeeForSS3_Certification(int CId, string country)
        {
            SqlParameter[] param = {
               new SqlParameter("@Cid",CId),
               new SqlParameter("@Country",country),
            };
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<AutoFeeForSS3Model>.ExecuteReader("proc_autoFeeForSS3_ForCertification", param);
            return _AutoFeeForSS3Model;
        }

        [NonAction]
        public TopicModel GetTopicView(string courseUrl)
        {
            TopicModel model = new TopicModel();

            var vm = UnitOfWork.KoenigDB.GetTopicDetails(courseUrl).SingleOrDefault();
            if (vm != null)
            {
                model = new TopicModel()
                {
                    CName = vm.CName,
                    CID = vm.CID,
                    CourseURL = vm.CourseURL,
                    DisplayName = vm.DisplayName,
                    MetaTitle = vm.MetaTitle,
                    MetaKeyword = vm.MetaKeyword,
                    MetaDescription = vm.MetaDescription,
                    TBTFlag = vm.TBTFlag,
                    NoIndex = vm.NoIndex,
                    Description = vm.Description,

                    SubTopic = UnitOfWork.KoenigDB.GetSubTopic(vm.CID).Select(z => new SubTopic()
                    {
                        topicName = z.topicName
                    }).ToList(),
                };
            }
            return model;
        }

        [NonAction]
        [OutputCache(Duration = 5600, Location = OutputCacheLocation.Client, VaryByParam = "GetBlogList", NoStore = true)]
        public List<BlogModel> GetBlogList()
        {
            List<BlogModel> model = UnitOfWork.KoenigDB.GetBlogList().Select(x => new BlogModel()
            {
                Id = x.Id,
                url = x.url,
                Heading = x.Heading,
                Body = x.Body
            }).ToList();

            return model;
        }

        //   [OutputCache(Duration = 43000, VaryByParam = "Type;Id")]
        public ActionResult GetLogo(int Type, int Id)
        {

            List<LogoModel> model = UnitOfWork.KoenigDB.Get_Logo_ImgUrl(Type, Id).Select(x => new LogoModel()
            {
                CName = x.CName,
                LogoPath = x.LogoPath,

            }).ToList();

            return PartialView(model);
        }

        public string GetSEOLogo(int Type, int Id)
        {

            LogoModel model = UnitOfWork.KoenigDB.Get_Logo_ImgUrl(Type, Id).Select(x => new LogoModel()
            {
                CName = x.CName,
                LogoPath = x.LogoPath,

            }).FirstOrDefault();

            return model.LogoPath;
        }

        [OutputCache(Duration = 10000, VaryByParam = "AzureCampaignBanner")]
        public ActionResult AzureCampaignBanner()
        {
            return PartialView(@"~\Views\Shared\AzureCampaignBanner.cshtml");
        }

        //VendorCourseViewModel
        #region ClassRegion        
        public class customers
        {
            public string name;
            public string email;
            public string contact;
        }
        public class OtherDetails
        {

            public string type;
            public int view_less;
            public decimal amount;
            public string currency;
            public string description;
            public customers customer;
        }
        public class acceptedAnswer
        {
            public string @type;
            public string text;
        }
        public class main
        {
            public string @type;
            public string name;
            public acceptedAnswer acceptedAnswer;
        }
        #endregion
        [OutputCache(Duration = 7000, VaryByParam = "FaqQusAnsList;FileUrl")]
        public string BindFAQ_Script(List<FaqQusAns> FaqQusAnsList, String FileUrl)
        {
            FileUrl = "https://www.koenig-solutions.com/" + FileUrl;
            String retundate = "";
            try
            {
                String head = @"<script type='application/ld+json'>
                {
                  '@context': 'https://schema.org',
                  '@type': 'FAQPage',
                  'mainEntity': [
                ";
                head = head.Replace("'", "\"");
                string JsonContentFixed = "";
                foreach (var item in FaqQusAnsList)
                {
                    var obj = new main
                    {
                        @type = "Question",
                        name = item.Question,

                        acceptedAnswer = new acceptedAnswer
                        {
                            @type = "Answer",
                            text = item.Answer.ToString() + "<a href='" + FileUrl + "'>View More</a>.",
                        },
                    };
                    var json = new JavaScriptSerializer().Serialize(obj);
                    JsonContentFixed += json.Replace("\"type\"", "\"@type\"");


                    JsonContentFixed += ",";

                }

                String Foot = @"]
                  }
                </script>";
                retundate = head + JsonContentFixed + Foot;
            }
            catch
            {
                retundate = string.Empty;
            }

            return retundate;
        }
        [HttpPost]
        public ActionResult SearchKey(SearchModel search)
        {
            var model = UnitOfWork.KoenigDB.LatestSiteSearch(search.SearhText).FirstOrDefault();

            try
            {
                if (model != null)
                {
                    if (model.Url != null)
                    {
                        return RedirectToAction("Details", "Course", new { courseUrl = model.Url });//Acutal
                    }
                    else
                    {
                        return View(@"~\Views\Home\nf.cshtml");
                    }


                }
                else
                {

                    return View(@"~\Views\Home\nf.cshtml");
                }
            }
            catch
            {
                return View(@"~\Views\Home\nf.cshtml");
            }


        }

        [NonAction]
        [OutputCache(Duration = 3600, Location = OutputCacheLocation.Client, VaryByParam = "GetJobList", NoStore = true)]
        public List<JobListModel> GetJobList()
        {


            List<JobListModel> model = UnitOfWork.KoenigDB.GetJobList().Select(x => new JobListModel()
            {
                Id = x.Id,
                Position = x.Position,
                JobDescription = x.JobDescription,
                Summary = x.Summary,
                CreatedOn = x.CreatedOn
            }).ToList();

            return model;
        }

        public String GetPageCountry(String country)
        {
            String returnUrl = "";
            //For USA redirection
            if (new string[] { "australia","austria","belgium","canada","croatia","curaçao","cyprus","denmark","finland","france","germany","greece","greenland","taiwan"
                    ,"guernsey","holy see","holy see (vatican city)","hong kong","iceland","ireland","israel","italy","japan","liechtenstein","luxembourg","macau","macedonia"
                    ,"netherlands","netherlands antilles","new caledonia","new zealand","new zealand - chatham islands","norway","poland","portugal","seychelles","monaco"
                    ,"singapore","sint maarten","sint maarten (dutch part)","south korea","spain","sweden","switzerland","uk","united kingdom","us","united states"
                    ,"british virgin islands"}.Contains(country))
                returnUrl = "usa";
            //For india redirection
            if (new string[] { "algeria","angola","benin","botswana","burkina faso","burundi","cameroon","cape verde","central african republic","chad","comoros"
                    ,"republic of the congo","cote d ivoire","democratic republic of the congo","djibouti","equatorial guinea","eritrea","ethiopia","french polynesia"
                    ,"gabon","gambia","ghana","guinea","guinea-bissau","haiti","jamaica","kenya","lesotho","liberia","libya","madagascar","malawi","mali","mauritania"
                    ,"mauritius","morocco","mozambique","namibia","niger","nigeria","rwanda","san marino","sao tome and principe","senegal","sierra leone","solomon islands"
                    ,"somalia","south africa","south sudan","sudan","swaziland","tanzania","togo","tunisia","uganda","western sahara","zambia","zimbabwe","afghanistan"
                    ,"albania","american samoa","andorra","antigua and barbuda","argentina","armenia","aruba","azerbaijan","bahamas","barbados","belarus","belize","bermuda"
                    ,"bolivia","bosnia and herzegovina","brazil","brunei","bulgaria","cambodia","cayman islands","chile","china","colombia","costa rica","cuba"
                    ,"czech republic","dominica","dominican republic","east timor (timor-leste)","ecuador","egypt","el salvador","estonia","falkland islands","micronesia"
                    ,"fiji","french guiana","georgia","gibraltar","grenada","guatemala","guyana","honduras","hungary","indonesia","iran","kazakhstan","kiribati","kosovo"
                    ,"kyrgyzstan","laos","latvia","lithuania","malaysia","maldives","malta","marshall islands","martinique","mexico","moldova","mongolia","montenegro","nauru"
                    ,"nicaragua","niue","north korea","pakistan","palau","panama","papua new guinea","paraguay","peru","philippines","romania","russia","saint kitts and nevis"
                    ,"saint lucia","saint vincent and the grenadines","samoa","serbia","slovakia","slovenia","suriname","syria","tajikistan","thailand","timor-leste"
                    ,"tokelau","tonga","trinidad and tobago","turkey","turkmenistan","tuvalu","ukraine","uruguay","uzbekistan","vanuatu","venezuela","vietnam","guadeloupe" }
                .Contains(country))
                returnUrl = "india";
            //For dubai redirection
            if (new string[] { "bahrain", "iraq", "jordan", "kuwait", "lebanon", "oman", "palestinian territory", "qatar", "saudi arabia", "uae", "united arab emirates" }
            .Contains(country))
                returnUrl = "dubai";
            //For bangalore redirection
            if (new string[] { "bangladesh", "bhutan", "burma (myanmar)", "burma", "sri lanka", "nepal", "myanmar", "india" }.Contains(country))
                returnUrl = "other";

            return returnUrl;
        }


        public void ScreenSize()
        {
            try
            {
                string userAgent = Request.ServerVariables["HTTP_USER_AGENT"];
                Regex OS = new Regex(@"(android|bb\d+|meego).+mobile|avantgo|bada\/|blackberry|blazer|compal|elaine|fennec|hiptop|iemobile|ip(hone|od)|iris|kindle|lge |maemo|midp|mmp|mobile.+firefox|netfront|opera m(ob|in)i|palm( os)?|phone|p(ixi|re)\/|plucker|pocket|psp|series(4|6)0|symbian|treo|up\.(browser|link)|vodafone|wap|windows ce|xda|xiino", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                Regex device = new Regex(@"1207|6310|6590|3gso|4thp|50[1-6]i|770s|802s|a wa|abac|ac(er|oo|s\-)|ai(ko|rn)|al(av|ca|co)|amoi|an(ex|ny|yw)|aptu|ar(ch|go)|as(te|us)|attw|au(di|\-m|r |s )|avan|be(ck|ll|nq)|bi(lb|rd)|bl(ac|az)|br(e|v)w|bumb|bw\-(n|u)|c55\/|capi|ccwa|cdm\-|cell|chtm|cldc|cmd\-|co(mp|nd)|craw|da(it|ll|ng)|dbte|dc\-s|devi|dica|dmob|do(c|p)o|ds(12|\-d)|el(49|ai)|em(l2|ul)|er(ic|k0)|esl8|ez([4-7]0|os|wa|ze)|fetc|fly(\-|_)|g1 u|g560|gene|gf\-5|g\-mo|go(\.w|od)|gr(ad|un)|haie|hcit|hd\-(m|p|t)|hei\-|hi(pt|ta)|hp( i|ip)|hs\-c|ht(c(\-| |_|a|g|p|s|t)|tp)|hu(aw|tc)|i\-(20|go|ma)|i230|iac( |\-|\/)|ibro|idea|ig01|ikom|im1k|inno|ipaq|iris|ja(t|v)a|jbro|jemu|jigs|kddi|keji|kgt( |\/)|klon|kpt |kwc\-|kyo(c|k)|le(no|xi)|lg( g|\/(k|l|u)|50|54|\-[a-w])|libw|lynx|m1\-w|m3ga|m50\/|ma(te|ui|xo)|mc(01|21|ca)|m\-cr|me(rc|ri)|mi(o8|oa|ts)|mmef|mo(01|02|bi|de|do|t(\-| |o|v)|zz)|mt(50|p1|v )|mwbp|mywa|n10[0-2]|n20[2-3]|n30(0|2)|n50(0|2|5)|n7(0(0|1)|10)|ne((c|m)\-|on|tf|wf|wg|wt)|nok(6|i)|nzph|o2im|op(ti|wv)|oran|owg1|p800|pan(a|d|t)|pdxg|pg(13|\-([1-8]|c))|phil|pire|pl(ay|uc)|pn\-2|po(ck|rt|se)|prox|psio|pt\-g|qa\-a|qc(07|12|21|32|60|\-[2-7]|i\-)|qtek|r380|r600|raks|rim9|ro(ve|zo)|s55\/|sa(ge|ma|mm|ms|ny|va)|sc(01|h\-|oo|p\-)|sdk\/|se(c(\-|0|1)|47|mc|nd|ri)|sgh\-|shar|sie(\-|m)|sk\-0|sl(45|id)|sm(al|ar|b3|it|t5)|so(ft|ny)|sp(01|h\-|v\-|v )|sy(01|mb)|t2(18|50)|t6(00|10|18)|ta(gt|lk)|tcl\-|tdg\-|tel(i|m)|tim\-|t\-mo|to(pl|sh)|ts(70|m\-|m3|m5)|tx\-9|up(\.b|g1|si)|utst|v400|v750|veri|vi(rg|te)|vk(40|5[0-3]|\-v)|vm40|voda|vulc|vx(52|53|60|61|70|80|81|83|85|98)|w3c(\-| )|webc|whit|wi(g |nc|nw)|wmlb|wonu|x700|yas\-|your|zeto|zte\-", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                string device_info = string.Empty;
                if (OS.IsMatch(userAgent))
                {
                    device_info = OS.Match(userAgent).Groups[0].Value;
                }
                if (device.IsMatch(userAgent.Substring(0, 4)))
                {
                    device_info += device.Match(userAgent).Groups[0].Value;
                }
                if (!string.IsNullOrEmpty(device_info))
                {

                    System.Configuration.ConfigurationManager.AppSettings.Set("PageSize", "2");
                    //ViewBag.DeviceInfo = "You are using a Mobile device. " + device_info;
                }
                else
                {
                    System.Configuration.ConfigurationManager.AppSettings.Set("PageSize", "10");
                    //ViewBag.DeviceInfo = "You are using a Desktop device.";
                }
            }
            catch
            {

            }

        }

        public ActionResult GetFeedback(int PageNo)
        {
            var TotalCount = 0;
            var CSRFeedbackList = UnitOfWork.KoenigDB.CSR_Feedback.AsQueryable().ToList();
            var FeedbackList = CSRFeedbackList.Select(x => new CSRFeedbackModel
            {
                Feed_File = x.Feed_File,
                F_Date = x.F_Date.GetValueOrDefault().ToString("dd MMM yyyy"),
                F_Rating = x.F_Rating,
                F_Type = x.F_Type,
                F_VedioLink = x.F_VedioLink,
                Id = x.Id,
                Remarks = x.Remarks,
                studentId = x.studentId,
                StudentName = x.Mst_Student_CSR.Name

            }).OrderByDescending(x => x.Id).Skip(PageNo * 20).Take(20).ToList();

            TotalCount = CSRFeedbackList.Count;

            return Json(new { Data = FeedbackList, TotalCount }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult GetVenue(string Id)
        {
            var Venuelist = UnitOfWork.KoenigDB.LNK_SubDomainCorporateCity.Where(x => x.tblCityList.CityName == Id)
                .Select(y => new Venue { CityId = y.CityId, CityName = y.tblCityList.CityName, Id = y.Id, CorporateId = y.CorporateId, CorporateName = y.MST_CORPORATES.CorporateName, Address = y.MST_CORPORATES.Address, SubdomainId = y.SubdomainId, URL = y.MST_CORPORATES.URL, GlassdoorLink = y.MST_CORPORATES.GlassdoorLink, WikipediaLink = y.MST_CORPORATES.WikipediaLink, GoogleMaps = y.MST_CORPORATES.GoogleMaps }).AsQueryable().ToList();
            return PartialView("pvVenue", Venuelist);
        }

        [OutputCache(Duration = 5000000, VaryByParam = "Id")]
        public async Task<ActionResult> GetPDf(string Id)
        {
            ViewBag.Id = Id;
            return PartialView("pvpdf");
        }

        public List<VendorCertCourModel> CoustListTech(int TECHID, String country, int CId)
        {
            int pagesize = Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]);
            List<VendorCertCourModel> VendorList = UnitOfWork.KoenigDB.GetAllCourCertByTechId_Ver_After_change(TECHID, 1, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country, null).Where(x => x.courseId != CId).Select(cl => new VendorCertCourModel()
            {
                courseId = cl.courseId,
                CName = cl.CName,
                CourseURL = cl.CourseURL,
                Frequency = cl.Frequency,
                UploadFilePath = cl.UploadFilePath,
                cType = cl.cType,
                Duraion = cl.Duraion,
                PS_Fee = cl.PS_Fee,
                Dubai_Fee = cl.Dubai_Fee,
                ILO_Fee = cl.ILO_Fee,
                India_Fee = cl.India_Fee,
                PS_Exam = cl.PS_Exam,
                London_Fee = cl.London_Fee,
                Country = country,
                australia_ILO_Fee = cl.australia_ILO_Fee,
                UK_ILO_Fee = cl.UK_ILO_Fee,
                CountryType = cl.CountryType,
                IsAuthorized = cl.IsAuthorized,
                IsAuthorizedDubai = cl.IsAuthorizedDubai,
                Australia_Fee = cl.Australia_Fee,
                Formated_fee = cl.Formated_fee,
            }).ToList();
            return VendorList;
        }

        [HttpPost]
        [OutputCache(Duration = 5600, Location = OutputCacheLocation.Client, VaryByParam = "pageindex;TECHID;country", NoStore = true)]
        public ActionResult CoustListByTech(int pageindex, int TECHID, String country, int CId)
        {

            int pagesize = Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]);
            List<VendorCertCourModel> VendorList = UnitOfWork.KoenigDB.GetAllCourCertByTechId_Ver_After_change(TECHID, pageindex, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country, null).Where(x => x.courseId != CId).Select(cl => new VendorCertCourModel()
            {
                courseId = cl.courseId,
                CName = cl.CName,
                CourseURL = cl.CourseURL,
                Frequency = cl.Frequency,
                UploadFilePath = cl.UploadFilePath,
                cType = cl.cType,
                Duraion = cl.Duraion,
                PS_Fee = cl.PS_Fee,
                Dubai_Fee = cl.Dubai_Fee,
                ILO_Fee = cl.ILO_Fee,
                India_Fee = cl.India_Fee,
                PS_Exam = cl.PS_Exam,
                London_Fee = cl.London_Fee,
                Country = country,
                australia_ILO_Fee = cl.australia_ILO_Fee,
                UK_ILO_Fee = cl.UK_ILO_Fee,
                CountryType = cl.CountryType,
                IsAuthorized = cl.IsAuthorized,
                IsAuthorizedDubai = cl.IsAuthorizedDubai,
                Australia_Fee = cl.Australia_Fee,
                Formated_fee = cl.Formated_fee,
            }).ToList();

            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = VendorList.Count() < pagesize;
            jsonmodel.HTMLString = renderPartialViewtostring("pv_FAQ_CourseList", VendorList);
            return Json(jsonmodel, JsonRequestBehavior.AllowGet);
        }


        //public JsonResult ChangeCurrency(int CourseId, string Currency, string Country)
        //{
        //    string Price = string.Empty;
        //    string PricePay = string.Empty;
        //    var data = UnitOfWork.KoenigDB.proc_GetChangeCurrency(CourseId, Currency, Country).FirstOrDefault();
        //    if (data != null)
        //    {
        //        Price = data.PriceString.Replace("INR", "₹");
        //        PricePay = data.CalculatedPrice;
        //    }
        //    return Json(new { Price, PricePay }, JsonRequestBehavior.AllowGet);
        //}

        public JsonResult ChangeCurrency(int CourseId, string Currency, string Country, string Amount = "0", string fromCurrency = "")
        {
            string Price = string.Empty;
            string PricePay = string.Empty;
            string OneOnePricePay = string.Empty;
            var data = UnitOfWork.KoenigDB.proc_GetChangeCurrency(CourseId, Currency, Country).FirstOrDefault();
            if (data != null)
            {
                Price = data.PriceString.Replace("INR", "₹");
                PricePay = data.CalculatedPrice;
            }
            var model = new List<ILTFeeModel>();
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@CurrencyId",Currency),
               new System.Data.SqlClient.SqlParameter("@Amount",Amount.Replace(",","")),
            };

            var amt = Utility.clsExecuteReader<OneOnOnePriceConvert>.ExecuteReader("GetOneOneConvertedPrice", param);
            if (amt != null)
            {
                OneOnePricePay = amt.PriceStraing;
            }

            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
            var visitor = UnitOfWork.KoenigDB.GetVisitorDetails(IP, null).FirstOrDefault();
            MailUtility mailUtility = new MailUtility();
            if (visitor != null)
            {

                mailUtility.visitorsChangeCurrency(fromCurrency, Currency, visitor.name, visitor.emailid, pageurl);
            }
            else
            {
                mailUtility.visitorsChangeCurrency(fromCurrency, Currency, null, null, pageurl);
            }

            return Json(new { Price, PricePay, OneOnePricePay }, JsonRequestBehavior.AllowGet);
        }


        public JsonResult ChangeCurrencyCert(int CourseId, string Currency, string Country)
        {
            string Price = string.Empty;
            var data = UnitOfWork.KoenigDB.GetChangeCurrencycert(CourseId, Currency, Country).FirstOrDefault();
            if (data != null)
            {
                Price = data.PriceString.Replace("INR", "₹");
            }
            return Json(Price, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [CaptchaValidator(
           ErrorMessage = "Invalid input captcha.",
           RequiredMessage = "The captcha field is required.")]
        public ActionResult PaymentLink(PaymentLinkModel model, bool captchaValid)
        {
            //bool captchaValid = false;
            bool CaptchaValid = false;
            string Paymenturl = string.Empty;
            CaptchaValid = captchaValid;
            if (captchaValid)
            {
                if (ModelState.IsValid)
                {
                    var amt = Convert.ToString(model.Amount);
                    long _amt = 0;
                    long.TryParse(amt, out _amt);

                    if (model.Currency == "INR")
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
                            amount = (Convert.ToInt32(_amt) * 100),
                            currency = model.Currency,
                            description = model.Name + model.Email
                        };

                        Paymenturl = PassComplexData("https://api.razorpay.com/v1/invoices/", obj);

                    }
                    //else if (model.Currency == "AED")
                    //{
                    //    Paymenturl = genrateCCAvenew(model.Name, model.Email, model.Currency, amt);

                    //}
                    else
                    {
                        var obj = new customerInfo() { Amount = _amt, Clientname = model.Name, EmailId = model.Email, Currency = model.Currency };
                        var url = GenrateInvoice(obj);
                        Paymenturl = url;
                    }

                    return Json(new { CaptchaValid, Paymenturl }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                CaptchaValid = false;
                return Json(new { CaptchaValid, Paymenturl }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { CaptchaValid, Paymenturl }, JsonRequestBehavior.AllowGet);
        }

        public String PaymentGenrateInvoice(customerInfo obj)
        {
            String ret_value = "";
            try
            {



                String Key_ = "";
                if (obj.Currency.ToLower() == "cad")
                {
                    Key_ = "STRIPE_SK_CANADA_PLACEHOLDER"; //CAD
                }
                else if (obj.Currency.ToLower() == "sgd")
                {
                    Key_ = "STRIPE_SK_SINGAPORE_PLACEHOLDER";
                }
                else if (obj.Currency.ToLower() == "aud")
                {
                    Key_ = "STRIPE_SK_AUSTRALIA_PLACEHOLDER";
                }
                else if (obj.Currency.ToLower() == "usd")
                {
                    Key_ = "STRIPE_SK_USA_PLACEHOLDER";
                }
                else
                {
                    Key_ = "STRIPE_SK_UK_PLACEHOLDER";
                }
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


            }
            catch (Exception ex)
            {
                ret_value = "Error";

            }

            return ret_value;
        }

        public class RootObject
        {
            public string error_desc { get; set; }
            public string invoice_id { get; set; }
            public string tiny_url { get; set; }
            public string qr_code { get; set; }
            public int invoice_status { get; set; }
            public string error_code { get; set; }
        }

        public string genrateCCAvenew(string name, string email, string currency, string amount)
        {
            String retrundata = "";
            try
            {

                string enc_request = "";
                string command = "";
                string access_code = "";

                int amt = 0;
                int.TryParse(amount, out amt);
                amt = amt * 100;

                String text = @"{
                'customer_name':'" + name + @"',
                'bill_delivery_type':'email',
        m        'customer_email_id':'" + email + @"',
                'customer_email_subject': 'Koenig Solutions',
                'invoice_description': 'Payment',
                'currency': '" + currency + @"',
                'valid_for': 5,
                'valid_type': 'days',
                'amount': " + amt.ToString() + @",
                'merchant_reference_no':123788,
                'terms_and_conditions': 'terms and condition',
                'sms_content':'Pls call  to pay your LegalEntity_Name bill for Invoice_Currency Invoice_Amount or pay online at Pay_Link.'
                }";




                text = text.Replace("'", "\"").Trim();

                CCACrypto ccaCrypto = new CCACrypto();
                enc_request = ccaCrypto.Encrypt(text, "2ED0F69B19D4029D46DFE0D634C1D1E1");
                access_code = "AVXS03GH07BC79SXCB";
                command = "generateQuickInvoice";



                String finalOutput = "";
                String Response_output = Post_Method("https://login.ccavenue.ae/apis/servlet/DoWebTrans", "enc_request=" + enc_request + "&access_code=" + access_code + "&command=" + command + @"&request_type=JSON&response_type=JSON&version=1.1");


                string[] Data = Response_output.Split('&');
                string[] Subdate = Data[0].Split('=');

                if (Subdate[1].ToString() == "0")
                {
                    Subdate = Data[1].Split('=');
                    finalOutput = ccaCrypto.Decrypt(Subdate[1], "2ED0F69B19D4029D46DFE0D634C1D1E1");
                    JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();
                    RootObject objCustomer = jsonSerializer.Deserialize<RootObject>(finalOutput);
                    int milliseconds = 1500;
                    Thread.Sleep(milliseconds);
                    retrundata = objCustomer.tiny_url;


                }
            }
            catch (Exception ex)
            {
                retrundata = ex.Message;
            }


            return retrundata;
        }
        public static string Post_Method(string uri, string command)
        {
            WebRequest req = null;
            WebResponse rsp = null;
            string tempReply = "";
            try
            {
                req = WebRequest.Create(uri);
                req.Method = "post";
                req.ContentType = "application/x-www-form-urlencoded";
                StreamWriter writer = new StreamWriter(req.GetRequestStream());
                writer.Write(command);
                writer.Close();

                // Send the data to the webserver
                rsp = req.GetResponse();

                StreamReader reader = new StreamReader(rsp.GetResponseStream());
                tempReply = reader.ReadToEnd().ToString();

                tempReply = tempReply.Trim();
            }
            catch (Exception ex)
            {
                tempReply = "01";
            }
            return tempReply;
        }

        #region New Code for Optimization

        //[HttpPost]
        //[Compress]
        //[OutputCache(Duration = 600, VaryByParam = "CourseId;country;Price", Location = OutputCacheLocation.Client)]
        //public ActionResult GetOnlineSchedule(int CourseId, string country, int Duration)
        //{
        //    CourseDetailViewModel model = new CourseDetailViewModel();
        //    List<Koenig.Web.Models.SEOCalendorModel> calendorList = new List<Koenig.Web.Models.SEOCalendorModel>();
        //    string HTMLString = "";
        //    string SEOCalendor = "";
        //    string logoPath = string.Empty;
        //    string TimeName = string.Empty;
        //    model.SsTable1 = UnitOfWork.KoenigDB.GetWeekDateWebCountry(CourseId, country).Select(z => new CourseSsTable1()
        //    {
        //        Location = z.Location,
        //        StartDate = z.SDate ?? DateTime.Now,
        //        EndDate = z.EDate ?? DateTime.Now,
        //    }).ToList();
        //    model.WeekEndDate = UnitOfWork.KoenigDB.GetWeekendbatch_plus(1, CourseId, country).Select(w => new WeekendBatch()
        //    {
        //        CityName = w.CityName,
        //        StartDate = w.start_date ?? DateTime.Now,
        //        EndDate = w.end_date ?? DateTime.Now,
        //        Lot = w.lot,
        //        FullyBooked = w.fully_booked
        //    }).ToList();
        //    //  Parallel.Invoke(() =>
        //    //  {

        //    //  },
        //    // // () =>
        //    // // {
        //    // //     model.otherDates = UnitOfWork.KoenigDB.GetWeekDateWebOtherDate_Plus_Add(CourseId, country).Select(z => new GetWeekDateWebOtherDate()
        //    // //     {
        //    // //         Location = z.Location,
        //    // //         StartDate = z.SDate ?? DateTime.Now,
        //    // //         EndDate = z.EDate ?? DateTime.Now,
        //    // //     }).ToList();

        //    // // },
        //    // () =>
        //    // {

        //    // }
        //    //);
        //    var Currency = new SelectList(UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres").Select(x => new { Name = x.csymbol }).ToList(), "Name", "Name");
        //    if (model.SsTable1.Count > 0)
        //    {
        //        model.StDuration = Duration;
        //        // model.Online_fee = Price;
        //        //model.CourseName = CourseName;
        //        //model.MetaDescription = MetaDescription;
        //        string logo = GetSEOLogo(3, CourseId);
        //        if (!string.IsNullOrEmpty(logo))
        //        {
        //            logoPath = "https://www.koenig-solutions.com" + logo.Replace("../course_logolp/", "/vendor_logo/").Replace("../vendor_logo/", "/vendor_logo/");
        //        }
        //        else
        //        {
        //            logoPath = "https://www.koenig-solutions.com/img/logo.png";
        //        }
        //        TimeName = SessionHelper.GetZoneByIdbyCountryName(country).StandardName;
        //        HTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvCourseCalendor.cshtml", model);
        //        calendorList = GetCalendor(model.SsTable1);
        //    }
        //    return Json(new { HTMLString, SEOCalendor, Currency, logoPath, calendorList, TimeName }, JsonRequestBehavior.AllowGet);

        //}

        [HttpPost]
        [Compress]
        [OutputCache(Duration = 6000, VaryByParam = "CourseId;country", Location = OutputCacheLocation.Client)]
        public ActionResult GetCourseFAQ(int CourseId, string country)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            List<Koenig.Web.Models.SEOCalendorModel> calendorList = new List<Koenig.Web.Models.SEOCalendorModel>();
            string HTMLString = "";

            string logoPath = string.Empty;

            #region New Changes
            clsEntityModel clsEntityModel = new clsEntityModel();
            var _fee = clsEntityModel.GetCourseCerFee(CourseId, 1, country);
            var _newversion = clsEntityModel.GetNewCourseVersion(CourseId);
            var faqExam = clsEntityModel.GetAutoFAQExam(CourseId);
            var faqTech = clsEntityModel.AutoFAQTech(CourseId);
            var faqBeforeAfter = clsEntityModel.GetBeforAfterFAQ(CourseId);
            string AllExamcode = string.Empty;
            int TECHID = 0;
            List<FaqQusAns> fqaList = new List<FaqQusAns>();
            if (faqTech.Count > 0)
            {
                FaqQusAns faqQusAns = new FaqQusAns();
                var _faqTech = faqTech.FirstOrDefault();
                var url = _faqTech.TechnologyUrl;
                url = string.IsNullOrEmpty(url) == true ? string.Empty : url.Replace("certification/", "").Replace("specialization/", "");
                faqQusAns.TechnologyUrl = url;
                faqQusAns.QuestionId = 1;
                faqQusAns.Question = "Which other courses do you offer in?";
                faqQusAns.Answer = _faqTech.TECHNAME;
                faqQusAns.CourseListByTech = CoustListTech(_faqTech.TECHID, country, CourseId);
                TECHID = _faqTech.TECHID;
                fqaList.Add(faqQusAns);
            }
            if (faqBeforeAfter.Count > 0)
            {
                var faq = faqBeforeAfter.FirstOrDefault();
                FaqQusAns faqQusAns = new FaqQusAns();
                faqQusAns.Question = "Which courses are recommended before/after this course?";
                faqQusAns.Answer = faq.BeforeName + " is recommended before," + faq.AfterName + " is recommended after.";
                faqQusAns.BeforeName = faq.BeforeName;
                faqQusAns.AfterName = faq.AfterName;
                faqQusAns.AfterCourseURL = faq.AfterCourseURL;
                faqQusAns.BeforeCourseURL = faq.BeforeCourseURL;
                faqQusAns.QuestionId = 2;
                fqaList.Add(faqQusAns);
            }
            if (faqExam.Count > 0)
            {
                AllExamcode = string.Join(",", faqExam.Select(x => x.Code).ToList());
                var faq = faqExam.Where(x => x.Code != null).Select(x => new { x.Code, x.ExamId }).FirstOrDefault();
                var faqExamCost = clsEntityModel.GetExamCost(country, faq.ExamId).FirstOrDefault();
                var _country = textInfo1.ToTitleCase(country);
                if (faqExamCost != null)
                {
                    var faqBeforeSymbol = clsEntityModel.GetCURRENCYSymbol(country);
                    FaqQusAns faqQusAns = new FaqQusAns();
                    faqQusAns.Question = "What is the cost of Exam (" + faq.Code + ") in " + _country + "?";
                    faqQusAns.Answer = "The cost is ";
                    faqQusAns.QuestionId = 3;
                    fqaList.Add(faqQusAns);
                    // ViewBag.Cost = faqExamCost.Cost;
                    ViewBag.Cost = faqExamCost.MRP;
                    ViewBag.Symbol = faqBeforeSymbol;
                    ViewBag.CurrencyId = faqExamCost.CurrIDForMRP;
                }
            }
            //var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Select(x => new { Name = x.csymbol }).ToList();
            //var Currency = string.IsNullOrEmpty(vm.Online_fee) == true ? "" : vm.Online_fee.Split(' ').FirstOrDefault();
            #endregion

            model = new CourseDetailViewModel()
            {
                AllExamCode = AllExamcode,
                TECHID = TECHID,
                AutoFQAList = fqaList,
                CourseId = CourseId,
                country = country,
                FaqQusAnsList = UnitOfWork.KoenigDB.GetFAQByCourseId(CourseId).Select(q => new FaqQusAns()
                {
                    CourseId = q.CourseId,
                    QuestionId = q.QuestionId,
                    Question = q.Question,
                    Answer = q.Answer
                }).ToList(),
            };

            HTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvCourseFAQ.cshtml", model);
            return Json(new { HTMLString, AllExamcode }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [OutputCache(Duration = 6000, VaryByParam = "CourseId", Location = OutputCacheLocation.Client)]
        public ActionResult GetCouserCertificatePrice(int CourseId)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            string HTMLString = "";

            model = new CourseDetailViewModel()
            {
                vCouserCertificatePrice = UnitOfWork.KoenigDB.GetCourse_CertDurationAndPrices(CourseId, "co").Select(w => new vCouserCertificatePrice()
                {
                    Course_id = w.Course_id,
                    Duraion = w.Duraion,
                    PS_Fee = w.PS_Fee,
                    Dubai_Fee = w.Dubai_Fee,
                    ILO_Fee = w.ILO_Fee,
                    India_Fee = w.India_Fee,
                    London_Fee = w.London_Fee
                }).ToList()
            };

            HTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvCouserCertificatePrice.cshtml", model);

            return Json(new { HTMLString }, JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        [Compress]
        [OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        public ActionResult GetButtomEnquery(string Country)
        {
            //CourseDetailViewModel model = new CourseDetailViewModel();
            ButtomEnquireModel model = new ButtomEnquireModel();
            string HTMLString = "";
            //model.enquireModel = new EnquireModel();
            model.Country = Country;
            HTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvCourseBottomEnquiry.cshtml", model);
            return Json(new { HTMLString }, JsonRequestBehavior.AllowGet);

        }

        // [OutputCache(Duration = 6000, VaryByParam = "Country")]
        public async Task<ActionResult> GetNewButtomEnquery(string Country)
        {

            ButtomEnquireModel model = new ButtomEnquireModel();
            model.Country = Country;
            return PartialView(@"~\Views\Course\Partial\pvCourseBottomEnquiry.cshtml", model);

        }
        // [OutputCache(Duration = 604800, VaryByParam = "Country")]
        public async Task<ActionResult> GetNewCourseButtomEnquery(string Country)
        {
            // CourseDetailViewModel model = new CourseDetailViewModel();
            ButtomEnquireModel model = new ButtomEnquireModel();
            model.Country = Country;
            return PartialView(@"~\Views\Course\Partial\pvNewCourseBottomEnquiry.cshtml", model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BottomEnquiry(ButtomEnquireModel _model)
        {
            var model = _model;
            bool captchaValid = true;
            bool IsVerifed = false;
            int id = 0;
            //var recaptcha = Convert.ToString(Request.Form["g-recaptcha-response"]);
            //if (!string.IsNullOrEmpty(recaptcha))
            //{
            //    captchaValid = true;

            //}

            this.ModelState.Remove("CityId");
            this.ModelState.Remove("NewCityId");
            if (ModelState.IsValid)
            {
                if (captchaValid)
                {
                    model.CityId = model.NewCityId;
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


                    var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                    if ("https://www.koenig-solutions.com/microsoft-webinar".ToLower() != pageurl.ToLower())
                    {
                        if ("https://www.koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "https://koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "http://www.koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "http://koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower())
                        {

                        }
                        else
                        {
                            var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, model.Remark, model.VendorId, model.TechId, model.CourseId, model.CountryId, CityId, model.IsCallBack, IP, MacIp, model.FormId);
                            IsVerifed = _result.IsVerified;
                            id = _result.SId;
                        }


                    }
                    if (IsVerifed)
                    {
                        #region SendEmail
                        try
                        {
                            if ("https://www.koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "https://koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "http://www.koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "http://koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower())
                            {
                                var req = "URL:" + Request.Url + "<br/> AbsoluteUri" + Request.UrlReferrer.AbsoluteUri;
                                req = req + "OriginalString<br>" + Request.UrlReferrer.OriginalString;
                                req = req + "<br> AbsoluteUri" + Request.UrlReferrer.AbsoluteUri + "<br>AbsolutePath" + Request.UrlReferrer.AbsolutePath;
                                SendEnqurymail(req);
                            }
                            else
                            {

                                SelectHelper.SendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, "", model.IsCallBack, id);
                            }
                        }
                        catch
                        {

                        }
                        #endregion
                        TempData["Name"] = model.Name;
                        return Json(new { IsStatus = true, Message = "success", IsVerifed }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    //ViewBag.ErrMessage = "Error: captcha is not valid.";
                    return Json(new { IsStatus = false, Message = "Error: captcha is not valid.", IsVerifed }, JsonRequestBehavior.AllowGet);
                }

            }
            return Json(new { IsStatus = false, Message = "Error: captcha is required.", IsVerifed }, JsonRequestBehavior.AllowGet);
        }

        #region New Changes

        [HttpPost]
        //[ValidateAntiForgeryToken]
        [CaptchaValidator(
        ErrorMessage = "Invalid input captcha.",
        RequiredMessage = "The captcha field is required.")]
        public ActionResult NewBottomEnquiry(ButtomEnquireModel _model, bool captchaValid = true)
        {
            var model = _model;
            //bool captchaValid = true;
            bool IsVerifed = false;
            int stid = 0;

            if (!captchaValid && !_model.IsEnquiryLogin)
            {
                TempData["Message"] = "Error: captcha is not verifed";
                return RedirectToAction("Index", "Error");
            }
            if (_model.IsEnquiryLogin)
            {
                this.ModelState.Remove("ReCaptcha");
            }
            else
            {
                this.ModelState.Remove("IsEnquiryLogin");
            }
            this.ModelState.Remove("CityId");
            this.ModelState.Remove("NewCityId");
            if (ModelState.IsValid)
            {
                //if (captchaValid)
                //{
                model.CityId = model.NewCityId;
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


                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();

                string PreferredMessenger = "";
                string msg = "";
                if (model.IsText)
                {
                    PreferredMessenger = "Preferred Messenger";
                    msg = "Text";
                }
                if (model.IsWhatsapp)
                {
                    PreferredMessenger = "Preferred Messenger";
                    if (!string.IsNullOrEmpty(msg))
                    {

                        msg = ", Whatsapp";
                    }
                    else
                    {
                        msg = "Whatsapp";
                    }


                }
                if (model.IsEmail)
                {
                    PreferredMessenger = "Preferred Messenger";
                    if (!string.IsNullOrEmpty(msg))
                    {

                        msg = ", Email";
                    }
                    else
                    {
                        msg = "Email";
                    };
                }
                if (model.IsCallBack)
                {
                    PreferredMessenger = "Preferred Messenger";
                    if (!string.IsNullOrEmpty(msg))
                    {

                        msg = ", Call";
                    }
                    else
                    {
                        msg = "Call";
                    };
                }


                if (!string.IsNullOrEmpty(model.ParticipantName) && !string.IsNullOrEmpty(model.ParticipantEmail))
                {
                    model.Remark = model.Remark + " Participant Name :" + model.ParticipantName + " Participant Email :" + model.ParticipantEmail;
                }
                if (!string.IsNullOrEmpty(PreferredMessenger))
                {
                    model.Remark = model.Remark + " " + PreferredMessenger + ":- " + msg;


                }
                if (!string.IsNullOrEmpty(model.YourGoal))
                {
                    model.Remark = model.Remark + " Goal After the Course:- " + model.YourGoal;
                }

                if ("https://www.koenig-solutions.com/microsoft-webinar".ToLower() != pageurl.ToLower())
                {
                    if ("https://www.koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "https://koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "http://www.koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "http://koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower())
                    {

                    }
                    else
                    {
                        var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, model.Remark, model.VendorId, model.TechId, model.CourseId, model.CountryId, CityId, model.IsCallBack, IP, MacIp, model.FormId);
                        IsVerifed = _result.IsVerified;
                        stid = _result.SId;
                    }


                }
                if (IsVerifed)
                {
                    #region SendEmail
                    try
                    {
                        //if ("https://www.koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "https://koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "http://www.koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "http://koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower())
                        //{
                        //    var req = "URL:" + Request.Url + "<br/> AbsoluteUri" + Request.UrlReferrer.AbsoluteUri;
                        //    req = req + "OriginalString<br>" + Request.UrlReferrer.OriginalString;
                        //    req = req + "<br> AbsoluteUri" + Request.UrlReferrer.AbsoluteUri + "<br>AbsolutePath" + Request.UrlReferrer.AbsolutePath;
                        //    SendEnqurymail(req);
                        //}
                        //else
                        //{

                        //    SelectHelper.SendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, "", model.IsCallBack, stid);
                        //}
                        SelectHelper.NewChangesSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, "", model.IsCallBack, stid);
                    }
                    catch
                    {

                    }
                    #endregion
                    TempData["PhonNo"] = model.Phone;
                    TempData["Name"] = model.Name;
                    if (_model.IsEnquiryLogin)
                    {
                        return Json(new { IsStatus = true, Message = "success", IsVerifed }, JsonRequestBehavior.AllowGet);
                    }
                    return Json(new { RedirectUrl = "/Home/Thankyou" }, JsonRequestBehavior.AllowGet);
                    //return RedirectToAction("Thankyou", "Home");
                    // }
                }
                else
                {
                    TempData["Error1"] = "1";
                    if (_model.IsEnquiryLogin)
                    {
                        return Json(new { IsStatus = false, Message = "Error", IsVerifed }, JsonRequestBehavior.AllowGet);
                    }
                    return Json(new { RedirectUrl = "/Error/Index" }, JsonRequestBehavior.AllowGet);

                    //return RedirectToAction("Index", "Error");
                    // return Json(new { IsStatus = false, Message = "Error: captcha is not valid.", IsVerifed }, JsonRequestBehavior.AllowGet);
                }

            }
            if (_model.IsEnquiryLogin)
            {
                return Json(new { IsStatus = false, Message = "", IsVerifed }, JsonRequestBehavior.AllowGet);
            }
            // return Json(new { IsStatus = false, Message = "Error: captcha is required.", IsVerifed }, JsonRequestBehavior.AllowGet);
            TempData["Error1"] = "1";
            return Json(new { RedirectUrl = "/Error/Index" }, JsonRequestBehavior.AllowGet);

            return RedirectToAction("Index", "Error");
        }
        #endregion




        public void SendEnqurymail(string body)
        {

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();
                m1.To = "rajpal.yadav@koenig-solutions.com";
                m1.Bcc = "rajpal.yadav@koenig-solutions.com";
                m1.From = "enquiry@koenig-solutions.com";
                m1.Subject = "https://www.koenig-solutions.com/Widget/BottomEnquiry";
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                SmtpMail.Send(m1);


            }
            catch { }


        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Enquire(EnquireModel model)
        {
            bool IsStatus = false;
            bool IsVefied = false;
            int SId = 0;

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
                if ("https://www.koenig-solutions.com/microsoft-webinar".ToLower() != pageurl.ToLower())
                {
                    if (model.VendorId == 0 && model.CourseId > 0)
                    {
                        model.VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
                    }

                    var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, model.Remark, model.VendorId, model.TechId, model.CourseId, model.CountryId, CityId, model.IsCallBack, IP, MacIp, model.FormId);
                    IsVefied = _result.IsVerified;
                    SId = _result.SId;
                    if (IsVefied)
                    {
                        if (!string.IsNullOrEmpty(model.SocialTracking))
                        {
                            tblSocialTracking _tblSocialTracking = new tblSocialTracking();
                            _tblSocialTracking.CreatedDate = DateTime.Now;
                            _tblSocialTracking.EmailId = model.Email;
                            _tblSocialTracking.EnqueryCount = 1;
                            _tblSocialTracking.EnqueryFrom = model.SocialTracking;
                            _tblSocialTracking.IsActive = true;
                            UnitOfWork.KoenigDB.tblSocialTrackings.Add(_tblSocialTracking);
                            UnitOfWork.KoenigDB.SaveChanges();
                        }
                    }

                }
                if (IsVefied)
                {
                    #region SendEmail
                    try
                    {

                        pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                        SelectHelper.SendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, model.TimeZone, model.IsCallBack, SId);
                        IsStatus = true;
                        TempData["Name"] = model.Name;
                    }
                    catch (Exception ex)
                    {
                        IsStatus = false;
                    }
                    #endregion
                }
                ModelState.Clear();
                return Json(new { IsStatus, Message = "success", IsVefied }, JsonRequestBehavior.AllowGet);
            }
            else
            {

                IsStatus = false;
                return Json(new { IsStatus, Message = "Error: captcha is not valid.", IsVefied }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { IsStatus, Message = "Error: captcha is requred.", IsVefied }, JsonRequestBehavior.AllowGet);
        }


        #region New Changes
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult NewEnquire(EnquireModel model)
        {
            bool IsStatus = false;
            bool IsVefied = false;
            int SId = 0;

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
                if ("https://www.koenig-solutions.com/microsoft-webinar".ToLower() != pageurl.ToLower())
                {
                    if (model.VendorId == 0 && model.CourseId > 0)
                    {
                        model.VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
                    }

                    var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, model.Remark, model.VendorId, model.TechId, model.CourseId, model.CountryId, CityId, model.IsCallBack, IP, MacIp, model.FormId);
                    IsVefied = _result.IsVerified;
                    SId = _result.SId;
                    if (IsVefied)
                    {
                        if (!string.IsNullOrEmpty(model.SocialTracking))
                        {
                            tblSocialTracking _tblSocialTracking = new tblSocialTracking();
                            _tblSocialTracking.CreatedDate = DateTime.Now;
                            _tblSocialTracking.EmailId = model.Email;
                            _tblSocialTracking.EnqueryCount = 1;
                            _tblSocialTracking.EnqueryFrom = model.SocialTracking;
                            _tblSocialTracking.IsActive = true;
                            UnitOfWork.KoenigDB.tblSocialTrackings.Add(_tblSocialTracking);
                            UnitOfWork.KoenigDB.SaveChanges();
                        }
                    }

                }
                if (IsVefied)
                {
                    #region SendEmail
                    try
                    {

                        pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                        SelectHelper.SendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, model.TimeZone, model.IsCallBack, SId);
                        IsStatus = true;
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
                    TempData["PhonNo"] = model.Phone;
                    TempData["Name"] = model.Name;
                    return RedirectToAction("Thankyou", "Home");
                }
                else
                {
                    TempData["Error1"] = "1";
                    return RedirectToAction("Index", "Error");
                }

                //return Json(new { IsStatus, Message = "success", IsVefied }, JsonRequestBehavior.AllowGet);
            }
            else
            {

                IsStatus = false;
                TempData["Error1"] = "1";
                return RedirectToAction("Index", "Error");
                // return Json(new { IsStatus, Message = "Error: captcha is not valid.", IsVefied }, JsonRequestBehavior.AllowGet);
            }


        }
        #endregion


        public List<SEOCalendorModel> GetCalendor(List<CourseSsTable1> SsTable1)
        {
            List<Koenig.Web.Models.SEOCalendorModel> calendorList = new List<Koenig.Web.Models.SEOCalendorModel>();

            foreach (var item2 in SsTable1.Where(y => y.Location.ToLower() != "weekend" && y.StartDate <= System.DateTime.Now.Date.AddDays(90)).Select(x => x.Month).Distinct())
            {
                foreach (var item3 in SsTable1.Where(y => y.Location.ToLower() != "weekend" && y.StartDate <= System.DateTime.Now.Date.AddDays(90)).GroupBy(g => new { g.StartDate }).Select(g => g.First()).ToList())
                {

                    if (item2 == item3.Month)
                    {
                        if (item3.StartDate == item3.EndDate)
                        {
                            calendorList.Add(new Koenig.Web.Models.SEOCalendorModel { StartDate = item3.StartDate.ToString("yyyy-MM-dd"), EndDate = item3.StartDate.ToString("yyyy-MM-dd") });
                        }
                        else
                        {
                            calendorList.Add(new Koenig.Web.Models.SEOCalendorModel { StartDate = item3.StartDate.ToString("yyyy-MM-dd"), EndDate = item3.EndDate.ToString("yyyy-MM-dd") });

                        }
                    }
                }
            }

            return calendorList;
        }

        [HttpPost]
        [Compress]
        [OutputCache(Duration = 6000, VaryByParam = "Id", Location = OutputCacheLocation.Client)]
        public ActionResult GetVendorFAQ(int Id)
        {
            string HTMLString = "";
            var FAQ = UnitOfWork.KoenigDB.GetFAQById("Category", Id).Select(r => new vTechnologyFAQ()
            {
                QuestionId = r.QuestionId,
                Question = r.Question,
                Answer = r.Answer
            }).ToList();

            HTMLString = renderPartialViewtostring(@"~\Views\Vendor\Partial\pvVendorFaq.cshtml", FAQ);

            return Json(new { HTMLString }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [Compress]
        [AjaxChildActionOnly]
        // [OutputCache(Duration = 6000, VaryByParam = "Id;Country", Location = OutputCacheLocation.Client)]
        public ActionResult GetCertCalFaq(int Id, string Country)
        {
            CertDetailsModel model = new CertDetailsModel();
            string HTMLString = "";
            string FAQHTMLString = "";
            string logoPath = string.Empty;
            model.country = Country;
            model.CertFAQ = UnitOfWork.KoenigDB.GetFAQById("Certification", Id).Select(r => new CertFAQ()
            {
                QuestionId = r.QuestionId,
                Question = r.Question,
                Answer = r.Answer
            }).ToList();
            model.CertCertificateDate = UnitOfWork.KoenigDB.GetCertficateDateWeb3(Id, Country).Select(t => new CertCertificateDate()
            {
                Location = t.Location,
                StartDate = t.SDate ?? DateTime.Now,
                EndDate = t.EDate ?? DateTime.Now,
            }).ToList();

            var Currency = new SelectList(UnitOfWork.KoenigDB.MST_CURRENCY.Where(x => x.csymbol != "mille livres").Select(x => new { Name = x.csymbol }).ToList(), "Name", "Name");
            string logo = GetSEOLogo(3, Id);
            if (!string.IsNullOrEmpty(logo))
            {
                logoPath = "https://www.koenig-solutions.com" + logo.Replace("../course_logolp/", "/vendor_logo/").Replace("../vendor_logo/", "/vendor_logo/");
            }
            else
            {
                logoPath = "https://www.koenig-solutions.com/img/logo.png";
            }

            HTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvCertCertificateDate.cshtml", model);
            FAQHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvCertFAQ.cshtml", model);
            return Json(new { HTMLString, FAQHTMLString, Currency, logoPath, SEOCalendor = GetCertCalendor(model.CertCertificateDate) }, JsonRequestBehavior.AllowGet);
        }
        public List<SEOCalendorModel> GetCertCalendor(List<CertCertificateDate> CertCertificateDate)
        {
            List<Koenig.Web.Models.SEOCalendorModel> calendorList = new List<Koenig.Web.Models.SEOCalendorModel>();

            foreach (var item2 in CertCertificateDate.Select(x => x.Month).Distinct())
            {
                foreach (var item3 in CertCertificateDate.GroupBy(g => new { g.StartDate }).Select(g => g.First()).ToList())
                {

                    if (item2 == item3.Month)
                    {
                        if (item3.StartDate == item3.EndDate)
                        {
                            calendorList.Add(new Koenig.Web.Models.SEOCalendorModel { StartDate = item3.StartDate.ToString("yyyy-MM-dd"), EndDate = item3.StartDate.ToString("yyyy-MM-dd") });

                        }
                        else
                        {
                            calendorList.Add(new Koenig.Web.Models.SEOCalendorModel { StartDate = item3.StartDate.ToString("yyyy-MM-dd"), EndDate = item3.EndDate.ToString("yyyy-MM-dd") });

                        }

                    }
                }

            }

            return calendorList;
        }
        [HttpPost]
        [AjaxChildActionOnly]
        [OutputCache(Duration = 6000, VaryByParam = "Index", Location = OutputCacheLocation.Client)]
        public ActionResult GetTechnology(int Index)
        {
            List<TechnologyModel> model = new List<TechnologyModel>();
            string HTMLString = "";
            int Count = 0;
            var AllTeachnology = UnitOfWork.KoenigDB.Proc_GetAllTeachnology(Index).ToList();
            Parallel.ForEach(AllTeachnology, tech =>
            {
                TechnologyModel _model = new TechnologyModel();
                _model.CourseCount = !string.IsNullOrEmpty(tech.CourseCount) ? tech.CourseCount.Split('_')[0] : "";
                _model.VendorId = !string.IsNullOrEmpty(tech.CourseCount) ? tech.CourseCount.Split('_')[1] : "";
                _model.VendorName = !string.IsNullOrEmpty(tech.CourseCount) ? tech.CourseCount.Split('_')[2] : "";
                _model.VendorIdList = _model.VendorId.Split(',').ToList();
                _model.TECHNAME = tech.TECHNAME;
                _model.Url = tech.Url;
                _model.TECHID = tech.TECHID ?? 0;
                model.Add(_model);
            });
            Count = AllTeachnology.Count;
            HTMLString = renderPartialViewtostring(@"~\Views\Technology\Partial\pvAllTechnology.cshtml", model);

            return Json(new { HTMLString, Count }, JsonRequestBehavior.AllowGet);
        }
        public string VendorLogo(int Type, int Id)
        {
            string LogoPath = "";
            var Logo = UnitOfWork.KoenigDB.Get_Logo_ImgUrl(Type, Id).FirstOrDefault();
            if (Logo != null)
            {
                LogoPath = Logo.LogoPath;

            }

            return LogoPath;
        }

        [AjaxChildActionOnly]
        [HttpPost]
        [OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        public ActionResult TechEnqueryForm()
        {
            return PartialView(@"~\Views\Technology\Partial\_TechnologyEnquire.cshtml", new Koenig.Web.Models.EnquireModel());
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        //[CaptchaValidator(
        //ErrorMessage = "Invalid input captcha.",
        //RequiredMessage = "The captcha field is required.")]
        public ActionResult TechEnquire(EnquireModel model)
        {
            bool IsStatus = false;
            int id = 0;
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }

            if (ModelState.IsValid)
            {
                //if (captchaValid)
                //{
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

                var pageurl = Request.UrlReferrer.ToString() + gclid + gclid_Session;//GetCurrentUrl();
                if ("https://www.koenig-solutions.com/microsoft-webinar".ToLower() != pageurl.ToLower())
                {
                    if (model.VendorId == 0 && model.CourseId > 0)
                    {
                        model.VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
                    }
                    var re = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, model.Remark, model.VendorId, model.TechId, model.CourseId, model.CountryId, CityId, model.IsCallBack, IP, MacIp, 0);
                    IsStatus = re.IsVerified;
                    id = re.SId;
                }

                #region SendEmail
                try
                {

                    pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                    if (IsStatus)
                    {
                        SelectHelper.TechSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, model.TimeZone, model.TechName, model.IsCallBack, id);
                        IsStatus = true;
                    }
                }
                catch (Exception ex)
                {
                    IsStatus = false;
                }
                #endregion
                TempData["Name"] = model.Name;
                ModelState.Clear();
                return Json(new { IsStatus, Message = "success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {

                IsStatus = false;
                return Json(new { IsStatus, Message = "Error: captcha is not valid." }, JsonRequestBehavior.AllowGet);
            }


            //}
            return Json(new { IsStatus, Message = "Error: captcha is requred." }, JsonRequestBehavior.AllowGet);
        }

        [AjaxChildActionOnly]
        [HttpGet]
        [OutputCache(Duration = 6000, VaryByParam = "country", Location = OutputCacheLocation.Client)]
        public ActionResult GetCurrency(string country)
        {
            var Currency = new SelectList(UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres").Select(x => new { Name = x.csymbol }).ToList(), "Name", "Name");
            var csymbol = (from c in UnitOfWork.KoenigDB.MST_COUNTRY
                           join c1 in UnitOfWork.KoenigDB.MST_CURRENCY on c.currencyid_for_website equals c1.CurrencyCode
                           where c.country_name == country
                           select c1.csymbol
                     ).FirstOrDefault();
            return Json(new { Currency, csymbol }, JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public void GeneratePdfCorporateItTraining()
        {
            #region Convert PDF 
            int Pageindex = 0;
            var _PageIndex = Convert.ToString(Request.Form["PageIndex"]);
            var Country = Convert.ToString(Request.Form["Country"]);
            var Currency = Convert.ToString(Request.Form["Currency"]);
            var _Url = Convert.ToString(Request.Form["Url"]);
            // var UserEmail = Convert.ToString(Request.Form["UserEmail"]);
            ViewBag.Url = _Url;
            int.TryParse(_PageIndex, out Pageindex);
            int pages = 250 * Pageindex;
            ViewBag.Country = Country;
            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
            //var remark = "PDF Download from Corporate IT Training Courses";
            // var _result = clsEnquiry.InsertIntoEnquiry_Result(UserEmail, UserEmail, "----", Country, pageurl, "---", remark, 0, 0, 0, 0, 0, false, IP, (MacIp + "_AR"), 22);
            //if (_result.IsVerified)
            //{
            //    MailUtility mailUtility = new MailUtility();
            //    mailUtility.visitorsdownloading(UserEmail, pageurl, Country);
            //}

            List<VendorCertCourCalModel> VendorList = new List<VendorCertCourCalModel>();
            var _VendorList = UnitOfWork.KoenigDB.create_all_course_cert_V1(1, 45, Country, Currency);

            foreach (var cl in _VendorList)
            {
                var obj = new VendorCertCourCalModel()
                {
                    courseId = cl.courseId,
                    CName = cl.CName,
                    CourseURL = cl.CourseURL,
                    //Frequency = cl.Frequency,
                    UploadFilePath = cl.UploadFilePath,
                    cType = cl.cType,
                    Duraion = cl.Duraion,
                    //PS_Fee = cl.PS_Fee,
                    //Dubai_Fee = cl.Dubai_Fee,
                    //ILO_Fee = cl.ILO_Fee,
                    //India_Fee = cl.India_Fee,
                    //PS_Exam = cl.PS_Exam,
                    //London_Fee = cl.London_Fee,
                    //Country = "india",
                    //australia_ILO_Fee = cl.australia_ILO_Fee,
                    //UK_ILO_Fee = cl.UK_ILO_Fee,
                    //CountryType = cl.CountryType,
                    //IsAuthorized = cl.IsAuthorized,
                    //IsAuthorizedDubai = cl.IsAuthorizedDubai,
                    //Australia_Fee = cl.Australia_Fee,
                    Formated_fee = cl.Formated_fee
                };
                SqlParameter[] param2 = {
                        new SqlParameter("@CourseId",cl.courseId),
                        new SqlParameter("@Country",Country)
            };
                obj.CertCourCalList = Utility.clsExecuteReader<CertCourCalModel>.ExecuteReaderList("Proc_GetSheduleDate", param2);
                obj.GMODate = GetGroupTrainingAssignment(cl.courseId ?? 0, Country);
                VendorList.Add(obj);

            }
            //List<VendorCertCourModel> VendorList = UnitOfWork.KoenigDB.create_all_course_cert_V1(1, 45, Country, Currency).Select(cl => new VendorCertCourModel()
            //{
            //    courseId = cl.courseId,
            //    CName = cl.CName,
            //    CourseURL = cl.CourseURL,
            //    Frequency = cl.Frequency,
            //    UploadFilePath = cl.UploadFilePath,
            //    cType = cl.cType,
            //    Duraion = cl.Duraion,
            //    PS_Fee = cl.PS_Fee,
            //    Dubai_Fee = cl.Dubai_Fee,
            //    ILO_Fee = cl.ILO_Fee,
            //    India_Fee = cl.India_Fee,
            //    PS_Exam = cl.PS_Exam,
            //    London_Fee = cl.London_Fee,
            //    Country = "india",
            //    australia_ILO_Fee = cl.australia_ILO_Fee,
            //    UK_ILO_Fee = cl.UK_ILO_Fee,
            //    CountryType = cl.CountryType,
            //    IsAuthorized = cl.IsAuthorized,
            //    IsAuthorizedDubai = cl.IsAuthorizedDubai,
            //    Australia_Fee = cl.Australia_Fee,
            //    Formated_fee = cl.Formated_fee,





            //}).ToList();
            MemoryStream stream = new System.IO.MemoryStream();
            var sbcurrent = RazorViewToStringFormat.RenderRazorViewToString(this, "pvGeneratePDF", VendorList);
            StringReader sr = new StringReader(sbcurrent.ToString());
            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
            pdfDoc.Open();
            XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
            pdfDoc.NewPage();
            pdfDoc.Close();
            byte[] bytes = stream.ToArray();
            stream.Close();
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + DateTime.Now.ToString("dd-MMM-yyyy") + ".pdf");
            Response.Buffer = true;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(bytes);
            Response.End();
            Response.Close();
            #endregion
        }
        [HttpPost]
        public void GeneratePdfVendor()
        {

            #region Convert PDF 
            int Pageindex = 0;
            int VendorId = 0;
            var _PageIndex = Convert.ToString(Request.Form["PageIndex"]);
            var Country = Convert.ToString(Request.Form["Country"]);
            var _VendorId = Convert.ToString(Request.Form["VendorId"]);
            var VendorName = Convert.ToString(Request.Form["VendorName"]);
            // var UserEmail = Convert.ToString(Request.Form["UserEmail"]);
            int.TryParse(_PageIndex, out Pageindex);
            int.TryParse(_VendorId, out VendorId);
            var Currency = Convert.ToString(Request.Form["Currency"]);
            var _Url = Convert.ToString(Request.Form["Url"]);
            ViewBag.Url = _Url;
            ViewBag.VendorName = VendorName;
            ViewBag.VendorId = _VendorId;
            ViewBag.Country = Country;
            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
            // var remark = "PDF Download from vendor page";
            //var _result = clsEnquiry.InsertIntoEnquiry_Result(UserEmail, UserEmail, "----", Country, pageurl, "---", remark, VendorId, null, 0, 0, 0, false, IP, (MacIp + "_AR"), 20);
            //string _url1 = string.Concat("https://www.koenig-solutions.com/", _Url);
            //if (_result.IsVerified)
            //{
            //    MailUtility mailUtility = new MailUtility();
            //    mailUtility.visitorsdownloading(UserEmail, _url1, Country);
            //}

            int pagesize = Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]);
            int pages = pagesize * Pageindex;

            var _VendorList = UnitOfWork.KoenigDB.GetAllCourCertByVendorId_after_change_one_GTR2(VendorId, 1, 45, Country, Currency).ToList();
            List<VendorCertCourCalModel> VendorList = new List<VendorCertCourCalModel>();
            foreach (var item in _VendorList)
            {
                var obj = new VendorCertCourCalModel()
                {
                    courseId = item.courseId,
                    CName = item.CName,
                    CourseURL = item.CourseURL,
                    UploadFilePath = item.UploadFilePath,
                    cType = item.cType,
                    Duraion = item.Duraion,
                    Formated_fee = item.Formated_fee,
                    PSFeeAsPerFormula = item.PSFeeAsPerFormula,

                };
                SqlParameter[] param2 = {
                        new SqlParameter("@CourseId",item.courseId),
                        new SqlParameter("@Country",Country)
            };
                obj.CertCourCalList = Utility.clsExecuteReader<CertCourCalModel>.ExecuteReaderList("Proc_GetSheduleDate", param2);
                obj.GMODate = GetGroupTrainingAssignment(item.courseId ?? 0, Country);

                VendorList.Add(obj);
            }






            MemoryStream stream = new System.IO.MemoryStream();
            var sbcurrent = RazorViewToStringFormat.RenderRazorViewToString(this, "pvVendorGeneratePDF", VendorList);
            StringReader sr = new StringReader(sbcurrent.ToString());
            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
            pdfDoc.Open();
            XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
            pdfDoc.NewPage();

            pdfDoc.Close();

            byte[] bytes = stream.ToArray();
            stream.Close();
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + DateTime.Now.ToString("dd-MMM-yyyy") + ".pdf");
            Response.Buffer = true;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(bytes);
            Response.End();
            Response.Close();
            #endregion

        }
        [HttpPost]
        public void GeneratePdfTechnology()
        {
            #region Convert PDF 
            int Pageindex = 0;
            int TechId = 0;
            var _PageIndex = Convert.ToString(Request.Form["PageIndex"]);
            var Country = Convert.ToString(Request.Form["Country"]);
            var _TechId = Convert.ToString(Request.Form["TechId"]);
            var TechName = Convert.ToString(Request.Form["TechName"]);
            int.TryParse(_PageIndex, out Pageindex);
            int.TryParse(_TechId, out TechId);
            var Currency = Convert.ToString(Request.Form["Currency"]);
            var _Url = Convert.ToString(Request.Form["Url"]);
            // var UserEmail = Convert.ToString(Request.Form["UserEmail"]);
            ViewBag.Url = _Url;
            ViewBag.TechName = TechName;
            ViewBag.TechId = TechId;
            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
            //var remark = "PDF Download from vendor page";
            //var _result = clsEnquiry.InsertIntoEnquiry_Result(UserEmail, UserEmail, "----", Country, pageurl, "---", remark, 0, TechId, 0, 0, 0, false, IP, (MacIp + "_AR"), 21);
            //string _url1 = string.Concat("https://www.koenig-solutions.com/", _Url);
            //MailUtility mailUtility = new MailUtility();
            //mailUtility.visitorsdownloading(UserEmail, _url1, Country);

            int pagesize = Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]);
            int pages = pagesize * Pageindex;
            ViewBag.Country = Country;


            var _TechList = UnitOfWork.KoenigDB.GetAllCourCertByTechId_Ver_After_change(TechId, 1, 45, Country, Currency).ToList();
            List<VendorCertCourCalModel> VendorList = new List<VendorCertCourCalModel>();
            foreach (var item in _TechList)
            {
                var obj = new VendorCertCourCalModel()
                {
                    courseId = item.courseId,
                    CName = item.CName,
                    CourseURL = item.CourseURL,
                    UploadFilePath = item.UploadFilePath,
                    cType = item.cType,
                    Duraion = item.Duraion,
                    Formated_fee = item.Formated_fee,
                    PSFeeAsPerFormula = item.PSFeeAsPerFormula
                };
                SqlParameter[] param2 = {
                        new SqlParameter("@CourseId",item.courseId),
                        new SqlParameter("@Country",Country)
            };
                obj.CertCourCalList = Utility.clsExecuteReader<CertCourCalModel>.ExecuteReaderList("Proc_GetSheduleDate", param2);
                obj.GMODate = GetGroupTrainingAssignment(item.courseId ?? 0, Country);
                VendorList.Add(obj);
            }





            MemoryStream stream = new System.IO.MemoryStream();
            var sbcurrent = RazorViewToStringFormat.RenderRazorViewToString(this, "pvTechGeneratePDF", VendorList);
            StringReader sr = new StringReader(sbcurrent.ToString());
            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
            pdfDoc.Open();
            XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
            pdfDoc.NewPage();
            pdfDoc.Close();
            byte[] bytes = stream.ToArray();
            stream.Close();
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + DateTime.Now.ToString("dd-MMM-yyyy") + ".pdf");
            Response.Buffer = true;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(bytes);
            Response.End();
            Response.Close();
            #endregion
        }

        [HttpPost]
        public void GenerateHomePdf()
        {

            #region Convert PDF            
            int VendorId = 0;
            var Country = Convert.ToString(Request.Form["Country"]);
            //  var UserEmail = Convert.ToString(Request.Form["UserEmail"]);


            ViewBag.Country = Country;
            // var remark = "PDF Download from vendor page";
            //var _result = clsEnquiry.InsertIntoEnquiry_Result(UserEmail, UserEmail, "----", Country, "https://www.koenig-solutions.com/", "---", remark, VendorId, null, 0, 0, 0, false, IP, (MacIp + "_AR"), 20);
            //string _url1 = string.Concat("https://www.koenig-solutions.com/");
            //if (_result.IsVerified)
            //{
            //    MailUtility mailUtility = new MailUtility();
            //    mailUtility.visitorsdownloading(UserEmail, _url1, Country);
            //}


            var _VendorList = UnitOfWork.KoenigDB.Get_50_Cource().ToList();
            List<VendorCertCourCalModel> VendorList = new List<VendorCertCourCalModel>();
            var _curreny = GetCurrenyWithDisplyFromSS3(Country);
            foreach (var item in _VendorList)
            {
                string Fee = "";

                var feess3 = GetautoFeeForSS3(item.CourseId, Country);

                if (feess3.Show_domestic_or_international == "Domestic")
                {
                    if (feess3.Ps_Fee_Domestic_GT > 0)
                    {

                        Fee = _curreny.Currency + " " + GetConverted_Price("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _curreny.Currency);
                    }

                }
                else
                {
                    if (feess3.ILO_Fee_GT > 0)
                    {

                        Fee = _curreny.Currency + " " + GetConverted_Price("USD", feess3.ILO_Fee_GT.ToString(), _curreny.Currency);
                    }


                }


                var obj = new VendorCertCourCalModel()
                {
                    courseId = item.CourseId,
                    CName = item.CName,
                    CourseURL = item.CourseURL,
                    UploadFilePath = item.UploadFilePath,
                    cType = item.cType,
                    Duraion = item.Duraion,
                    Formated_fee = Fee

                };
                SqlParameter[] param2 = {
                        new SqlParameter("@CourseId",item.CourseId),
                        new SqlParameter("@Country",Country)
            };
                obj.CertCourCalList = Utility.clsExecuteReader<CertCourCalModel>.ExecuteReaderList("Proc_GetSheduleDate", param2);
                obj.GMODate = GetGroupTrainingAssignment(item.CourseId, Country);

                VendorList.Add(obj);
            }
            MemoryStream stream = new System.IO.MemoryStream();
            var sbcurrent = RazorViewToStringFormat.RenderRazorViewToString(this, "pvHomeGeneratePDF", VendorList);
            StringReader sr = new StringReader(sbcurrent.ToString());
            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
            pdfDoc.Open();
            XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
            pdfDoc.NewPage();

            pdfDoc.Close();

            byte[] bytes = stream.ToArray();
            stream.Close();
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + DateTime.Now.ToString("dd-MMM-yyyy") + ".pdf");
            Response.Buffer = true;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(bytes);
            Response.End();
            Response.Close();
            #endregion

        }
        public AutoFeeForSS3Model GetautoFeeForSS3(int CId, string country)
        {
            SqlParameter[] param = {
               new SqlParameter("@Cid",CId),
               new SqlParameter("@Country",country),
            };
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<AutoFeeForSS3Model>.ExecuteReader("proc_autoFeeForSS3_ForTechVendor", param);
            return _AutoFeeForSS3Model;
        }
        public CurrenyWithDisplyFromSS3Model GetCurrenyWithDisplyFromSS3(string country)
        {
            SqlParameter[] param = {

               new SqlParameter("@country",country),
            };
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<CurrenyWithDisplyFromSS3Model>.ExecuteReader("proc_GetCurrenyWithDisplyFromSS3", param);
            return _AutoFeeForSS3Model;
        }

        public string GetConverted_Price(string fromCurrency, string Amount, string ToCurrency)
        {
            SqlParameter[] param = {
               new SqlParameter("@CurrencyId",fromCurrency),
               new SqlParameter("@Amount",Amount.Replace(",","")),
               new SqlParameter("@ToCurrencyId",ToCurrency),
            };
            var amt = Utility.clsExecuteReader<OneOnOnePriceConvert>.ExecuteReader("GetConvertedPrice_V1", param);
            if (amt != null)
            {
                Amount = amt.PriceStraing;
            }
            return Amount;
        }


        [AjaxChildActionOnly]
        [HttpPost]
        public ActionResult GetCookieMobile()
        {
            return PartialView("pvMobileCookie");
        }
        [AjaxChildActionOnly]
        [HttpPost]
        public ActionResult GetCookieDesktop()
        {
            string HTMLString = "";
            var _Url = Koenig.Web.Utility.CustomCookies.Url;
            var Count = Koenig.Web.Utility.CustomCookies.GetCookie().Where(x => x.Url != _Url).ToList().Count;
            HTMLString = renderPartialViewtostring("pvDesktopCookie", null);
            return Json(new { HTMLString, Count }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [Compress]
        //[OutputCache(Duration = 600, VaryByParam = "CourseId;country;Price", Location = OutputCacheLocation.Client)]
        public ActionResult GetCurrencyProce(string Currency, string Country)
        {
            proc_GetChangeCurrency_Result model = new proc_GetChangeCurrency_Result();
            System.Data.SqlClient.SqlParameter[] param = {
                new System.Data.SqlClient.SqlParameter("@CurrencyId",Currency),
                        new System.Data.SqlClient.SqlParameter("@country",Country)
            };
            var getPrice = Utility.clsExecuteReader<proc_GetChangeCurrency_Result>.ExecuteReader("proc_GetCurrency", param);

            return Json(new { price_String = getPrice.PriceString }, JsonRequestBehavior.AllowGet);

        }

        #endregion

        #region Bynow

        [HttpGet]
        public ActionResult BuyNow(int courseId, String country, String type, string TrainingType, string ChangeCurrency = "", bool IsChangeCurrency = false, int Duration = 0, string Amount = "")
        {
            country = country.Replace("_", " ");
            // var vm = CourseService.GetCourseByCourseId(courseId);
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();

            BuyNowModel model = new BuyNowModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
            model.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
            model.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);
            int VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == courseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
            if (type.ToLower() == "co")
            {
                model = new BuyNowModel()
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
                    Amount = Amount,
                    VendorId = VendorId,
                };

            }
            else
            {
                model = new BuyNowModel()
                {

                    CourseId = model.CourseId,
                    CourseName = model.CourseName,
                    Country = country,
                    TimeZone = Zone.StandardName,
                    CountryId = CountryList.Where(x => x.CountryName.ToLower() == country.ToLower()).Select(x => x.CountryId).FirstOrDefault(),
                    ddlTimeZone = model.ddlTimeZone,
                    ddlCountry = model.ddlCountry,
                    ZoneId = Zone.ZoneById,
                    Duration = Duration,
                    Amount = Amount,
                    VendorId = VendorId
                };
            }

            string PhoneNumber = string.Empty;
            var continent = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryName.Contains(country)).Select(x => x.Continent).FirstOrDefault();
            if (continent == "Asia" && country == "india")
            {
                PhoneNumber = "+91-8095073333";
            }
            else if (continent == "Asia" && country == "United Arab Emirates")
            {
                PhoneNumber = "+971524856717";
            }
            else if (continent == "Europe")
            {
                PhoneNumber = "+447786378779";
            }
            else if (continent == "Oceania")
            {
                PhoneNumber = "+61290995670";
            }
            else if (continent == "North America")
            {
                PhoneNumber = "+1(604)8251567";
            }
            else if (country.ToLower() == "Dubai".ToLower())
            {
                PhoneNumber = "+971524856717";
            }
            else
            {
                PhoneNumber = "+91-8095073333";
            }

            model.ContinentPhone = PhoneNumber;
            model.ChangeCurency = ChangeCurrency;
            model.IsChangeCurency = IsChangeCurrency;


            return PartialView(@"~\Views\Course\Partial\pvBuyNow.cshtml", model);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult BuyNow(BuyNowModel model)
        {
            String Paymenturl = "";
            String country = "india";
            String City = null;
            bool IsVerified = true;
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

            if (model.Country != null)
                country = model.Country;
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = model.City;
            }
            int amount = 0;
            string Currency = "";
            if (!string.IsNullOrEmpty(model.Amount) && !string.IsNullOrWhiteSpace(model.Amount))
            {
                int amt = 1000;
                int.TryParse(model.Amount.Replace(",", ""), out amt);
                amount = amt;
                Currency = model.ChangeCurency;
            }
            else if (model.IsChangeCurency)
            {
                var _amt = UnitOfWork.KoenigDB.proc_GetChangeCurrency(model.CourseId, model.ChangeCurency, model.Country).FirstOrDefault();

                if (_amt != null)
                {

                    if (!string.IsNullOrEmpty(_amt.CalculatedPrice))
                    {
                        int amt = 1000;
                        int.TryParse(_amt.CalculatedPrice.Replace(",", ""), out amt);
                        amount = amt;
                        Currency = model.ChangeCurency;
                    }
                    //else
                    //{
                    //    amount = 1000;
                    //    Currency = "USD";
                    //}
                }
                else
                {
                    var Amount = UnitOfWork.KoenigDB.get_fee_cour_f_Book_Online(model.CourseId, 1, country).FirstOrDefault();
                    if (Amount != null)
                    {

                        if (!string.IsNullOrEmpty(Amount.Price))
                        {
                            int amt = 1000;
                            int.TryParse(Amount.Price.Replace(",", ""), out amt);
                            amount = amt;
                            Currency = Amount.CSymbol;
                        }


                    }
                    //else
                    //{
                    //    amount = 1000;
                    //    Currency = "USD";
                    //}

                }
            }
            else
            {
                var Amount = UnitOfWork.KoenigDB.get_fee_cour_f_Book_Online(model.CourseId, 1, country).FirstOrDefault();
                if (Amount != null)
                {

                    if (!string.IsNullOrEmpty(Amount.Price))
                    {
                        int amt = 1000;
                        int.TryParse(Amount.Price.Replace(",", ""), out amt);
                        amount = amt;
                        Currency = Amount.CSymbol;
                    }

                }
            }
            #endregion

            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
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
                    if (amount > 0)
                    {
                        //if (Currency.ToUpper() == "INR")
                        //{

                        //    //var Amount = obj.amount - (obj.amount * 5 / 100);
                        //    //obj.amount = Amount;
                        //    obj.amount = obj.amount + (obj.amount * 18 / 100);
                        //    Paymenturl = PassComplexData("https://api.razorpay.com/v1/invoices/", obj);
                        //}
                        //else
                        //{
                        //    Paymenturl = Stript_Api_call(model.Name, model.Email, Convert.ToInt32(amount), Currency.ToUpper());
                        //}

                        if (!string.IsNullOrEmpty(model.PaymentType))
                        {
                            if (model.PaymentType == "SATV" && model.PaymentType1 == "SATV")
                            {
                                _razorpayOrder.IsStatus = false;
                            }
                            else if (model.PaymentType == "CLC" && model.PaymentType1 == "CLC")
                            {
                                _razorpayOrder.IsStatus = false;
                            }
                            else
                            {
                                if (obj.currency.ToUpper() == "INR")
                                {
                                    obj.amount = obj.amount + (obj.amount * 18 / 100);
                                    string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                                    _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                                    _razorpayOrder.PaymentType = "Rozor";
                                    _razorpayOrder.name = model.Name;
                                    _razorpayOrder.email = model.Email;
                                    _razorpayOrder.phone = model.Phone;
                                    _razorpayOrder.country = model.Country;



                                }
                                else
                                {
                                    _razorpayOrder.name = model.Name;
                                    _razorpayOrder.currency = obj.currency;
                                    _razorpayOrder.amount = (int)obj.amount;
                                    _razorpayOrder.country = model.Country;
                                    _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvStripPayment.cshtml", _razorpayOrder);
                                    //_razorpayOrder.Paymenturl = Stript_Api_call(model.Name, model.Email, Convert.ToInt32(amount), Currency.ToUpper());
                                    _razorpayOrder.PaymentType = "Strip";
                                    Session["StripPyment"] = _razorpayOrder;

                                }
                            }
                        }
                        else
                        {

                            if (obj.currency.ToUpper() == "INR")
                            {
                                obj.amount = obj.amount + (obj.amount * 18 / 100);
                                string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                                _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                                _razorpayOrder.PaymentType = "Rozor";
                                _razorpayOrder.name = model.Name;
                                _razorpayOrder.email = model.Email;
                                _razorpayOrder.phone = model.Phone;
                                _razorpayOrder.country = model.Country;


                            }
                            else
                            {
                                _razorpayOrder.name = model.Name;
                                _razorpayOrder.currency = obj.currency;
                                _razorpayOrder.amount = (int)obj.amount;
                                _razorpayOrder.country = model.Country;
                                _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvStripPayment.cshtml", _razorpayOrder);
                                //_razorpayOrder.Paymenturl = Stript_Api_call(model.Name, model.Email, Convert.ToInt32(amount), Currency.ToUpper());
                                _razorpayOrder.PaymentType = "Strip";
                                Session["StripPyment"] = _razorpayOrder;

                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Paymenturl = ex.Message;

                }

                var Payment = "";

                if (!string.IsNullOrEmpty(model.PaymentType))
                {
                    if (model.PaymentType1 == "SATV")
                    {
                        Payment = "Using SATV";
                        if (!string.IsNullOrEmpty(model.CLCDetail))
                        {
                            Payment = Payment + " & SAVT Details :- " + model.CLCDetail;
                        }
                    }
                    else if (model.PaymentType1 == "CLC")
                    {
                        Payment = "Using CLC";
                        if (!string.IsNullOrEmpty(model.CLCDetail))
                        {
                            Payment = " & CLC Details :- " + model.CLCDetail;
                        }

                    }

                }
                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                var remark = "Date:-" + model.DateRange + " Booking Date " + model.TrainingSheduleDate + Payment;
                var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, City, remark, VendorId, null, model.CourseId, model.CountryId, model.CityId, false, IP, (MacIp + "_AR"), model.FormId);
                if (_result.IsVerified)
                {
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
                    MailUtility.send_Mail_BuyNow(model, country, City, pageurl, _result.Id.GetValueOrDefault());
                    TempData["Name"] = model.Name;

                    if (amount > 0)
                    {
                        if (_razorpayOrder.PaymentType == "Rozor")
                        {
                            Session["BookNow"] = model;
                            Session["Country"] = country;
                            Session["City"] = City;
                            Session["pageurl"] = pageurl;
                            _razorpayOrder.IsStatus = true;
                            return Json(_razorpayOrder);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(_razorpayOrder.StripHTMLString))// && _razorpayOrder.Paymenturl.ToLower().Contains("http"))
                            {
                                Session["BookNow"] = model;
                                Session["Country"] = country;
                                Session["City"] = City;
                                Session["pageurl"] = pageurl;
                                _razorpayOrder.IsStatus = true;
                                return Json(_razorpayOrder);
                            }
                            else
                            {
                                _razorpayOrder.IsStatus = false;
                                return Json(_razorpayOrder);
                            }
                        }
                    }
                    else
                    {
                        //  model.PaymentUrl = Paymenturl;
                        _razorpayOrder.IsStatus = false;
                        return Json(_razorpayOrder);

                    }
                }
                else
                {
                    _razorpayOrder.IsVerified = false;
                }

            }

            return Json(new { _razorpayOrder }, JsonRequestBehavior.AllowGet);
        }

        [NonAction]
        public void send_email_toinfo_forBuyNow(BuyNowModel model, String country, String City = null, string pageurl = null)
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

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    //mail.To = "deepak.goel@koenig-solutions.com";
                    //mail.To = "rajpal.yadav@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //mail.Bcc = "rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name + " wants to buy course: " + model.CourseName;
                    //  mail.Subject = "Thanks for your booking!";
                    mail.Subject = "Your Booking for " + model.CourseName;

                    var TrainingMode = "";
                    var Duration = "";
                    var Payment = "";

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

                    if (string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = "";
                    }
                    else
                    {
                        TrainingMode = @"<br/>Live Online:-" + model.TrainingType;

                    }

                    if (model.City != null)
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>We have Booked your course as follows:"
                                + @"<br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                 + @"<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      //+ @"<br/>Date:-" + model.DateRange
                                      + TrainingMode
                                      + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                      + Duration
                                      + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                      + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate + "<br/>" + Payment
                                       + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with any queries."

                                      + @"</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                <br/>We have recorded Booking for following:"
                                    + @"<br/><br/> Name:-" + textInfo1.ToTitleCase(model.Name)
                                    + @"<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                    //+ @"<br/>Date:-" + model.DateRange
                                    + TrainingMode
                                     + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                     + Duration
                                     + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                    + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate + "<br/>" + Payment
                                     + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with any queries."
                                    + @"</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        SmtpMail.Send(mail);
                    }

                    //var _body = SelectHelper.returnnewClientMail();
                    //MailMessage m = new MailMessage();
                    //m.To = model.Email;
                    ////m.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //m.Bcc = "rajpal.yadav@koenig-solutions.com";
                    //m.From = "info@koenig-solutions.com";
                    //m.Subject = "Enquiry By : " + model.Name + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                    //m.Body = _body;
                    //m.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(m);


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

        #region RequestOnlineDemo

        //[OutputCache(Duration = 3000, VaryByParam = "courseId;country;type", Location = OutputCacheLocation.Client)]
        [HttpGet]
        public ActionResult RequestTrialClassILO(int courseId, String country, String type, string TrainingType)
        {
            country = country.Replace("_", " ");
            // var vm = CourseService.GetCourseByCourseId(courseId);
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();

            RequestTrialClassILOModel model = new RequestTrialClassILOModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
            model.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
            model.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);

            if (type.ToLower() == "co")
            {
                model = new RequestTrialClassILOModel()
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
                    ZoneId = Zone.ZoneById
                };

            }
            else
            {
                model = new RequestTrialClassILOModel()
                {

                    CourseId = model.CourseId,
                    CourseName = model.CourseName,
                    Country = country,
                    TimeZone = Zone.StandardName,
                    CountryId = CountryList.Where(x => x.CountryName.ToLower() == country.ToLower()).Select(x => x.CountryId).FirstOrDefault(),
                    ddlTimeZone = model.ddlTimeZone,
                    ddlCountry = model.ddlCountry,
                    ZoneId = Zone.ZoneById
                };
            }

            #region oldCode
            //string PhoneNumber = string.Empty;
            //var continent = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryName.Contains(country)).Select(x => x.Continent).FirstOrDefault();
            //if (continent == "Asia" && country == "india")
            //{
            //    PhoneNumber = "+91-8095073333";
            //}
            //else if (continent == "Asia" && country == "United Arab Emirates")
            //{
            //    PhoneNumber = "+971524856717";
            //}
            //else if (continent == "Europe")
            //{
            //    PhoneNumber = "+447786378779";
            //}
            //else if (continent == "Oceania")
            //{
            //    PhoneNumber = "+61290995670";
            //}
            //else if (continent == "North America")
            //{
            //    PhoneNumber = "+1(604)8251567";
            //}
            //else if (country.ToLower() == "Dubai".ToLower())
            //{
            //    PhoneNumber = "+971524856717";
            //}
            //else
            //{
            //    PhoneNumber = "+91-8095073333";
            //}

            //model.ContinentPhone = PhoneNumber;
            #endregion

            return PartialView(@"~\Views\Course\Partial\_pvRequestTrialClassILO.cshtml", model);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult RequestTrialClassILO(RequestTrialClassILOModel model)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            String Paymenturl = "";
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

            if (model.Country != null)
            {
                country = textInfo1.ToTitleCase(model.Country);
            }
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = textInfo1.ToTitleCase(model.City);

            }
            else
            {
                City = null;
            }


            try
            {
                #region Oldcode                
                //var time = model.Time.Split('-');
                //var fromTime = Convert.ToDateTime(time[0]).ToString("hh:mm tt");
                //var toTime = Convert.ToDateTime(time[1]).ToString("hh:mm tt");
                //model.Time = fromTime + " - " + toTime;
                #endregion

                model.Time = Convert.ToDateTime(model.Time).ToString("hh:mm tt");
                string pageurl = string.Empty;
                string _pageurl = Request.UrlReferrer.ToString();//GetCurrentUrl();
                if (_pageurl.Contains("?"))
                {
                    pageurl = _pageurl.Split('?')[0];
                }
                else
                {
                    pageurl = _pageurl;
                }
                pageurl = pageurl + gclid + gclid_Session;

                var remark = "Time Zone:-" + model.TimeZone + "Date:-" + model.DateRange + "Time:-" + model.Time;
                var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
                var _result = clsEnquiry.InsertIntoEnquiry_Result2(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, remark, VendorId, null, null, model.CountryId, model.CityId, false, IP, MacIp, model.FormId, "Demo");
                if (_result.IsVerified)
                {
                    model.SId = _result.SId;
                    var _pageurl2 = Request.UrlReferrer.ToString().Split('?').FirstOrDefault();
                    send_email_toinfo_forTrialClassILO(model, country, City, _pageurl2);
                    TempData["TrialClassILO"] = "success";
                    TempData["Name"] = model.Name;
                    model.IsVerified = _result.IsVerified;
                }
                else
                {
                    model.IsVerified = _result.IsVerified;
                }
            }
            catch (Exception ex)
            {


            }
            //if (Paymenturl.ToLower().Contains("http"))
            //{

            //    model.PaymentUrl = Paymenturl;
            //    return Json(model);
            //}
            //  }

            return Json(model);

        }
        [NonAction]
        public void send_email_toinfo_forTrialClassILO(RequestTrialClassILOModel model, String country, String City = null, string pageurl = null)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.TrimEnd('?') : pageurl;

                    TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                    MailMessage mail = new MailMessage();
                    // mail.To = "aditya.sharma@koenig-solutions.com";
                    //mail.To = "info@koenig-solutions.com";
                    //""
                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com;";
                    //mail.To = "enquiry@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //mail.From = "sms@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name + " wants to book seat for course " + model.CourseName;
                    //mail.Subject = model.Name + " wants to book ilo demo class";
                    mail.Subject = "Confirmation of your Demo Class";


                    string lointo = "";
                    if (model.SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:"
                                                + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                  + @"<br/>Login Id:- " + model.Email
                                                    + @"<br/>Password:- " + model.SId.ToString();
                    }

                    try
                    {
                        if (country.ToLower() == "india")
                        {

                            mail.Body = @"<html>
                                <body> <br/> <b>Your Details:</b> <br/><br/>Name:-" + model.Name + "<br/>Email:-" + model.Email
                                            + @"<br/>Country:-" + country
                                            + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                            //+ @"<br/>Time Zone:-" + model.TimeZone
                                            + @"<br/>Contact Number:-" + (model.Phone == null ? "-" : model.Phone)
                                            + @"<br/>Course:-" + model.CourseName
                                            + @"<br/>Date:-" + model.DateRange
                                            + @"<br/>Demo Time:-" + model.Time + " " + model.TimeZone
                                            + @"<br/>Duration:- Up to 60 minutes"
                                             + @"<br/>Training Mode:-" + model.TrainingType
                                             + @"<br/>Page Url:- " + pageurl + lointo

                                            + @"</body>
                                   </html>";
                        }
                        else
                        {
                            mail.Body = @"<html>
                                <body> <br/> Your Details <br/>Name:-" + model.Name + "<br/>Email:-" + model.Email
                                           + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                           //+ @"<br/>Time Zone:-" + model.TimeZone
                                           + @"<br/>Contact Number:-" + (model.Phone == null ? "-" : model.Phone)
                                           + @"<br/>Course:-" + model.CourseName
                                           + @"<br/>Date:-" + model.DateRange
                                           + @"<br/>Demo Time:-" + model.Time + " " + model.TimeZone
                                            + @"<br/>Duration:- Up to 60 minutes"
                                           + @"<br/>Training Mode:-" + model.TrainingType
                                            + @"<br/>Page Url:- " + pageurl + lointo
                                           + @"</body>
                                   </html>";

                        }
                    }
                    catch
                    {
                        mail.Body = @"<html>
                                <body> <br/> Your Details <br/>Name:-" + model.Name + "<br/>Email:-" + model.Email
                                          + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                          //+ @"<br/>Time Zone:-" + model.TimeZone
                                          + @"<br/>Course:-" + model.CourseName
                                          + @"<br/>Date:-" + model.DateRange
                                          + @"<br/>Demo Time Request:-" + model.Time + " " + model.TimeZone
                                           + @"<br/>Duration:- Up to 60 minutes"
                                          + @"<br/>Training Mode:-" + model.TrainingType
                                          + @"<br/>URL:- " + pageurl
                                          + @"</body>
                                   </html>";

                    }

                    mail.BodyFormat = MailFormat.Html;
                    MailUtility.TrialClassILOEmail_v1(mail.To, mail.Subject, mail.Body);

                    // SmtpMail.Send(mail);
                    //if (country != "93")
                    //{

                    //    mail.BodyFormat = MailFormat.Html;
                    //(model, country, City);
                    //    SmtpMail.Send(mail);
                    //}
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
        public void send_email_toinfo_forTrialClassILO_Customer(RequestTrialClassILOModel model, String country, String City = null)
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
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //mail.From = "sms@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name + " wants to book seat for course " + model.CourseName;
                    mail.Subject = "Demo Class";
                    //mail.Subject = model.Name + " wants to book ilo trial class";
                    if (model.City != null)
                    {
                        //mail.Body = @"<html>
                        //        <body>  <br/>Thanks for the requset for the trial class, and as we have received  your request. My team will be contact within 24 Hours with you."
                        //           + @"<br/>For contact. <a href='https://www.koenig-solutions.com/contact' target='_blank'>Click Here</a>"
                        //           + @"</body>
                        //           </html>";
                        mail.Body = @"<html>
                                <body>  <br/>We acknowledge your request for a demo. We will contact you shortly (usually within 8 hours)."
                                  + @"</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>                                
                                  <br/>We acknowledge your request for a demo. We will contact you shortly (usually within 8 hours)."
                                   + @"</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        //SmtpMail.Send(mail);
                        // MailUtility.TrialClassILOEmail_v1(mail.To, mail.Subject, mail.Body);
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

        #endregion
        #region RequestOnlineDemoNew
        [HttpGet]
        [AjaxChildActionOnly]
        public ActionResult RequestOnlineDemo(String country, String type, string TrainingType)
        {
            country = country.Replace("_", " ");
            RequestOnlineDemoModel model = new RequestOnlineDemoModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
            model.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
            model.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);
            if (type.ToLower() == "co")
            {
                model = new RequestOnlineDemoModel()
                {
                    Country = country,
                    TrainingType = TrainingType,
                    Type = type,
                    TimeZone = Zone.StandardName,
                    CountryId = CountryList.Where(x => x.CountryName.ToLower() == country.ToLower()).Select(x => x.CountryId).FirstOrDefault(),
                    ddlTimeZone = model.ddlTimeZone,
                    ddlCountry = model.ddlCountry,
                    ZoneId = Zone.ZoneById
                };

            }
            else
            {
                model = new RequestOnlineDemoModel()
                {

                    CourseId = model.CourseId,
                    CourseName = model.CourseName,
                    Country = country,
                    TimeZone = Zone.StandardName,
                    CountryId = CountryList.Where(x => x.CountryName.ToLower() == country.ToLower()).Select(x => x.CountryId).FirstOrDefault(),
                    ddlTimeZone = model.ddlTimeZone,
                    ddlCountry = model.ddlCountry,
                    ZoneId = Zone.ZoneById
                };
            }

            string PhoneNumber = string.Empty;
            var continent = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryName.Contains(country)).Select(x => x.Continent).FirstOrDefault();
            if (continent == "Asia" && country == "india")
            {
                PhoneNumber = "+91-8095073333";
            }
            else if (continent == "Asia" && country == "United Arab Emirates")
            {
                PhoneNumber = "+971524856717";
            }
            else if (continent == "Europe")
            {
                PhoneNumber = "+447786378779";
            }
            else if (continent == "Oceania")
            {
                PhoneNumber = "+61290995670";
            }
            else if (continent == "North America")
            {
                PhoneNumber = "+1(604)8251567";
            }
            else if (country.ToLower() == "Dubai".ToLower())
            {
                PhoneNumber = "+971524856717";
            }
            else
            {
                PhoneNumber = "+91-8095073333";
            }

            model.ContinentPhone = PhoneNumber;


            return PartialView(@"~\Views\Course\Partial\_pvRequestOnlineDemo.cshtml", model);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        [AjaxChildActionOnly]
        public ActionResult RequestOnlineDemo(RequestOnlineDemoModel model)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            String country = "india";
            String City = null;
            if (model.Country != null)
            {
                country = textInfo1.ToTitleCase(model.Country);
            }
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = textInfo1.ToTitleCase(model.City);

            }
            else
            {
                City = null;
            }

            try
            {


                model.Time = Convert.ToDateTime(model.Time).ToString("hh:mm tt");
                string pageurl = string.Empty;
                string _pageurl = Request.UrlReferrer.ToString();//GetCurrentUrl();
                if (_pageurl.Contains("?"))
                {
                    pageurl = _pageurl.Split('?')[0];
                }
                else
                {
                    pageurl = _pageurl;
                }

                var remark = "Time Zone:-" + model.TimeZone + "Date:-" + model.DateRange + "Time:-" + model.Time;
                var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
                //var a = UnitOfWork.KoenigDB.InsertIntoEnquiry(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, remark, VendorId, null, null, model.CountryId, model.CityId, false, IP, MacIp);
                var Result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, remark, VendorId, null, null, model.CountryId, model.CityId, false, IP, MacIp, model.FormId);
                if (Result.IsVerified)
                {
                    model.IsVerified = Result.IsVerified;
                    pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                    TempData["TrialClassILO"] = "success";
                    TempData["Name"] = model.Name;
                    send_email_toinfo_forOnlineDemo(model, country, City, pageurl);
                }
                else
                {
                    model.IsVerified = Result.IsVerified;
                }
            }
            catch (Exception ex)
            {


            }


            return Json(model);

        }


        #region New Changes

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult NewRequestOnlineDemo(RequestOnlineDemoModel model)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            String country = "india";
            String City = null;
            if (model.Country != null)
            {
                country = textInfo1.ToTitleCase(model.Country);
            }
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = textInfo1.ToTitleCase(model.City);

            }
            else
            {
                City = null;
            }

            try
            {


                model.Time = Convert.ToDateTime(model.Time).ToString("hh:mm tt");
                string pageurl = string.Empty;
                string _pageurl = Request.UrlReferrer.ToString();//GetCurrentUrl();
                if (_pageurl.Contains("?"))
                {
                    pageurl = _pageurl.Split('?')[0];
                }
                else
                {
                    pageurl = _pageurl;
                }

                var remark = "Time Zone:-" + model.TimeZone + "Date:-" + model.DateRange + "Time:-" + model.Time;
                var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
                //var a = UnitOfWork.KoenigDB.InsertIntoEnquiry(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, remark, VendorId, null, null, model.CountryId, model.CityId, false, IP, MacIp);
                var Result = clsEnquiry.InsertIntoEnquiry_Result2(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, remark, VendorId, null, null, model.CountryId, model.CityId, false, IP, MacIp, model.FormId, "Demo");
                if (Result.IsVerified)
                {
                    model.IsVerified = Result.IsVerified;
                    model.SId = Result.SId;
                    pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                    TempData["TrialClassILO"] = "success";
                    TempData["PhonNo"] = model.Phone;
                    TempData["Name"] = model.Name;
                    send_email_toinfo_forOnlineDemo(model, country, City, pageurl);
                }
                else
                {
                    model.IsVerified = Result.IsVerified;
                }
            }
            catch (Exception ex)
            {


            }

            if (model.IsVerified)
            {
                return RedirectToAction("Thankyou", "Home");
            }
            else
            {
                TempData["Error1"] = "1";
                return RedirectToAction("Index", "Error");
            }
            //  return Json(model);

        }
        #endregion
        public void send_email_toinfo_forOnlineDemo(RequestOnlineDemoModel model, String country, String City = null, string pageurl = null)
        {
            try
            {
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

                    TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                    MailMessage mail = new MailMessage();
                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com;";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";

                    mail.Subject = "Confirmation of your Demo Class";

                    string lointo = "";
                    if (model.SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:"
                                                 + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                   + @"<br/>Login Id:- " + model.Email
                                                     + @"<br/>Password:- " + model.SId.ToString();
                    }
                    if (country.ToLower() == "india")
                    {

                        mail.Body = @"<html>
                                <body> <br/> <b>Your Details:</b> <br/><br/>Name:-" + model.Name + "<br/>Email:-" + model.Email
                                        + @"<br/>Country:-" + country
                                        + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                        //+ @"<br/>Time Zone:-" + model.TimeZone
                                        + @"<br/>Contact Number:-" + model.Phone
                                        + @"<br/>Course:-" + model.CourseName
                                        + @"<br/>Date:-" + model.DateRange
                                        + @"<br/>Demo Time:-" + model.Time + " " + model.TimeZone
                                         + @"<br/>Duration:- Up to 60 minutes"
                                        + @"<br/>Training Mode:-" + model.TrainingType
                                         + @"<br/>Page Url:- " + pageurl + lointo
                                        + @"</body>
                                   </html>";
                    }
                    else
                    {
                        mail.Body = @"<html>
                                <body> <br/> Your Details <br/>Name:-" + model.Name + "<br/>Email:-" + model.Email
                                       + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                       //+ @"<br/>Time Zone:-" + model.TimeZone
                                       + @"<br/>Contact Number:-" + model.Phone
                                       + @"<br/>Course:-" + model.CourseName
                                       + @"<br/>Date:-" + model.DateRange
                                       + @"<br/>Demo Time:-" + model.Time + " " + model.TimeZone
                                        + @"<br/>Duration:- Up to 60 minutes"
                                       + @"<br/>Training Mode:-" + model.TrainingType
                                        + @"<br/>Page Url:- " + pageurl + lointo
                                       + @"</body>
                                   </html>";

                    }

                    if (country != "93")
                    {

                        mail.BodyFormat = MailFormat.Html;
                        send_email_toinfo_forOnlineDemo(model, country, City);
                        //  SmtpMail.Send(mail);

                        MailUtility.TrialClassILOEmail_v1(mail.To, mail.Subject, mail.Body);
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
        [NonAction]
        public void send_email_toinfo_forOnlineDemo(RequestOnlineDemoModel model, String country, String City = null)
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
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //mail.From = "sms@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name + " wants to book seat for course " + model.CourseName;
                    mail.Subject = "Demo Class";
                    //mail.Subject = model.Name + " wants to book ilo trial class";
                    if (model.City != null)
                    {
                        //mail.Body = @"<html>
                        //        <body>  <br/>Thanks for the requset for the trial class, and as we have received  your request. My team will be contact within 24 Hours with you."
                        //           + @"<br/>For contact. <a href='https://www.koenig-solutions.com/contact' target='_blank'>Click Here</a>"
                        //           + @"</body>
                        //           </html>";
                        mail.Body = @"<html>
                                <body>  <br/>We acknowledge your request for a demo. We will contact you shortly (usually within 8 hours)."
                                  + @"</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>                                
                                  <br/>We acknowledge your request for a demo. We will contact you shortly (usually within 8 hours)."
                                   + @"</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        //SmtpMail.Send(mail);
                        // MailUtility.TrialClassILOEmail_v1(mail.To, mail.Subject, mail.Body);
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

        [HttpGet]
        [AjaxChildActionOnly]
        public ActionResult GetUpdateSearchValue(int Id, string RUrl)
        {
            var redisect = UnitOfWork.KoenigDB.tblWebSiteSearchKeys.Where(x => x.Id == Id).FirstOrDefault();
            if (redisect != null)
            {
                RUrl = RUrl.TrimStart('/');
                redisect.RedirectPage = RUrl;
                UnitOfWork.KoenigDB.SaveChanges();
            }
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public void UpdateSearchValue(int Id, string RUrl)
        {
            var redisect = UnitOfWork.KoenigDB.tblWebSiteSearchKeys.Where(x => x.Id == Id).FirstOrDefault();
            if (redisect != null)
            {
                RUrl = RUrl.TrimStart('/');
                redisect.RedirectPage = RUrl;
                UnitOfWork.KoenigDB.SaveChanges();
            }

        }

        #endregion

        #region scholarship
        [HttpPost]
        public ActionResult ScholarshipForm(string Country)
        {
            ScholarshipModel model = new ScholarshipModel();
            model.CountryName = Country;
            return PartialView(@"~\Views\Course\Partial\_pvScholarship.cshtml", model);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        //[CaptchaValidator(
        //           ErrorMessage = "Invalid input captcha.",
        //           RequiredMessage = "The captcha field is required.")]
        public ActionResult Scholarship(ScholarshipModel model)
        {
            bool IsStatus = false;
            string _Message = "";
            if (ModelState.IsValid)
            {
                //if (captchaValid)
                //{
                try
                {
                    tblScholarship _tblScholarship = new tblScholarship();
                    _tblScholarship.Name = model.Name;
                    _tblScholarship.Email = model.Email;
                    _tblScholarship.Phone = model.Phone;
                    _tblScholarship.CountryId = model.CountryId;
                    _tblScholarship.LinkUrl = model.LinkUrl;
                    _tblScholarship.IsTermsConditions = model.IsTermsConditions;
                    _tblScholarship.CollageName = model.CollageName;
                    _tblScholarship.CreatedOn = DateTime.Now;
                    _tblScholarship.ModifiedOn = DateTime.Now;
                    _tblScholarship.IsActive = true;
                    UnitOfWork.KoenigDB.tblScholarships.Add(_tblScholarship);
                    UnitOfWork.KoenigDB.SaveChanges();
                    ModelState.Clear();
                    _Message = "You have successfully Submitted your details!";
                    IsStatus = true;

                    var cname = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryId == model.CountryId).Select(x => x.CountryName).FirstOrDefault();

                    model.CountryName = cname;
                    send_email_toinfo_forScholarship(model);

                }
                catch (Exception ex)
                {
                    _Message = ex.Message;
                    IsStatus = false;
                }

                return Json(new { IsStatus, Message = _Message }, JsonRequestBehavior.AllowGet);
            }
            else
            {

                IsStatus = false;
                return Json(new { IsStatus, Message = "Error: captcha is not valid." }, JsonRequestBehavior.AllowGet);
            }

            // return RedirectToAction("Thankyou", "Home");
            // }
            return Json(new { IsStatus, Message = "Error: Please fill all required field ." }, JsonRequestBehavior.AllowGet);
        }

        public void send_email_toinfo_forScholarship(ScholarshipModel model)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    string path = Server.MapPath("~/EmailTemplate/ScholarshipMailTemplate.html");
                    string EmailTemplate = System.IO.File.ReadAllText(path);

                    TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                    EmailTemplate = EmailTemplate.Replace("{ApplicantName}", textInfo1.ToTitleCase(model.Name));
                    EmailTemplate = EmailTemplate.Replace("{Name}", textInfo1.ToTitleCase(model.Name));
                    EmailTemplate = EmailTemplate.Replace("{Email}", model.Email);
                    EmailTemplate = EmailTemplate.Replace("{PhoneNumber}", model.Phone);
                    EmailTemplate = EmailTemplate.Replace("{Country}", textInfo1.ToTitleCase(model.CountryName));
                    EmailTemplate = EmailTemplate.Replace("{CollageName}", textInfo1.ToTitleCase(model.CollageName));
                    EmailTemplate = EmailTemplate.Replace("{LinkURL}", model.LinkUrl);

                    MailMessage mail = new MailMessage();
                    mail.To = model.Email;
                    mail.Bcc = "mangesh.shahi@koenig-solutions.com; aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Confirmation for Scholarship ";
                    mail.BodyFormat = MailFormat.Html;
                    mail.Body = EmailTemplate;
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
        #endregion

        #region NewVendorPage
        [HttpPost]
        [AjaxChildActionOnly]
        public ActionResult GetNewTechnology(int Id, string Cuntry)
        {
            System.Data.SqlClient.SqlParameter[] param = {
                new System.Data.SqlClient.SqlParameter("@VendorId",Id)
            };
            List<NewTechnologyModel> List = Utility.clsExecuteReader<NewTechnologyModel>.ExecuteReaderList("Proc_GetTechnologyByVendor", param);
            int count = 0;
            List<NewTechnologyModel> TechList = new List<NewTechnologyModel>();
            foreach (var x in List)
            {
                if (count == 0)
                {
                    System.Data.SqlClient.SqlParameter[] param1 = {
                new System.Data.SqlClient.SqlParameter("@TechId",x.TECHID),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry),
                new System.Data.SqlClient.SqlParameter("@VendorId",x.VendorId)
            };
                    var Tech = new NewTechnologyModel
                    {
                        TECHID = x.TECHID,
                        TECHNAME = x.TECHNAME,
                        Url = x.Url,
                        VendorId = x.VendorId,
                        CourseList = Utility.clsExecuteReader<NewTechnologyCourseModel>.ExecuteReaderList("GetAllCourCertByTechId", param1)
                    };
                    TechList.Add(Tech);
                }
                else
                {
                    var Tech = new NewTechnologyModel
                    {
                        TECHID = x.TECHID,
                        TECHNAME = x.TECHNAME,
                        Url = x.Url,
                        VendorId = x.VendorId
                    };
                    TechList.Add(Tech);
                }
                count++;
            }


            return PartialView(@"~\Views\Vendor\Partial\pv_NewTechnologyList.cshtml", TechList);
        }
        [HttpPost]
        [AjaxChildActionOnly]
        public ActionResult GetNewCourse(int Id, string Cuntry, int? VId = 0)
        {
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@TechId",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry),
                new System.Data.SqlClient.SqlParameter("@VendorId",VId)
            };
            List<NewTechnologyCourseModel> CourseList = Utility.clsExecuteReader<NewTechnologyCourseModel>.ExecuteReaderList("GetAllCourCertByTechId", param);

            return PartialView(@"~\Views\Vendor\Partial\pv_NewCourseList.cshtml", CourseList);
        }

        [HttpPost]
        [AjaxChildActionOnly]
        public ActionResult GetNewCourseDetail(int Id, string Cuntry, string type)
        {
            if (type == "co")
            {
                var model = new CourseDetailViewModel();
                System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@Id",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry)
            };
                model.country = Cuntry;
                model = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReader("GetCourseByUrlPlus_V3", param);
                return PartialView(@"~\Views\Vendor\Partial\pv_CourseDetail.cshtml", model);
            }
            else
            {
                var model = new CertDetailsModel();
                System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@Id",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry)
            };
                model = Utility.clsExecuteReader<CertDetailsModel>.ExecuteReader("GetDetailsbycertUrl_V2", param);
                model.country = Cuntry;
                return PartialView(@"~\Views\Vendor\Partial\pv_CertCourseDetail.cshtml", model);

            }
        }

        [HttpPost]
        //[Compress]
        //[OutputCache(Duration = 6000, VaryByParam = "Id", Location = OutputCacheLocation.Client)]
        public ActionResult GetNewCourseListFirstPage(int Id, string Date, string Cuntry)
        {
            var _date = Convert.ToDateTime(Date);
            ViewBag.Date = _date;
            string HTMLString = "";
            int TotalCount = 0;
            var model = new List<CourseDetailViewModel>();
            string region;
            if (TempData["Region"] != null)
            {
                region = Convert.ToString(TempData["Region"]);
                TempData["Region"] = region;
            }
            else
            {
                region = SelectHelper.GetRegionName();
                TempData["Region"] = region;
            }
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@Id",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry),
                 new System.Data.SqlClient.SqlParameter("@PageIndex",1),
                new System.Data.SqlClient.SqlParameter("@PageSize","5"),
                 new SqlParameter("@region", region),
            };
            var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetCourseByVendorId", param);

            foreach (var item in List)
            {
                CourseDetailViewModel courseDetailViewModel = new CourseDetailViewModel();
                courseDetailViewModel = item;
                courseDetailViewModel.country = Cuntry;
                System.Data.SqlClient.SqlParameter[] param1 = {
               new System.Data.SqlClient.SqlParameter("@courseId",item.CourseId),
                new System.Data.SqlClient.SqlParameter("@Country",Cuntry),
                 new System.Data.SqlClient.SqlParameter("@DateTime",_date),

            };
                var ssDate = Utility.clsExecuteReader<GetWeekDateWebCountry_Result>.ExecuteReaderList("GetWeekDateWebCountryWithMonth", param1);
                if (ssDate != null)
                {
                    courseDetailViewModel.SsTable1 = ssDate.Select(z => new CourseSsTable1()
                    {
                        Location = z.Location,
                        StartDate = z.SDate ?? DateTime.Now,
                        EndDate = z.EDate ?? DateTime.Now,
                    }).ToList();
                }

                model.Add(courseDetailViewModel);

            }



            HTMLString = renderPartialViewtostring(@"~\Views\Vendor\Partial\pv_CourseList.cshtml", model);
            TotalCount = model.Select(x => x.TotalCount).FirstOrDefault();
            return Json(new { HTMLString, TotalCount }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [AjaxChildActionOnly]
        public ActionResult GetNewCourseList(int Id, int PageIndex, string Date, string Cuntry)
        {
            var _date = Convert.ToDateTime(Date);
            ViewBag.Date = _date;
            var model = new List<CourseDetailViewModel>();
            string region;
            if (TempData["Region"] != null)
            {
                region = Convert.ToString(TempData["Region"]);
                TempData["Region"] = region;
            }
            else
            {
                region = SelectHelper.GetRegionName();
                TempData["Region"] = region;
            }
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@Id",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry),
                 new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex),
                new System.Data.SqlClient.SqlParameter("@PageSize","5"),
                  new SqlParameter("@region", region),
            };

            var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetCourseByVendorId", param);
            foreach (var item in List)
            {
                CourseDetailViewModel courseDetailViewModel = new CourseDetailViewModel();
                courseDetailViewModel = item;
                courseDetailViewModel.country = Cuntry;
                System.Data.SqlClient.SqlParameter[] param1 = {
               new System.Data.SqlClient.SqlParameter("@courseId",item.CourseId),
                new System.Data.SqlClient.SqlParameter("@Country",Cuntry),
                 new System.Data.SqlClient.SqlParameter("@DateTime",_date),

            };
                var ssDate = Utility.clsExecuteReader<GetWeekDateWebCountry_Result>.ExecuteReaderList("GetWeekDateWebCountryWithMonth", param1);
                if (ssDate != null)
                {
                    courseDetailViewModel.SsTable1 = ssDate.Select(z => new CourseSsTable1()
                    {
                        Location = z.Location,
                        StartDate = z.SDate ?? DateTime.Now,
                        EndDate = z.EDate ?? DateTime.Now,
                    }).ToList();
                }

                model.Add(courseDetailViewModel);

            }


            return PartialView(@"~\Views\Vendor\Partial\pv_CourseList.cshtml", model);
        }

        [HttpGet]
        [AjaxChildActionOnly]
        public ActionResult NewRequestOnlineDemo(String country, String type, string TrainingType)
        {
            country = country.Replace("_", " ");
            RequestOnlineDemoModel model = new RequestOnlineDemoModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
            model.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
            model.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);
            if (type.ToLower() == "co")
            {
                model = new RequestOnlineDemoModel()
                {
                    Country = country,
                    TrainingType = TrainingType,
                    Type = type,
                    TimeZone = Zone.StandardName,
                    CountryId = CountryList.Where(x => x.CountryName.ToLower() == country.ToLower()).Select(x => x.CountryId).FirstOrDefault(),
                    ddlTimeZone = model.ddlTimeZone,
                    ddlCountry = model.ddlCountry,
                    ZoneId = Zone.ZoneById
                };

            }
            else
            {
                model = new RequestOnlineDemoModel()
                {

                    CourseId = model.CourseId,
                    CourseName = model.CourseName,
                    Country = country,
                    TimeZone = Zone.StandardName,
                    CountryId = CountryList.Where(x => x.CountryName.ToLower() == country.ToLower()).Select(x => x.CountryId).FirstOrDefault(),
                    ddlTimeZone = model.ddlTimeZone,
                    ddlCountry = model.ddlCountry,
                    ZoneId = Zone.ZoneById
                };
            }

            string PhoneNumber = string.Empty;
            var continent = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryName.Contains(country)).Select(x => x.Continent).FirstOrDefault();
            if (continent == "Asia" && country == "india")
            {
                PhoneNumber = "+91-8095073333";
            }
            else if (continent == "Asia" && country == "United Arab Emirates")
            {
                PhoneNumber = "+971524856717";
            }
            else if (continent == "Europe")
            {
                PhoneNumber = "+447786378779";
            }
            else if (continent == "Oceania")
            {
                PhoneNumber = "+61290995670";
            }
            else if (continent == "North America")
            {
                PhoneNumber = "+1(604)8251567";
            }
            else if (country.ToLower() == "Dubai".ToLower())
            {
                PhoneNumber = "+971524856717";
            }
            else
            {
                PhoneNumber = "+91-8095073333";
            }

            model.ContinentPhone = PhoneNumber;


            return PartialView(@"~\Views\Vendor\Partial\_pvRequestOnlineDemo.cshtml", model);
        }
        #endregion

        #region Code withSocilamedia
        [AjaxChildActionOnly]
        [HttpPost]
        public ActionResult CourseEnqueryForm(string country, string Name, string Email)
        {
            var model = new EnquireModel();
            model.Email = Email;
            model.Name = Name;
            var CountryList = SelectHelper.ListCountry();
            var CountryId = CountryList.Where(x => x.Text.ToLower() == country.ToLower()).Select(x => x.Value).FirstOrDefault();
            if (!string.IsNullOrEmpty(CountryId))
            {

                model.CountryId = Convert.ToInt32(CountryId);
            }
            model.Country = country.ToLower();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.Id, x.TimeZoneAbbreviation }).ToList();
            model.ddlTimeZone = new SelectList(TimeZoneList, "Id", "TimeZoneAbbreviation");
            model.ZoneId = Zone.ZoneById;
            ViewBag.CountryList = CountryList;

            return PartialView(@"~\Views\Shared\_NewEnquire.cshtml", model);
        }
        #endregion

        #region Qubits42

        public ActionResult GetQubits42(int Cid)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();
            string HTMLString = "";

            var qlist = UnitOfWork.CourseMasterDB.MST_ObjQuestionMaster.Where(x => x.QuesCourseId == Cid && x.Duplicate == 0 && x.Hidden == false).Take(10).ToList();
            if (qlist.Count > 0)
            {
                model.QubitsQuestionList = qlist.Select(x => new QubitsQuestionModel
                {
                    Ans1 = x.Ans1,
                    Ans2 = x.Ans2,
                    Ans3 = x.Ans3,
                    Ans4 = x.Ans4,
                    Ans5 = x.Ans5,
                    Checked = x.Checked,
                    Image = x.Image,
                    Incorrect = x.Incorrect,
                    QuesCourseId = x.QuesCourseId,
                    QuesId = x.QuesId,
                    Question = x.Question,
                    ScenarioId = x.ScenarioId,
                    Tag1 = x.Tag1,
                    Tag2 = x.Tag2,
                    Tag3 = x.Tag3,
                    Tag4 = x.Tag4,
                    Tag5 = x.Tag5
                }).ToList();
            }

            HTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pv_qubitsQuestion.cshtml", model);

            return Json(new { HTMLString }, JsonRequestBehavior.AllowGet);

        }
        #endregion

        #region MyRegion


        [HttpPost]
        [Compress]
        //[OutputCache(Duration = 6000, VaryByParam = "Id", Location = OutputCacheLocation.Client)]
        public ActionResult GetCourseList(int Id, string Date, string Cuntry)
        {
            var _date = Convert.ToDateTime(Date);
            ViewBag.Date = _date;
            string HTMLString = "";
            int TotalCount = 0;
            var model = new List<CourseDetailViewModel>();
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@Id",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry)
            };
            var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetCourseById_V1", param);

            foreach (var item in List)
            {
                CourseDetailViewModel courseDetailViewModel = new CourseDetailViewModel();
                courseDetailViewModel = item;
                courseDetailViewModel.country = Cuntry;
                System.Data.SqlClient.SqlParameter[] param1 = {
               new System.Data.SqlClient.SqlParameter("@courseId",item.CourseId),
                new System.Data.SqlClient.SqlParameter("@Country",Cuntry),
                 new System.Data.SqlClient.SqlParameter("@DateTime",_date),

            };
                var ssDate = Utility.clsExecuteReader<GetWeekDateWebCountry_Result>.ExecuteReaderList("GetWeekDateWebCountryWithMonth", param1);
                if (ssDate != null)
                {
                    courseDetailViewModel.SsTable1 = ssDate.Select(z => new CourseSsTable1()
                    {
                        Location = z.Location,
                        StartDate = z.SDate ?? DateTime.Now,
                        EndDate = z.EDate ?? DateTime.Now,
                    }).ToList();
                }

                model.Add(courseDetailViewModel);

            }
            HTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pv_CourseList.cshtml", model);
            TotalCount = model.Select(x => x.TotalCount).FirstOrDefault();
            var Currency = new SelectList(UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres").Select(x => new { Name = x.csymbol }).ToList(), "Name", "Name");
            return Json(new { HTMLString, Currency }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult NewChangeCurrency(int CourseId, string Currency, string Country)
        {
            string Price = string.Empty;
            var data = UnitOfWork.KoenigDB.proc_GetChangeCurrency(CourseId, Currency, Country).FirstOrDefault();
            if (data != null)
            {
                Price = data.PriceString;
            }
            return Json(Price, JsonRequestBehavior.AllowGet);
        }
        #endregion


        #region MyRegion


        [HttpPost]
        [Compress]
        [OutputCache(Duration = 6000, VaryByParam = "Id", Location = OutputCacheLocation.Client)]
        public ActionResult GetILTFee(int Id, string Country)
        {
            var model = new List<ILTFeeModel>();
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@CourseId",Id),
               new System.Data.SqlClient.SqlParameter("@Country",Country),
            };
            ViewBag.ContinentName = SelectHelper.GetContinentName(Country);
            ViewBag.Country = Country;
            model = Utility.clsExecuteReader<ILTFeeModel>.ExecuteReaderList("GetILTFee", param);
            return PartialView(@"~\Views\Course\Partial\pv_ILTFee.cshtml", model);
        }


        [HttpPost]
        [Compress]
        [OutputCache(Duration = 6000, VaryByParam = "Id;Country", Location = OutputCacheLocation.Client)]
        public ActionResult GetILTCourseFee(int Id, string Country)
        {
            var model = new List<ILTFeeModel>();
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@CourseId",Id),
               new System.Data.SqlClient.SqlParameter("@Country",Country),
            };
            ViewBag.ContinentName = SelectHelper.GetContinentName(Country);
            ViewBag.Country = Country;
            model = Utility.clsExecuteReader<ILTFeeModel>.ExecuteReaderList("GetILTFee", param);
            return PartialView(@"~\Views\Course\Partial\pv_ILTCourseFee.cshtml", model);
        }
        #endregion


        #region GroupTrainingAssignment

        public ActionResult GetOnlineSchedule(int CourseId, string country, int Duration, int VendorId = 0)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();

            if (VendorId == 7)
            {
                model.SsTable3 = UnitOfWork.KoenigDB.GetWeekDateWebCountry(CourseId, country).Select(z => new CourseSsTable3()
                {
                    Location = z.Location,
                    StartDate = z.SDate ?? DateTime.Now,
                    EndDate = z.EDate,
                }).ToList();
                model.WeekEndDate = UnitOfWork.KoenigDB.GetWeekendbatch_plus(1, CourseId, country).Select(w => new WeekendBatch()
                {
                    CityName = w.CityName,
                    StartDate = w.start_date ?? DateTime.Now,
                    EndDate = w.end_date ?? DateTime.Now,
                    Lot = w.lot,
                    FullyBooked = w.fully_booked
                }).ToList();
            }
            else
            {
                model.SsTable1 = UnitOfWork.KoenigDB.GetWeekDateWebCountry(CourseId, country).Select(z => new CourseSsTable1()
                {
                    Location = z.Location,
                    StartDate = z.SDate ?? DateTime.Now,
                    EndDate = z.EDate ?? DateTime.Now,
                }).ToList();
                model.WeekEndDate = UnitOfWork.KoenigDB.GetWeekendbatch_plus(1, CourseId, country).Select(w => new WeekendBatch()
                {
                    CityName = w.CityName,
                    StartDate = w.start_date ?? DateTime.Now,
                    EndDate = w.end_date ?? DateTime.Now,
                    Lot = w.lot,
                    FullyBooked = w.fully_booked
                }).ToList();

            }

            model.StDuration = Duration;
            model.VendorId = VendorId;

            return PartialView(@"~\Views\Course\Partial\pvCourseCalendor.cshtml", model);

        }


        //  [OutputCache(Duration = 600, VaryByParam = "CourseId;country;Duration")]
        public ActionResult GetGroupTrainingAssignment(int CourseId, string country, int Duration)
        {
            List<GroupTrainingAssignmentModel> GroupTrainingAssignment = new List<GroupTrainingAssignmentModel>();
            ICache _cache = new InMemoryCache();

            var Id = country + Convert.ToString(CourseId);
            GroupTrainingAssignment = _cache.GetOrSetVendor(() => GetGroupTrainingAssignmentDate(CourseId, country), new { CourseSheduleDateAvailableId = Id }, new TimeSpan(24, 0, 0));

            ViewBag.CourseId = CourseId;
            ViewBag.Duration = Duration;
            return PartialView(@"~\Views\Course\Partial\pv_GroupTrainingAssignment.cshtml", GroupTrainingAssignment);
        }

        public List<GroupTrainingAssignmentModel> GetGroupTrainingAssignmentDate(int CourseId, string country)
        {
            List<GroupTrainingAssignmentModel> GroupTrainingAssignment = new List<GroupTrainingAssignmentModel>();


            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@CId",CourseId),
                         new System.Data.SqlClient.SqlParameter("@Country",country),
            };

            var assignmentlist = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetGroupTrainingAssignment", param);
            if (assignmentlist != null && assignmentlist.Count() > 0)
            {
                GroupTrainingAssignment = (from c in assignmentlist
                                           group c by new
                                           {
                                               c.TrainerBatchId
                                           } into gcs
                                           select new GroupTrainingAssignmentModel()
                                           {
                                               TrainerBatchId = gcs.Key.TrainerBatchId,
                                               SCStatus = "NotTentative",
                                               GroupTrainingList = gcs.Select(x => new GroupTrainingListAssignmentModel
                                               {
                                                   TrainerBatchId = x.TrainerBatchId,
                                                   StartDate = x.StartDate,
                                                   EndDate = x.EndDate,
                                                   StartTime = x.StartTime,
                                                   EndTime = x.EndTime,
                                                   ToatlHour = x.ToatlHour,
                                                   TimeZone = x.TimeZone

                                               }).ToList()
                                           }).ToList();

            }
            System.Data.SqlClient.SqlParameter[] param1 = {
                        new System.Data.SqlClient.SqlParameter("@CId",CourseId),
                         new System.Data.SqlClient.SqlParameter("@Country",country),
            };
            var assignmentlist_Tentative = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetGroupTrainingAssignment_Tentative", param1);
            if (assignmentlist_Tentative != null && assignmentlist_Tentative.Count() > 0)
            {
                if (GroupTrainingAssignment == null)
                {
                    GroupTrainingAssignment = new List<GroupTrainingAssignmentModel>();

                }
                var GroupTrainingAssignment_Ten = (from c in assignmentlist_Tentative
                                                   group c by new
                                                   {
                                                       c.TrainerBatchId,
                                                       c.SCStatus
                                                   } into gcs
                                                   select new GroupTrainingAssignmentModel()
                                                   {
                                                       TrainerBatchId = gcs.Key.TrainerBatchId,
                                                       SCStatus = gcs.Key.SCStatus,

                                                       GroupTrainingList = gcs.Select(x => new GroupTrainingListAssignmentModel
                                                       {
                                                           TrainerBatchId = x.TrainerBatchId,
                                                           StartDate = x.StartDate,
                                                           EndDate = x.EndDate,
                                                           StartTime = x.StartTime,
                                                           EndTime = x.EndTime,
                                                           ToatlHour = x.ToatlHour,
                                                           TimeZone = x.TimeZone

                                                       }).ToList()
                                                   }).ToList();

                GroupTrainingAssignment.AddRange(GroupTrainingAssignment_Ten);

            }


            System.Data.SqlClient.SqlParameter[] param2 = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",CourseId),
                        new System.Data.SqlClient.SqlParameter("@Country",country)
            };
            var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDate", param2);
            if (assignmentlist_SheduleDate != null)
            {
                var ScheduleDate = new GroupTrainingAssignmentModel()
                {
                    TrainerBatchId = 0,
                    SCStatus = "ScheduleDate",
                    GroupTrainingList = assignmentlist_SheduleDate.Select(x => new GroupTrainingListAssignmentModel
                    {
                        TrainerBatchId = x.TrainerBatchId,
                        StartDate = x.StartDate,
                        EndDate = x.EndDate,
                        StartTime = x.StartTime,
                        EndTime = x.EndTime,
                        ToatlHour = x.ToatlHour,
                        TimeZone = x.TimeZone

                    }).ToList()
                };
                GroupTrainingAssignment.Add(ScheduleDate);
            }

            return GroupTrainingAssignment;

        }


        [HttpPost]
        [Compress]
        [OutputCache(Duration = 600, VaryByParam = "CourseId;country;Duration")]
        public ActionResult GetLogoTimeZone(int CourseId, string country, int Duration)
        {
            string logoPath = string.Empty;
            string TimeName = string.Empty;
            var Currency = new SelectList(UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres").Select(x => new { Name = x.csymbol }).ToList(), "Name", "Name");
            //string logo = GetSEOLogo(3, CourseId);
            //if (!string.IsNullOrEmpty(logo))
            //{
            //    logoPath = "https://www.koenig-solutions.com" + logo.Replace("../course_logolp/", "/vendor_logo/").Replace("../vendor_logo/", "/vendor_logo/");
            //}
            //else
            //{
            //    logoPath = "https://www.koenig-solutions.com/img/logo.png";
            //}
            TimeName = SessionHelper.GetZoneByIdbyCountryName(country).StandardName;
            return Json(new { Currency, TimeName }, JsonRequestBehavior.AllowGet);
        }


        //[HttpPost]
        //[OutputCache(Duration = 6000, VaryByParam = "Id", Location = OutputCacheLocation.Client)]
        //public ActionResult GetAvailableTrainer(int Id)
        //{
        //    List<TrainerListModel> _TrainerListModel = new List<TrainerListModel>();
        //    List<TrainerModel> _TrainerModel = new List<TrainerModel>();


        //    System.Data.SqlClient.SqlParameter[] param = {
        //                new System.Data.SqlClient.SqlParameter("@CourseId",Id),

        //    };
        //    _TrainerListModel = Utility.clsExecuteReader<TrainerListModel>.ExecuteReaderList("Proc_GetAvailbleTrainer_V1", param);
        //    if (_TrainerListModel != null && _TrainerListModel.Count > 0)
        //    {
        //        foreach (var item in _TrainerListModel)
        //        {

        //            //if (!string.IsNullOrEmpty(item.TrainerName) && item.TrainerName.Contains(","))
        //            //{
        //            //    var allTrn = item.TrainerName.Split(',');
        //            //    foreach (var item1 in allTrn)
        //            //    {
        //            //        TrainerModel _trm = new TrainerModel();
        //            //        _trm.start = item.Dates.GetValueOrDefault().ToString("yyyy-MM-dd");
        //            //        _trm.title = item1;
        //            //        _TrainerModel.Add(_trm);

        //            //    }
        //            //}
        //            //else
        //            if (!string.IsNullOrEmpty(item.TrainerName))
        //            {
        //                TrainerModel _trm = new TrainerModel();
        //                _trm.start = item.Dates.GetValueOrDefault().ToString("MM/dd/yyyy");
        //                _trm.title = item.TrainerName;
        //                _TrainerModel.Add(_trm);
        //            }
        //            //}

        //        }
        //    }

        //    return Json(_TrainerModel, JsonRequestBehavior.AllowGet);

        //}

        [HttpPost]
        [OutputCache(Duration = 6000, VaryByParam = "Id")]
        public async Task<ActionResult> GetAvailableTrainer(int Id)
        {
            List<TrainerModel> _TrainerModel = new List<TrainerModel>();
            ICache _cache = new InMemoryCache();
            List<ClientFeedBack> model = new List<ClientFeedBack>();
            _TrainerModel = await _cache.GetOrSetVendor(async () => await _GetAvailableTrainer(Id), new { CourseTrainerAvailableId = Id }, new TimeSpan(24, 0, 0));

            return Json(_TrainerModel, JsonRequestBehavior.AllowGet);
        }
        public async Task<List<TrainerModel>> _GetAvailableTrainer(int Id)
        {
            List<TrainerListModel> _TrainerListModel = new List<TrainerListModel>();
            List<TrainerModel> _TrainerModel = new List<TrainerModel>();
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",Id),

            };
            _TrainerListModel = Utility.clsExecuteReader<TrainerListModel>.ExecuteReaderList("Proc_GetAvailbleTrainer_V1", param);
            if (_TrainerListModel != null && _TrainerListModel.Count > 0)
            {
                foreach (var item in _TrainerListModel)
                {

                    //if (!string.IsNullOrEmpty(item.TrainerName) && item.TrainerName.Contains(","))
                    //{
                    //    var allTrn = item.TrainerName.Split(',');
                    //    foreach (var item1 in allTrn)
                    //    {
                    //        TrainerModel _trm = new TrainerModel();
                    //        _trm.start = item.Dates.GetValueOrDefault().ToString("yyyy-MM-dd");
                    //        _trm.title = item1;
                    //        _TrainerModel.Add(_trm);

                    //    }
                    //}
                    //else
                    //if (!string.IsNullOrEmpty(item.TrainerName))
                    //{
                    //    TrainerModel _trm = new TrainerModel();
                    //    _trm.start = item.Dates.GetValueOrDefault().ToString("MM/dd/yyyy");
                    //    _trm.title = item.TrainerName;
                    //    _TrainerModel.Add(_trm);
                    //}
                    //}
                    if (item.Dates != null)
                    {
                        TrainerModel _trm = new TrainerModel();
                        _trm.start = item.Dates.GetValueOrDefault().ToString("MM/dd/yyyy");
                        _trm.title = item.TrainerName;
                        _TrainerModel.Add(_trm);
                    }

                }
            }
            return _TrainerModel;

        }


        [HttpGet]
        public ActionResult TrainnerAvailable(int courseId, String country, String type, string ChangeCurrency = "", bool IsChangeCurrency = false, int Duration = 0, string Amount = "")
        {
            country = country.Replace("_", " ");
            // var vm = CourseService.GetCourseByCourseId(courseId);
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();

            TrainerAvailbleModel model = new TrainerAvailbleModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
            model.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
            model.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);
            int VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == courseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
            if (type.ToLower() == "co")
            {
                model = new TrainerAvailbleModel()
                {

                    CourseId = courseId,
                    CourseName = vm.cname,
                    Country = country,
                    CourseURL = vm.CourseURL,
                    //TrainingType = TrainingType,
                    UploadFilePath = vm.UploadFilePath,
                    Type = type,
                    TimeZone = Zone.StandardName,
                    CountryId = CountryList.Where(x => x.CountryName.ToLower() == country.ToLower()).Select(x => x.CountryId).FirstOrDefault(),
                    ddlTimeZone = model.ddlTimeZone,
                    ddlCountry = model.ddlCountry,
                    ZoneId = Zone.ZoneById,
                    Duration = Duration,
                    Amount = Amount,
                    VendorId = VendorId,
                };

            }
            else
            {
                model = new TrainerAvailbleModel()
                {

                    CourseId = model.CourseId,
                    CourseName = model.CourseName,
                    Country = country,
                    TimeZone = Zone.StandardName,
                    CountryId = CountryList.Where(x => x.CountryName.ToLower() == country.ToLower()).Select(x => x.CountryId).FirstOrDefault(),
                    ddlTimeZone = model.ddlTimeZone,
                    ddlCountry = model.ddlCountry,
                    ZoneId = Zone.ZoneById,
                    Duration = Duration,
                    Amount = Amount,
                    VendorId = VendorId
                };
            }

            string PhoneNumber = string.Empty;
            var continent = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryName.Contains(country)).Select(x => x.Continent).FirstOrDefault();
            if (continent == "Asia" && country == "india")
            {
                PhoneNumber = "+91-8095073333";
            }
            else if (continent == "Asia" && country == "United Arab Emirates")
            {
                PhoneNumber = "+971524856717";
            }
            else if (continent == "Europe")
            {
                PhoneNumber = "+447786378779";
            }
            else if (continent == "Oceania")
            {
                PhoneNumber = "+61290995670";
            }
            else if (continent == "North America")
            {
                PhoneNumber = "+1(604)8251567";
            }
            else if (country.ToLower() == "Dubai".ToLower())
            {
                PhoneNumber = "+971524856717";
            }
            else
            {
                PhoneNumber = "+91-8095073333";
            }

            model.ContinentPhone = PhoneNumber;
            model.ChangeCurency = ChangeCurrency;
            model.IsChangeCurency = IsChangeCurrency;


            return PartialView(@"~\Views\Course\Partial\pvTrainerAvailble.cshtml", model);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult BookNow(TrainerAvailbleModel model)
        {
            String Paymenturl = "";
            String country = "india";
            String City = null;

            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            PaymentModel paymentModel = new PaymentModel();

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

            if (model.Country != null)
                country = model.Country;
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = model.City;
            }
            int amount = 0;
            string Currency = "";
            if (!string.IsNullOrEmpty(model.Amount) && !string.IsNullOrWhiteSpace(model.Amount))
            {
                int amt = 1000;
                int.TryParse(model.Amount.Replace(",", ""), out amt);
                amount = amt;
                Currency = model.ChangeCurency;
            }
            //else if (model.IsChangeCurency)
            //{
            //    var _amt = UnitOfWork.KoenigDB.proc_GetChangeCurrency(model.CourseId, model.ChangeCurency, model.Country).FirstOrDefault();

            //    if (_amt != null)
            //    {

            //        if (!string.IsNullOrEmpty(_amt.CalculatedPrice))
            //        {
            //            int amt = 1000;
            //            int.TryParse(_amt.CalculatedPrice.Replace(",", ""), out amt);
            //            amount = amt;
            //            Currency = model.ChangeCurency;
            //        }
            //        //else
            //        //{
            //        //    amount = 1000;
            //        //    Currency = "USD";
            //        //}
            //    }
            //    else
            //    {
            //        var Amount = UnitOfWork.KoenigDB.get_fee_cour_f_Book_Online(model.CourseId, 1, country).FirstOrDefault();
            //        if (Amount != null)
            //        {

            //            if (!string.IsNullOrEmpty(Amount.Price))
            //            {
            //                int amt = 1000;
            //                int.TryParse(Amount.Price.Replace(",", ""), out amt);
            //                amount = amt;
            //                Currency = Amount.CSymbol;
            //            }


            //        }
            //        //else
            //        //{
            //        //    amount = 1000;
            //        //    Currency = "USD";
            //        //}

            //    }
            //}
            //else
            //{
            //    var Amount = UnitOfWork.KoenigDB.get_fee_cour_f_Book_Online(model.CourseId, 1, country).FirstOrDefault();
            //    if (Amount != null)
            //    {

            //        if (!string.IsNullOrEmpty(Amount.Price))
            //        {
            //            int amt = 1000;
            //            int.TryParse(Amount.Price.Replace(",", ""), out amt);
            //            amount = amt;
            //            Currency = Amount.CSymbol;
            //        }

            //    }
            //}
            #endregion


            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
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
                    if (amount > 0)
                    {
                        //if (Currency.ToUpper() == "INR")
                        //{

                        //    //var Amount = obj.amount - (obj.amount * 5 / 100);
                        //    //obj.amount = Amount;
                        //    obj.amount = obj.amount + (obj.amount * 18 / 100);
                        //    Paymenturl = PassComplexData("https://api.razorpay.com/v1/invoices/", obj);
                        //}
                        //else
                        //{
                        //    Paymenturl = Stript_Api_call(model.Name, model.Email, Convert.ToInt32(amount), Currency.ToUpper());
                        //}


                        if (obj.currency.ToUpper() == "INR")
                        {
                            obj.amount = obj.amount + (obj.amount * 18 / 100);
                            string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                            _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                            _razorpayOrder.PaymentType = "Rozor";
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.email = model.Email;
                            _razorpayOrder.phone = model.Phone;
                            _razorpayOrder.country = model.Country;



                        }
                        else
                        {
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.currency = obj.currency;
                            _razorpayOrder.amount = (int)obj.amount;
                            _razorpayOrder.country = model.Country;
                            _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvStripPayment.cshtml", _razorpayOrder);
                            //_razorpayOrder.Paymenturl = Stript_Api_call(model.Name, model.Email, Convert.ToInt32(amount), Currency.ToUpper());
                            _razorpayOrder.PaymentType = "Strip";
                            Session["StripPyment"] = _razorpayOrder;

                        }

                    }
                }
                catch (Exception ex)
                {
                    Paymenturl = ex.Message;

                }

                var Payment = "";


                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                var remark = "Booking  Date:-" + model.DateRange;
                var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, City, remark, VendorId, null, model.CourseId, model.CountryId, model.CityId, false, IP, (MacIp + "_AR"), model.FormId);
                if (_result.IsVerified)
                {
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
                    pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                    send_email_toinfo_forbookNow(model, country, City, pageurl);
                    TempData["Name"] = model.Name;

                    if (amount > 0)
                    {
                        if (_razorpayOrder.PaymentType == "Rozor")
                        {
                            Session["BookNow"] = model;
                            Session["Country"] = country;
                            Session["City"] = City;
                            Session["pageurl"] = pageurl;
                            _razorpayOrder.IsStatus = true;
                            return Json(_razorpayOrder);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(_razorpayOrder.StripHTMLString))// && _razorpayOrder.Paymenturl.ToLower().Contains("http"))
                            {
                                Session["BookNow"] = model;
                                Session["Country"] = country;
                                Session["City"] = City;
                                Session["pageurl"] = pageurl;
                                _razorpayOrder.IsStatus = true;
                                return Json(_razorpayOrder);
                            }
                            else
                            {
                                _razorpayOrder.IsStatus = false;
                                return Json(_razorpayOrder);
                            }
                        }
                    }
                    else
                    {
                        //  model.PaymentUrl = Paymenturl;
                        _razorpayOrder.IsStatus = false;
                        return Json(_razorpayOrder);

                    }
                }
                else
                {
                    _razorpayOrder.IsVerified = false;
                }

            }

            return Json(new { _razorpayOrder }, JsonRequestBehavior.AllowGet);
        }

        [NonAction]
        public void send_email_toinfo_forbookNow(TrainerAvailbleModel model, String country, String City = null, string pageurl = null)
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
                    //  mail.Subject = "Thanks for your booking!";
                    mail.Subject = "Your Booking for " + model.CourseName;

                    var TrainingMode = "";
                    var Duration = "";
                    var Payment = "";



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

                    if (string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = "";
                    }
                    else
                    {
                        TrainingMode = @"<br/>Live Online:-" + model.TrainingType;

                    }

                    if (model.City != null)
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>We have Booked your course as follows:"
                                + @"<br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                 + @"<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      + @"<br/>Trainer Name:-" + model.TrainerName
                                      //+ @"<br/>Date:-" + model.DateRange
                                      + TrainingMode
                                      + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                      + Duration
                                      + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                      + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate + "<br/>" + Payment
                                       + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with any queries."

                                      + @"</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                <br/>We have Booked your course as follows:"
                                    + @"<br/><br/> Name:-" + textInfo1.ToTitleCase(model.Name)
                                    + @"<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                     + @"<br/>Trainer Name:-" + model.TrainerName
                                    //+ @"<br/>Date:-" + model.DateRange
                                    + TrainingMode
                                     + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                     + Duration
                                     + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                    + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate + "<br/>" + Payment
                                     + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with any queries."
                                    + @"</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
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

        [HttpGet]
        [AjaxChildActionOnly]
        public ActionResult GroupTrainingBookYourSet(int courseId, int Duration, String country, String type, string TrainingType, string ChangeCurrency = "", bool IsChangeCurrency = false, string PageName = "", string Amount = "")
        {
            country = country.Replace("_", " ");
            // var vm = CourseService.GetCourseByCourseId(courseId);
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();

            ReserveSetGroupTraingModel model = new ReserveSetGroupTraingModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();

            if (type.ToLower() == "co")
            {

                System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@CId",courseId),
                         new System.Data.SqlClient.SqlParameter("@Country",country),
            };
                model = new ReserveSetGroupTraingModel()
                {
                    PageName = PageName,
                    ActuallCountry = country,
                    CourseId = courseId,
                    CourseName = vm.cname,
                    Country = country,
                    Type = type,
                    CourseURL = vm.CourseURL,
                    UploadFilePath = vm.UploadFilePath,
                    TrainingType = TrainingType,
                    ZoneId = Zone.ZoneById,
                    Amount = Amount,
                    Duration = Duration,
                    ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById),
                    //  DateList = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetGroupTrainingAssignment", param)
                };
                model.DateList = GetGroupTrainingAssignmentDate(courseId, country);

            }
            model.ContinentName = SelectHelper.GetContinentName(country);
            model.ChangeCurency = ChangeCurrency;
            model.IsChangeCurency = IsChangeCurrency;

            return PartialView(@"~\Views\Course\Partial\pvGroupBookYourSeet.cshtml", model);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult GroupTrainingBookYourSet(ReserveSetModel model)
        {
            String Paymenturl = "";
            String country = "india";
            String City = null;
            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            PaymentModel paymentModel = new PaymentModel();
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

            if (model.Country != null)
                country = model.Country;
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = model.City;
            }
            int amount = 0;
            string Currency = "";

            if (!string.IsNullOrEmpty(model.Amount) && !string.IsNullOrWhiteSpace(model.Amount))
            {
                int amt = 0;
                int.TryParse(model.Amount.Replace(",", ""), out amt);
                amount = amt;
                Currency = model.ChangeCurency;
            }
            #endregion


            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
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
                    if (amount > 0)
                    {


                        if (obj.currency.ToUpper() == "INR")
                        {
                            obj.amount = obj.amount + (obj.amount * 18 / 100);
                            string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                            _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                            _razorpayOrder.PaymentType = "Rozor";
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.email = model.Email;
                            _razorpayOrder.IsStatus = true;
                            _razorpayOrder.phone = model.Phone;
                            _razorpayOrder.country = model.Country;
                        }
                        else
                        {
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.currency = obj.currency;
                            _razorpayOrder.amount = (int)obj.amount;
                            _razorpayOrder.country = model.Country;
                            _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvStripPayment.cshtml", _razorpayOrder);
                            _razorpayOrder.PaymentType = "Strip";
                            Session["StripPyment"] = _razorpayOrder;
                            _razorpayOrder.IsStatus = true;

                        }
                    }
                }
                catch (Exception ex)
                {
                    _razorpayOrder.message = ex.Message;

                }


                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                string remark = "";

                remark = "Date:-" + model.DateRange;



                var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, City, remark, VendorId, null, model.CourseId, model.CountryId, model.CityId, false, IP, (MacIp + "_AR"), model.FormId);
                if (_result.IsVerified)
                {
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
                    Session["Schedule"] = model;
                    Session["country"] = country;
                    Session["City"] = City;
                    Session["pageurl"] = pageurl;
                    pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                    send_email_toGroupTraininginfo(model, country, City, pageurl);
                    TempData["Name"] = model.Name;
                    if (amount > 0)
                    {

                        if (_razorpayOrder.PaymentType == "Rozor")
                        {
                            _razorpayOrder.IsStatus = true;
                            return Json(_razorpayOrder);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(_razorpayOrder.StripHTMLString))//.Paymenturl.ToLower().Contains("http"))
                            {

                                _razorpayOrder.IsStatus = true;
                                return Json(_razorpayOrder);
                            }
                            else
                            {
                                _razorpayOrder.IsStatus = false;
                                return Json(_razorpayOrder);
                            }
                        }

                    }
                    else
                    {
                        //  model.PaymentUrl = Paymenturl;
                        _razorpayOrder.IsStatus = false;
                        return Json(_razorpayOrder);

                    }
                }
                else
                {
                    _razorpayOrder.IsVerified = false;
                }
            }

            return Json(_razorpayOrder);

        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult NewBookNow(BookNowModel model)
        {
            String Paymenturl = "";
            String country = "india";
            String City = null;

            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            PaymentModel paymentModel = new PaymentModel();
            var _pageurl = Request.UrlReferrer.ToString().TrimEnd('?');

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

            if (model.Country != null)
                country = model.Country;
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = model.City;
            }
            int amount = 0;
            string Currency = "";
            if (!string.IsNullOrEmpty(model.Amount) && !string.IsNullOrWhiteSpace(model.Amount))
            {
                int amt = 1000;
                int.TryParse(model.Amount.Replace(",", ""), out amt);
                amount = amt;
                Currency = model.ChangeCurency;
            }
            else if (model.IsChangeCurency)
            {
                var _amt = UnitOfWork.KoenigDB.proc_GetChangeCurrency(model.CourseId, model.ChangeCurency, model.Country).FirstOrDefault();

                if (_amt != null)
                {

                    if (!string.IsNullOrEmpty(_amt.CalculatedPrice))
                    {
                        int amt = 1000;
                        int.TryParse(_amt.CalculatedPrice.Replace(",", ""), out amt);
                        amount = amt;
                        Currency = model.ChangeCurency;
                    }

                }
                else
                {
                    var Amount = UnitOfWork.KoenigDB.get_fee_cour_f_Book_Online(model.CourseId, 1, country).FirstOrDefault();
                    if (Amount != null)
                    {

                        if (!string.IsNullOrEmpty(Amount.Price))
                        {
                            int amt = 1000;
                            int.TryParse(Amount.Price.Replace(",", ""), out amt);
                            amount = amt;
                            Currency = Amount.CSymbol;
                        }


                    }

                }
            }
            else
            {
                var Amount = UnitOfWork.KoenigDB.get_fee_cour_f_Book_Online(model.CourseId, 1, country).FirstOrDefault();
                if (Amount != null)
                {

                    if (!string.IsNullOrEmpty(Amount.Price))
                    {
                        int amt = 1000;
                        int.TryParse(Amount.Price.Replace(",", ""), out amt);
                        amount = amt;
                        Currency = Amount.CSymbol;
                    }

                }
            }
            #endregion


            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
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
                    if (amount > 0)
                    {


                        if (!string.IsNullOrEmpty(model.PaymentType))
                        {
                            if (model.PaymentType == "SATV" && model.PaymentType1 == "SATV")
                            {
                                _razorpayOrder.IsStatus = false;
                            }
                            else if (model.PaymentType == "CLC" && model.PaymentType1 == "CLC")
                            {
                                _razorpayOrder.IsStatus = false;
                            }
                            else
                            {
                                if (obj.currency.ToUpper() == "INR")
                                {
                                    obj.amount = obj.amount + (obj.amount * 18 / 100);
                                    string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                                    _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                                    _razorpayOrder.PaymentType = "Rozor";
                                    _razorpayOrder.name = model.Name;
                                    _razorpayOrder.email = model.Email;
                                    _razorpayOrder.phone = model.Phone;
                                    _razorpayOrder.country = model.Country;


                                }
                                else
                                {
                                    _razorpayOrder.name = model.Name;
                                    _razorpayOrder.currency = obj.currency;
                                    _razorpayOrder.amount = (int)obj.amount;
                                    _razorpayOrder.country = model.Country;
                                    _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvStripPayment.cshtml", _razorpayOrder);
                                    _razorpayOrder.PaymentType = "Strip";
                                    Session["StripPyment"] = _razorpayOrder;

                                }
                            }
                        }
                        else
                        {

                            if (obj.currency.ToUpper() == "INR")
                            {
                                obj.amount = obj.amount + (obj.amount * 18 / 100);
                                string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                                _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                                _razorpayOrder.PaymentType = "Rozor";
                                _razorpayOrder.name = model.Name;
                                _razorpayOrder.email = model.Email;
                                _razorpayOrder.phone = model.Phone;
                                _razorpayOrder.country = model.Country;


                            }
                            else
                            {
                                _razorpayOrder.name = model.Name;
                                _razorpayOrder.currency = obj.currency;
                                _razorpayOrder.amount = (int)obj.amount;
                                _razorpayOrder.country = model.Country;
                                _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvStripPayment.cshtml", _razorpayOrder);
                                _razorpayOrder.PaymentType = "Strip";
                                Session["StripPyment"] = _razorpayOrder;

                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Paymenturl = ex.Message;

                }

                var Payment = "";


                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                var remark = "Date:-" + model.DateRange + " Booking Date " + model.TrainingSheduleDate + Payment + " AB Test Form Id " + Convert.ToString(model.FormId);
                var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, City, remark, VendorId, null, model.CourseId, model.CountryId, model.CityId, false, IP, (MacIp + "_AR"), model.FormId);
                if (_result.IsVerified)
                {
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


                    MailUtility.send_Mail_BookNow(model, country, City, pageurl, _result.Id.GetValueOrDefault(), _result.SId);
                    TempData["Name"] = model.Name;
                    if (amount > 0)
                    {
                        if (_razorpayOrder.PaymentType == "Rozor")
                        {
                            Session["BookNow"] = model;
                            Session["Country"] = country;
                            Session["City"] = City;
                            Session["pageurl"] = pageurl;
                            _razorpayOrder.IsStatus = true;
                            return Json(_razorpayOrder);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(_razorpayOrder.StripHTMLString))// && _razorpayOrder.Paymenturl.ToLower().Contains("http"))
                            {
                                Session["BookNow"] = model;
                                Session["Country"] = country;
                                Session["City"] = City;
                                Session["pageurl"] = pageurl;
                                _razorpayOrder.IsStatus = true;
                                return Json(_razorpayOrder);
                            }
                            else
                            {
                                _razorpayOrder.IsStatus = false;
                                return Json(_razorpayOrder);
                            }
                        }
                    }
                    else
                    {

                        _razorpayOrder.IsStatus = false;
                        return Json(_razorpayOrder);

                    }
                }
                else
                {
                    _razorpayOrder.IsVerified = false;
                }

            }

            return Json(new { _razorpayOrder }, JsonRequestBehavior.AllowGet);
        }

        [NonAction]
        public void send_email_toinfo_forBookNow(BookNowModel model, String country, String City = null, string pageurl = null)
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

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    //mail.To = "deepak.goel@koenig-solutions.com";
                    //mail.To = "rajpal.yadav@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //mail.Bcc = "rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name + " wants to buy course: " + model.CourseName;
                    //  mail.Subject = "Thanks for your booking!";
                    mail.Subject = "Your Booking for " + model.CourseName;

                    var TrainingMode = "";
                    var Duration = "";
                    var Payment = "";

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

                    if (string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = "";
                    }
                    else
                    {
                        TrainingMode = @"<br/>Live Online:-" + model.TrainingType;

                    }

                    if (model.City != null)
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>We have Booked your course as follows:"
                                + @"<br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                 + @"<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      //+ @"<br/>Date:-" + model.DateRange
                                      + TrainingMode
                                      + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                      + Duration
                                      + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                      + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate + "<br/>" + Payment
                                       + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with any queries."

                                      + @"</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                <br/>We have Booked your course as follows:"
                                    + @"<br/><br/> Name:-" + textInfo1.ToTitleCase(model.Name)
                                    + @"<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                    //+ @"<br/>Date:-" + model.DateRange
                                    + TrainingMode
                                     + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                     + Duration
                                     + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                    + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate + "<br/>" + Payment
                                     + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with any queries."
                                    + @"</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        SmtpMail.Send(mail);
                    }

                    //var _body = SelectHelper.returnnewClientMail();
                    //MailMessage m = new MailMessage();
                    //m.To = model.Email;
                    ////m.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //m.Bcc = "rajpal.yadav@koenig-solutions.com";
                    //m.From = "info@koenig-solutions.com";
                    //m.Subject = "Enquiry By : " + model.Name + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                    //m.Body = _body;
                    //m.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(m);


                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        [HttpGet]
        public ActionResult BookNow(int courseId, String country, String type, string TrainingType, string ChangeCurrency = "", bool IsChangeCurrency = false, int Duration = 0, string Amount = "")
        {
            country = country.Replace("_", " ");
            // var vm = CourseService.GetCourseByCourseId(courseId);
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();

            BookNowModel model = new BookNowModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
            model.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
            model.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);
            int VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == courseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
            if (type.ToLower() == "co")
            {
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
                    Amount = Amount,
                    VendorId = VendorId,
                };

            }
            else
            {
                model = new BookNowModel()
                {

                    CourseId = model.CourseId,
                    CourseName = model.CourseName,
                    Country = country,
                    TimeZone = Zone.StandardName,
                    CountryId = CountryList.Where(x => x.CountryName.ToLower() == country.ToLower()).Select(x => x.CountryId).FirstOrDefault(),
                    ddlTimeZone = model.ddlTimeZone,
                    ddlCountry = model.ddlCountry,
                    ZoneId = Zone.ZoneById,
                    Duration = Duration,
                    Amount = Amount,
                    VendorId = VendorId
                };
            }

            string PhoneNumber = string.Empty;
            var continent = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryName.Contains(country)).Select(x => x.Continent).FirstOrDefault();
            if (continent == "Asia" && country == "india")
            {
                PhoneNumber = "+91-8095073333";
            }
            else if (continent == "Asia" && country == "United Arab Emirates")
            {
                PhoneNumber = "+971524856717";
            }
            else if (continent == "Europe")
            {
                PhoneNumber = "+447786378779";
            }
            else if (continent == "Oceania")
            {
                PhoneNumber = "+61290995670";
            }
            else if (continent == "North America")
            {
                PhoneNumber = "+1(604)8251567";
            }
            else if (country.ToLower() == "Dubai".ToLower())
            {
                PhoneNumber = "+971524856717";
            }
            else
            {
                PhoneNumber = "+91-8095073333";
            }

            model.ContinentPhone = PhoneNumber;
            model.ChangeCurency = ChangeCurrency;
            model.IsChangeCurency = IsChangeCurrency;


            return PartialView(@"~\Views\Course\Partial\pvBookNow.cshtml", model);
        }

        [NonAction]
        public void send_email_toGroupTraininginfo(ReserveSetModel model, String country, String City = null, string pageurl = null)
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
                    //mail.From = "sms@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name "info@koenig-solutions.com"; + " wants to book seat for course " + model.CourseName;
                    mail.Subject = "Your Booking for " + model.CourseName;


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

                    DateRange = @"<br/>Date:-" + model.DateRange;


                    if (model.City != null)
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>We have Booked your course as follows:                                
                                  <br/>Name:-" + model.Name
                                  + "<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + country
                                      + @"<br/>City:-" + model.City
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      + DateRange + TrainingMode + duration
                                       + @"<br/>Page Name:-" + pageurl
                                      + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with any queries.</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                
                                <br/>We have Booked your course as follows:                                
                                  <br/><br/>Name:-" + model.Name
                                  + "<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + country
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                   + DateRange + TrainingMode + duration
                                     + @"<br/>Page Name:-" + pageurl
                                    + @"You will shortly be contacted by a Customer Success Manager to help with any queries.</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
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

        [HttpGet]
        public ActionResult GroupTrainigBuyNow(int courseId, String country, String type, string TrainingType, string ChangeCurrency = "", bool IsChangeCurrency = false, int Duration = 0, string Amount = "")
        {
            country = country.Replace("_", " ");
            // var vm = CourseService.GetCourseByCourseId(courseId);
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();

            GroupTrainingBuyNowModel model = new GroupTrainingBuyNowModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
            model.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
            model.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);
            int VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == courseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
            if (type.ToLower() == "co")
            {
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
                    Amount = Amount,
                    VendorId = VendorId,
                };

            }

            string PhoneNumber = string.Empty;
            model.ChangeCurency = ChangeCurrency;
            model.IsChangeCurency = IsChangeCurrency;
            if (model.ChangeCurency == "INR")
            {
                model.PaymentEmployerAmount = "2,000";
            }
            else
            {
                SqlParameter[] param = {
               new SqlParameter("@CurrencyId","USD"),
               new SqlParameter("@Amount","50"),
               new SqlParameter("@ToCurrencyId",ChangeCurrency),
            };
                var amt = Utility.clsExecuteReader<OneOnOnePriceConvert>.ExecuteReader("GetConvertedPrice_V1", param);
                if (amt != null)
                {
                    model.PaymentEmployerAmount = amt.PriceStraing;
                }

            }



            return PartialView(@"~\Views\Course\Partial\pvGroupTrainigBuyNow.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CaptchaValidator(
        ErrorMessage = "Invalid input captcha.",
        RequiredMessage = "The captcha field is required.")]
        public ActionResult GroupTrainingBuyNow(GroupTrainingBuyNowModel model, bool captchaValid = true, int enquiryId = 0, int studentId = 0)
        {


            if (!captchaValid)
            {
                bool IsVerified = false;
                int Type = 1;
                return Json(new { IsVerified, Type }, JsonRequestBehavior.AllowGet);
            }
            String Paymenturl = "";
            String country = "india";
            String City = null;
            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            PaymentModel paymentModel = new PaymentModel();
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

            if (model.Country != null)
                country = model.Country;
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = model.City;
            }
            int amount = 0;
            string Currency = "";

            if (!string.IsNullOrEmpty(model.Amount) && !string.IsNullOrWhiteSpace(model.Amount))
            {
                int amt = 0;
                if (model.IsPaymentEmployer)
                {
                    int.TryParse(model.PaymentEmployerAmount.Replace(",", ""), out amt);
                }
                else
                {
                    int.TryParse(model.Amount.Replace(",", ""), out amt);
                }

                amount = amt;
                Currency = model.ChangeCurency;
            }
            #endregion


            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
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
                    if (amount > 0)
                    {


                        if (obj.currency.ToUpper() == "INR")
                        {
                            if (model.IsPaymentEmployer)
                            {
                                obj.amount = obj.amount;// + (obj.amount * 18 / 100);
                            }
                            else
                            {
                                obj.amount = obj.amount + (obj.amount * 18 / 100);
                            }
                            string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                            _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                            _razorpayOrder.PaymentType = "Rozor";
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.email = model.Email;
                            _razorpayOrder.IsStatus = true;
                            _razorpayOrder.phone = model.Phone;
                            _razorpayOrder.country = model.Country;
                        }
                        else
                        {
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.currency = obj.currency;
                            _razorpayOrder.amount = (int)obj.amount;
                            _razorpayOrder.country = model.Country;
                            if (enquiryId > 0)
                            {
                                ViewBag.RedirectMethod = "IsFromLET";
                            }
                            _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvStripPayment.cshtml", _razorpayOrder);
                            _razorpayOrder.PaymentType = "Strip";
                            Session["StripPyment"] = _razorpayOrder;
                            _razorpayOrder.IsStatus = true;

                        }
                    }
                }
                catch (Exception ex)
                {
                    _razorpayOrder.message = ex.Message;

                }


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


                var resultVerified = false;
                var developerRemarks = enquiryId > 0 ? "Added from LET" : string.Empty;
                if (enquiryId > 0)
                {
                    resultVerified = clsEnquiry.UpdateEnquiryRemarks(remark, "Added From LET", enquiryId);
                }
                else
                {
                    var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
                    var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, City, remark, VendorId, null, model.CourseId, model.CountryId, model.CityId, false, IP, (MacIp + "_AR"), model.FormId, null, null);
                    resultVerified = _result.IsVerified;
                    enquiryId = _result.Id ?? 0;
                    studentId = _result.SId;
                }

                if (resultVerified)
                {
                    tblPaymentTransaction _tblPaymentTransaction = new tblPaymentTransaction();
                    try
                    {



                        _tblPaymentTransaction.EnqueryId = enquiryId;
                        _tblPaymentTransaction.KsOrderId = _razorpayOrder.receipt;
                        _tblPaymentTransaction.RazorOrStripOrderId = _razorpayOrder.id;
                        _tblPaymentTransaction.PaymentSorce = _razorpayOrder.PaymentType;
                        _tblPaymentTransaction.PaymentStatus = "Pending";
                        _tblPaymentTransaction.EmailId = model.Email;
                        UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
                        UnitOfWork.KoenigDB.SaveChanges();

                    }
                    catch (Exception ex)
                    {

                        var ss = ex;
                    }
                    Session["PaymentTransaction"] = _razorpayOrder;
                    Session["PaymentTransactionId"] = _tblPaymentTransaction.Id;
                    TempData["Name"] = model.Name;
                    Session["Schedule"] = model;
                    Session["country"] = country;
                    Session["City"] = City;
                    Session["pageurl"] = pageurl;
                    pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                    MailUtility.send_Mail_GroupTrainingBookNow(model, country, City, pageurl, enquiryId, studentId);
                    // send_email_toGroupTraininginfo_BuyNow(model, country, City, pageurl);
                    TempData["Name"] = model.Name;
                    if (amount > 0)
                    {

                        if (_razorpayOrder.PaymentType == "Rozor")
                        {
                            _razorpayOrder.IsStatus = true;
                            return Json(_razorpayOrder);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(_razorpayOrder.StripHTMLString))//.Paymenturl.ToLower().Contains("http"))
                            {

                                _razorpayOrder.IsStatus = true;
                                return Json(_razorpayOrder);
                            }
                            else
                            {
                                _razorpayOrder.IsStatus = false;
                                return Json(_razorpayOrder);
                            }
                        }

                    }
                    else
                    {
                        //  model.PaymentUrl = Paymenturl;
                        _razorpayOrder.IsStatus = false;
                        return Json(_razorpayOrder);

                    }
                }
                else
                {
                    _razorpayOrder.IsVerified = false;
                }
            }

            return Json(_razorpayOrder);

        }
        [NonAction]
        public void send_email_toGroupTraininginfo_BuyNow(GroupTrainingBuyNowModel model, String country, String City = null, string pageurl = null)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;

                    MailMessage mail = new MailMessage();
                    // mail.To = "aditya.sharma@koenig-solutions.com";
                    //mail.To = "info@koenig-solutions.com";

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //mail.From = "sms@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name "info@koenig-solutions.com"; + " wants to book seat for course " + model.CourseName;
                    mail.Subject = "Your Booking for " + model.CourseName;


                    var TrainingMode = "";
                    var duration = "";
                    var DateRange = "";


                    if (!string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = @"<br/>Training Mode:-" + model.TrainingType;
                    }
                    duration = @"<br/>Duration:-" + Convert.ToString(model.Duration);

                    DateRange = @"<br/>Date:-" + model.DateRange;


                    if (model.City != null)
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>We have Booked your course as follows:                                
                                  <br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                  + "<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      + DateRange + TrainingMode + duration
                                       + @"<br/>Page Name:-" + pageurl
                                      + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with any queries.</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                
                                <br/>We have Booked your course as follows:                                
                                  <br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                  + "<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                   + DateRange + TrainingMode + duration
                                     + @"<br/>Page Name:-" + pageurl
                                    + @"You will shortly be contacted by a Customer Success Manager to help with any queries.</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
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

        #endregion

        #region feedback
        // [OutputCache(Duration = 6000,  Location = OutputCacheLocation.Client)]
        public ActionResult GetPagewiseFeedBack(string Country, string Date)
        {
            string HTMLString = "";
            //List<FeedbackModel> model = UnitOfWork.KoenigDB.get_FeedBack_All().Select(x => new FeedbackModel()
            //{
            //    StdId = x.StdId,
            //    StudentName = x.StudentName,
            //    CountryName = x.CountryName,
            //    TextAnswer = x.TextAnswer,
            //    CourseSDate = x.CourseSDate,
            //    CName = x.CName,
            //    displaydate = x.displaydate,
            //    CreatedOn = x.CreatedOn,
            //    star = x.star
            //}).ToList();
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@Country",(string.IsNullOrEmpty(Country)?null:Country)),
               new System.Data.SqlClient.SqlParameter("@Date",(string.IsNullOrEmpty(Date)?null:Date)),
            };

            List<FeedbackModel> modelList = new List<FeedbackModel>();
            //List<FeedbackModel> model = Utility.clsExecuteReader<FeedbackModel>.ExecuteReaderList("get_FeedBack_All_Pegination", param);
            modelList = Utility.clsExecuteReader<FeedbackModel>.ExecuteReaderList("GetFeedBack", param);
            List<FeedbackListModel> model = new List<FeedbackListModel>();
            if (modelList != null && modelList.Count > 0)
            {

                model = (from c in modelList
                         group c by new
                         {
                             c.QId,
                             c.Question
                         } into gcs
                         select new FeedbackListModel()
                         {
                             QId = gcs.Key.QId,
                             Question = gcs.Key.Question,
                             FeedbackList = gcs.Select(x => new FeedbackModel
                             {
                                 QId = x.QId,
                                 Question = x.Question,
                                 CreatedOn = x.CreatedOn,
                                 StudentName = x.StudentName,
                                 TextAnswer = x.TextAnswer,
                                 CountryName = x.CountryName,
                                 CName = x.CName
                             }).ToList()
                         }).ToList();
            }


            HTMLString = renderPartialViewtostring(@"~\Views\Feedback\pv_Feedback.cshtml", model);
            return Json(HTMLString, JsonRequestBehavior.AllowGet);
        }
        // [OutputCache(Duration = 6000, VaryByParam = "QId;PageIndex;PageSize", Location = OutputCacheLocation.Client)]
        public ActionResult GetPagewisePaginationFeedBack(int QId, int PageIndex, int PageSize, string Country, string Date)
        {
            string HTMLString = "";

            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@QId",QId),
               new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex),
                new System.Data.SqlClient.SqlParameter("@PageSize",PageSize),
                 new System.Data.SqlClient.SqlParameter("@Country",(string.IsNullOrEmpty(Country)?null:Country)),
               new System.Data.SqlClient.SqlParameter("@Date",(string.IsNullOrEmpty(Date)?null:Date)),
            };

            List<FeedbackModel> model = Utility.clsExecuteReader<FeedbackModel>.ExecuteReaderList("get_FeedBack_Pegination", param);
            HTMLString = renderPartialViewtostring(@"~\Views\Feedback\pv_FeedbackList.cshtml", model);
            return Json(HTMLString, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region WebinarDetails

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
        public WebinarTableModel GetAWS_DiscoveryConvertedTime(DateTime Date, string Time, string TimeZone, string Country)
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
        #region GetExam
        public ActionResult GetExamByVendorId(int Id, int Id2, int? item = 9)
        {
            ExamVoucherModels model = new ExamVoucherModels();
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Id",Id),
                         new System.Data.SqlClient.SqlParameter("@Id2",Id2),
                         new System.Data.SqlClient.SqlParameter("@record",item),
            };
            //var Exam = Utility.clsExecuteReader<proc_GetExam>.ExecuteReaderList("proc_GetExam", param);
            var Exam = Utility.clsExecuteReader<proc_GetExam>.ExecuteReaderList("usp_list_exam_vouchers", param);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName, x.currencyid_for_website }).ToList();
            var CurencySymbol = CountryList.Where(x => x.CountryId == Id2).Select(x => x.currencyid_for_website).FirstOrDefault();
            var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres");
            var csymbol = currencyList.Where(x => x.CurrencyCode == CurencySymbol).Select(x => x.CURRENCYSYMBOL).FirstOrDefault();

            model.Exam = Exam;
            model.CurrencySymbol = csymbol;
            model.CountryId = Id2;
            //return Json(new { Exam, csymbol }, JsonRequestBehavior.AllowGet);
            return PartialView(@"~\Views\Home\pv_VoucherList.cshtml", model);
        }
        public ActionResult GetMSExamByVendorId(int Id, int Id2, int? item = 9)
        {
            ExamVoucherModels model = new ExamVoucherModels();
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Id",Id),
                         new System.Data.SqlClient.SqlParameter("@Id2",Id2),
                         //new System.Data.SqlClient.SqlParameter("@record",item),
            };
            var Exam = Utility.clsExecuteReader<proc_GetExam>.ExecuteReaderList("proc_GetExam", param);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName, x.currencyid_for_website }).ToList();
            var CurencySymbol = CountryList.Where(x => x.CountryId == Id2).Select(x => x.currencyid_for_website).FirstOrDefault();
            var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres");
            var csymbol = currencyList.Where(x => x.CurrencyCode == CurencySymbol).Select(x => x.CURRENCYSYMBOL).FirstOrDefault();
            return Json(new { Exam, csymbol }, JsonRequestBehavior.AllowGet);
            // return PartialView(@"~\Views\Home\pv_VoucherList.cshtml", model);
        }
        public JsonResult GetExamFee(int ExamId, int CountryId, int VId, string Currency = "")
        {
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@ExamId",ExamId),
                        new System.Data.SqlClient.SqlParameter("@CountryId",CountryId),
                        new System.Data.SqlClient.SqlParameter("@Currency",Currency)

                   };
            var ExamFee = Utility.clsExecuteReader<proc_GetExamfeeModel>.ExecuteReader("proc_GetExamfee", param);

            System.Data.SqlClient.SqlParameter[] param1 = {
                        new System.Data.SqlClient.SqlParameter("@ExamId",ExamId),
                        new System.Data.SqlClient.SqlParameter("@VId",VId)
            };
            var Voucher = Utility.clsExecuteReader<proc_GetVoucher>.ExecuteReader("proc_GetVoucher", param1);

            Voucher.ValidateDate = Voucher.ValidDate.GetValueOrDefault().ToString("MM/dd/yyyy");


            return Json(new { ExamFee, Voucher }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult PostBuyExam(StudentBuyExam model)
        {
            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            string Paymenturl = "";
            bool status = false;
            PaymentModel paymentModel = new PaymentModel();
            //SessionHelper sessionHelper = new SessionHelper();
            var ename = Request.Form["ename"];
            var eemail = Request.Form["eemail"];
            var obj = new OtherDetails
            {
                customer = new customers
                {
                    name = Request.Form["ename"],
                    email = Request.Form["eemail"],
                },
                type = "link",
                view_less = 1,
                amount = (Convert.ToInt32(model.MRP_Amount) * 100),
                currency = model.CurrencySymbol,
                //description = sessionHelper.Name + " " + sessionHelper.Email
                description = "Payment link for buy exam"
            };
            try
            {
                if (obj.amount > 0)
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

                    Session["PageUrl"] = pageurl;
                    Session["ExamDetals"] = model;
                    Session["cname"] = ename;
                    Session["cemail"] = eemail;
                    if (obj.currency.ToUpper() == "INR")
                    {
                        // obj.amount = obj.amount + (obj.amount * 18 / 100);
                        //  Paymenturl = paymentModel.PassComplexData("https://api.razorpay.com/v1/invoices/", obj);

                        string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                        _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                        _razorpayOrder.PaymentType = "Rozor";
                        _razorpayOrder.country = model.country;
                    }
                    else
                    {
                        _razorpayOrder.name = ename;
                        _razorpayOrder.currency = obj.currency;
                        _razorpayOrder.amount = (int)obj.amount;
                        _razorpayOrder.email = eemail;
                        _razorpayOrder.country = model.country;
                        _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvOracleVoucherStrip.cshtml", _razorpayOrder);
                        _razorpayOrder.PaymentType = "Strip";
                        _razorpayOrder.IsStatus = true;
                    }
                    Session["Payment2"] = _razorpayOrder;

                    //send_email__buyExam_toinfo(model);

                }
                status = true;
            }
            catch (Exception ex)
            {
                status = false;
                Paymenturl = ex.Message;

            }

            //return Json(new { Paymenturl, status }, JsonRequestBehavior.AllowGet);
            return Json(new { Payment = _razorpayOrder, status }, JsonRequestBehavior.AllowGet);
        }

        //public ActionResult Paymentsuccess()
        //{
        //    StudentBuyExam model = new StudentBuyExam();
        //    if (Session["ExamDetals"] != null)
        //    {
        //        model = (StudentBuyExam)Session["ExamDetals"];
        //        var _RazorpayOrder = (RazorpayOrder)Session["Payment2"];
        //        var transactionId = "";
        //        if (_RazorpayOrder.PaymentType == "Strip")
        //        {
        //            if (Session["transactionId"] != null)
        //            {
        //                transactionId = Session["transactionId"].ToString();
        //            }
        //            else
        //            {
        //                transactionId = "StripeTestingFromWeb";
        //            }
        //        }
        //        else
        //        {
        //            transactionId = _RazorpayOrder.id;
        //        }
        //        string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
        //        System.Data.SqlClient.SqlParameter[] param = {
        //                new System.Data.SqlClient.SqlParameter("@Id",model.VoucherId),
        //                 new System.Data.SqlClient.SqlParameter("@EmailId",Session["cemail"].ToString()),
        //                 //new System.Data.SqlClient.SqlParameter("@EmailId","aditya.sharma@koenig-solutions.com"),
        //                 new System.Data.SqlClient.SqlParameter("@Price",model.MRP_Amount),
        //                 new System.Data.SqlClient.SqlParameter("@Currency",model.CurrencySymbol),
        //                  new System.Data.SqlClient.SqlParameter("@KsOrderId",odr),
        //                 new System.Data.SqlClient.SqlParameter("@RazorOrderId",transactionId),
        //                  new System.Data.SqlClient.SqlParameter("@PaymentSorce",_RazorpayOrder.PaymentType)
        //                };
        //        var Voucher = Utility.clsExecuteReader<proc_GetVoucher>.ExecuteReader("proc_UpdateVoucher", param);


        //        send_email_con_toinfo(model, Session["cname"].ToString(), Session["cemail"].ToString());



        //        tblPaymentTransaction _tblPaymentTransaction = new tblPaymentTransaction();
        //        _tblPaymentTransaction.EnqueryId = 1925;
        //        //_tblPaymentTransaction.KsOrderId = _razorpayOrder.receipt;
        //        _tblPaymentTransaction.RazorOrStripOrderId = transactionId;
        //        _tblPaymentTransaction.PaymentSorce = _RazorpayOrder.PaymentType;
        //        _tblPaymentTransaction.PaymentStatus = "Done";
        //        _tblPaymentTransaction.EmailId = Session["cemail"].ToString();
        //        UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
        //        UnitOfWork.KoenigDB.SaveChanges();

        //        UnitOfWork.KoenigDB.Enquiries.Add(new Data.Enquiry
        //        {
        //            name = Session["cname"].ToString(),
        //            emailid = Session["cemail"].ToString(),
        //            phone = model.Phone,
        //            countryid = model.CountryId.ToString(),
        //            remarks = model.ExamId.ToString() + " Voucher purchased",
        //            PageURL = Session["PageUrl"].ToString()
        //        });
        //        UnitOfWork.KoenigDB.SaveChanges();
        //        Session["ExamDetals"] = null;
        //        Session["Payment2"] = null;
        //        Session["PageUrl"] = null;
        //        Session["transactionId"] = null;
        //    }
        //    else
        //    {
        //        return Redirect("index");
        //    }
        //    TempData["name"] = Session["cname"].ToString();
        //    TempData["email"] = Session["cemail"].ToString();
        //    Session["cname"] = null;
        //    Session["cemail"] = null;
        //    return View("pvSuccessOracleVoucher", model);
        //}


        public void send_email_con_toinfo(StudentBuyExam model, string name, string email)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {

                    string Name = name;
                    string Email = email;
                    MailMessage mail = new MailMessage();
                    mail.To = Email;
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;mohammad.muqtada@koenig-solutions.com;manpreet.kaur@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Exam Voucher Payment Confirmation";
                    mail.Body = @"<html>
                                <body>
                                <br/>
                                    Your purchase is successful!
                                <br/>
                                <br/>
                                Name : " + Name + @"
                                  <br/>Email : " + Email
                                + @"<br/>Voucher Valid In : " + model.country
                                + @"<br/>Exam Name : " + model.ExamName
                                + @"<br/>Cost : " + model.CurrencySymbol + " " + model.MRP_Amount
                                 + @"<br/><br/>You will receive your exam voucher shortly.";
                    mail.Body = mail.Body + @"<br/>                                       
                                   </html>";
                    mail.BodyFormat = MailFormat.Html;
                    // SmtpMail.Send(mail);

                    MailUtility.VoucherPaymentConfirmation(Email, mail.Subject, mail.Body);
                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        [HttpPost]
        [Obsolete]
        public ActionResult OracleVoucherPayment(string stripeToken, string stripeEmail)
        {
            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            if (Session["Payment2"] != null)
            {
                _razorpayOrder = (RazorpayOrder)Session["Payment2"];
            }

            if (_razorpayOrder.currency.ToLower() == "sgd" || _razorpayOrder.currency.ToLower() == "aud" || _razorpayOrder.currency.ToLower() == "eur" || _razorpayOrder.currency.ToLower() == "cad")
            {
                //singapore Key
                Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_SINGAPORE_PLACEHOLDER");
                Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_SINGAPORE_PLACEHOLDER";
            }
            else
            {
                Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_USA_PLACEHOLDER");
                Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_USA_PLACEHOLDER";
                //Usa
            }

            // Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_TEST_PLACEHOLDER");
            //Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_TEST_PLACEHOLDER";

            var myCharge = new Stripe.ChargeCreateOptions();
            // always set these properties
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
                Session["transactionId"] = stripeCharge.Id;

                if (_razorpayOrder.currency.ToLower() == "sgd" || _razorpayOrder.currency.ToLower() == "aud" || _razorpayOrder.currency.ToLower() == "gbp" || _razorpayOrder.currency.ToLower() == "eur" || _razorpayOrder.currency.ToLower() == "cad")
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
                return RedirectToAction("Paymentsuccess", "Course", null);
            }
            TempData["Name"] = _razorpayOrder.name;
            TempData["PhonNo"] = _razorpayOrder.phone;
            return RedirectToAction("Thankyou", "Home", null);
            //return View();
        }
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
        private void SendmailtoCCC(Invoice obj)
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
                        // obj.Currency = "";
                        //(obj.AmountPaid / 100)
                        //obj.CustomerEmail;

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
                        new System.Data.SqlClient.SqlParameter("@EmailId",Email) };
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
                        MailUtility.Thanksbooking(mail.To, mail.Subject, mail.Body, "");
                        //SmtpMail.Send(mail);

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
        #endregion

        #region msvouchar
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Post_BuyExam(StudentBuyExam model)
        {
            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            string Paymenturl = "";
            bool status = false;
            PaymentModel paymentModel = new PaymentModel();
            //SessionHelper sessionHelper = new SessionHelper();
            var ename = Request.Form["ename"];
            var eemail = Request.Form["eemail"];
            var obj = new OtherDetails
            {
                customer = new customers
                {
                    name = Request.Form["ename"],
                    email = Request.Form["eemail"],
                },
                type = "link",
                view_less = 1,
                amount = (Convert.ToInt32(model.MRP_Amount) * 100),
                currency = model.CurrencySymbol,
                //description = sessionHelper.Name + " " + sessionHelper.Email
                description = "Payment link for buy exam"
            };
            try
            {
                if (obj.amount > 0)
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

                    Session["PageUrl"] = pageurl;
                    Session["ExamDetals"] = model;
                    Session["cname"] = ename;
                    Session["cemail"] = eemail;
                    if (obj.currency.ToUpper() == "INR")
                    {
                        // obj.amount = obj.amount + (obj.amount * 18 / 100);
                        //  Paymenturl = paymentModel.PassComplexData("https://api.razorpay.com/v1/invoices/", obj);

                        string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                        _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                        _razorpayOrder.PaymentType = "Rozor";
                        _razorpayOrder.name = ename;
                        _razorpayOrder.email = eemail;
                        _razorpayOrder.country = model.country;
                    }
                    else
                    {
                        _razorpayOrder.name = ename;
                        _razorpayOrder.currency = obj.currency;
                        _razorpayOrder.amount = (int)obj.amount;
                        _razorpayOrder.email = eemail;
                        _razorpayOrder.country = model.country;
                        _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvOracleVoucherStrip.cshtml", _razorpayOrder);
                        _razorpayOrder.PaymentType = "Strip";
                        _razorpayOrder.IsStatus = true;
                    }
                    Session["Payment2"] = _razorpayOrder;

                    //send_email__buyExam_toinfo(model);

                }
                status = true;
            }
            catch (Exception ex)
            {
                status = false;
                Paymenturl = ex.Message;

            }

            //return Json(new { Paymenturl, status }, JsonRequestBehavior.AllowGet);
            return Json(new { Payment = _razorpayOrder, status }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        public ActionResult GetExamcostByCourseId(int CourseId, string Country, string Currency)
        {

            string ExamCost = "";
            SqlParameter[] param1 = {
               new SqlParameter("@CourseId",CourseId),
               new SqlParameter("@Country",Country),
            };
            var _ExamCost = Utility.clsExecuteReader<GetExamCostByCourseIdResult>.ExecuteReader("GetExamCostByCourseId", param1);
            SqlParameter[] param = {
               new SqlParameter("@CurrencyId",_ExamCost.csymbol),
               new SqlParameter("@Amount",_ExamCost.MRP),
               new SqlParameter("@ToCurrencyId",Currency),
            };
            var amt = Utility.clsExecuteReader<OneOnOnePriceConvert>.ExecuteReader("GetConvertedPrice", param);
            if (amt != null)
            {
                ExamCost = amt.PriceStraing.Replace(",", "");
            }

            return Json(new { ExamCost }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetConvertedPrice(string fromCurrency, string Amount, string ToCurrency)
        {
            SqlParameter[] param = {
               new SqlParameter("@CurrencyId",fromCurrency),
               new SqlParameter("@Amount",Amount.Replace(",","")),
               new SqlParameter("@ToCurrencyId",ToCurrency),
            };
            var amt = Utility.clsExecuteReader<OneOnOnePriceConvert>.ExecuteReader("GetConvertedPrice_V1", param);
            if (amt != null)
            {
                Amount = amt.PriceStraing.Replace(",", "");
            }
            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
            var visitor = UnitOfWork.KoenigDB.GetVisitorDetails(IP, null).FirstOrDefault();
            MailUtility mailUtility = new MailUtility();
            if (visitor != null)
            {

                mailUtility.visitorsChangeCurrency(fromCurrency, ToCurrency, visitor.name, visitor.emailid, pageurl);
            }
            else
            {
                mailUtility.visitorsChangeCurrency(fromCurrency, ToCurrency, null, null, pageurl);
            }
            return Json(new { Amount }, JsonRequestBehavior.AllowGet);
        }

        #region Added by Avishek
        [NonAction]
        [OutputCache(Duration = 5600, Location = OutputCacheLocation.Client, VaryByParam = "GetBlogList", NoStore = true)]
        public BlogHomeModel GetBlogCategoryList()
        {
            BlogHomeModel model = new BlogHomeModel();
            List<BlogCategoryModel1> modelCategoryList = new List<BlogCategoryModel1>();
            List<BlogCategoryModel1> modelMostPopularList = new List<BlogCategoryModel1>();
            List<BlogCategoryModel1> modelArticleList = new List<BlogCategoryModel1>();
            List<BlogCategoryModel1> modelCategoryNameList = new List<BlogCategoryModel1>();

            try
            {
                DataSet ds = new DataSet();
                string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetBlogHomePageAllData";
                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                con.Close();



                if (ds.Tables.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        BlogCategoryModel1 mc = new BlogCategoryModel1();
                        mc.Id = int.Parse(ds.Tables[0].Rows[i]["Id"].ToString());
                        mc.CategoryName = ds.Tables[0].Rows[i]["CategoryName"].ToString();
                        mc.CategoryDescription = ds.Tables[0].Rows[i]["CategoryDescription"].ToString();
                        mc.CategoryTitle = ds.Tables[0].Rows[i]["CategoryTitle"].ToString();
                        mc.CategoryKeywords = ds.Tables[0].Rows[i]["CategoryKeywords"].ToString();
                        mc.SequenceNo = int.Parse(ds.Tables[0].Rows[i]["SequenceNo"].ToString());
                        mc.Url = ds.Tables[0].Rows[i]["Url"].ToString();
                        mc.Heading = ds.Tables[0].Rows[i]["Heading"].ToString();
                        mc.imagepath = ds.Tables[0].Rows[i]["ImagePath"].ToString();
                        mc.CreatedOn = string.IsNullOrEmpty(ds.Tables[0].Rows[i]["CreatedOn"].ToString()) ? DateTime.Now : Convert.ToDateTime(ds.Tables[0].Rows[i]["CreatedOn"].ToString());
                        mc.CreatedBy = int.Parse(ds.Tables[0].Rows[i]["CreatedBy"].ToString());
                        mc.Title = ds.Tables[0].Rows[i]["Title"].ToString();
                        mc.Keywords = ds.Tables[0].Rows[i]["Keywords"].ToString();
                        mc.Technology = ds.Tables[0].Rows[i]["Technology"].ToString();
                        mc.CategoryHeading = ds.Tables[0].Rows[i]["CategoryHeading"].ToString();
                        mc.ImageSUrl = ds.Tables[0].Rows[i]["ImageSUrl"].ToString();
                        mc.ImageMUrl = ds.Tables[0].Rows[i]["ImageMUrl"].ToString();
                        mc.ImageLUrl = ds.Tables[0].Rows[i]["ImageLUrl"].ToString();
                        mc.MetaDescription = ds.Tables[0].Rows[i]["MetaDescription"].ToString();
                        mc.AuthorId = int.Parse(ds.Tables[0].Rows[i]["AuthorId"].ToString());
                        mc.CategoryId = int.Parse(ds.Tables[0].Rows[i]["CategoryId"].ToString());
                        mc.BlogViews = int.Parse(ds.Tables[0].Rows[i]["BlogViews"].ToString());
                        mc.AuthorDescription = ds.Tables[0].Rows[i]["AuthorDescription"].ToString();
                        mc.AuthorUrl = ds.Tables[0].Rows[i]["AuthorUrl"].ToString();
                        mc.AuthorName = ds.Tables[0].Rows[i]["AuthorName"].ToString();
                        mc.AuthorWebsite = ds.Tables[0].Rows[i]["AuthorWebsite"].ToString();
                        mc.BlogCategoryUrl = ds.Tables[0].Rows[i]["CategoryUrl"].ToString();
                        modelCategoryList.Add(mc);
                    }


                    if (ds.Tables.Count > 1)   // Most popular
                    {
                        for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                        {
                            BlogCategoryModel1 mc = new BlogCategoryModel1()
                            {
                                Id = int.Parse(ds.Tables[1].Rows[i]["Id"].ToString()),
                                CategoryName = ds.Tables[1].Rows[i]["CategoryName"].ToString(),
                                CategoryTitle = ds.Tables[1].Rows[i]["CategoryTitle"].ToString(),
                                CategoryKeywords = ds.Tables[1].Rows[i]["CategoryKeywords"].ToString(),
                                SequenceNo = int.Parse(ds.Tables[1].Rows[i]["SequenceNo"].ToString()),
                                Url = ds.Tables[1].Rows[i]["Url"].ToString(),
                                Heading = ds.Tables[1].Rows[i]["Heading"].ToString(),
                                imagepath = ds.Tables[1].Rows[i]["ImagePath"].ToString(),
                                CreatedOn = string.IsNullOrEmpty(ds.Tables[1].Rows[i]["CreatedOn"].ToString()) ? DateTime.Now : Convert.ToDateTime(ds.Tables[1].Rows[i]["CreatedOn"].ToString()),
                                Title = ds.Tables[1].Rows[i]["Title"].ToString(),
                                CategoryHeading = ds.Tables[1].Rows[i]["CategoryHeading"].ToString(),
                                ImageSUrl = ds.Tables[1].Rows[i]["ImageSUrl"].ToString(),
                                ImageMUrl = ds.Tables[1].Rows[i]["ImageMUrl"].ToString(),
                                ImageLUrl = ds.Tables[1].Rows[i]["ImageLUrl"].ToString(),
                                MetaDescription = ds.Tables[1].Rows[i]["MetaDescription"].ToString(),
                                BlogViews = int.Parse(ds.Tables[1].Rows[i]["BlogView"].ToString()),
                                AuthorName = ds.Tables[1].Rows[i]["AuthorName"].ToString()
                            };
                            modelMostPopularList.Add(mc);
                        }
                    }

                    if (ds.Tables.Count > 2)  //Latest Article
                    {
                        for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                        {
                            BlogCategoryModel1 mc = new BlogCategoryModel1()
                            {
                                Id = int.Parse(ds.Tables[2].Rows[i]["Id"].ToString()),
                                CategoryName = ds.Tables[2].Rows[i]["CategoryName"].ToString(),
                                CategoryDescription = ds.Tables[2].Rows[i]["CategoryDescription"].ToString(),
                                CategoryTitle = ds.Tables[2].Rows[i]["CategoryTitle"].ToString(),
                                CategoryKeywords = ds.Tables[2].Rows[i]["CategoryKeywords"].ToString(),
                                SequenceNo = int.Parse(ds.Tables[2].Rows[i]["SequenceNo"].ToString()),
                                Url = ds.Tables[2].Rows[i]["Url"].ToString(),
                                Heading = ds.Tables[2].Rows[i]["Heading"].ToString(),
                                imagepath = ds.Tables[2].Rows[i]["ImagePath"].ToString(),
                                CreatedOn = string.IsNullOrEmpty(ds.Tables[2].Rows[i]["CreatedOn"].ToString()) ? DateTime.Now : Convert.ToDateTime(ds.Tables[2].Rows[i]["CreatedOn"].ToString()),
                                CreatedBy = int.Parse(ds.Tables[2].Rows[i]["CreatedBy"].ToString()),
                                Title = ds.Tables[2].Rows[i]["Title"].ToString(),
                                Keywords = ds.Tables[2].Rows[i]["Keywords"].ToString(),
                                Technology = ds.Tables[2].Rows[i]["Technology"].ToString(),
                                CategoryHeading = ds.Tables[2].Rows[i]["CategoryHeading"].ToString(),
                                ImageSUrl = ds.Tables[2].Rows[i]["ImageSUrl"].ToString(),
                                ImageMUrl = ds.Tables[2].Rows[i]["ImageMUrl"].ToString(),
                                ImageLUrl = ds.Tables[2].Rows[i]["ImageLUrl"].ToString(),
                                MetaDescription = ds.Tables[2].Rows[i]["MetaDescription"].ToString(),
                                AuthorId = int.Parse(ds.Tables[2].Rows[i]["AuthorId"].ToString()),
                                CategoryId = int.Parse(ds.Tables[2].Rows[i]["CategoryId"].ToString()),
                                BlogViews = int.Parse(ds.Tables[2].Rows[i]["BlogViews"].ToString()),
                                AuthorDescription = ds.Tables[2].Rows[i]["AuthorDescription"].ToString(),
                                AuthorUrl = ds.Tables[2].Rows[i]["AuthorUrl"].ToString(),
                                AuthorName = ds.Tables[2].Rows[i]["AuthorName"].ToString(),
                                AuthorWebsite = ds.Tables[2].Rows[i]["AuthorWebsite"].ToString(),
                                BlogCategoryUrl = ds.Tables[2].Rows[i]["CategoryUrl"].ToString()
                            };
                            modelArticleList.Add(mc);
                        }

                    }


                    if (ds.Tables.Count > 3)  //Category Name List
                    {
                        for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                        {
                            BlogCategoryModel1 mc = new BlogCategoryModel1()
                            {
                                Id = int.Parse(ds.Tables[3].Rows[i]["Id"].ToString()),
                                CategoryName = ds.Tables[3].Rows[i]["CategoryName"].ToString(),
                                CategoryTitle = ds.Tables[3].Rows[i]["CategoryTitle"].ToString(),
                                CategoryKeywords = ds.Tables[3].Rows[i]["CategoryKeywords"].ToString(),
                                SequenceNo = int.Parse(ds.Tables[3].Rows[i]["SequenceNo"].ToString()),
                                Url = ds.Tables[3].Rows[i]["Url"].ToString(),
                                Heading = ds.Tables[3].Rows[i]["Heading"].ToString(),
                                imagepath = ds.Tables[3].Rows[i]["ImagePath"].ToString(),
                                CreatedOn = string.IsNullOrEmpty(ds.Tables[3].Rows[i]["CreatedOn"].ToString()) ? DateTime.Now : Convert.ToDateTime(ds.Tables[3].Rows[i]["CreatedOn"].ToString()),
                                Title = ds.Tables[3].Rows[i]["Title"].ToString(),
                                CategoryHeading = ds.Tables[3].Rows[i]["CategoryHeading"].ToString(),
                                ImageSUrl = ds.Tables[3].Rows[i]["ImageSUrl"].ToString(),
                                ImageMUrl = ds.Tables[3].Rows[i]["ImageMUrl"].ToString(),
                                ImageLUrl = ds.Tables[3].Rows[i]["ImageLUrl"].ToString(),
                                MetaDescription = ds.Tables[3].Rows[i]["MetaDescription"].ToString(),
                                AuthorName = ds.Tables[3].Rows[i]["AuthorName"].ToString(),
                                BlogCategoryUrl = ds.Tables[3].Rows[i]["CategoryUrl"].ToString()

                            };
                            modelCategoryNameList.Add(mc);
                        }
                    }


                }
            }
            catch (Exception ex)
            {

            }

            model.blogArticleList = modelArticleList;
            model.blogMostPopularList = modelMostPopularList;
            model.blogCategoryList = modelCategoryList;
            model.blogCategoryNameList = modelCategoryNameList;


            return model;
        }

        #endregion

        #region Added by Muqtada       
        [HttpPost]
        public ActionResult BuyExamVoucher()
        {
            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            string Paymenturl = "";
            bool status = false;
            PaymentModel paymentModel = new PaymentModel();
            HttpCookie cookie = HttpContext.Request.Cookies.Get("cartItemList");
            var voucherDetails = JArray.Parse(cookie.Value);
            int amount = 0;
            var curresncy = voucherDetails[0][2].ToString();
            for (int i = 0; i < voucherDetails.Count(); i++)
            {
                amount = amount + Convert.ToInt32(voucherDetails[i][3]);
            }
            var ename = Request.Form["ename"];
            var eemail = Request.Form["eemail"];
            var model = new StudentBuyExam();
            model.MRP_Amount = amount;
            model.CurrencySymbol = curresncy;
            var obj = new OtherDetails
            {
                customer = new customers
                {
                    name = Request.Form["ename"],
                    email = Request.Form["eemail"],
                },
                type = "link",
                view_less = 1,
                amount = (Convert.ToInt32(model.MRP_Amount) * 100),
                currency = model.CurrencySymbol,
                //description = sessionHelper.Name + " " + sessionHelper.Email
                description = "Payment link for buy exam"
            };
            try
            {
                if (obj.amount > 0)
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

                    Session["PageUrl"] = pageurl;
                    Session["ExamDetals"] = model;
                    Session["cname"] = ename;
                    Session["cemail"] = eemail;
                    if (obj.currency.ToUpper() == "INR")
                    {
                        // obj.amount = obj.amount + (obj.amount * 18 / 100);
                        //  Paymenturl = paymentModel.PassComplexData("https://api.razorpay.com/v1/invoices/", obj);

                        string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                        _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                        _razorpayOrder.PaymentType = "Rozor";
                        _razorpayOrder.name = ename;
                        _razorpayOrder.email = eemail;
                        _razorpayOrder.country = model.country;
                    }
                    else
                    {
                        _razorpayOrder.name = ename;
                        _razorpayOrder.currency = obj.currency;
                        _razorpayOrder.amount = (int)obj.amount;
                        _razorpayOrder.email = eemail;
                        _razorpayOrder.country = model.country;
                        _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvOracleVoucherStrip.cshtml", _razorpayOrder);
                        _razorpayOrder.PaymentType = "Strip";
                        _razorpayOrder.IsStatus = true;
                    }
                    Session["Payment2"] = _razorpayOrder;

                    //send_email__buyExam_toinfo(model);

                }
                status = true;
            }
            catch (Exception ex)
            {
                status = false;
                Paymenturl = ex.Message;

            }

            //return Json(new { Paymenturl, status }, JsonRequestBehavior.AllowGet);
            return Json(new { Payment = _razorpayOrder, status }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult VoucherPaymentsuccess()
        {
            StudentBuyExam model = new StudentBuyExam();
            if (Session["ExamDetals"] != null)
            {
                model = (StudentBuyExam)Session["ExamDetals"];
                var _RazorpayOrder = (RazorpayOrder)Session["Payment2"];
                var transactionId = "";
                if (_RazorpayOrder.PaymentType == "Strip")
                {
                    if (Session["transactionId"] != null)
                    {
                        transactionId = Session["transactionId"].ToString();
                    }
                    else
                    {
                        transactionId = "StripeTestingFromWeb";
                    }
                }
                else
                {
                    transactionId = _RazorpayOrder.id;
                }
                string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");

                HttpCookie cookie = HttpContext.Request.Cookies.Get("cartItemList");
                var voucherDetails = JArray.Parse(cookie.Value);
                var examName = "";
                var voucherNO = "";
                var validDates = "";
                for (int i = 0; i < voucherDetails.Count(); i++)
                {
                    System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@ExamCode",voucherDetails[i][0].ToString()),
                         new System.Data.SqlClient.SqlParameter("@EmailId",Session["cemail"].ToString()),
                         new System.Data.SqlClient.SqlParameter("@Price",Convert.ToInt32(voucherDetails[i][3])),
                         new System.Data.SqlClient.SqlParameter("@Quantity",Convert.ToInt32(voucherDetails[i][1])),
                         new System.Data.SqlClient.SqlParameter("@countryId",Convert.ToInt32(voucherDetails[i][4])),
                         new System.Data.SqlClient.SqlParameter("@Currency",voucherDetails[i][2].ToString()),
                          new System.Data.SqlClient.SqlParameter("@KsOrderId",odr),
                         new System.Data.SqlClient.SqlParameter("@RazorOrderId",transactionId),
                          new System.Data.SqlClient.SqlParameter("@PaymentSorce",_RazorpayOrder.PaymentType)
                        };
                    var Voucher = Utility.clsExecuteReader<proc_GetVoucher>.ExecuteReader("usp_update_voucher_purchase", param);
                    int countryId = Convert.ToInt32(voucherDetails[i][4].ToString());
                    model.country = UnitOfWork.KoenigDB.MST_COUNTRY.Where(w => w.CountryId == countryId).Select(s => s.CountryName).FirstOrDefault();
                    var vh = "";
                    foreach (var v in Voucher.Voucher_No.Split(new[] { "</br>" }, StringSplitOptions.None))
                    {
                        if (!string.IsNullOrEmpty(v))
                        {
                            vh = vh + VoucherEncDec.EncryptDecrypt.Decrypt(v.ToString()) + "</br>";
                        }
                    }
                    //model.VoucherNo = Voucher.Voucher_No;
                    model.VoucherNo = vh;
                    model.ExamName = Voucher.Voucher_Series;
                    model.ValidDate = Voucher.ValidateDate;
                    send_email_con_toinfo(model, Session["cname"].ToString(), Session["cemail"].ToString());

                    //UnitOfWork.KoenigDB.Enquiries.Add(new Data.Enquiry
                    //{
                    //    name = Session["cname"].ToString(),
                    //    emailid = Session["cemail"].ToString(),
                    //    phone = model.Phone,
                    //    countryid = voucherDetails[i][4].ToString(),
                    //    remarks = model.ExamName + " (Voucher purchased)",
                    //    PageURL = Session["PageUrl"].ToString(),
                    //    FormType = 25
                    //});
                    //UnitOfWork.KoenigDB.SaveChanges();

                    var enq = new Data.Enquiry
                    {
                        name = Session["cname"].ToString(),
                        emailid = Session["cemail"].ToString(),
                        phone = model.Phone,
                        countryid = voucherDetails[i][4].ToString(),
                        remarks = model.ExamName + " (Voucher purchased)",
                        PageURL = Session["PageUrl"].ToString(),
                        FormType = 25
                    };
                    var result = clsEnquiry.InsertIntoEnquiry2(enq.name, enq.emailid, enq.phone, enq.countryid, enq.PageURL, "", enq.remarks, 0, 0, 0, 0, 0, false, IP, MacIp, "", "");
                    examName = examName + "</br>" + model.ExamName;
                    voucherNO = voucherNO + "</br>" + model.VoucherNo;
                    validDates = validDates + "</br>" + model.ValidDate;
                }

                model.ExamName = examName;
                model.VoucherNo = voucherNO;
                model.ValidDate = validDates;
                tblPaymentTransaction _tblPaymentTransaction = new tblPaymentTransaction();
                _tblPaymentTransaction.EnqueryId = 1925;
                _tblPaymentTransaction.RazorOrStripOrderId = transactionId;
                _tblPaymentTransaction.PaymentSorce = _RazorpayOrder.PaymentType;
                _tblPaymentTransaction.PaymentStatus = "Done";
                _tblPaymentTransaction.EmailId = Convert.ToString(Session["cemail"]);
                UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
                UnitOfWork.KoenigDB.SaveChanges();

                Session["ExamDetals"] = null;
                Session["Payment2"] = null;
                Session["PageUrl"] = null;
                Session["transactionId"] = null;
                cookie.Expires = DateTime.Now.AddSeconds(1);
                Response.Cookies.Add(cookie);
            }
            else
            {
                return Redirect("index");
            }
            TempData["name"] = Session["cname"].ToString();
            TempData["email"] = Session["cemail"].ToString();
            Session["cname"] = null;
            Session["cemail"] = null;
            return View("pvSuccessOracleVoucher", model);
        }
        public ActionResult Paymentsuccess()
        {
            StudentBuyExam model = new StudentBuyExam();
            if (Session["ExamDetals"] != null)
            {
                model = (StudentBuyExam)Session["ExamDetals"];
                var _RazorpayOrder = (RazorpayOrder)Session["Payment2"];
                var transactionId = "";
                if (_RazorpayOrder.PaymentType == "Strip")
                {
                    if (Session["transactionId"] != null)
                    {
                        transactionId = Session["transactionId"].ToString();
                    }
                    else
                    {
                        transactionId = "StripeTestingFromWeb";
                    }
                }
                else
                {
                    transactionId = _RazorpayOrder.id;
                }
                string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Id",model.VoucherId),
                         new System.Data.SqlClient.SqlParameter("@EmailId",Session["cemail"].ToString()),
                         //new System.Data.SqlClient.SqlParameter("@EmailId","aditya.sharma@koenig-solutions.com"),
                         new System.Data.SqlClient.SqlParameter("@Price",model.MRP_Amount),
                         new System.Data.SqlClient.SqlParameter("@Currency",model.CurrencySymbol),
                          new System.Data.SqlClient.SqlParameter("@KsOrderId",odr),
                         new System.Data.SqlClient.SqlParameter("@RazorOrderId",transactionId),
                          new System.Data.SqlClient.SqlParameter("@PaymentSorce",_RazorpayOrder.PaymentType)
                        };
                var Voucher = Utility.clsExecuteReader<proc_GetVoucher>.ExecuteReader("proc_UpdateVoucher", param);

                model.VoucherNo = VoucherEncDec.EncryptDecrypt.Decrypt(model.VoucherNo);
                send_email_con_toinfo(model, Session["cname"].ToString(), Session["cemail"].ToString());



                tblPaymentTransaction _tblPaymentTransaction = new tblPaymentTransaction();
                _tblPaymentTransaction.EnqueryId = 1925;
                //_tblPaymentTransaction.KsOrderId = _razorpayOrder.receipt;
                _tblPaymentTransaction.RazorOrStripOrderId = transactionId;
                _tblPaymentTransaction.PaymentSorce = _RazorpayOrder.PaymentType;
                _tblPaymentTransaction.PaymentStatus = "Done";
                _tblPaymentTransaction.EmailId = Session["cemail"].ToString();
                UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
                UnitOfWork.KoenigDB.SaveChanges();

                UnitOfWork.KoenigDB.Enquiries.Add(new Data.Enquiry
                {
                    name = Session["cname"].ToString(),
                    emailid = Session["cemail"].ToString(),
                    phone = model.Phone,
                    countryid = model.CountryId.ToString(),
                    remarks = model.ExamId.ToString() + " Voucher purchased",
                    PageURL = Session["PageUrl"].ToString()
                });
                UnitOfWork.KoenigDB.SaveChanges();
                Session["ExamDetals"] = null;
                Session["Payment2"] = null;
                Session["PageUrl"] = null;
                Session["transactionId"] = null;
            }
            else
            {
                return Redirect("index");
            }
            TempData["name"] = Session["cname"].ToString();
            TempData["email"] = Session["cemail"].ToString();
            Session["cname"] = null;
            Session["cemail"] = null;
            return View("pvSuccessOracleVoucher", model);
        }
        public ActionResult VoucherCheckout()
        {
            return View();
        }



        #endregion


        #region ABTest
        [Compress]
        public JsonResult GetTimeZone(string Country)
        {
            var Zone = SessionHelper.GetZoneByIdbyCountryName(Country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
            var TimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);
            return Json(new { TimeZone, Zone.ZoneById }, JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult BookNowAB(int courseId, String country, String type, string TrainingType, string ChangeCurrency = "", bool IsChangeCurrency = false, int Duration = 0, string Amount = "")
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
                Amount = Amount,
                VendorId = VendorId,
            };
            model.ChangeCurency = ChangeCurrency;
            model.IsChangeCurency = IsChangeCurrency;
            return PartialView(@"~\Views\Course\Partial\pvBookNowAB.cshtml", model);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        [CaptchaValidator(
        ErrorMessage = "Invalid input captcha.",
        RequiredMessage = "The captcha field is required.")]
        public ActionResult NewBookNowAB(BookNowModel model, bool captchaValid = true)
        {
            String Paymenturl = "";
            String country = "india";
            String City = null;

            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            PaymentModel paymentModel = new PaymentModel();
            var _pageurl = Request.UrlReferrer.ToString().TrimEnd('?');

            if (!captchaValid)
            {
                return Json(new { IsVerified = false, Type = 1 }, JsonRequestBehavior.AllowGet);
            }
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

            if (model.Country != null)
                country = model.Country;
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = model.City;
            }
            int amount = 0;
            string Currency = "";

            int pCount = 1;
            if (!string.IsNullOrEmpty(model.StudentDetail))
            {
                var st = string.IsNullOrEmpty(model.StudentDetail) ? new List<clsStudentDetails>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<clsStudentDetails>>(model.StudentDetail);
                if (st != null && st.Count > 0)
                {
                    pCount = st.Count + 1;
                }
            }

            if (!string.IsNullOrEmpty(model.Amount) && !string.IsNullOrWhiteSpace(model.Amount))
            {
                int amt = 1000;
                int.TryParse(model.Amount.Replace(",", ""), out amt);
                amount = amt * pCount;
                Currency = model.ChangeCurency;
            }
            else if (model.IsChangeCurency)
            {
                var _amt = UnitOfWork.KoenigDB.proc_GetChangeCurrency(model.CourseId, model.ChangeCurency, model.Country).FirstOrDefault();

                if (_amt != null)
                {

                    if (!string.IsNullOrEmpty(_amt.CalculatedPrice))
                    {
                        int amt = 1000;
                        int.TryParse(_amt.CalculatedPrice.Replace(",", ""), out amt);
                        amount = amt * pCount;
                        Currency = model.ChangeCurency;
                    }

                }
                else
                {
                    var Amount = UnitOfWork.KoenigDB.get_fee_cour_f_Book_Online(model.CourseId, 1, country).FirstOrDefault();
                    if (Amount != null)
                    {

                        if (!string.IsNullOrEmpty(Amount.Price))
                        {
                            int amt = 1000;
                            int.TryParse(Amount.Price.Replace(",", ""), out amt);
                            amount = amt * pCount;
                            Currency = Amount.CSymbol;
                        }


                    }

                }
            }
            else
            {
                var Amount = UnitOfWork.KoenigDB.get_fee_cour_f_Book_Online(model.CourseId, 1, country).FirstOrDefault();
                if (Amount != null)
                {

                    if (!string.IsNullOrEmpty(Amount.Price))
                    {
                        int amt = 1000;
                        int.TryParse(Amount.Price.Replace(",", ""), out amt);
                        amount = amt * pCount;
                        Currency = Amount.CSymbol;
                    }

                }
            }
            #endregion


            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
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
                    if (amount > 0)
                    {


                        if (!string.IsNullOrEmpty(model.PaymentType))
                        {
                            if (model.PaymentType == "SATV" && model.PaymentType1 == "SATV")
                            {
                                _razorpayOrder.IsStatus = false;
                            }
                            else if (model.PaymentType == "CLC" && model.PaymentType1 == "CLC")
                            {
                                _razorpayOrder.IsStatus = false;
                            }
                            else
                            {
                                if (obj.currency.ToUpper() == "INR")
                                {

                                    //if (model.IsSurcharge && model.TrainingWeekDateType == "2")
                                    //{
                                    //    obj.amount = obj.amount + (obj.amount * 20 / 100);
                                    //    obj.amount = obj.amount + (obj.amount * 18 / 100);
                                    //}
                                    //else
                                    //{
                                    //    obj.amount = obj.amount + (obj.amount * 18 / 100);
                                    //}
                                    obj.amount = obj.amount + (obj.amount * 18 / 100);
                                    string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                                    _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                                    _razorpayOrder.PaymentType = "Rozor";
                                    _razorpayOrder.name = model.Name;
                                    _razorpayOrder.email = model.Email;
                                    _razorpayOrder.phone = model.Phone;
                                    _razorpayOrder.country = model.Country;


                                }
                                else
                                {
                                    _razorpayOrder.name = model.Name;
                                    _razorpayOrder.currency = obj.currency;
                                    //if (model.IsSurcharge && model.TrainingWeekDateType == "2")
                                    //{
                                    //    _razorpayOrder.amount = ((int)obj.amount + ((int)obj.amount * 20 / 100));
                                    //}
                                    //else
                                    //{
                                    //    _razorpayOrder.amount = (int)obj.amount;
                                    //}
                                    _razorpayOrder.amount = (int)obj.amount;

                                    _razorpayOrder.country = model.Country;
                                    _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvStripPayment.cshtml", _razorpayOrder);
                                    _razorpayOrder.PaymentType = "Strip";
                                    Session["StripPyment"] = _razorpayOrder;

                                }
                            }
                        }
                        else
                        {

                            if (obj.currency.ToUpper() == "INR")
                            {
                                obj.amount = obj.amount + (obj.amount * 18 / 100);
                                string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                                _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                                _razorpayOrder.PaymentType = "Rozor";
                                _razorpayOrder.name = model.Name;
                                _razorpayOrder.email = model.Email;
                                _razorpayOrder.phone = model.Phone;
                                _razorpayOrder.country = model.Country;


                            }
                            else
                            {
                                _razorpayOrder.name = model.Name;
                                _razorpayOrder.currency = obj.currency;
                                _razorpayOrder.amount = (int)obj.amount;
                                _razorpayOrder.country = model.Country;
                                _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvStripPayment.cshtml", _razorpayOrder);
                                _razorpayOrder.PaymentType = "Strip";
                                Session["StripPyment"] = _razorpayOrder;

                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Paymenturl = ex.Message;

                }

                var Payment = "";


                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;
                var remark = "Date:-" + model.DateRange + " Booking Date " + model.TrainingSheduleDate + Payment;// + " AB Test Form Id " + Convert.ToString(model.FormId);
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
                    tblPaymentTransaction _tblPaymentTransaction = new tblPaymentTransaction();
                    _tblPaymentTransaction.EnqueryId = _result.Id;
                    _tblPaymentTransaction.KsOrderId = _razorpayOrder.receipt;
                    _tblPaymentTransaction.RazorOrStripOrderId = _razorpayOrder.id;
                    _tblPaymentTransaction.PaymentSorce = _razorpayOrder.PaymentType;
                    _tblPaymentTransaction.PaymentStatus = "Pending";
                    _tblPaymentTransaction.EmailId = model.Email;
                    UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
                    UnitOfWork.KoenigDB.SaveChanges();
                    _razorpayOrder.SId = _result.SId;
                    Session["PaymentTransaction"] = _razorpayOrder;
                    Session["PaymentTransactionId"] = _tblPaymentTransaction.Id;
                    MailUtility.send_Mail_BookNow(model, country, City, pageurl, _result.Id.GetValueOrDefault(), _result.SId);
                    TempData["Name"] = model.Name;
                    if (amount > 0)
                    {
                        if (_razorpayOrder.PaymentType == "Rozor")
                        {
                            Session["BookNow"] = model;
                            Session["Country"] = country;
                            Session["City"] = City;
                            Session["pageurl"] = pageurl;
                            _razorpayOrder.IsStatus = true;
                            return Json(_razorpayOrder);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(_razorpayOrder.StripHTMLString))// && _razorpayOrder.Paymenturl.ToLower().Contains("http"))
                            {
                                Session["BookNow"] = model;
                                Session["Country"] = country;
                                Session["City"] = City;
                                Session["pageurl"] = pageurl;
                                _razorpayOrder.IsStatus = true;
                                return Json(_razorpayOrder);
                            }
                            else
                            {
                                _razorpayOrder.IsStatus = false;
                                return Json(_razorpayOrder);
                            }
                        }
                    }
                    else
                    {

                        _razorpayOrder.IsStatus = false;
                        return Json(_razorpayOrder);

                    }
                }
                else
                {
                    _razorpayOrder.IsVerified = false;
                }

            }

            return Json(new { _razorpayOrder }, JsonRequestBehavior.AllowGet);
        }


        #endregion



        #region NewChangesCourseOptomize
        [OutputCache(Duration = 604800)]
        //[OutputCache(Duration = 604800, VaryByParam = "CourseId;country")]
        public async Task<ActionResult> ClientFeedBack(int CourseId, string country)
        {
            List<ClientFeedBack> model = new List<ClientFeedBack>();
            model = await GetfromcachCourseFeedback(CourseId, "Course", country);
            ViewBag.Country = country;
            return PartialView(@"~\Views\Widget\Feedback.cshtml", model);
        }

        [OutputCache(Duration = 604800)]
        public async Task<ActionResult> GetNewCourseFAQ(int CourseId, string country, string OfficialCoursewar, int QubitsTest, SimilarCourseModel SimilarCourseList, int RemoteLabs, string Vendor, string CourseName, int Duration, string ExamInclude, int VendorId, string ExamCode, int opt = 0, int IsAuthorized = 0)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();
            try
            {
                ICache _cache = new InMemoryCache();
                model = await _cache.GetOrSetVendor(() => CourseFAQList(CourseId, country), new { CourseFAQId = CourseId }, new TimeSpan(24, 0, 0));
                // model = await CourseFAQList(CourseId, country);
                ViewBag.faqOfficialCoursewar = OfficialCoursewar;
                ViewBag.faqQubitsTest = QubitsTest;
                ViewBag.faqSimilarCourseList = SimilarCourseList;
                ViewBag.faqRemoteLabs = RemoteLabs;
                ViewBag.faqVendor = Vendor;
                ViewBag.Duration = Duration;
                ViewBag.faqCourseName = CourseName;
                ViewBag.ExamInclude = ExamInclude;
                ViewBag.VendorId = VendorId;
                ViewBag.ExamCode = ExamCode;
                ViewBag.IsAuthorized = IsAuthorized;
                model.similarCourse = SimilarCourseList;
                model.LinkAutoFAQList = GetAutoFAQ(CourseId);
                if (model.LinkAutoFAQList == null)
                {
                    model.LinkAutoFAQList = new List<AutoFAQModelView>();
                }
            }
            catch (Exception)
            {

            }

            if (opt == 1)
            {
                return PartialView(@"~\Views\Student\pv_EnquiryCourseFAQ.cshtml", model);
            }
            else
            {
                return PartialView(@"~\Views\Course\Partial\pvCourseFAQ.cshtml", model);
            }

        }

        public List<AutoFAQModelView> GetAutoFAQ(int CourseId)
        {
            List<AutoFAQModelView> model = new List<AutoFAQModelView>();


            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",CourseId)

            }; model = Utility.clsExecuteReader<AutoFAQModelView>.ExecuteReaderList("PorcGetAutoFAQ", param);


            return model;

        }
        public async Task<CourseDetailViewModel> CourseFAQList(int CourseId, string country)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            List<Koenig.Web.Models.SEOCalendorModel> calendorList = new List<Koenig.Web.Models.SEOCalendorModel>();
            string HTMLString = "";

            string logoPath = string.Empty;

            #region New Changes
            clsEntityModel clsEntityModel = new clsEntityModel();
            var _fee = clsEntityModel.GetCourseCerFee(CourseId, 1, country);
            var _newversion = clsEntityModel.GetNewCourseVersion(CourseId);
            var faqExam = clsEntityModel.GetAutoFAQExam(CourseId);
            var faqTech = clsEntityModel.AutoFAQTech(CourseId);
            var faqBeforeAfter = clsEntityModel.GetBeforAfterFAQ(CourseId);
            string AllExamcode = string.Empty;
            int TECHID = 0;
            List<FaqQusAns> fqaList = new List<FaqQusAns>();
            if (faqTech.Count > 0)
            {
                FaqQusAns faqQusAns = new FaqQusAns();
                var _faqTech = faqTech.FirstOrDefault();
                var url = _faqTech.TechnologyUrl;
                url = string.IsNullOrEmpty(url) == true ? string.Empty : url.Replace("certification/", "").Replace("specialization/", "");
                faqQusAns.TechnologyUrl = url;
                faqQusAns.QuestionId = 1;
                faqQusAns.Question = "Which other courses do you offer in?";
                faqQusAns.Answer = _faqTech.TECHNAME;
                faqQusAns.CourseListByTech = CoustListTech(_faqTech.TECHID, country, CourseId);
                TECHID = _faqTech.TECHID;
                fqaList.Add(faqQusAns);
            }
            if (faqBeforeAfter.Count > 0)
            {
                var faq = faqBeforeAfter.FirstOrDefault();
                FaqQusAns faqQusAns = new FaqQusAns();
                faqQusAns.Question = "Which courses are recommended before/after this course?";
                faqQusAns.Answer = faq.BeforeName + " is recommended before," + faq.AfterName + " is recommended after.";
                faqQusAns.BeforeName = faq.BeforeName;
                faqQusAns.AfterName = faq.AfterName;
                faqQusAns.AfterCourseURL = faq.AfterCourseURL;
                faqQusAns.BeforeCourseURL = faq.BeforeCourseURL;
                faqQusAns.QuestionId = 2;
                fqaList.Add(faqQusAns);
            }
            if (faqExam.Count > 0)
            {
                AllExamcode = string.Join(",", faqExam.Select(x => x.Code).ToList());
                var faq = faqExam.Where(x => x.Code != null).Select(x => new { x.Code, x.ExamId }).FirstOrDefault();
                var faqExamCost = clsEntityModel.GetExamCost(country, faq.ExamId).FirstOrDefault();
                var _country = textInfo1.ToTitleCase(country);
                if (faqExamCost != null)
                {
                    var faqBeforeSymbol = clsEntityModel.GetCURRENCYSymbol(country);
                    FaqQusAns faqQusAns = new FaqQusAns();
                    faqQusAns.Question = "What is the cost of Exam (" + faq.Code + ") in " + _country + "?";
                    faqQusAns.Answer = "The cost is ";
                    faqQusAns.QuestionId = 3;
                    fqaList.Add(faqQusAns);
                    // ViewBag.Cost = faqExamCost.Cost;
                    ViewBag.Cost = faqExamCost.MRP;
                    ViewBag.Symbol = faqBeforeSymbol;
                    ViewBag.CurrencyId = faqExamCost.CurrIDForMRP;
                }
            }

            if (faqExam.Count > 0)
            {
                AllExamcode = string.Join(",", faqExam.Select(x => x.Code).ToList());
                var faq = faqExam.Where(x => x.Code != null).Select(x => new { x.Code, x.ExamId }).FirstOrDefault();
                var faqExamCost = clsEntityModel.GetExamCost(country, faq.ExamId).FirstOrDefault();
                var _country = textInfo1.ToTitleCase(country);
                if (faqExamCost != null)
                {
                    var faqBeforeSymbol = clsEntityModel.GetCURRENCYSymbol(country);
                    FaqQusAns faqQusAns = new FaqQusAns();
                    faqQusAns.Question = "Does the course fee include the examination fee as well? ";
                    faqQusAns.Answer = "Fee can be included at an extra cost of " + faq.Code + ", current fee as per exam MRP & country.";
                    faqQusAns.QuestionId = 4;
                    fqaList.Add(faqQusAns);
                    // ViewBag.Cost = faqExamCost.Cost;
                    ViewBag.Cost = faqExamCost.MRP;
                    ViewBag.Symbol = faqBeforeSymbol;
                    ViewBag.CurrencyId = faqExamCost.CurrIDForMRP;
                }
            }

            //var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Select(x => new { Name = x.csymbol }).ToList();
            //var Currency = string.IsNullOrEmpty(vm.Online_fee) == true ? "" : vm.Online_fee.Split(' ').FirstOrDefault();
            #endregion

            model = new CourseDetailViewModel()
            {

                AllExamCode = AllExamcode,
                TECHID = TECHID,
                AutoFQAList = fqaList,
                CourseId = CourseId,
                country = country,
                FaqQusAnsList = UnitOfWork.KoenigDB.GetFAQByCourseId(CourseId).Select(q => new FaqQusAns()
                {
                    CourseId = q.CourseId,
                    QuestionId = q.QuestionId,
                    Question = q.Question,
                    Answer = q.Answer
                }).ToList(),



            };
            return model;

        }
        //[OutputCache(Duration = 604800)]
        public async Task<ActionResult> GetGroupTrainingDate(int courseId, string BaseOnline_GT_fee, string BaseILO_Fee_1On1, string country, int VendorId, int stDuration, bool FlagFeeFromSS3, string Online_GT_fee, string Online_1_On_1_fee, string PSFeeAsPerFormula, string Cname, string MetaDescription, string CurrencyId, string ExamInclude, string ViewName, bool IsFourHoursShow, string FlexiSampleUrl, string OfficialCoursewar, decimal UltrComrt)
        {
            string region = "";
            if (TempData["Region"] != null)
            {
                region = Convert.ToString(TempData["Region"]);
                TempData["Region"] = region;
            }
            string Show_domestic_or_international = "";
            ViewBag.CourseId = courseId;
            ViewBag.country = country;
            ViewBag.VendorId = VendorId;
            ViewBag.stDuration = stDuration;
            ViewBag.FlagFeeFromSS3 = FlagFeeFromSS3;
            ViewBag.Online_GT_fee = Online_GT_fee;
            ViewBag.Online_1_On_1_fee = Online_1_On_1_fee;
            ViewBag.PSFeeAsPerFormula = PSFeeAsPerFormula;
            ViewBag.BaseOnline_GT_fee = BaseOnline_GT_fee;
            ViewBag.BaseILO_Fee_1On1 = BaseILO_Fee_1On1;
            ViewBag.Course_Name = Cname;
            ViewBag.Meta_Description = MetaDescription;
            ViewBag.CurrencyId = CurrencyId;
            ViewBag.ExamInclude = ExamInclude;
            ViewBag.IsFourHoursShow = IsFourHoursShow;
            ViewBag.FlexiSampleUrl = FlexiSampleUrl;
            ViewBag.OfficialCoursewar = OfficialCoursewar;
            ViewBag.UltrComrt = UltrComrt;
            if (TempData["DomInt"] != null)
            {
                Show_domestic_or_international = Convert.ToString(TempData["DomInt"]);
                TempData["DomInt"] = Show_domestic_or_international;
            }

            List<GroupTrainingAssignmentModel> model = new List<GroupTrainingAssignmentModel>();
            model = await GetGroupTrainingAssignmentDatev1(courseId, country, region);

            //System.Data.SqlClient.SqlParameter[] param2 = {
            //            new System.Data.SqlClient.SqlParameter("@CourseId",courseId),

            //};
            // var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingListAssignmentModel>.ExecuteReaderList("proc_CheckAMOAlerts", param2);

            //bool MO_Alerts = false;
            //if (assignmentlist_SheduleDate != null && assignmentlist_SheduleDate.Count > 0)
            //{
            //    ViewBag.MO_Alerts = true;
            //    MO_Alerts = true;
            //}
            //else
            //{
            //    ViewBag.MO_Alerts = false;
            //    MO_Alerts = false;
            //}

            //if ((model == null || model.Count == 0) && MO_Alerts == false && country.ToLower() == "india")
            //{
            //    ViewBag.Online_GT_fee = Online_1_On_1_fee;
            //    ViewBag.BaseOnline_GT_fee = BaseILO_Fee_1On1;
            //}
            //else if (!model.Where(x => x.SCStatus == "NotTentative").Any() && !model.Where(x => x.SCStatus == "Tentative").Any() && MO_Alerts == false && country.ToLower() == "india")
            //{
            //    ViewBag.Online_GT_fee = Online_1_On_1_fee;
            //    ViewBag.BaseOnline_GT_fee = BaseILO_Fee_1On1;
            //}
            //if ((model == null || model.Count == 0) && country.ToLower() == "india")
            //{
            //    ViewBag.Online_GT_fee = Online_1_On_1_fee;
            //    ViewBag.BaseOnline_GT_fee = BaseILO_Fee_1On1;
            //}
            //else if (!model.Where(x => x.SCStatus == "NotTentative").Any() && !model.Where(x => x.SCStatus == "Tentative").Any() && MO_Alerts == false && country.ToLower() == "india")
            //else if ((!model.Where(x => x.SCStatus == "NotTentative").Any() && !model.Where(x => x.SCStatus == "Tentative").Any()) && country.ToLower() == "india")
            //{
            //    ViewBag.Online_GT_fee = Online_1_On_1_fee;
            //    ViewBag.BaseOnline_GT_fee = BaseILO_Fee_1On1;
            //}

            //
            //return PartialView(@"~\Views\Course\Partial\pv_GroupTrainingAssignmentAB.cshtml", model);

            return PartialView(@"~\Views\Course\Partial\" + ViewName, model);
        }
        public async Task<List<GroupTrainingAssignmentModel>> GetGroupTrainingAssignmentDatev1(int CourseId, string country, string region)
        {
            List<GroupTrainingAssignmentModel> GroupTrainingAssignment = new List<GroupTrainingAssignmentModel>();


            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@CId",CourseId),
                         new System.Data.SqlClient.SqlParameter("@Country",country),
            };

            var assignmentlist = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetGroupTrainingAssignment_V1", param);
            if (assignmentlist != null && assignmentlist.Count() > 0)
            {

                ////var _assignmentlist = assignmentlist.Where(x => x.Location != "Online").ToList().Select(x => new GroupTrainingAssignmentModel
                //{

                //    TrainerBatchId = x.TrainerBatchId,
                //    StartDate = x.StartDate,
                //    EndDate = x.EndDate,
                //    StartTime = x.StartTime,
                //    EndTime = x.EndTime,
                //    ToatlHour = x.ToatlHour,
                //    TimeZone = x.TimeZone,
                //    Mode = x.Mode,
                //    Location = "Online",
                //    SCStatus = "NotTentative",

                //}).ToList();


                GroupTrainingAssignment = assignmentlist.Select(x => new GroupTrainingAssignmentModel
                {

                    TrainerBatchId = x.TrainerBatchId,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    ToatlHour = x.ToatlHour,
                    TimeZone = x.TimeZone,
                    Mode = x.Mode,
                    Location = x.Location,
                    SCStatus = "NotTentative",
                    TotalStudentCount = x.TotalStudentCount

                }).ToList();

                //  GroupTrainingAssignment.AddRange(_assignmentlist);



            }

            System.Data.SqlClient.SqlParameter[] paramIlt = {
                        new System.Data.SqlClient.SqlParameter("@CId",CourseId),
                         new System.Data.SqlClient.SqlParameter("@Country",country),
            };
            var assignmentlistilt = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetGroupTrainingAssignmentILT_V1", paramIlt);

            if (assignmentlistilt != null && assignmentlistilt.Count > 0)
            {
                var _assignmentlist = assignmentlistilt.ToList().Select(x => new GroupTrainingAssignmentModel
                {

                    TrainerBatchId = x.TrainerBatchId,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    ToatlHour = x.ToatlHour,
                    TimeZone = x.TimeZone,
                    Mode = x.Mode,
                    Location = x.Location,
                    SCStatus = "NotTentative",
                    TotalStudentCount = x.TotalStudentCount

                }).ToList();

                GroupTrainingAssignment.AddRange(_assignmentlist);
            }

            System.Data.SqlClient.SqlParameter[] param1 = {
                        new System.Data.SqlClient.SqlParameter("@CId",CourseId),
                         new System.Data.SqlClient.SqlParameter("@Country",country),
            };
            var assignmentlist_Tentative = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetGroupTrainingAssignment_Tentative_V1", param1);
            if (assignmentlist_Tentative != null && assignmentlist_Tentative.Count() > 0)
            {
                if (GroupTrainingAssignment == null)
                {
                    GroupTrainingAssignment = new List<GroupTrainingAssignmentModel>();

                }

                if (assignmentlist_Tentative != null)
                {

                    var GroupTrainingAssignment_Ten = assignmentlist_Tentative.Select(x => new GroupTrainingAssignmentModel
                    {

                        TrainerBatchId = x.TrainerBatchId,
                        StartDate = x.StartDate,
                        EndDate = x.EndDate,
                        StartTime = x.StartTime,
                        EndTime = x.EndTime,
                        ToatlHour = x.ToatlHour,
                        TimeZone = x.TimeZone,
                        SCStatus = "Tentative",
                        Mode = "2",
                        Location = "Online",

                    }).ToList();



                    GroupTrainingAssignment.AddRange(GroupTrainingAssignment_Ten);
                }
            }


            System.Data.SqlClient.SqlParameter[] param2 = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",CourseId),
                        new System.Data.SqlClient.SqlParameter("@Country",country),
                        new System.Data.SqlClient.SqlParameter("@region",region)
            };


            //var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV1", param2);

            //var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV5", param2);
            var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV8", param2);
            if (assignmentlist_SheduleDate != null)
            {
                //var _GroupTrainingList = GroupTrainingAssignment.Select(x => x.Month).ToList();

                ////if (country.ToLower() == "india")
                ////{
                //var GTRDate = assignmentlist_SheduleDate.Where(x => x.SCStatus == "GTR" && !_GroupTrainingList.Contains(x.Month)).ToList();
                //// var GTRDate = assignmentlist_SheduleDate.Where(x => x.SCStatus == "GTR").ToList();
                //if (GTRDate != null && GTRDate.Count > 0)
                //{
                //    var _GTRDate = GTRDate.Select(x => new GroupTrainingAssignmentModel
                //    {

                //        TrainerBatchId = x.TrainerBatchId,
                //        StartDate = x.StartDate,
                //        EndDate = x.EndDate,
                //        //StartTime = "09:00 AM",
                //        //EndTime = "05:00 PM",
                //        StartTime = x.StartTime,
                //        EndTime = x.EndTime,
                //        ToatlHour = "08",
                //        TimeZone = x.TimeZone,
                //        SCStatus = "NotTentative",
                //        IsGTR = x.IsGTR,
                //        IsReseller = x.IsReseller,
                //        Mode = "2",
                //        Location = "Online"

                //    }).ToList();
                //    GroupTrainingAssignment.AddRange(_GTRDate);
                //}
                //  }
                var ScheduleDate = new GroupTrainingAssignmentModel()
                {
                    TrainerBatchId = 0,
                    SCStatus = "ScheduleDate",
                    GroupTrainingList = assignmentlist_SheduleDate.Select(x => new GroupTrainingListAssignmentModel
                    {
                        TrainerBatchId = x.TrainerBatchId,
                        StartDate = x.StartDate,
                        EndDate = x.EndDate,
                        StartTime = x.StartTime,
                        EndTime = x.EndTime,
                        ToatlHour = x.ToatlHour,
                        TimeZone = x.TimeZone,
                        Mode = "2",
                        Location = "Online",

                    }).ToList()//.Where(x => x.SCStatus != "GTR").ToList()
                };
                GroupTrainingAssignment.Add(ScheduleDate);
            }

            return GroupTrainingAssignment;

        }
        public async Task<ActionResult> GetScheduleDateValuedClients(int CourseId, string country)
        {
            List<GroupTrainingAssignmentModel> model = new List<GroupTrainingAssignmentModel>();
            ViewBag.country = country;
            model = await GetGroupTrainingAssignmentDatev1(CourseId, country, "Delhi");
            return PartialView(@"~\Views\Home\Partial\pvCourseDate.cshtml", model);
        }


        // [OutputCache(Duration = 6000, VaryByParam = "CourseId,VendorId")]
        [OutputCache(Duration = 604800)]
        public async Task<ActionResult> GetCoursesAssociatedTech(int CourseId, int VendorId)
        {
            List<CoursesAssociatedTechModel> model = new List<CoursesAssociatedTechModel>();
            model = await GetCoursesAssociatedTechList(CourseId, VendorId);
            return PartialView(@"~\Views\Course\Partial\pv_CoursesAssociatedTech.cshtml", model);
        }
        public async Task<List<CoursesAssociatedTechModel>> GetCoursesAssociatedTechList(int CourseId, int VendorId)
        {
            List<CoursesAssociatedTechModel> CoursesAssociatedTech = new List<CoursesAssociatedTechModel>();
            SqlParameter[] param = {
                        new SqlParameter("@CId",CourseId),
                         new SqlParameter("@VId",VendorId),
            };
            CoursesAssociatedTech = clsExecuteReader<CoursesAssociatedTechModel>.ExecuteReaderList("CoursesAssociatedTech_V1", param);

            if (CoursesAssociatedTech == null)
            {
                CoursesAssociatedTech = new List<CoursesAssociatedTechModel>();

            }
            return CoursesAssociatedTech;

        }

        [HttpPost]
        //[Compress]
        // [OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        public ActionResult GetvaluedclientsButtomEnquery(string Country)
        {
            //CourseDetailViewModel model = new CourseDetailViewModel();
            ButtomEnquireModel model = new ButtomEnquireModel();
            string HTMLString = "";
            //model.enquireModel = new EnquireModel();
            model.Country = Country;
            HTMLString = renderPartialViewtostring(@"~\Views\Home\Partial\ValuedClientsButtomEnquery.cshtml", model);
            return Json(new { HTMLString }, JsonRequestBehavior.AllowGet);

        }
        public ActionResult GetPaperSet(string c_id, string no)
        {
            string PaperSet = "";
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://api.koenig-solutions.com:8182");
                string url = string.Concat("/api/qubits/get_random_qubit_question?c_id=", c_id, "&no=", no);// " / api/CourseApi/GetCourseDetail?courseUrl=microsoft-azure-administrator-training&country=india&region=delhi";
                HttpResponseMessage responseMessage = client.GetAsync(url).GetAwaiter().GetResult();
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    PaperSet = Newtonsoft.Json.JsonConvert.DeserializeObject<string>(responseData);
                }
            }
            catch (Exception ex)
            {
                PaperSet = "0";


            }
            return Json(PaperSet, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Prep

        [HttpGet]
        public ActionResult GroupTrainigBuyNowPrep(int courseId, String country, String type, string TrainingType, string ChangeCurrency = "", bool IsChangeCurrency = false, int Duration = 0, string Amount = "")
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
                Amount = Amount,
                VendorId = VendorId,
            };


            model.ChangeCurency = ChangeCurrency;
            model.IsChangeCurency = IsChangeCurrency;


            return PartialView(@"~\Views\Course\Partial\pvGroupTrainigBuyNowPrep.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GroupTrainigBuyNowPrep(GroupTrainingBuyNowModel model)
        {
            String Paymenturl = "";
            String country = "india";
            String City = null;
            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            PaymentModel paymentModel = new PaymentModel();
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

            if (model.Country != null)
                country = model.Country;
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = model.City;
            }
            int amount = 0;
            string Currency = "";

            if (!string.IsNullOrEmpty(model.Amount) && !string.IsNullOrWhiteSpace(model.Amount))
            {
                int amt = 0;
                int.TryParse(model.Amount.Replace(",", ""), out amt);
                amount = amt;
                Currency = model.ChangeCurency;
            }
            #endregion


            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
            this.ModelState.Remove("DateRange");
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
                    if (amount > 0)
                    {


                        if (obj.currency.ToUpper() == "INR")
                        {
                            obj.amount = obj.amount + (obj.amount * 18 / 100);
                            string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                            _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                            _razorpayOrder.PaymentType = "Rozor";
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.email = model.Email;
                            _razorpayOrder.IsStatus = true;
                            _razorpayOrder.phone = model.Phone;
                            _razorpayOrder.country = model.Country;
                        }
                        else
                        {
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.currency = obj.currency;
                            _razorpayOrder.amount = (int)obj.amount;
                            _razorpayOrder.country = model.Country;
                            _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvStripPayment.cshtml", _razorpayOrder);
                            _razorpayOrder.PaymentType = "Strip";
                            Session["StripPyment"] = _razorpayOrder;
                            _razorpayOrder.IsStatus = true;

                        }
                    }
                }
                catch (Exception ex)
                {
                    _razorpayOrder.message = ex.Message;

                }


                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                string remark = "";

                remark = "Date:-" + model.DateRange;



                var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, country, pageurl, City, remark, VendorId, null, model.CourseId, model.CountryId, model.CityId, false, IP, (MacIp + "_AR"), model.FormId);
                if (_result.IsVerified)
                {
                    tblPaymentTransaction _tblPaymentTransaction = new tblPaymentTransaction();
                    try
                    {

                        _tblPaymentTransaction.EnqueryId = _result.Id;
                        _tblPaymentTransaction.KsOrderId = _razorpayOrder.receipt;
                        _tblPaymentTransaction.RazorOrStripOrderId = _razorpayOrder.id;
                        _tblPaymentTransaction.PaymentSorce = _razorpayOrder.PaymentType;
                        _tblPaymentTransaction.PaymentStatus = "Pending";
                        _tblPaymentTransaction.EmailId = model.Email;
                        UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
                        UnitOfWork.KoenigDB.SaveChanges();

                    }
                    catch (Exception ex)
                    {

                        var ss = ex;
                    }
                    _razorpayOrder.SId = _result.SId;
                    Session["PaymentTransaction"] = _razorpayOrder;
                    Session["PaymentTransactionId"] = _tblPaymentTransaction.Id;
                    TempData["Name"] = model.Name;
                    Session["Schedule"] = model;
                    Session["country"] = country;
                    Session["City"] = City;
                    Session["pageurl"] = pageurl;
                    pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
                    MailUtility.send_Mail_GroupTrainingBookNowPrep(model, country, City, pageurl, _result.Id.GetValueOrDefault());

                    TempData["Name"] = model.Name;
                    if (amount > 0)
                    {

                        if (_razorpayOrder.PaymentType == "Rozor")
                        {
                            _razorpayOrder.IsStatus = true;
                            return Json(_razorpayOrder);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(_razorpayOrder.StripHTMLString))//.Paymenturl.ToLower().Contains("http"))
                            {

                                _razorpayOrder.IsStatus = true;
                                return Json(_razorpayOrder);
                            }
                            else
                            {
                                _razorpayOrder.IsStatus = false;
                                return Json(_razorpayOrder);
                            }
                        }

                    }
                    else
                    {

                        _razorpayOrder.IsStatus = false;
                        return Json(_razorpayOrder);

                    }
                }
                else
                {
                    _razorpayOrder.IsVerified = false;
                }
            }

            return Json(_razorpayOrder);

        }
        #endregion


        #region All GTR Date

        public ActionResult GetGTRDate(int AssignmentId, string country)
        {
            List<GroupTrainingAssignmentModel> GroupTrainingAssignment = new List<GroupTrainingAssignmentModel>();


            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@AssignmentId",AssignmentId),
                         new System.Data.SqlClient.SqlParameter("@Country",country),
            };

            var assignmentlist = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetAllGroupTrainingAssignment", param);
            if (assignmentlist != null && assignmentlist.Count() > 0)
            {
                GroupTrainingAssignment = assignmentlist.Select(x => new GroupTrainingAssignmentModel
                {

                    TrainerBatchId = x.TrainerBatchId,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    ToatlHour = x.ToatlHour,
                    TimeZone = x.TimeZone,
                    SCStatus = "NotTentative",

                }).ToList();

            }
            return PartialView(@"~\Views\Course\Partial\pv_TrainingAssignmentDate.cshtml", GroupTrainingAssignment);

        }
        public ActionResult GetCostudent(int Id)
        {
            List<CostudentModel> costudentModels = new List<CostudentModel>();


            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Id",Id),
            };

            var assignmentlist = Utility.clsExecuteReader<CostudentModel>.ExecuteReaderList("Proc_GetCostudent", param);
            if (assignmentlist != null && assignmentlist.Count() > 0)
            {
                costudentModels = assignmentlist.Select(x => new CostudentModel
                {

                    TrainerBatchId = x.TrainerBatchId,
                    StdId = x.StdId,
                    Country = x.Country,
                    StudentName = x.StudentName,
                    Email = x.Email

                }).ToList();

            }
            return PartialView(@"~\Views\Course\Partial\pv_Co_Student.cshtml", costudentModels);

        }
        //[OutputCache(Duration = 5000000)]
        public async Task<ActionResult> GetYoutubeView()
        {
            return PartialView("_pvyoutube");
        }
        public ActionResult AddRemoveLike(string Name, int Id)
        {
            List<LiveVrtuaClassRoomModel> costudentModels = new List<LiveVrtuaClassRoomModel>();
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@IconName",Name),
                           new System.Data.SqlClient.SqlParameter("@IPAddres",IP),
                                    new System.Data.SqlClient.SqlParameter("@IconId",Id),
            };
            var obj = Utility.clsExecuteReader<LiveVrtuaClassRoomModel>.ExecuteReader("AddremoveLiveVrtuaClassRoomLike", param);
            if (Session["LikeId" + Id.ToString()] == null)
            {
                Session["LikeId" + Id.ToString()] = true;
            }
            else if (Convert.ToBoolean(Session["LikeId" + Id.ToString()]) == false)
            {
                Session["LikeId" + Id.ToString()] = true;
            }
            else
            {
                Session["LikeId" + Id.ToString()] = false;
            }

            return Json(obj, JsonRequestBehavior.AllowGet);

        }
        #endregion


      


        [HttpPost]
        public JsonResult BookMySeat(int enquiryId, string currency, string amount, bool isPaymentEmployer, string employerAmount, string remark, int studentId, int duration)
        {
            SqlDataAccessLayer ob = new SqlDataAccessLayer();
            string query = "Select * from Enquiry where ID=" + enquiryId;
            var details = ob.ExecuteReader(CommandType.Text, query);
            if (details != null)
            {
                var enquiryDetails = details.MapToSingle<Enquiry>();
                GroupTrainingBuyNowModel model = new GroupTrainingBuyNowModel();
                model.ChangeCurency = currency;
                model.Amount = amount;
                model.IsPaymentEmployer = isPaymentEmployer;
                model.PaymentEmployerAmount = employerAmount;
                model.Name = enquiryDetails.name;
                model.City = enquiryDetails.CityName;
                model.Country = enquiryDetails.countryid;
                model.CountryId = enquiryDetails.Country_ID ?? 0;
                model.CourseId = enquiryDetails.CId ?? 0;
                model.CourseName = enquiryDetails.coursename;
                model.Phone = enquiryDetails.phone;
                model.Email = enquiryDetails.emailid;
                model.IsChangeCurency = false;
                model.VendorId = enquiryDetails.VendorId ?? 0;
                model.Remark = enquiryDetails.remarks + remark;
                model.Duration = duration;
                //string pattern = @"Date:-.*?Remaining will be paid later";	
                //model.Remark = Regex.Replace(model.Remark, pattern, "");	
                model.DateRange = remark;
                var result = GroupTrainingBuyNow(model, true, enquiryDetails.ID, studentId);
                return Json(result);
            }
            return Json(ob);

        }
    }
}
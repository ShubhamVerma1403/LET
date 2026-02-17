using Koenig.AppService;
using Koenig.Web.Mapping;
using Koenig.Web.Models;
//using Koenig.Web.Models;
//using Koenig.Web.Security;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.Mail;
using System.Text;
using Koenig.Web.Helpers;
using CaptchaMvc.HtmlHelpers;
using System.Web.UI;
using Koenig.Dal;
using Koenig.Data;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using iTextSharp.text;
using System.Globalization;
using System.Net;
using System.Web.Script.Serialization;
using Newtonsoft.Json.Linq;
using Koenig.Web.Filter;
using System.Web;
using reCAPTCHA.MVC;
using Koenig.Web.Utility;
using Stripe;
using System.Data.SqlClient;
using System.Net.Http;
using System.Data;
using System.Configuration;
using Koenig.Web.RepositoryModel;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Koenig.Web.Controllers
{
    public class HomeController : BaseController
    {
        #region Dependency

        [Dependency]
        public ICourseService CourseService { get; set; }
        [Dependency]
        public ISsTable2Service SsTable2Service { get; set; }

        #endregion Dependency

        string MacIp = "";
        string IP = "";

        public HomeController()
        {
            MacIp = SelectHelper.GetMacAddress();
            IP = SelectHelper.GetIP();
        }

        // GET: Home
        #region Old Code widoutsocialmedia
        //public ActionResult Index(String country)
        //{
        //    //country = "canada";

        //    if (country == null)
        //    {
        //        country = SelectHelper.GetCountryName().ToLower();
        //    }
        //    if (country == null)
        //        country = "india";
        //    if (new string[] { "bangladesh", "bhutan", "burma (myanmar)", "burma", "sri lanka", "nepal", "myanmar", "india" }.Contains(country.ToLower()))
        //    {
        //        country = "india";
        //    }

        //    country = country.Replace("%20", " ");

        //    if (country.ToLower() == "uk")
        //        country = "united kingdom";
        //    else if (country.ToLower() == "nz")
        //        country = "new zealand";
        //    else if (country.ToLower() == "us")
        //        country = "united states";
        //    else if (country.ToLower() == "usa")
        //        country = "united states";

        //    ViewBag.country = country;

        //    return View();
        //}

        public async Task<ActionResult> Index(String country, string code, string error, string success)
        {

            //country = "canada";
            Session["THXCountryName"] = "";
            if (country == null)
            {
                country = await SelectHelper.GetCountryNameAsync();
                //  country = SelectHelper.GetCountryName().ToLower();
            }

            Session["THXCountryName"] = country;

            if (country == null)
                country = "india";
            //if (new string[] { "bangladesh", "bhutan", "burma (myanmar)", "burma", "sri lanka", "nepal", "myanmar", "india" }.Contains(country.ToLower()))
            //{
            //    country = "india";
            //}

            country = country.Replace("%20", " ");

            if (code != null)
            {
                SelectHelper.GetLinkedInToken(code);
                var Linkden = SelectHelper.GetPersonDetails();
                ViewBag.LinkdenName = Linkden.Name;
                ViewBag.LinkdenEmail = Linkden.Email;
            }
            else if (error != null)
            {

            }
            else if (success != null)
            {

            }


            if (country.ToLower() == "uk")
                country = "united kingdom";
            else if (country.ToLower() == "nz")

                country = "new zealand";
            else if (country.ToLower() == "us")
                country = "united states";
            else if (country.ToLower() == "usa")
                country = "united states";

            ViewBag.country = country;
            ViewBag.Continent = SelectHelper.GetContinentName(country);
            ViewBag.FourEyes = SelectHelper.GetFourEyes(country);
            //if (DateTime.Now.Hour % 2 == 0)
            //{
            //    return View("Index2");

            //}
            //else
            //{
            //    return View("Index");
            //}
            return View("Index");



        }
        // [OutputCache(Duration = 604800, VaryByParam = "country;Continent,FourEyes")]
        public async Task<ActionResult> getHomeDetail(string country, string Continent, bool FourEyes)
        {
            ViewBag.country = country;
            ViewBag.Continent = Continent;
            ViewBag.FourEyes = FourEyes;
            return PartialView("pv_Index");
        }

        #endregion

        //[HttpGet]
        //[ChildActionOnly]

        //[OutputCache(Duration = 8000, VaryByParam = "PartialTopCourse")]

        #region oldCode
        //[AjaxChildActionOnly]
        //[OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        //public ActionResult PartialTopCourse()
        //{
        //    // var vm = CourseService.GetTopCourse();
        //    //List<CourseViewModel> model = UnitOfWork.KoenigDB.GetTopCourseList().Select(x => new CourseViewModel()
        //    //{
        //    //    CId = x.CId,
        //    //    CCode = x.CCode,
        //    //    CName = x.CName,
        //    //    CourseURL = x.CourseURL.Replace(".aspx", "")
        //    //}).ToList();

        //    //var InClause = new int[] { 2524, 235, 8157, 2685, 742, 3964, 8507, 899, 711, 31, 898, 3963, 4094, 7151, 6106, 6117, 549, 55, 1526, 9116 };
        //    ////Last var InClause = new int[] { 2524, 235, 8157, 2685, 742, 3964, 8507, 899, 711, 31, 898, 3963, 4094, 7151, 6106, 6117, 549, 55, 1526, 9051 };
        //    List<CourseViewModel> model = (from c in UnitOfWork.CourseMasterDB.MST_Course
        //                                       //  where InClause.Contains(c.CId)
        //                                   orderby c.Frequency descending
        //                                   select new CourseViewModel
        //                                   {
        //                                       CId = c.CId,
        //                                       CCode = c.CCode,
        //                                       CName = c.CName,
        //                                       CourseURL = c.CourseURL.Replace(".aspx", "")
        //                                   }
        //        //).Take(20).AsQueryable().ToList();
        //        ).Take(20).AsQueryable().ToList();
        //    return PartialView(@"~\Views\Home\Partial\_TopCourse.cshtml", model);
        //}
        #endregion
        // [ChildActionOnly]
        [OutputCache(Duration = 6000)]
        [Compress]
        public ActionResult PartialTopCourse()
        {
            CachedFaqRepository _cache = new CachedFaqRepository();
            List<CourseViewModel> model = new List<CourseViewModel>();
            model = _cache.GetOrSetCourse(() => FnCours());
            return PartialView(@"~\Views\Home\Partial\_TopCourse.cshtml", model);

            // return PartialView(@"~\Views\Home\Partial\_TopCourse.cshtml");
        }

        public JsonResult PartialTopTempCourse()
        {

            List<CourseViewModel> model = new List<CourseViewModel>();
            model = FnCours();
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [NonAction]
        public List<CourseViewModel> FnCours()
        {
            List<CourseViewModel> model = (from c in UnitOfWork.CourseMasterDB.MST_Course
                                           orderby c.Frequency descending
                                           select new CourseViewModel
                                           {
                                               CId = c.CId,
                                               CCode = c.CCode,
                                               CName = c.CName,
                                               CourseURL = c.CourseURL.Replace(".aspx", ""),
                                               Frequency = c.Frequency
                                           }

               ).Take(20).AsQueryable().ToList();
            return model;
        }

        // [HttpGet]
        // [ChildActionOnly]
        // [OutputCache(Duration = 8000, VaryByParam = "PartialTopTechnology")]

        #region OldCode
        //[AjaxChildActionOnly]
        //[OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        //public ActionResult PartialTopTechnology()
        //{
        //    List<TechnologyViewModel> model = UnitOfWork.KoenigDB.GetTechnologyList().Select(x => new TechnologyViewModel()
        //    {
        //        Id = x.Id,
        //        Name = x.TechnologyName,
        //        TechnologyUrl = x.CUrl
        //    }).ToList();

        //    return PartialView(@"~\Views\Home\Partial\_TopTechnology.cshtml", model.ToList());
        //}
        #endregion

        public ActionResult PartialTopTechnology()
        {
            CachedFaqRepository _cache = new CachedFaqRepository();
            List<TechnologyViewModel> model = new List<TechnologyViewModel>();
            model = _cache.GetOrSetTech(() => FnTechnology());
            return PartialView(@"~\Views\Home\Partial\_TopTechnology.cshtml", model.ToList());
        }

        public ActionResult PartialTopTempTechnology()
        {
            CachedFaqRepository _cache = new CachedFaqRepository();
            List<TechnologyViewModel> model = new List<TechnologyViewModel>();
            model = FnTechnology();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        [NonAction]
        public List<TechnologyViewModel> FnTechnologyAsync()
        {
            List<TechnologyViewModel> model = UnitOfWork.KoenigDB.GetTechnologyList().Select(x => new TechnologyViewModel()
            {
                Id = x.Id,
                Name = x.TechnologyName,
                TechnologyUrl = x.CUrl,
                Frequency = x.Frequency ?? 0
            }).ToList();
            return model;
        }
        [NonAction]
        public List<TechnologyViewModel> FnTechnology()
        {
            List<TechnologyViewModel> model = UnitOfWork.KoenigDB.GetTechnologyList().Select(x => new TechnologyViewModel()
            {
                Id = x.Id,
                Name = x.TechnologyName,
                TechnologyUrl = x.CUrl,
                Frequency = x.Frequency ?? 0
            }).ToList();
            return model;
        }

        #region OldCode
        //[AjaxChildActionOnly]
        //[OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        //public ActionResult PartialTopVendor()
        //{

        //    // var InClause = new int[] { 19, 1, 32, 2, 39, 8, 3, 5, 4, 25, 89, 38, 12, 17, 46, 64, 90, 22, 55, 29 };

        //    List<VendorViewModel> model = (from v in UnitOfWork.CourseMasterDB.MST_VENDOR
        //                                   join vc in UnitOfWork.CourseMasterDB.MST_CATEGOTY_LIST
        //                                on v.VId equals vc.VendorId
        //                                   where vc.TechId == 0 && v.IsActive == true && v.VId != 57 && vc.IsActive == true
        //                                   && v.IsAuthorised != 2

        //                                   //&& v.frequency > 0
        //                                   && vc.Id != 322
        //                                   //&& InClause.Contains(v.VId)

        //                                   orderby v.frequency descending
        //                                   select new VendorViewModel
        //                                   {
        //                                       Url = vc.CUrl,
        //                                       VId = v.VId,
        //                                       VName = v.VName
        //                                       //  }).AsQueryable().ToList();
        //                                   }).Take(35).AsQueryable().ToList();



        //    // List<VendorViewModel> model = Utility.clsExecuteReader<VendorViewModel>.ExecuteReaderList("proc_GetTopVendor", null);
        //    return PartialView(@"~\Views\Home\Partial\_TopVendor.cshtml", model.ToList());
        //}
        #endregion
        //[ChildActionOnly]
        [OutputCache(Duration = 6000)]
        [Compress]
        public ActionResult PartialTopVendor()
        {
            List<VendorViewModel> model = new List<VendorViewModel>();
            CachedFaqRepository _cache = new CachedFaqRepository();
            model = _cache.GetOrSetVendor(() => FnTopVendor());
            return PartialView(@"~\Views\Home\Partial\_TopVendor.cshtml", model.ToList());

            // return PartialView(@"~\Views\Home\Partial\_TopVendor.cshtml");
        }


        public JsonResult PartialTempTopVendor()
        {
            List<VendorViewModel> model = new List<VendorViewModel>();
            CachedFaqRepository _cache = new CachedFaqRepository();
            model = FnTopVendor();
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [NonAction]
        public List<VendorViewModel> FnTopVendor()
        {
            List<VendorViewModel> model = (from v in UnitOfWork.CourseMasterDB.MST_VENDOR
                                           join vc in UnitOfWork.CourseMasterDB.MST_CATEGOTY_LIST
                                        on v.VId equals vc.VendorId
                                           where vc.TechId == 0 && v.IsActive == true && v.VId != 57 && vc.IsActive == true
                                           && v.IsAuthorised != 2
                                           && vc.Id != 322
                                           orderby v.frequency descending
                                           select new VendorViewModel
                                           {
                                               Url = vc.CUrl,
                                               VId = v.VId,
                                               VName = v.VName,
                                               frequency = v.frequency
                                           }).Take(35).AsQueryable().ToList();
            return model;
        }

        [NonAction]
        public async Task<List<VendorViewModel>> FnTopVendor_V1Async()
        {
            List<VendorViewModel> model = (from v in UnitOfWork.CourseMasterDB.MST_VENDOR
                                           join vc in UnitOfWork.CourseMasterDB.MST_CATEGOTY_LIST
                                        on v.VId equals vc.VendorId
                                           where vc.TechId == 0 && v.IsActive == true && v.VId != 57 && vc.IsActive == true
                                           && v.IsAuthorised != 2
                                           && vc.Id != 322
                                           orderby v.frequency descending
                                           select new VendorViewModel
                                           {
                                               Url = vc.CUrl,
                                               VId = v.VId,
                                               VName = v.VName,
                                               frequency = v.frequency
                                           }).Take(35).AsQueryable().ToList();
            return model;
        }
        [NonAction]
        public async Task<List<TechnologyViewModel>> FnTechnology_V1()
        {
            List<TechnologyViewModel> model = UnitOfWork.KoenigDB.GetTechnologyList().Take(20).Select(x => new TechnologyViewModel()
            {
                Id = x.Id,
                Name = x.TechnologyName,
                TechnologyUrl = x.CUrl,
                Frequency = x.Frequency ?? 0
            }).ToList();
            return model;
        }
        [NonAction]
        public async Task<List<CourseViewModel>> FnCours_V1()
        {


            List<CourseViewModel> model = (from c in UnitOfWork.CourseMasterDB.MST_Course
                                           orderby c.Frequency descending
                                           select new CourseViewModel
                                           {
                                               CId = c.CId,
                                               CCode = c.CCode,
                                               CName = c.CName,
                                               CourseURL = c.CourseURL.Replace(".aspx", ""),
                                               Frequency = c.Frequency
                                           }

               ).Take(20).AsQueryable().ToList();
            return model;
        }

        // [ChildActionOnly]
        //[OutputCache(Duration = 6000)]

        //public async Task<ActionResult> GetHomeCourseTechVendorAsync()
        public ActionResult GetHomeCourseTechVendorAsync()
        {
            HomeListViewModel model = new HomeListViewModel();
            try
            {
                var vm = Utility.clsExecuteReader<HomeVendorTechCourseListResultModel>.ExecuteReaderList("Proc_GetHomeVendorTechCourseList", null).FirstOrDefault();
                //model = await FnTopVendorTechCourseList();
                if (vm != null)
                {
                    model.VendorList = string.IsNullOrEmpty(vm.VendorList) ? new List<VendorViewModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<VendorViewModel>>(vm.VendorList);
                    model.TechnologyList = string.IsNullOrEmpty(vm.TechList) ? new List<TechnologyViewModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<TechnologyViewModel>>(vm.TechList);
                    model.CourseList = string.IsNullOrEmpty(vm.CourseList) ? new List<CourseViewModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseViewModel>>(vm.CourseList);
                }
                //model.VendorList = await FnTopVendor_V1Async();
                //model.TechnologyList = await FnTechnology_V1();
                //model.CourseList = await FnCours_V1();
            }
            catch (Exception ex)
            {
                MailUtility.ExptionMail(ex, "home");

            }
            return PartialView(@"~\Views\Home\Partial\_pvHome.cshtml", model);
        }

        // [NonAction]
        public async Task<HomeListViewModel> FnTopVendorTechCourseList()
        {
            HomeListViewModel model = new HomeListViewModel();
            using (var db = new KoeingEntities())
            {
                var vm = db.Proc_GetHomeVendorTechCourseList().FirstOrDefault();
                model = new HomeListViewModel()
                {
                    VendorList = string.IsNullOrEmpty(vm.VendorList) ? new List<VendorViewModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<VendorViewModel>>(vm.VendorList),
                    TechnologyList = string.IsNullOrEmpty(vm.TechList) ? new List<TechnologyViewModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<TechnologyViewModel>>(vm.TechList),
                    CourseList = string.IsNullOrEmpty(vm.CourseList) ? new List<CourseViewModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseViewModel>>(vm.CourseList)

                };
            }
            return model;
        }

        public ActionResult Footer()
        {
            List<TechnologyViewModel> model = UnitOfWork.KoenigDB.GetTechnologyList().Select(x => new TechnologyViewModel()
            {
                Id = x.Id,
                Name = x.TechnologyName,
                TechnologyUrl = x.CUrl
            }).ToList();

            return PartialView(@"~\Views\Shared\_Footer.cshtml");
        }

        //[HttpGet]
        //[OutputCache(Duration = 8000, VaryByParam = "prefix", Location = OutputCacheLocation.Client)]
        [AjaxChildActionOnly]
        public JsonResult Search(string prefix)
        {
            var model = UnitOfWork.KoenigDB.LatestSiteSearch(prefix);

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AjaxChildActionOnly]
        public JsonResult CourseSearch(string prefix)
        {
            var model = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CourseStatus == "standard" &&
x.CourseURL != "" && x.CourseURL != null && x.IsDuplicate != true && x.IsDiscontinued != true && x.IsActive == true && (x.CName.Contains(prefix) || x.CCode.Contains(prefix))).Select(x => new { x.CName, x.CId }).Take(8).ToList();

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AjaxChildActionOnly]
        [HttpPost]
        public ActionResult GetSearchValue(string prefix, string Id, string country)
        {
            SearchSiteModel _model = new SearchSiteModel();
            ViewBag.Text = prefix;
            string HTMLString = "";
            int Count = 0;
            ViewBag.SearchId = Id;
            if (!string.IsNullOrEmpty(prefix) && (prefix.ToLower().Contains("flexi") || prefix.ToLower().Contains("tbt") || prefix.ToLower().Contains("topic based training") || prefix.ToLower().Contains("destination") || prefix.ToLower().Contains("qubits") || prefix.ToLower().Contains("qubits-test") || prefix.ToLower().Contains("qubits42")))
            {
                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;

                System.Data.SqlClient.SqlParameter[] param1 = {
                    new System.Data.SqlClient.SqlParameter("@searchText",prefix)
                    };
                //_model.SiteSearchList = Utility.clsExecuteReader<SiteSearchKeyModel>.ExecuteReaderList("SearhInstedOff", param);
                //var SearchKey = Utility.clsExecuteReader<SiteSearchKeyModel>.ExecuteReaderList("SearhInstedOff_New", param1);
                ViewBag.Serchkey = prefix;
                ViewBag.Serchkey2 = prefix;// SearchKey.Select(x => x.correct_keyword).FirstOrDefault();
                string url = prefix.ToLower() == "flexi" ? "flexi" : (prefix.ToLower() == "TBT".ToLower() || prefix.ToLower() == "topic based training") ? "topic-based-training-course" : prefix.ToLower() == "destination" ? "destination-training" : (prefix.ToLower().Contains("qubits") || prefix.ToLower().Contains("qubits-test") || prefix.ToLower().Contains("qubits42")) ? "qubits-test" : "";
                _model.SiteSearchList = new List<SiteSearchModel>();
                _model.SiteSearchList.Add(new SiteSearchModel() { Url = url, CourseName = textInfo1.ToTitleCase(prefix), CourseIntro = textInfo1.ToTitleCase(prefix) });

                HTMLString = renderPartialViewtostring("pvSearchData2", _model);
            }
            else
            {

                _model.SiteSearchList = UnitOfWork.KoenigDB.SiteSearchText(prefix, country).ToList().Select(x => new SiteSearchModel
                {
                    CourseId = x.CourseId,
                    CourseName = x.CourseName,
                    INDXVAL = x.INDXVAL,
                    ord = x.ord,
                    Priority = x.Priority,
                    Type = x.Type,
                    Url = x.Url,
                    CourseIntro = x.CourseIntro
                }).ToList();
                //Count = List.Count;
                if (_model.SiteSearchList == null || _model.SiteSearchList.Count == 0)
                {
                    System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@searchText",prefix),
               new System.Data.SqlClient.SqlParameter("@country",country),
                };

                    _model.SiteSearchList = Utility.clsExecuteReader<SiteSearchModel>.ExecuteReaderList("Step2_SiteSearchText", param);

                    if (_model.SiteSearchList == null || _model.SiteSearchList.Count == 0)
                    {

                        System.Data.SqlClient.SqlParameter[] param1 = {
                    new System.Data.SqlClient.SqlParameter("@searchText",prefix)
                    };
                        //_model.SiteSearchList = Utility.clsExecuteReader<SiteSearchKeyModel>.ExecuteReaderList("SearhInstedOff", param);
                        var SearchKey = Utility.clsExecuteReader<SiteSearchKeyModel>.ExecuteReaderList("SearhInstedOff_New", param1);
                        if (SearchKey == null || SearchKey.Count == 0)
                        {
                            int _Id = 0;
                            int.TryParse(Id, out _Id);
                            var redisect = UnitOfWork.KoenigDB.tblWebSiteSearchKeys.Where(x => x.Id == _Id).FirstOrDefault();
                            if (redisect != null)
                            {

                                redisect.SearchResult = "No Result Found";
                                UnitOfWork.KoenigDB.SaveChanges();
                            }
                            HTMLString = renderPartialViewtostring("pvSearchData2", _model);
                        }
                        else
                        {
                            _model.SiteSearchList = UnitOfWork.KoenigDB.SiteSearchText(SearchKey.Select(x => x.correct_keyword).FirstOrDefault(), country).ToList().Select(x => new SiteSearchModel
                            {
                                CourseId = x.CourseId,
                                CourseName = x.CourseName,
                                INDXVAL = x.INDXVAL,
                                ord = x.ord,
                                Priority = x.Priority,
                                Type = x.Type,
                                Url = x.Url,
                                CourseIntro = x.CourseIntro
                            }).ToList();
                            ViewBag.Serchkey = prefix;
                            ViewBag.Serchkey2 = SearchKey.Select(x => x.correct_keyword).FirstOrDefault();
                            HTMLString = renderPartialViewtostring("pvSearchData", _model);
                        }
                    }
                    else
                    {
                        HTMLString = renderPartialViewtostring("pvSearchData2", _model);
                    }
                }
                else
                {
                    HTMLString = renderPartialViewtostring("pvSearchData", _model);
                    if (HTMLString.ToLower().Contains("No Results".ToLower()))
                    {
                        System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@searchText",prefix),
               new System.Data.SqlClient.SqlParameter("@country",country),
                };

                        _model.SiteSearchList = Utility.clsExecuteReader<SiteSearchModel>.ExecuteReaderList("Step2_SiteSearchText", param);

                        if (_model.SiteSearchList == null || _model.SiteSearchList.Count == 0)
                        {
                            //int _Id = 0;
                            //int.TryParse(Id, out _Id);
                            //var redisect = UnitOfWork.KoenigDB.tblWebSiteSearchKeys.Where(x => x.Id == _Id).FirstOrDefault();
                            //if (redisect != null)
                            //{

                            //    redisect.SearchResult = "No Result Found";
                            //    UnitOfWork.KoenigDB.SaveChanges();
                            //}
                            // HTMLString = renderPartialViewtostring("pvSearchData2", _model);

                            System.Data.SqlClient.SqlParameter[] param3 = {
                    new System.Data.SqlClient.SqlParameter("@searchText",prefix)
                    };
                            var SearchKey = Utility.clsExecuteReader<SiteSearchKeyModel>.ExecuteReaderList("SearhInstedOff_New", param3);
                            if (SearchKey == null || SearchKey.Count == 0)
                            {
                                int _Id = 0;
                                int.TryParse(Id, out _Id);
                                var redisect = UnitOfWork.KoenigDB.tblWebSiteSearchKeys.Where(x => x.Id == _Id).FirstOrDefault();
                                if (redisect != null)
                                {

                                    redisect.SearchResult = "No Result Found";
                                    UnitOfWork.KoenigDB.SaveChanges();
                                }
                                HTMLString = renderPartialViewtostring("pvSearchData2", _model);
                            }
                            else
                            {
                                _model.SiteSearchList = UnitOfWork.KoenigDB.SiteSearchText(SearchKey.Select(x => x.correct_keyword).FirstOrDefault(), country).ToList().Select(x => new SiteSearchModel
                                {
                                    CourseId = x.CourseId,
                                    CourseName = x.CourseName,
                                    INDXVAL = x.INDXVAL,
                                    ord = x.ord,
                                    Priority = x.Priority,
                                    Type = x.Type,
                                    Url = x.Url,
                                    CourseIntro = x.CourseIntro
                                }).ToList();
                                ViewBag.Serchkey = prefix;
                                ViewBag.Serchkey2 = SearchKey.Select(x => x.correct_keyword).FirstOrDefault();
                                HTMLString = renderPartialViewtostring("pvSearchData", _model);
                            }


                        }
                        else
                        {
                            HTMLString = renderPartialViewtostring("pvSearchData2", _model);
                        }
                    }


                }
                if (_model.SiteSearchList != null && _model.SiteSearchList.Count > 0)
                {
                    Count = _model.SiteSearchList.Count;
                }
            }
            return Json(new { HTMLString, Count }, JsonRequestBehavior.AllowGet);
        }

        public string GetSearchLogo(int Type, int Id)
        {
            string HTMLString = "";
            List<LogoModel> model = UnitOfWork.KoenigDB.Get_Logo_ImgUrl(Type, Id).Select(x => new LogoModel()
            {
                CName = x.CName,
                LogoPath = x.LogoPath,

            }).ToList();
            HTMLString = renderPartialViewtostring("GetSearchLogo", model);

            return HTMLString;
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

        /// <summary>
        /// Enquire Partial view
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Enquire()
        {
            return View(@"~\Views\Shared\_Enquire.cshtml");
        }

        // [HttpPost]

        #region OldCode
        //[AjaxChildActionOnly]
        //[OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        //public ActionResult Homeourpartner()
        //{
        //    return View(@"~\Views\Home\Partial\_OurPartners.cshtml");
        //}
        #endregion
        // [ChildActionOnly]
        //[OutputCache(Duration = 6000)]
        public ActionResult Homeourpartner()
        // public async Task<ActionResult> Homeourpartner()
        {
            return PartialView(@"~\Views\Home\Partial\_OurPartners.cshtml");
        }

        #region OldCode
        //[AjaxChildActionOnly]
        //[OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        //public ActionResult Homewhatsnew()
        //{
        //    return View(@"~\Views\Home\Partial\_WhatsNew.cshtml");
        //}
        #endregion
        //[HttpPost]
        //[ChildActionOnly]
        //[OutputCache(Duration = 6000)]
        public ActionResult Homewhatsnew()
        {
            return PartialView(@"~\Views\Home\Partial\_WhatsNew.cshtml");
        }

        #region OldCode
        //[AjaxChildActionOnly]
        //[OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        //public ActionResult HomeLeaningMethod()
        //{
        //    return View(@"~\Views\Home\Partial\_Leaning_Method.cshtml");
        //}
        #endregion
        // [HttpPost]
        [ChildActionOnly]
        //  [OutputCache(Duration = 6000)]
        public ActionResult HomeLeaningMethod()
        {
            return PartialView(@"~\Views\Home\Partial\_Leaning_Method.cshtml");
        }

        [HttpPost]
        public ActionResult HomeVideoLink()
        {
            return View(@"~\Views\Home\Partial\_HomeVideoLink.cshtml");
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Enquire(EnquireModel model)
        {
            int id = 0;
            if (ModelState.IsValid)
            {
                if (this.IsCaptchaValid("Captcha is not valid"))
                {
                    int CityId = model.CityId;
                    String City = model.City;

                    if (model.CountryId != 93)
                    {
                        CityId = 0;
                        City = "";
                    }

                    var pageurl = Request.UrlReferrer.ToString();//GetCurrentUrl();
                    if ("https://www.koenig-solutions.com/microsoft-webinar".ToLower() != pageurl.ToLower())
                    {
                        if (model.VendorId == 0 && model.CourseId > 0)
                        {
                            model.VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
                        }
                        var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, model.Remark, model.VendorId, model.TechId, model.CourseId, model.CountryId, CityId, model.IsCallBack, IP, MacIp, model.FormId);
                        id = a.SId;
                    }

                    #region SendEmail
                    try
                    {

                        //var CData = UnitOfWork.KoenigDB.GetCountryNameByIdWith(Convert.ToInt32(model.CountryId)).SingleOrDefault();
                        //if (CData != null)
                        //country = CData.CountryName.ToLower();
                        SelectHelper.SendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, model.TimeZone, false, id);
                    }
                    catch (Exception ex)
                    {

                    }
                    #endregion

                    ModelState.Clear();
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    ViewBag.ErrMessage = "Error: captcha is not valid.";
                    // return Json(false, JsonRequestBehavior.AllowGet);
                    return PartialView(@"~\Views\Shared\_Enquire.cshtml", model);
                }

                // return RedirectToAction("Thankyou", "Home");
            }
            return PartialView(@"~\Views\Shared\_Enquire.cshtml", model);
        }

        //[Route("AboutUs")]

        public ActionResult AboutUs()
        {

            return Redirect("/about-koenig");
        }
        public ActionResult Contact()
        {
            //ContactUsModel model = new ContactUsModel();
            //var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            //model.ddlCoutry = new SelectList(CountryList, "CountryId", "CountryName");
            //var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.Id, x.TimeZoneAbbreviation }).ToList();
            //model.ddlTimeZone = new SelectList(TimeZoneList, "Id", "TimeZoneAbbreviation");
            //return View(model);

            return Redirect("/contact");
        }

        //[OutputCache(Duration = 7000, VaryByParam = "Contact")]
        [HttpPost]
        [ValidateAntiForgeryToken()]
        [Obsolete]
        [CaptchaValidator(
        ErrorMessage = "Invalid input captcha.",
        RequiredMessage = "The captcha field is required.")]
        public ActionResult Contact(ContactUsModel vm, bool captchaValid = true)
        {
            //if(ModelState.IsValid)
            //{
            //    return View();
            //}
            //return View(@"~\Views\Home\Contact.cshtml", new ContactUsModel());

            //if (this.IsCaptchaValid("Captcha is not valid"))

            //Regex objAlphaPattern = new Regex("[^a-zA-Z]");

            //if(objAlphaPattern.IsMatch(vm.Message) && objAlphaPattern.IsMatch(vm.Subject))
            //{
            //    captchaValid = true;
            //}
            //else
            //{
            //    captchaValid = false; ;
            //}

            bool IsVerified = false;

            if (captchaValid)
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

                #region SendEmail
                try
                {
                    var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                    var _resul = clsEnquiry.InsertIntoEnquiry_Result(vm.Name, vm.Email, vm.Phone, vm.CountryName, pageurl, vm.CityName, vm.Message, null, null, null, vm.CountryId, vm.CityId, vm.IsCallBack, IP, MacIp, vm.FormId, vm.LangId);
                    //var _resul = clsEnquiry.InsertIntoEnquiry_Result(vm.Name, vm.Email, vm.Phone, vm.CountryName, pageurl, vm.CityName, vm.Message, null, null, null, vm.CountryId, vm.CityId, vm.IsCallBack, IP, MacIp, vm.FormId);
                    if (_resul.IsVerified)
                    {
                        IsVerified = _resul.IsVerified;
                        string PrimaryLanguage = "";
                        //var PreferLang = Utility.clsExecuteReader<LanguageDetail>.ExecuteReaderList("ProcGetLanguageDetail", null);
                        //if(PreferLang!=null)
                        //{
                        //    PrimaryLanguage = PreferLang.Where(x => x.Id == vm.LangId).Select(x => x.Name).FirstOrDefault();
                        //}
                        SelectHelper.ContactSendEnqurymail(pageurl, vm.Name, vm.Email, vm.Subject.Replace("?", ""), vm.Message, vm.CountryId, vm.CountryName, vm.CityName, vm.IsCallBack, vm.TimeZone, vm.Phone, _resul.SId, PrimaryLanguage);
                    }
                }
                catch
                {

                }
                #endregion

                ModelState.Clear();
                ContactUsModel model = new ContactUsModel();
                var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
                model.ddlCoutry = new SelectList(CountryList, "CountryId", "CountryName");
                var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.Id, x.TimeZoneAbbreviation }).ToList();
                model.ddlTimeZone = new SelectList(TimeZoneList, "Id", "TimeZoneAbbreviation");
                ViewBag.Message = "success";
                TempData["ContactMessage"] = "success";
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = vm.Name;
                if (IsVerified)
                {
                    return this.RedirectToAction("Thankyou", "Home", null);
                }
                else
                {
                    TempData["Message"] = "Allreday Subminted";
                    return this.RedirectToAction("Details", "Course", new { courseUrl = "contact" });

                }


                //return View(@"~\Views\Home\Contact.cshtml", model);
            }
            else
            {
                ViewBag.ErrMessage = "Error: captcha is not valid.";
                TempData["ErrMessage"] = "Error: captcha is not valid.";
                var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
                vm.ddlCoutry = new SelectList(CountryList, "CountryId", "CountryName");
                var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.Id, x.TimeZoneAbbreviation }).ToList();
                vm.ddlTimeZone = new SelectList(TimeZoneList, "Id", "TimeZoneAbbreviation");
                //return PartialView(@"~\Views\Home\Contact.cshtml", vm);
                return this.RedirectToAction("Details", "Course", new { courseUrl = "contact" });
            }

        }

        public ActionResult LearningMethods()
        {
            return View();
        }
        public ActionResult Locations()
        {
            return View();
        }
        //public ActionResult ItBootCampTrainingCourses()
        //{
        //    return View();
        //}
        //public ActionResult Downloads()
        //{
        //    return View();
        //}
        //public ActionResult MediaReport()
        //{
        //    return View();
        //}
        public ActionResult KoenigAwards()
        {
            return Redirect("/koenig-awards");
            // return View();
        }
        //public ActionResult SocialResponsibility()
        //{
        //    return View();
        //}
        //public ActionResult Happiness()
        //{
        //    return View();
        //}
        //public ActionResult JobOpenings()
        //{
        //    return View();
        //}
        //public ActionResult OracleExamVoucher()
        //{
        //    return View();
        //}
        //public ActionResult TopicBasedTrainingCourse()
        //{
        //    return View();
        //}
        //public ActionResult Dehradun()
        //{
        //    return View();
        //}
        //public ActionResult Dubai()
        //{
        //    return View();
        //}
        //public ActionResult ItBootCampChennai()
        //{
        //    return View();
        //}
        //public ActionResult ItBootCampGoa()
        //{
        //    return View();
        //}
        //public ActionResult ItBootCampDelhi()
        //{
        //    return View();
        //}
        //public ActionResult Management()
        //{
        //    return View();
        //}
        //public ActionResult FantasticAfterCourseTechnicalSupport()
        //{
        //    return View();
        //}
        //public ActionResult ClassRoomTraining()
        //{
        //    return View();
        //}
        //public ActionResult LiveVirtualClassroom()
        //{
        //    return View();
        //}
        //public ActionResult FlyMeaTrainer()
        //{
        //    return View();
        //}
        //public ActionResult OneOnOneTraining()
        //{
        //    return View();
        //}
        //public ActionResult TheatreExperience()
        //{
        //    return View();
        //}
        //public ActionResult OnDemand()
        //{
        //    return View();
        //}
        //public ActionResult SimulatedInternship()
        //{
        //    return View();
        //}
        //public ActionResult ItBootCampBangalore()
        //{
        //    return View();
        //}
        public ActionResult Faq()
        {
            return View();
        }
        public ActionResult PaymentMethods()
        {
            ViewBag.HtmlContent = UnitOfWork.KoenigDB.Mst_StaticEMail.Where(x => x.Id == 133).Select(x => x.HtmlContent).FirstOrDefault();
            return View();
        }
        //public ActionResult Shimla()
        //{
        //    return View();
        //}
        public ActionResult PrivacyPolicy()
        {
            return View();
        }
        //public ActionResult ExamPrep()
        //{
        //    return View();
        //}
        //public ActionResult Video()
        //{
        //    return View();
        //}
        //public ActionResult CustomisedBootCamp()
        //{
        //    return View();
        //}
        //public ActionResult VisaGuidance()
        //{
        //    return View();
        //}
        //public ActionResult MocOnDemandTraining()
        //{
        //    return View();
        //}
        //public ActionResult UpcomingWebinars()
        //{
        //    return View();
        //}

        public ActionResult MicrosoftExamVoucher()
        {
            return View();
        }
        public ActionResult VmwareExamVoucher()
        {
            return View();
        }

        public ActionResult ComptiaExamVoucher()
        {
            return View();
        }

        public ActionResult Career()
        {
            return View();
        }

        public ActionResult WhatsNew()
        {

            List<WhatsNewModel> model = new List<WhatsNewModel>();
            CourseMasterDBEntities db = new CourseMasterDBEntities();
            var CourseList = db.MST_Course.Where(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != "" && x.CourseURL != null && x.CreatedOn != null).Select(x => new { x.CId, x.CName, x.CCode, x.CourseURL, x.CreatedOn }).OrderByDescending(x => x.CreatedOn).AsQueryable().ToList();
            model = (from c in CourseList
                     group c by new
                     {
                         c.CreatedOn.GetValueOrDefault().Month,
                         c.CreatedOn.GetValueOrDefault().Year
                     } into gcs
                     select new WhatsNewModel()
                     {
                         CreatedOn = Convert.ToDateTime(string.Format("{0}/{1}", gcs.Key.Month, gcs.Key.Year)),
                         whatsNewList = gcs.Select(x => new WhatsNewListModel
                         {
                             CCode = x.CCode,
                             CName = x.CName,
                             CourseURL = x.CourseURL,
                             CId = x.CId,
                             CreatedOn = x.CreatedOn

                         }).ToList()
                     }).ToList();

            return View(model);
        }

        public ActionResult YogaClasses()
        {
            return View();
        }

        //public ActionResult systemandapplicationhacking()
        //{
        //    return View();
        //}

        //public ActionResult Superiorilt()
        //{
        //    return View();
        //}

        public ActionResult tos()
        {
            return View();
        }
        //public ActionResult webinarDP100T01()
        //{
        //    return View();
        //}

        //[OutputCache(Duration = 7000, VaryByParam = "Thankyou")]
        public ActionResult Thankyou()
        {
            if (TempData["BalanceTransactionId"] != null)
            {
                TempData["TransactionId"] = TempData["BalanceTransactionId"];
            }
            return View();
        }

        public ActionResult Paymentsuccess(RazorSuccessCallback _razorSuccessCallback)
        {
            if (Session["PaymentTransaction"] != null)
            {
                RazorpayOrder _razorpayOrder = (RazorpayOrder)Session["PaymentTransaction"];
                if (!string.IsNullOrEmpty(_razorpayOrder.id))
                {
                    int Id = (int)Session["PaymentTransactionId"];
                    var PaymentTransaction = UnitOfWork.KoenigDB.tblPaymentTransactions.Where(x => x.Id == Id).FirstOrDefault();
                    PaymentTransaction.PaymentStatus = "Completed";
                    UnitOfWork.KoenigDB.SaveChanges();
                    //   Session["PaymentTransaction"] = null;
                    var en = UnitOfWork.KoenigDB.Enquiries.Where(x => x.ID == PaymentTransaction.EnqueryId).FirstOrDefault();
                    if (en != null)
                    {
                        en.FormType = 25;
                        UnitOfWork.KoenigDB.SaveChanges();
                    }

                }


            }
            if (Session["BookNow"] != null)
            {

                // BuyNowModel model = (BuyNowModel)Session["BookNow"];
                object _model = (object)Session["BookNow"];
                ThankYouModel model = PaymentModel.Format<ThankYouModel>(_model);
                string country = Convert.ToString(Session["Country"]);
                string City = Convert.ToString(Session["City"]);
                string pageurl = Convert.ToString(Session["pageurl"]);
                send_email_toinfo_forBuyNow(model, country, City, pageurl);
                TempData["BookNow"] = model;
                Session["BookNow"] = null;
                TempData["OrderValue"] = Convert.ToString(model.Amount);
            }
            if (Session["Schedule"] != null)
            {
                object _model = (object)Session["Schedule"];
                ThankYouModel model = PaymentModel.Format<ThankYouModel>(_model);
                // ReserveSetModel model = (ReserveSetModel)Session["Schedule"];
                string country = Convert.ToString(Session["Country"]);
                string City = Convert.ToString(Session["City"]);
                string pageurl = Convert.ToString(Session["pageurl"]);
                //send_email_toinfo(model, country, City, pageurl);
                send_email_toinfo_forBuyNow(model, country, City, pageurl);
                TempData["PhonNo"] = model.Phone;
                TempData["Name"] = model.Name;
                TempData["BookNow"] = model;
                Session["Schedule"] = null;
                TempData["OrderValue"] = Convert.ToString(model.Amount);

            }

            if (_razorSuccessCallback != null)
            {
                TempData["TransactionId"] = _razorSuccessCallback.razorpay_payment_id;

            }
            if (Session["PaymentTransaction"] != null)
            {

                var id = (int)Session["PaymentTransactionId"];
                var PaymentTransaction = UnitOfWork.KoenigDB.tblPaymentTransactions.Where(x => x.Id == id).FirstOrDefault();
                PaymentTransaction.PaymentStatus = "Completed";
                UnitOfWork.KoenigDB.SaveChanges();


                using (var context = new KoeingEntities())
                {
                    //var clientIdParameter = new SqlParameter("@Id", PaymentTransaction.EnqueryId);
                    //context.Database.ExecuteSqlCommand("exec UpdateFormType @Id", clientIdParameter);

                    clsEnquiry.UpdateFormType(PaymentTransaction.EnqueryId ?? 0);
                }
            }
            //return RedirectToAction("Thankyou", "Home", null);
            return RedirectToAction("Details", "Course", new { courseUrl = "thank-you-for-payment" });
        }

        [NonAction]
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
                            participant = participant + @"<br/><br/>Name:-" + item.StudentName
                                                     + @"<br/>Email:- " + item.StudentEmail
                                                       + @"<br/>City:- " + item.StudentPhone
                                                       + @"<br/>Country:- " + item.StudentCountry
                                                       + @"<br/>City:- " + item.StudentCity;
                        }
                        listOfPersons = string.Join(",", st.Select(p => p.StudentEmail));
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

                    if (string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = "";
                    }
                    else
                    {
                        TrainingMode = @"<br/>Live Online:-" + model.TrainingType;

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
                    if (model.City != null)
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>We have recorded your online purchase as following:"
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
                                      + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate + "<br/>" + Payment + remark + participant
                                       + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager for the next step."

                                      + @"</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                <br/>We have recorded your online purchase as following:"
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
                                    + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate + "<br/>" + Payment + remark + participant
                                     + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager for the next step."
                                    + @"</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        //  SmtpMail.Send(mail);
                        MailUtility.Thanksbooking(mail.To, mail.Subject, mail.Body, listOfPersons);
                    }

                    var _body = SelectHelper.returnnewClientMail();
                    MailMessage m = new MailMessage();
                    m.To = model.Email;
                    //m.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    m.Bcc = "rajpal.yadav@koenig-solutions.com";
                    m.From = "info@koenig-solutions.com";
                    m.Subject = "Enquiry By : " + model.Name + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                    m.Body = _body;
                    m.BodyFormat = MailFormat.Html;
                    //  SmtpMail.Send(m);
                    MailUtility.Thanksbooking(m.To, m.Subject, m.Body, listOfPersons);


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

                    if (model.City != null)
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>
                                " + model.Name + @" wants to book seat.
                                  <br/>Email:-" + model.Email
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
                                " + model.Name + @" wants to book seat.
                                  <br/>Email:-" + model.Email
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

        [NonAction]
        public void ContectMail(ContactUsModel vm)
        {
            string phone = string.Empty;
            string city = string.Empty;
            string commId = string.Empty;

            MailMessage message = new MailMessage();
            //message.From = "enquiry@koenig-solutions.com";
            //message.To = "info@koenig-solutions.com";
            //message.Cc = "info@koenig-india.com";

            message.From = "enquiry@koenig-solutions.com";
            message.To = "info@koenig-solutions.com";
            message.Cc = "info@koenig-solutions.com";

            string dt = System.DateTime.Today.ToShortDateString();
            message.Subject = "Contact Us Query Intimation - " + dt;
            message.BodyFormat = MailFormat.Html;
            SmtpMail.SmtpServer = "LOCALHOST";
            StringBuilder strBody = new StringBuilder();
            strBody.Append("<table border='1'>");
            strBody.Append("<tr align='center'><td colspan='2'><b>Enquiry</b></td></tr><td>Page Name: </td><td>");
            strBody.Append(Session["pageURLContact"].ToString());
            strBody.Append("</td>");
            strBody.Append("</tr>");
            strBody.Append("<tr>");
            strBody.Append("<td>Name :</td>");
            strBody.Append("<td>");
            strBody.Append(vm.Name);
            strBody.Append("</td>");
            strBody.Append("</tr>");

            strBody.Append("<tr>");
            strBody.Append("<td>Email :</td>");
            strBody.Append("<td>");
            strBody.Append(vm.Email);
            strBody.Append("</td>");
            strBody.Append("</tr>");



            strBody.Append("<tr>");
            strBody.Append("<td>Remarks :</td>");
            strBody.Append("<td>");
            strBody.Append(vm.Message);
            strBody.Append("</td>");
            strBody.Append("</tr>");
            strBody.Append("</table>");
            message.Body = strBody.ToString();
            try
            {
                System.Web.Mail.SmtpMail.Send(message);
                //  ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('detail submitted successfully!!');", true);
                return;
            }
            catch
            {
                try
                {
                    //message.To = "koenigwebalert@koenig-solutions.com,koenigwebalert@gmail.com";
                    message.To = "raman.thakur@koenig-solutions.com;anil.sahu@koenig-solutions.com;arpit.gupta@koenig-solutions.com";
                    SmtpMail.Send(message);
                }
                catch
                {
                }
                // clear();
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('error in submission!!');", true);
                return;
            }
        }


        [NonAction]
        public void MailUser(ContactUsModel vm)
        {

            string dt = System.DateTime.Today.ToShortDateString();
            string time = String.Format("{0:T}", System.DateTime.Now);
            string Subject = "Enquiry By : " + vm.Email.Trim() + ", " + dt;

            bool flag = MailUtility.SendMaitoUser("info@koenig-solutions.com;", vm.Email.Trim(), Subject);
            if (flag)
            {
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Enquiry submitted successfully');", true);
                return;

            }
            else
            {

            }
        }


        public void PrintAllReport(string id)
        {
            int ids = 0;
            int.TryParse(id, out ids);
            CourseCalendarModel model = new CourseCalendarModel();
            var clientIdParameter = new System.Data.SqlClient.SqlParameter("@VendorId", ids);
            using (var db = new KoeingEntities())
            {
                model.CourseList = db.Database.SqlQuery<CourseCalendarModelList>("ProcGetCourseCalendar", clientIdParameter).ToList();
                var LogoPath = UnitOfWork.KoenigDB.Get_Logo_ImgUrl(1, ids).Select(x => x.LogoPath).FirstOrDefault();
                string path = string.Empty;
                if (LogoPath != null)
                {
                    path = LogoPath.Replace("../course_logolp/", "vendor_logo/");
                }

                var Body = showResellerCalenderPDFBody1(model.CourseList, path);
                string pdfBody = Body;
                pdfBody = pdfBody.Replace("\r\n", "");
                string pathPdf = Server.MapPath("~/pdf/CourseCalendar.pdf");
                string htmlString = "";
                Document document = new Document(PageSize.A4, 40, 40, 40, 40);
                var memoryStream = new MemoryStream();
                PdfWriter writer = PdfWriter.GetInstance(document, memoryStream);
                document.Open();
                htmlString = pdfBody.ToString();
                XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, new StringReader(htmlString));
                document.Close();
                System.IO.File.WriteAllBytes(pathPdf.ToString().Replace("//", "\\"), memoryStream.ToArray());
                Response.Clear();
                Response.Buffer = true;
                Response.ClearContent();
                Response.ClearHeaders();
                Response.Charset = "";
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=CourseCalendar.pdf");
                Response.TransmitFile(Server.MapPath("~/pdf/CourseCalendar.pdf"));
                Response.End();
            }
        }

        private string showResellerCalenderPDFBody1(List<CourseCalendarModelList> dt, string imgpath)
        {

            StringBuilder strBuilder = new StringBuilder();
            string imgurlbg = Server.MapPath("~/pdf/watermark.jpg");
            strBuilder.Append(@"
        <p style='text-align:center;font-size:22px;'><b>Koenig Training Calendar</b></p><br/><br/>
        <div style='text-align:right'>");
            strBuilder.Append(@"<img src='https://www.koenig-solutions.com/" + (imgpath) + "' style='width:85px;border-width:0px;align:right;' /></div>");
            strBuilder.Append(@"<table class='customers' border='1' style='width: 700px;'><tr><th style='border: 2px solid #0077b1;width: 200px;
                padding-top: 12px;
                padding-bottom: 12px;
                text-align: left;
                background-color: #0077b1;  
        border-collapse: collapse;'>
                    <b> Course</b></th>
                    <th style='border: 2px solid #0077b1;width: 500px;
                padding-top: 12px;
                padding-bottom: 12px;
                text-align: left;
                background-color: #0077b1; 
        border-collapse: collapse;'><b> Schedule</b>       
        </th> </tr>
        ");
            foreach (var row in dt)
            {
                strBuilder.Append(@"
                <tr style='border: 1px solid #0077b1;
                 padding:8px;
        border-collapse: collapse;'>            
                    <td style='border: 1px solid #0077b1;width: 200px;word-wrap: break-word;
               padding:8px;
               border-collapse: collapse;'>" + (row.Course) + @"</td>
                    <td style=' border: 1px solid #0077b1;width: 500px;
               padding:8px; word-wrap: break-word;
               border-collapse: collapse;'>" + (row.IndSchedule) + @"</td>
                </tr>");
            }
            string sBody = @"<html xmlns='http://www.w3.org/1999/xhtml'>
        <head>
        <style>

        </style>
        </head>
        <body><div style='background-image:" + imgurlbg + ";'>" + strBuilder + "</table></div></body></html>";
            return sBody;
        }

        #region EMEA
        public ActionResult Emea(string country)
        {
            EmeaViewModel emeaViewModel = new EmeaViewModel();
            SessionHelper sessionHelper = new SessionHelper();
            TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
            string Domain = sessionHelper.AppSetting("subdomaiName");
            int ZoneId = 0;

            emeaViewModel = UnitOfWork.KoenigDB.MST_SubDomainMaster.Where(x => x.SubDomainName == Domain && x.IsActive == true).ToList()
                .Select(x => new EmeaViewModel
                {
                    Id = x.Id,
                    SubDomainName = x.SubDomainName,
                    CountryFlag = x.CountryFlag,
                    PaymentFlag = x.PaymentFlag,
                    EmpId = x.EmpId,
                    Currency = x.Currency,
                    CultureInfoCode = x.CultureInfoCode,
                }).FirstOrDefault();
            if (emeaViewModel == null)
            {
                emeaViewModel = new EmeaViewModel();

            }
            if (country == null)
            {
                country = SelectHelper.GetCountryName().ToLower();
            }
            if (country == null)
                country = "india";

            var ZoneAbbreviation = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Where(x => x.MST_COUNTRY.CountryName.ToLower() == country.ToLower()).FirstOrDefault();
            if (ZoneAbbreviation != null)
            {
                ZoneId = ZoneAbbreviation.Id;
                emeaViewModel.AbbreviationsCode = ZoneAbbreviation.TimeZoneAbbreviation;
            }
            else
            {
                var _TimeZone = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.ToList().Select(x => new TimeZoneAbbreviationModel { TimeZoneAbbreviation = x.TimeZoneAbbreviation, Id = x.Id }).OrderBy(qu => Guid.NewGuid()).FirstOrDefault();

                ZoneId = _TimeZone.Id;
                emeaViewModel.AbbreviationsCode = _TimeZone.TimeZoneAbbreviation;
            }


            emeaViewModel.CourseList = new List<EmeaCourseViewModel>();
            var _CourseList = UnitOfWork.KoenigDB.ProcGetMicrosoftEmiratesCourse(emeaViewModel.Id).ToList();
            var _DateFees = UnitOfWork.KoenigDB.ProcGetMicrosoftSSTable(0, emeaViewModel.Id, country, ZoneId).ToList();
            if (_CourseList.Count > 0)
            {
                emeaViewModel.CourseList = _CourseList.Select(x => new EmeaCourseViewModel
                {
                    CourseId = x.CourseId,
                    CourseName = x.CourseName,
                    CourseURL = x.CourseURL,
                    MetaTitle = x.MetaTitle,
                    MetaKeyword = x.MetaKeyword,
                    MetaDescription = x.MetaDescription,
                    OldIndiaFee = x.OldIndiaFee,
                    IndiaFee = x.IndiaFee,
                    OldDubaiFee = x.OldDubaiFee,
                    DubaiFee = x.DubaiFee,
                    IsWorkshop = x.IsWorkshop,
                    UploadFilePath = (x.UploadFilePath == null ? "" : x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/")),
                    StDuration = x.StDuration,
                    PriceFlag = x.PriceFlag,
                    AliasEmail = x.AliasEmail,
                    AliasName = x.AliasName,
                    CCode = x.CCode,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    OffEmail = x.OffEmail,
                    OffPhone = x.OffPhone,
                    PSName = x.PSName,
                    DateFees = _DateFees.Where(z => z.CourseId == x.CourseId).Select(z => new CourseFeeViewModel
                    {
                        CourseId = z.CourseId,
                        Duraion = z.Duraion,
                        Location = textInfo.ToTitleCase(z.Location),
                        StartDate = z.StartDate ?? DateTime.Now,
                        EndDate = z.EndDate ?? DateTime.Now,
                        DeliveryName = z.DeliveryName,
                        StartTime = z.StartTime,
                        HoursPerDay = z.HoursPerDay,
                        PS = z.PS,
                        TimeZone = z.TimeZone


                    }).ToList()

                }).ToList();

            }



            return View(emeaViewModel);
        }





        //        [HttpPost]
        //        public ActionResult EmeaReserveSeat(EmeaViewModel model)
        //        {
        //            SessionHelper sessionHelper = new SessionHelper();
        //            string currency = string.Empty;
        //            int amount = 0;
        //            //if (model.UKEnquiry.CountryName.ToLower() == "India".ToLower())
        //            //{
        //            //    currency = "INR";
        //            //    amount = 10000;
        //            //}
        //            //else
        //            //{
        //            //amount = 1000;
        //            //currency = "USD";
        //            amount = (int)model.EmeaEnquiry.Amount;
        //            currency = model.EmeaEnquiry.Currency;

        //            // }
        //            var obj = new OtherDetails
        //            {
        //                customer = new customers
        //                {
        //                    name = model.EmeaEnquiry.Name,
        //                    email = model.EmeaEnquiry.Email,
        //                    contact = model.EmeaEnquiry.Phone
        //                },
        //                type = "link",
        //                view_less = 1,
        //                amount = amount * 100,
        //                currency = currency,
        //                description = model.EmeaEnquiry.Name + "-" + model.EmeaEnquiry.Email
        //            };

        //            var Paymenturl = PassComplexData("https://api.razorpay.com/v1/invoices/", obj);


        //            string Key = sessionHelper.AppSetting("subdomaiName");
        //            var SubDomainId = UnitOfWork.KoenigDB.MST_SubDomainMaster.Where(x => x.SubDomainName == Key && x.IsActive == true).Select(x => x.Id).AsQueryable().FirstOrDefault();
        //            // var CityId = UnitofWork.RepoCity.Where(x => x.CityName == model.UKEnquiry.CityName).Select(x => x.CityId).AsQueryable().FirstOrDefault();
        //            tblSubDomainEnquiry _tblSubDomainEnquiry = new tblSubDomainEnquiry();
        //            _tblSubDomainEnquiry.Name = model.EmeaEnquiry.Name;
        //            _tblSubDomainEnquiry.Email = model.EmeaEnquiry.Email;
        //            _tblSubDomainEnquiry.CourseId = model.EmeaEnquiry.CourseId;
        //            _tblSubDomainEnquiry.Phone = model.EmeaEnquiry.Phone;
        //            _tblSubDomainEnquiry.SubDomainId = SubDomainId;
        //            _tblSubDomainEnquiry.StartDate = model.EmeaEnquiry.StartDate;
        //            _tblSubDomainEnquiry.EndDate = model.EmeaEnquiry.EndDate;
        //            _tblSubDomainEnquiry.Remark = model.EmeaEnquiry.Remark;
        //            _tblSubDomainEnquiry.IsActive = true;
        //            _tblSubDomainEnquiry.CreatedDate = DateTime.Now;
        //            //_tblSubDomainEnquiry.CityId = CityId;
        //            _tblSubDomainEnquiry.CourseName = model.EmeaEnquiry.CourseName;
        //            _tblSubDomainEnquiry.IsCertification = model.EmeaEnquiry.IsCertification;
        //            UnitOfWork.KoenigDB.tblSubDomainEnquiries.Add(_tblSubDomainEnquiry);
        //            UnitOfWork.KoenigDB.SaveChanges();
        //            send_email_toinfo(model.EmeaEnquiry, model.EmeaEnquiry.CountryName);

        //            if (!Paymenturl.Contains(""))
        //            {
        //                return Redirect("error");
        //            }
        //            else
        //            {
        //                return Redirect(Paymenturl);
        //            }
        //            // return null;
        //        }


        //        [HttpPost]
        //        public ActionResult AjaxReserveSeat(EmeaViewModel model)
        //        {
        //            bool Status = false;
        //            string message = "";
        //            try
        //            {

        //                SessionHelper sessionHelper = new SessionHelper();
        //                string currency = string.Empty;
        //                int amount = 0;

        //                //if (!string.IsNullOrEmpty(model.EmeaEnquiry.CountryName))
        //                //{
        //                //    if (model.EmeaEnquiry.CountryName.ToLower() == "India".ToLower())
        //                //    {
        //                //        currency = "INR";
        //                //        amount = 10000;
        //                //    }
        //                //    else
        //                //    {
        //                //        amount = 1000;
        //                //        currency = "USD";

        //                //    }
        //                //}
        //                //else
        //                //{
        //                //    amount = 1000;
        //                //    currency = "USD";
        //                //}

        //                //amount = (int)model.EmeaEnquiry.Amount;
        //                //currency = model.EmeaEnquiry.Currency;
        //                //var obj = new OtherDetails
        //                //{
        //                //    customer = new customers
        //                //    {
        //                //        name = model.EmeaEnquiry.Name,
        //                //        email = model.EmeaEnquiry.Email,
        //                //        contact = model.EmeaEnquiry.Phone
        //                //    },
        //                //    type = "link",
        //                //    view_less = 1,
        //                //    amount = amount * 100,
        //                //    currency = currency,
        //                //    description = model.EmeaEnquiry.Name + model.EmeaEnquiry.Email
        //                //};

        //                //var Paymenturl = PassComplexData("https://api.razorpay.com/v1/invoices/", obj);
        //                send_email_toinfo(model.EmeaEnquiry, model.EmeaEnquiry.CountryName);

        //                string Key = sessionHelper.AppSetting("subdomaiName");
        //                var SubDomainId = UnitOfWork.KoenigDB.MST_SubDomainMaster.Where(x => x.SubDomainName == Key && x.IsActive == true).Select(x => x.Id).AsQueryable().FirstOrDefault();
        //                //var CityId = UnitofWork.RepoCity.Where(x => x.CityName == model.EmeaEnquiry.CityName).Select(x => x.CityId).AsQueryable().FirstOrDefault();
        //                tblSubDomainEnquiry _tblSubDomainEnquiry = new tblSubDomainEnquiry();
        //                _tblSubDomainEnquiry.Name = model.EmeaEnquiry.Name;
        //                _tblSubDomainEnquiry.Email = model.EmeaEnquiry.Email;
        //                _tblSubDomainEnquiry.CourseId = model.EmeaEnquiry.CourseId;
        //                _tblSubDomainEnquiry.Phone = model.EmeaEnquiry.Phone;
        //                _tblSubDomainEnquiry.SubDomainId = SubDomainId;
        //                _tblSubDomainEnquiry.StartDate = model.EmeaEnquiry.StartDate;
        //                _tblSubDomainEnquiry.EndDate = model.EmeaEnquiry.EndDate;
        //                _tblSubDomainEnquiry.Remark = model.EmeaEnquiry.Remark;
        //                _tblSubDomainEnquiry.IsActive = true;
        //                _tblSubDomainEnquiry.CreatedDate = DateTime.Now;
        //                //_tblSubDomainEnquiry.CityId = CityId;
        //                _tblSubDomainEnquiry.CourseName = model.EmeaEnquiry.CourseName;
        //                _tblSubDomainEnquiry.IsCertification = model.EmeaEnquiry.IsCertification;
        //                UnitOfWork.KoenigDB.tblSubDomainEnquiries.Add(_tblSubDomainEnquiry);
        //                UnitOfWork.KoenigDB.SaveChanges();
        //                Status = true;
        //                message = "Thanks for registering. We wish you happy training";
        //            }
        //            catch (Exception ex)
        //            {
        //                Status = false;
        //                message = ex.Message;
        //            }
        //            return Json(new { IsStatus = Status, Message = message });
        //        }

        //        [HttpPost]
        //        public ActionResult AjaxOnRequest(EmeaViewModel model)
        //        {
        //            bool Status = false;
        //            string message = "";

        //            try
        //            {
        //                send_email_toinfoonrequesr(model.OnRequest, model.OnRequest.CityName);
        //                Status = true;
        //                message = "Thanks for registering. We wish you happy training";
        //            }
        //            catch (Exception ex)
        //            {
        //                Status = false;
        //                message = ex.Message; throw;
        //            }
        //            return Json(new { IsStatus = Status, Message = message });

        //        }

        //        public void send_email_toinfoonrequesr(OnRequest model, String city)
        //        {
        //            try
        //            {
        //                try { SmtpMail.SmtpServer = "LOCALHOST"; }
        //                catch { }
        //                try
        //                {
        //                    SessionHelper sessionHelper = new SessionHelper();
        //                    string Key = sessionHelper.AppSetting("subdomaiName");
        //                    //var EMPId = UnitofWork.RepoSubDomain.Where(x => x.SubDomainName == Key && x.IsActive == true).Select(x => x.EmpId).AsQueryable().FirstOrDefault();
        //                    //var EmailIds = (
        //                    //    from LN in PayrollUnitOfWork.PayrollDB.lnk_EmployeeRepManager
        //                    //    join EMP1 in PayrollUnitOfWork.PayrollDB.Mst_EmpDetail on LN.EmpCode equals EMP1.EmpCode
        //                    //    join EMP2 in PayrollUnitOfWork.PayrollDB.Mst_EmpDetail on LN.RepMngrCode equals EMP2.EmpCode into EMP3
        //                    //    from EMP2 in EMP3.DefaultIfEmpty()
        //                    //    where LN.EmpCode == EMPId && LN.IsActive == true && EMP1.IsActive == true
        //                    //    select new { RepoOffEmail = EMP2.OffEmail, EMPEmail = EMP1.OffEmail }
        //                    //    ).AsQueryable().FirstOrDefault();



        //                    MailMessage mail = new MailMessage();

        //                    //if (EmailIds != null)
        //                    //{
        //                    //    mail.To = EmailIds.EMPEmail != null ? EmailIds.EMPEmail : "";
        //                    //    mail.Cc = EmailIds.RepoOffEmail != null ? EmailIds.RepoOffEmail : "";

        //                    //mail.To = "rajpal.yadav@koenig-solutions.com";
        //                    //mail.Bcc = "rajpal.yadav@koenig-solutions.com";
        //                    mail.To = "rick@koenig-solutions.com";
        //                    mail.Bcc = "rajpal.yadav@koenig-solutions.com";
        //                    mail.From = "info@koenig-solutions.com";
        //                    mail.Subject = model.Name + " wants to date for book seat of course " + model.CourseName;
        //                    string cetification = string.Empty;
        //                    mail.Body = @"<html>
        //                                <body>
        //                                <br/>
        //                                " + model.Name + @" wants to date for book seat.
        //                                  <br/>Email:-" + model.Email
        //                                    + @"<br/>City:-" + city
        //                                    + @"<br/>Contact Number:-" + model.Phone
        //                                    + @"<br/>Course:-" + model.CourseName
        //                                     + @"<br/>On Requset Date:-" + model.Date
        //                                    + "<br/><br/>Remark:-" + model.Remark + @"
        //                                    </body>
        //                                </html>";

        //                    mail.BodyFormat = MailFormat.Html;
        //                    SmtpMail.Send(mail);
        //                    // }
        //                }
        //                catch
        //                {

        //                }

        //            }
        //            catch
        //            {

        //            }

        //        }

        //        public void send_email_toinfo(EmeaEnquiry model, String country)
        //        {
        //            try
        //            {
        //                try { SmtpMail.SmtpServer = "LOCALHOST"; }
        //                catch { }
        //                try
        //                {
        //                    SessionHelper sessionHelper = new SessionHelper();
        //                    string Key = sessionHelper.AppSetting("subdomaiName");
        //                    //var EMPId = UnitofWork.RepoSubDomain.Where(x => x.SubDomainName == Key && x.IsActive == true).Select(x => x.EmpId).AsQueryable().FirstOrDefault();
        //                    //var EmailIds = (
        //                    //    from LN in PayrollUnitOfWork.PayrollDB.lnk_EmployeeRepManager
        //                    //    join EMP1 in PayrollUnitOfWork.PayrollDB.Mst_EmpDetail on LN.EmpCode equals EMP1.EmpCode
        //                    //    join EMP2 in PayrollUnitOfWork.PayrollDB.Mst_EmpDetail on LN.RepMngrCode equals EMP2.EmpCode into EMP3
        //                    //    from EMP2 in EMP3.DefaultIfEmpty()
        //                    //    where LN.EmpCode == EMPId && LN.IsActive == true && EMP1.IsActive == true
        //                    //    select new { RepoOffEmail = EMP2.OffEmail, EMPEmail = EMP1.OffEmail }
        //                    //    ).AsQueryable().FirstOrDefault();



        //                    MailMessage mail = new MailMessage();

        //                    //if (EmailIds != null)
        //                    //{
        //                    //mail.To = EmailIds.EMPEmail != null ? EmailIds.EMPEmail : "";
        //                    //mail.Cc = EmailIds.RepoOffEmail != null ? EmailIds.RepoOffEmail : "";

        //                    //mail.To = "rajpal.yadav@koenig-solutions.com";
        //                    //mail.Bcc = "rajpal.yadav@koenig-solutions.com";


        //                    mail.To = "rick@koenig-solutions.com";

        //                    mail.Bcc = "rajpal.yadav@koenig-solutions.com";
        //                    mail.From = "info@koenig-solutions.com";
        //                    mail.Subject = model.Name + " wants to book seat for course " + model.CourseName;
        //                    string cetification = string.Empty;
        //                    if (model.IsCertification)
        //                    {
        //                        cetification = "<br/><br/>Yes, I am interested in  certification.";
        //                    }
        //                    if (!string.IsNullOrEmpty(country))
        //                    {

        //                        mail.Body = @"<html>
        //                                <body>
        //                                <br/>
        //                                " + model.Name + @" wants to book seat.
        //                                  <br/>Email:-" + model.Email
        //                                      + @"<br/>Country:-" + country
        //                                      + @"<br/>Contact Number:-" + model.Phone
        //                                      + @"<br/>Course:-" + model.CourseName
        //                                      + @"<br/>Date:-" + model.ReservationDate
        //                                       + @"<br/>Time:-" + model.Time
        //                                      + "<br/><br/>Remark:-" + model.Remark + cetification + @"
        //                                    </body>
        //                                </html>";
        //                    }
        //                    else
        //                    {
        //                        mail.Body = @"<html>
        //                                <body>
        //                                <br/>
        //                                " + model.Name + @" wants to book seat.
        //                                  <br/>Email:-" + model.Email
        //                                         + @"<br/>Contact Number:-" + model.Phone
        //                                         + @"<br/>Course:-" + model.CourseName
        //                                         + @"<br/>Date:-" + model.ReservationDate
        //                                         + @"<br/>Time:-" + model.Time
        //                                         + "<br/><br/>Remark:-" + model.Remark + cetification + @"
        //                                    </body>
        //                                </html>";
        //                    }





        //                    mail.BodyFormat = MailFormat.Html;
        //                    SmtpMail.Send(mail);
        //                    //}
        //                }
        //                catch
        //                {

        //                }

        //            }
        //            catch
        //            {

        //            }

        //        }

        #endregion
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

        public ActionResult UserFeedback(string UserFeedback)
        {

            return View();
        }
        public JsonResult UserFeed(FeedbackParam obj)
        {

            string result = UserFeedbacks.GetClientFeedbackSubmited(obj.Id, obj.Feedback);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCitylist(int id)
        {
            var List = UnitOfWork.KoenigDB.tblCityLists.Where(x => x.CountryId == id && x.CityId > 0).Select(x => new { x.CityId, x.CityName }).ToList();
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        #region new Code for Course footer added on 15_7_2020
        [AjaxChildActionOnly]
        //[HttpPost]
        [OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        public ActionResult FooterCourse()
        {

            return PartialView(@"~\Views\Shared\_FooterCourse.cshtml");
        }

        #endregion

        #region OldCode withoutSocilamedia
        //[AjaxChildActionOnly]
        //[HttpPost]
        //[OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        //public ActionResult CourseEnqueryForm()
        //{

        //    return PartialView(@"~\Views\Shared\_EnquireCourse.cshtml", new Koenig.Web.Models.EnquireModel());
        //}
        #endregion
        #region Code withSocilamedia
        [AjaxChildActionOnly]
        [HttpPost]
        //[OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        public ActionResult CourseEnqueryForm(string Name, string Email)
        {
            var model = new Koenig.Web.Models.EnquireModel();
            model.Email = Email;
            model.Name = Name;
            if (!string.IsNullOrEmpty(Name) && !string.IsNullOrEmpty(Email))
            {
                model.SocialTracking = "LinkedInLogin";
            }

            return PartialView(@"~\Views\Shared\_EnquireCourse.cshtml", model);
        }
        #endregion
        #region Linked

        public ActionResult LinkedInLogin()
        {
            UriBuilder uriBuilder = new UriBuilder("https://www.linkedin.com/oauth/v2/authorization");
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);
            query["response_type"] = "code";
            query["client_id"] = "785j0mpw3pzy3p";
            query["redirect_uri"] = "https://www.koenig-solutions.com/";
            query["state"] = "xyzmpudqutlgadvnfkeada$cndowoclsjdfk";
            query["scope"] = "r_liteprofile r_emailaddress";
            uriBuilder.Query = query.ToString();
            return Redirect(uriBuilder.ToString());
        }
        #endregion

        #region Menu
        //[AjaxChildActionOnly]
        //[OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        //[OutputCache(Duration = 6000, VaryByParam = "none", Location = System.Web.UI.OutputCacheLocation.Server)]
        //[OutputCache(Duration = 6000)]
        public ActionResult ParentMenu()
        {
            ParentMenu model = new ParentMenu();
            //ICache _cache = new InMemoryCache();
            //model = _cache.GetOrSetParentMenu(() => GetParentMenu());
            return PartialView(@"~\Views\Shared\pv_ParentTopMenu.cshtml", model);
        }
        public ParentMenu GetParentMenu()
        {
            ParentMenu model = new ParentMenu();
            model.ParentTopMenuList = (from v in UnitOfWork.CourseMasterDB.MST_VENDOR
                                       join vc in UnitOfWork.CourseMasterDB.MST_CATEGOTY_LIST
                                    on v.VId equals vc.VendorId
                                       where vc.TechId == 0 && v.IsActive == true && v.VId != 57 && v.VId != 7 && vc.IsActive == true
                                       && v.IsAuthorised != 2 && v.frequency > 0
                                       orderby v.frequency descending
                                       select new ParentTopMenu
                                       {
                                           Url = vc.CUrl,
                                           Id = v.VId,
                                           Name = v.VName

                                       }).Take(15).AsQueryable().ToList();
            model.ParentTopMenuList.Add(new ParentTopMenu
            {
                Url = "sap-training-certification-courses",
                Id = 7,
                Name = "SAP"
            });
            model.CourseList = (from c in UnitOfWork.CourseMasterDB.MST_Course
                                    //  where InClause.Contains(c.CId)
                                orderby c.Frequency descending
                                select new ParentTopMenu
                                {
                                    Id = c.CId,
                                    Name = c.CName,
                                    Url = c.CourseURL.Replace(".aspx", "")
                                }

                ).Take(20).AsQueryable().ToList();
            var CourseList = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.CourseStatus == "Standard" && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != "" && x.CourseURL != null && x.CreatedOn != null).Select(x => new { x.CId, x.CName, x.CCode, x.CourseURL, x.CreatedOn }).OrderByDescending(x => x.CreatedOn).Take(20).AsQueryable().ToList();

            model.NewCourseList = CourseList.Select(c => new ParentTopMenu
            {
                Id = c.CId,
                Name = c.CName,
                Url = c.CourseURL.Replace(".aspx", "")

            }).ToList();

            return model;

        }

        public JsonResult GetTempParentMenu()
        {
            ParentMenu model = new ParentMenu();


            List<ParentTopMenu> ParentTopMenuList = (from v in UnitOfWork.CourseMasterDB.MST_VENDOR
                                                     join vc in UnitOfWork.CourseMasterDB.MST_CATEGOTY_LIST
                                                  on v.VId equals vc.VendorId
                                                     where vc.TechId == 0 && v.IsActive == true && v.VId != 57 && v.VId != 7 && vc.IsActive == true
                                                     && v.IsAuthorised != 2 && v.frequency > 0
                                                     orderby v.frequency descending
                                                     select new ParentTopMenu
                                                     {
                                                         Url = vc.CUrl,
                                                         Id = v.VId,
                                                         Name = v.VName

                                                     }).Take(15).AsQueryable().ToList();
            ParentTopMenuList.Add(new ParentTopMenu
            {
                Url = "sap-training-certification-courses",
                Id = 7,
                Name = "SAP"
            });

            model.ParentTopMenuList = new List<ParentTopMenu>();

            foreach (var x in ParentTopMenuList)
            {
                var menu = new ParentTopMenu
                {
                    Url = x.Url,
                    Id = x.Id,
                    Name = x.Name,
                    ChieldTopMenuList = GetChildMenu(x.Id)

                };
                model.ParentTopMenuList.Add(menu);
            }



            model.CourseList = (from c in UnitOfWork.CourseMasterDB.MST_Course
                                    //  where InClause.Contains(c.CId)
                                orderby c.Frequency descending
                                select new ParentTopMenu
                                {
                                    Id = c.CId,
                                    Name = c.CName,
                                    Url = c.CourseURL.Replace(".aspx", "")
                                }

                ).Take(20).AsQueryable().ToList();
            var CourseList = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.CourseStatus == "Standard" && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != "" && x.CourseURL != null && x.CreatedOn != null).Select(x => new { x.CId, x.CName, x.CCode, x.CourseURL, x.CreatedOn }).OrderByDescending(x => x.CreatedOn).Take(20).AsQueryable().ToList();

            model.NewCourseList = CourseList.Select(c => new ParentTopMenu
            {
                Id = c.CId,
                Name = c.CName,
                Url = c.CourseURL.Replace(".aspx", "")

            }).ToList();

            return Json(model, JsonRequestBehavior.AllowGet);

        }


        public ActionResult ChildMenu(int Id)
        {
            List<ChieldTopMenu> model = new List<ChieldTopMenu>();
            ICache _cache = new InMemoryCache();
            //model = _cache.GetOrSetData<ChieldTopMenu>((int Id1) => GetChildMenu(Id1), Id, new { ChieldId = Id }, new TimeSpan(24, 0, 0));
            model = _cache.GetOrSetParentChildMenu<ChieldTopMenu>((int Id1) => GetChildMenu(Id1), Id);
            return PartialView(@"~\Views\Shared\pv_ChildMenu.cshtml", model);
        }



        public List<ChieldTopMenu> GetChildMenu(int Id)
        {

            List<ChieldTopMenu> model = new List<ChieldTopMenu>();
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@VId",Id)
            };
            model = Utility.clsExecuteReader<ChieldTopMenu>.ExecuteReaderList("Proc_GetChildMenu_V1", param);
            return model;

        }
        [AjaxChildActionOnly]
        [OutputCache(Duration = 6000, VaryByParam = "Id", Location = System.Web.UI.OutputCacheLocation.Server)]
        public ActionResult ParentChildMenu(int Id)
        {
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@VendorId",Id)
            };
            var model = Utility.clsExecuteReader<ChieldTopMenu>.ExecuteReaderList("Proc_GetTopMenuTechnology", param);


            return PartialView(@"~\Views\Shared\pv_ParentChildMenu.cshtml", model);
        }


        #endregion


        #region MMenu
        [AjaxChildActionOnly]
        [OutputCache(Duration = 6000, VaryByParam = "none", Location = System.Web.UI.OutputCacheLocation.Client)]
        public ActionResult MParentMenu()
        {
            //ParentMenu model = new ParentMenu();
            //model.ParentTopMenuList = (from v in UnitOfWork.CourseMasterDB.MST_VENDOR
            //                           join vc in UnitOfWork.CourseMasterDB.MST_CATEGOTY_LIST
            //                        on v.VId equals vc.VendorId
            //                           where vc.TechId == 0 && v.IsActive == true && v.VId != 57 && vc.IsActive == true
            //                           && v.IsAuthorised != 2 && v.frequency > 0
            //                           orderby v.frequency descending
            //                           select new ParentTopMenu
            //                           {
            //                               Url = vc.CUrl,
            //                               Id = v.VId,
            //                               Name = v.VName

            //                           }).Take(10).AsQueryable().ToList();
            //model.CourseList = (from c in UnitOfWork.CourseMasterDB.MST_Course
            //                    where c.IsActive == true && c.IsDiscontinued == false && c.IsDuplicate == false && c.CourseStatus == "" && c.CourseURL != null && c.CourseURL != ""
            //                    orderby c.Frequency descending
            //                    select new ParentTopMenu
            //                    {
            //                        Id = c.CId,
            //                        Name = c.CName,
            //                        Url = c.CourseURL.Replace(".aspx", "")
            //                    }

            //    ).Take(20).AsQueryable().ToList();



            ParentMenu model = new ParentMenu();
            model.ParentTopMenuList = (from v in UnitOfWork.CourseMasterDB.MST_VENDOR
                                       join vc in UnitOfWork.CourseMasterDB.MST_CATEGOTY_LIST
                                    on v.VId equals vc.VendorId
                                       where vc.TechId == 0 && v.IsActive == true && v.VId != 57 && v.VId != 7 && vc.IsActive == true
                                       && v.IsAuthorised != 2 && v.frequency > 0
                                       orderby v.frequency descending
                                       select new ParentTopMenu
                                       {
                                           Url = vc.CUrl,
                                           Id = v.VId,
                                           Name = v.VName

                                       }).Take(15).AsQueryable().ToList();
            model.ParentTopMenuList.Add(new ParentTopMenu
            {
                Url = "sap-training-certification-courses",
                Id = 7,
                Name = "SAP"
            });
            model.CourseList = (from c in UnitOfWork.CourseMasterDB.MST_Course
                                    //  where InClause.Contains(c.CId)
                                orderby c.Frequency descending
                                select new ParentTopMenu
                                {
                                    Id = c.CId,
                                    Name = c.CName,
                                    Url = c.CourseURL.Replace(".aspx", "")
                                }

                ).Take(20).AsQueryable().ToList();
            var CourseList = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.CourseStatus == "Standard" && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != "" && x.CourseURL != null && x.CreatedOn != null).Select(x => new { x.CId, x.CName, x.CCode, x.CourseURL, x.CreatedOn }).OrderByDescending(x => x.CreatedOn).Take(20).AsQueryable().ToList();

            model.NewCourseList = CourseList.Select(c => new ParentTopMenu
            {
                Id = c.CId,
                Name = c.CName,
                Url = c.CourseURL.Replace(".aspx", "")

            }).ToList();

            return PartialView(@"~\Views\Shared\pv_MParentTopMenu.cshtml", model);
        }

        [AjaxChildActionOnly]
        [OutputCache(Duration = 6000, VaryByParam = "Id", Location = System.Web.UI.OutputCacheLocation.Client)]
        public ActionResult MParentChildMenu(int Id)
        {
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@VendorId",Id)
            };
            var model = Utility.clsExecuteReader<ChieldTopMenu>.ExecuteReaderList("Proc_GetTopMenuTechnology", param);


            return PartialView(@"~\Views\Shared\pv_MParentChildMenu.cshtml", model);
        }
        [AjaxChildActionOnly]
        [OutputCache(Duration = 6000, VaryByParam = "Id", Location = System.Web.UI.OutputCacheLocation.Client)]
        public ActionResult MChildMenu(int Id)
        {
            //System.Data.SqlClient.SqlParameter[] param = {
            //   new System.Data.SqlClient.SqlParameter("@TechId",Id)
            //};
            //var model = Utility.clsExecuteReader<ChieldTopMenu>.ExecuteReaderList("Proc_GetChildMenu", param);


            var model = (from c in UnitOfWork.CourseMasterDB.MST_Course
                         where c.VendorId == Id && c.IsActive == true && c.IsDiscontinued == false && c.IsDuplicate == false && c.CourseStatus == "standard" && c.CourseURL != null && c.CourseURL != ""
                         orderby c.Frequency descending
                         select new ChieldTopMenu
                         {
                             Id = c.CId,
                             Name = c.CName,
                             Url = c.CourseURL.Replace(".aspx", "")
                         }

               ).Take(30).AsQueryable().ToList();

            return PartialView(@"~\Views\Shared\pv_MChildMenu.cshtml", model);
        }


        #endregion

        #region ourPartner
        [AjaxChildActionOnly]
        // [HttpPost]
        [OutputCache(Duration = 6000, Location = OutputCacheLocation.Client)]
        public ActionResult GetOurPartners()
        {
            List<OurPartnersModel> model = new List<OurPartnersModel>();
            model = (from v in UnitOfWork.CourseMasterDB.MST_VENDOR
                     join vc in UnitOfWork.CourseMasterDB.MST_CATEGOTY_LIST
                  on v.VId equals vc.VendorId
                     where vc.TechId == 0 && v.IsActive == true && v.VId != 57 && vc.IsActive == true
                     && v.IsAuthorised == 1 && v.VId != 39
                     orderby v.frequency descending
                     select new OurPartnersModel
                     {
                         VendorUrl = vc.CUrl,
                         VendorName = v.VName,
                         CertificateLink = v.CertificateLink,
                         CertificateLogo = v.CertificateLogo,
                         LogoPath = v.IsAuthorised == 1 ? v.VLogoPath : ""

                     }).AsQueryable().ToList();

            return PartialView(@"~\Views\Home\Partial\pvOurPartners.cshtml", model);
        }
        #endregion
        #region send Email from search page
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult SerachEnquery(SearchSiteModel model)
        {
            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');

            var CounteyId = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.country_name == model.CountryName).Select(x => x.CountryId).FirstOrDefault();
            var re = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.CountryName, pageurl, null, model.Remark, null, null, CounteyId, 0, 0, false, IP, MacIp, 0);
            if (re.IsVerified)
            {
                send_serach_email_toinfo(model, pageurl);
            }
            return Json(new { IsStatus = true, Message = "success" }, JsonRequestBehavior.AllowGet);

        }

        [NonAction]
        public void send_serach_email_toinfo(SearchSiteModel model, string pageurl = null)
        {

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage mail = new MailMessage();
                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                mail.To = model.Email;
                mail.Cc = "info@koenig-solutions.com";
                mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                mail.From = "info@koenig-solutions.com";
                mail.Subject = "Enquiry via search box";
                mail.Body = @"<html>
                                <body>
                                <br/><br/>Name :- " + textInfo1.ToTitleCase(model.Name)
                                + "<br/>Email :- " + model.Email
                                + "<br/>Country :- " + textInfo1.ToTitleCase(model.CountryName);

                if (!string.IsNullOrEmpty(model.Phone))
                {
                    mail.Body = mail.Body + @"<br/>Phone :- " + model.Phone;
                }
                if (!string.IsNullOrEmpty(model.Remark))
                {
                    mail.Body = mail.Body + @"<br/>Remark :- " + model.Remark;
                }

                //mail.Body = mail.Body + @"<br/>Page Name:-" + pageurl
                mail.Body = mail.Body + @"<br/>Search keyword used was :- " + model.SerachKey
                              + @"</body>
                                   </html>";

                MailUtility.SendEnqurymail_v1(mail.To, mail.Subject, mail.Body);

                //mail.BodyFormat = MailFormat.Html;
                // SmtpMail.Send(mail);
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
        #endregion
        #region WebRegForm
        [AjaxChildActionOnly]
        [HttpPost]
        public ActionResult WebRegForm(string country, int WebId)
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

            return PartialView(@"~\Views\Home\Partial\pvwebinorRegistraion.cshtml", model);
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
        [CaptchaValidator(ErrorMessage = "Invalid input captcha.", RequiredMessage = "The captcha field is required.")]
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

                            //WebinarRegistration webinarRegistration = new WebinarRegistration();
                            //webinarRegistration.ClientID = (int)studentDetaisl.StdId;
                            //webinarRegistration.WebinarID = model.Id;
                            //webinarRegistration.DateOfClicking = DateTime.Now;
                            //webinarRegistration.URL = pageurl;
                            //UnitOfWork.KoenigDB.WebinarRegistrations.Add(webinarRegistration);
                            //UnitOfWork.KoenigDB.SaveChanges();


                            model.STId = clsEnquiry.InsertIntoWebinar((int)studentDetaisl.StdId, model.Email, model.Name, model.Phone, model.CountryName, model.CountryId, pageurl, model.City, model.Remark, model.CityId, model.Id, model.Source);


                            send_webinar_email_toinfo(model);
                        }
                        else
                        {
                            return Json(new { IsStatus = false, Message = "Already registered in webinar!" }, JsonRequestBehavior.AllowGet);
                        }

                    }
                    else
                    {

                        model.STId = clsEnquiry.InsertIntoWebinar(0, model.Email, model.Name, model.Phone, model.CountryName, model.CountryId, pageurl, model.City, model.Remark, model.CityId, model.Id, model.Source);
                        //MST_STUDENTDETAILS mST_STUDENTDETAILS = new MST_STUDENTDETAILS();
                        //mST_STUDENTDETAILS.Email = model.Email;
                        //mST_STUDENTDETAILS.Name = model.Name;
                        //mST_STUDENTDETAILS.Phone = model.Phone;
                        //mST_STUDENTDETAILS.Country = model.CountryName;
                        //mST_STUDENTDETAILS.CountryID = model.CountryId;
                        //mST_STUDENTDETAILS.City = model.City;
                        //mST_STUDENTDETAILS.CityId = model.CityId;
                        //mST_STUDENTDETAILS.Remark = model.Remark;
                        //UnitOfWork.KoenigDB.MST_STUDENTDETAILS.Add(mST_STUDENTDETAILS);
                        //UnitOfWork.KoenigDB.SaveChanges();

                        //WebinarRegistration webinarRegistration = new WebinarRegistration();
                        //webinarRegistration.ClientID = (int)mST_STUDENTDETAILS.StdId;
                        //webinarRegistration.WebinarID = model.Id;
                        //webinarRegistration.DateOfClicking = DateTime.Now;
                        //webinarRegistration.URL = pageurl;

                        //UnitOfWork.KoenigDB.WebinarRegistrations.Add(webinarRegistration);
                        //UnitOfWork.KoenigDB.SaveChanges();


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
        #region Old mail format
        //[NonAction]
        //public void send_webinar_email_toinfo(WebinarModel model)
        //{

        //    try { SmtpMail.SmtpServer = "LOCALHOST"; }
        //    catch { }
        //    try
        //    {
        //        string lointo = "";

        //        if (model.STId > 0)
        //        {
        //            lointo = @"<br/><br/><br/>Please Log into LET (Learning Enhancement Tool), for meeting link for the webinar:"
        //                                    + @"<br/><br/>Url: https://www.mykoenig.com/login"
        //                                      + @"<br/>Login Id:- " + model.Email
        //                                        + @"<br/>Password:- " + model.STId.ToString();
        //        }

        //        var webinarDetails = UnitOfWork.KoenigDB.WebinarTables.Where(x => x.WebinarID == model.Id).FirstOrDefault();
        //        if (webinarDetails != null)
        //        {
        //            var Convertdatetime = GetConvertedTime(webinarDetails.Date.GetValueOrDefault(), webinarDetails.Time, webinarDetails.TimeZone, model.CountryName);
        //            var Convertime = Convert.ToDateTime(Convertdatetime.Time);
        //            if (!string.IsNullOrEmpty(webinarDetails.WebinarUrl))
        //            {
        //                string _dur = string.Empty;
        //                if (webinarDetails.Duration > 10)
        //                {
        //                    _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
        //                }
        //                else
        //                {
        //                    if (webinarDetails.Duration == 1)
        //                    {
        //                        _dur = Convert.ToString(Convert.ToInt32(webinarDetails.Duration)) + " Hour";
        //                    }
        //                    else
        //                    {

        //                        _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
        //                    }

        //                }


        //                MailMessage mail = new MailMessage();
        //                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
        //                mail.To = model.Email;
        //                //mail.Cc = "info@koenig-solutions.com";
        //                mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
        //                mail.From = "info@koenig-solutions.com";
        //                mail.Subject = "Webinar Registration";
        //                mail.Body = @"<html>
        //                        <body>
        //                        <br/><br/>Dear " + textInfo1.ToTitleCase(model.Name)
        //                                + "<br/><br/>Thanks for the registration in the following Webinar."
        //                                + "<br/><br/>Title : " + textInfo1.ToTitleCase(webinarDetails.Topic)
        //                                + "<br/><br/>Date : " + Convertime.ToString("dd MMM yyyy")
        //                                + "<br/><br/>Time : " + Convertime.ToString("hh:mm tt") + " " + Convertdatetime.TimeZone
        //                                + "<br/><br/>Duration : " + _dur
        //                                + "<br/><br/>Country : " + model.CountryName
        //                                //+ "<br/><br/>Webinar Link : <a href=" + webinarDetails.WebinarUrl + ">Webinar Link</a>"
        //                                + "<br/><br/><a href=" + webinarDetails.WebinarUrl + ">Add to Calendar</a>"
        //                                   //+ "<br/><br/>The webinar is limited to max 100 attendant on first -come first-served basis."
        //                                   //+ "<br/><br/>Hoping to see you at the webinar. "
        //                                   + lointo
        //                                   + "<br/><br/>Looking forward to see you at the webinar. "
        //                                  + "<br/><br/>Thanks & Regards"
        //                                  + "<br/>Koenig Solutions"
        //                              + @"</body>
        //                           </html>";
        //                mail.BodyFormat = MailFormat.Html;
        //                // SmtpMail.Send(mail);
        //                MailUtility.WebinarEmail(mail.To, mail.Subject, mail.Body);

        //                var i = UnitOfWork.KoenigDB.WebSiteUpdateEmailStatus(null, mail.Body, mail.Subject, mail.To, mail.From, mail.Cc, mail.Bcc, "Website", "", 2149);
        //            }
        //            else
        //            {

        //                string _dur = string.Empty;
        //                if (webinarDetails.Duration > 10)
        //                {
        //                    _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
        //                }
        //                else
        //                {
        //                    if (webinarDetails.Duration == 1)
        //                    {
        //                        _dur = Convert.ToString(Convert.ToInt32(webinarDetails.Duration)) + " Hour";
        //                    }
        //                    else
        //                    {

        //                        _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
        //                    }


        //                }

        //                MailMessage mail = new MailMessage();
        //                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
        //                mail.To = model.Email;
        //                //mail.Cc = "info@koenig-solutions.com";
        //                mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
        //                mail.From = "info@koenig-solutions.com";
        //                mail.Subject = "Webinar Registration";
        //                mail.Body = @"<html>
        //                        <body>
        //                        <br/><br/>Dear " + textInfo1.ToTitleCase(model.Name)
        //                                + "<br/><br/>Thanks for the registration in the following Webinar."
        //                                + "<br/><br/>Title : " + textInfo1.ToTitleCase(webinarDetails.Topic)
        //                                + "<br/><br/>Date : " + Convertime.ToString("dd MMM yyyy")
        //                                + "<br/><br/>Time : " + Convertime.ToString("hh:mm tt") + " " + Convertdatetime.TimeZone
        //                                 + "<br/><br/>Duration : " + _dur
        //                                 + "<br/><br/>Country : " + model.CountryName
        //                                 //+ "<br/><br/>The webinar is limited to max 100 attendant on first -come first-served basis."
        //                                 // + "<br/><br/>Hoping to see you at the webinar. "
        //                                 + lointo
        //                                 + "<br/><br/>Looking forward to see you at the webinar. "
        //                                  + "<br/><br/>Thanks & Regards"
        //                                  + "<br/>Koenig Solutions"
        //                              + @"</body>
        //                           </html>";
        //                mail.BodyFormat = MailFormat.Html;
        //                //SmtpMail.Send(mail);
        //                MailUtility.WebinarEmail(mail.To, mail.Subject, mail.Body);
        //                var i = UnitOfWork.KoenigDB.WebSiteUpdateEmailStatus(null, mail.Body, mail.Subject, mail.To, mail.From, mail.Cc, mail.Bcc, "Website", "", 2149);
        //            }
        //        }
        //    }
        //    catch
        //    {

        //    }
        //}


        [NonAction]
        public void send_webinar_email_toinfo(WebinarModel model)
        {

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                string lointo = "";

                //if (model.STId > 0)
                //{
                //    lointo = @"<br/><br/><br/>Please Log into LET (Learning Enhancement Tool), for meeting link for the webinar:"
                //                            + @"<br/><br/>Url: https://www.mykoenig.com/login"
                //                              + @"<br/>Login Id:- " + model.Email
                //                                + @"<br/>Password:- " + model.STId.ToString();
                //}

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
                        mail.Subject = "Webinar Registration Confirmation";
                        mail.Body = @"<html>
                                <body>
                                <br/><br/><b>Dear " + textInfo1.ToTitleCase(model.Name)
                                        + ",</b><br/><br/>Thank you for registering for our webinar " + textInfo1.ToTitleCase(webinarDetails.Topic)  
                                        //+ "<br/><br/><b>Date/Time:</b>" + textInfo1.ToTitleCase(webinarDetails.Topic)
                                        + "<br/><br/><b>Date/Time:</b>" + Convertime.ToString("dd MMM yyyy hh:mm tt") + " " + Convertdatetime.TimeZone
                                        // + "<br/><br/>Time : " + Convertime.ToString("hh:mm tt") + " " + Convertdatetime.TimeZone
                                        // + "<br/><br/>Duration : " + _dur
                                        //  + "<br/><br/>Country : " + model.CountryName
                                        + "<br/><br/><b>Please click this URL to join at the mentioned time</b> : <a href=" + webinarDetails.WebinarUrl + ">Webinar joining link</a>"
                                        + "<br/><br/><a href=" + webinarDetails.WebinarUrl + ">Add to Calendar</a>"
                                           //+ "<br/><br/>The webinar is limited to max 100 attendant on first -come first-served basis."
                                           //+ "<br/><br/>Hoping to see you at the webinar. "
                                           + lointo
                                           + "<br/><br/>Looking forward to see you at the webinar. "
                                          + "<br/><br/>Best Regards,"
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
                                <br/><br/><b>Dear " + textInfo1.ToTitleCase(model.Name)
                                                                + ",</b><br/><br/>Thank you for registering for our webinar " + textInfo1.ToTitleCase(webinarDetails.Topic)  
                                                                //+ "<br/><br/><b>Date/Time:</b>" + textInfo1.ToTitleCase(webinarDetails.Topic)
                                                                + "<br/><br/><b>Date/Time:</b>" + Convertime.ToString("dd MMM yyyy hh:mm tt") + " " + Convertdatetime.TimeZone
                                                                // + "<br/><br/>Time : " + Convertime.ToString("hh:mm tt") + " " + Convertdatetime.TimeZone
                                                                // + "<br/><br/>Duration : " + _dur
                                                                //  + "<br/><br/>Country : " + model.CountryName
                                                                + "<br/><br/><b>Please click this URL to join at the mentioned time</b> : <a href=" + webinarDetails.WebinarUrl + ">Webinar joining link</a>"
                                                                + "<br/><br/><a href=" + webinarDetails.WebinarUrl + ">Add to Calendar</a>"
                                                                   //+ "<br/><br/>The webinar is limited to max 100 attendant on first -come first-served basis."
                                                                   //+ "<br/><br/>Hoping to see you at the webinar. "
                                                                   + lointo
                                                                   + "<br/><br/>Looking forward to see you at the webinar. "
                                                                  + "<br/><br/>Best Regards,"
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


        #endregion
        #region one-training
        public ActionResult GetOneOne(string Country)
        {
            OneOneTraingModel model = new OneOneTraingModel();

            var Zone = SessionHelper.GetZoneByIdbyCountryName(Country);
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.TimeZoneAbbreviation }).ToList();
            model.ddTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "TimeZoneAbbreviation", "TimeZoneAbbreviation", Zone.StandardName);

            return PartialView(@"~/Views/Home/Partial/pvOneOneTraining.cshtml", model);
        }
        [AjaxChildActionOnly]
        [HttpPost]
        [CaptchaValidator(
          ErrorMessage = "Invalid input captcha.",
          RequiredMessage = "The captcha field is required.")]
        public ActionResult PostOneOne(OneOneTraingModel model, bool captchaValid)
        {

            if (ModelState.IsValid)
            {
                if (captchaValid)
                {


                    string gclid = "";
                    if (TempData["gclid"] != null)
                    {
                        gclid = "?" + Convert.ToString(TempData["gclid"]);
                        TempData.Keep("gclid");
                    }


                    var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid;//GetCurrentUrl();

                    #region SendEmail
                    //var remark = "Time Zone:-" + model.TimeZone + "Start Date:-" + model.FromDate + "To Date:-" + model.ToDate + " Training Type:-" + (model.TraingType == "4" ? "4 Hours" : "8 Hours");
                    var remark = "Time Zone:-" + model.TimeZone + "Start Date:-" + model.FromDate + " Training Type:-" + (model.TraingType == "4" ? "4 Hours" : "8 Hours");

                    string countryName = SelectHelper.GetCountryName();
                    var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, null, countryName, pageurl, null, remark, null, null, model.CId, 0, 0, false, IP, MacIp, model.FormId);
                    if (a.IsVerified)
                    {
                        send_email_toinfo_OneToOne(model, pageurl);
                        TempData["Name"] = model.Name;
                        #endregion
                        return Json(new { IsStatus = true, Message = "success" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { IsStatus = false, Message = "Error: captcha is not valid." }, JsonRequestBehavior.AllowGet);
                    }

                }
                else
                {
                    //ViewBag.ErrMessage = "Error: captcha is not valid.";
                    return Json(new { IsStatus = false, Message = "Error: captcha is not valid." }, JsonRequestBehavior.AllowGet);
                }

            }
            return Json(new { IsStatus = false, Message = "Error: captcha is required." }, JsonRequestBehavior.AllowGet);

        }
        public ActionResult GetCourse(string prefix)
        {
            using (var db = new CourseMasterDBEntities())
            {
                var result = db.MST_Course.Where(x => (x.CName.Contains(prefix) || x.CCode.Contains(prefix)) && x.IsDuplicate == false && x.IsDiscontinued == false && x.CourseURL != null && x.CourseURL != "" && x.CourseStatus == "standard").Take(10).Select(x => new { x.CId, x.CName }).AsQueryable().ToList();
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public void send_email_toinfo_OneToOne(OneOneTraingModel model, string PageUrl)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {

                    MailMessage mail = new MailMessage();
                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com;";
                    mail.Bcc = "rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = model.Name + " wants to book seat for course " + model.CourseName;

                    mail.Body = @"<html>
                                <body>
                                <br/>
                                " + model.Name + @" wants to book seat.
                                  <br/>Email:-" + model.Email
                               + @"<br/>Course:-" + model.CourseName
                                  + @"<br/>Start Date:-" + model.FromDate
                                   //+ @"<br/>Date:-" + model.ToDate
                                   + @"<br/>Training Type:-" + model.TraingType + " Hours"
                                 + @"<br/>Time Zone:-" + model.TimeZone
                                 + @"<br/>Page-" + PageUrl
                                 + @"</body>
                                </html>";


                    mail.BodyFormat = MailFormat.Html;
                    SmtpMail.Send(mail);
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
        #endregion

        #region Microsoft Learn Chekout Process 

        public ActionResult Checkout(string offering, string msVisitorId)
        {
            CheckoutModel model = new CheckoutModel();
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            model.ddlCoutry = new SelectList(CountryList, "CountryId", "CountryName");
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.Id, x.TimeZoneAbbreviation }).ToList();
            model.ddlTimeZone = new SelectList(TimeZoneList, "Id", "TimeZoneAbbreviation");

            if (string.IsNullOrEmpty(offering))
            {
                model.CourseName = "";
                return View(model);
            }

            var data = new CheckoutModel();
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@offering_id",offering),
               new System.Data.SqlClient.SqlParameter("@type",1)
            };
            data = clsExecuteReader<CheckoutModel>.ExecuteReader("usp_microsoft_learn_operations", param);
            if (!string.IsNullOrEmpty(data.CourseName) && !string.IsNullOrEmpty(msVisitorId))
            {
                model.CourseName = data.CourseName;
                model.Price = data.Price;
                model.newPrice = data.Price * 100;
                model.DeliveryFormat = data.DeliveryFormat;
                model.Location = data.Location;
                model.Quantity = data.Quantity;
                model.OfferingId = offering;
                model.VisitorId = msVisitorId;
                model.Dates = data.StartDate.ToString() + " - " + data.EndDate.ToString();
                model.StartDate = data.StartDate;
                model.EventId = data.EventId;
                model.TimeZone = data.start_time.ToString() + " - " + data.end_time.ToString() + " (" + data.TimeZone + ")";
                //SqlParameter[] enrollmentParameter = {
                //new SqlParameter("@type",7),
                //new SqlParameter("@visitor_id",msVisitorId),
                //new SqlParameter("@offering_id",offering)
                //};
                //var checkEnrollment = clsExecuteReader<Enrollment>.ExecuteReader("usp_microsoft_learn_operations", enrollmentParameter);
                //if (string.IsNullOrEmpty(checkEnrollment.userId))
                //{
                //    EnrollVisitor(offering, msVisitorId);
                //}
            }
            else
            {
                model.CourseName = "";
            }

            return View(model);
        }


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
                    var checkEnrollment = clsExecuteReader<Enrollment>.ExecuteReader("usp_microsoft_learn_operations", enrollmentParameter);
                }
                else
                {
                    try { SmtpMail.SmtpServer = "LOCALHOST"; }
                    catch { }
                    try
                    {
                        MailMessage mail = new MailMessage();

                        mail.To = "mohammad.muqtada@koenig-solutions.com;";
                        mail.From = "info@koenig-solutions.com";
                        mail.Subject = "MS Learn Issue while Enrollements!";
                        mail.Body = success.ToString();
                        mail.BodyFormat = MailFormat.Html;
                        SmtpMail.Send(mail);
                    }
                    catch (Exception e)
                    {

                    }
                }


            }
            catch (Exception ex)
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    MailMessage mail = new MailMessage();

                    mail.To = "mohammad.muqtada@koenig-solutions.com;";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "MS Learn Issue while Enrollement!";
                    mail.Body = ex.Message;
                    mail.BodyFormat = MailFormat.Html;
                    SmtpMail.Send(mail);
                }
                catch (Exception e)
                {

                }
            }
        }


        [HttpPost]
        [Obsolete]
        public ActionResult Charge(string stripeToken, string stripeEmail)
        {
            var cityId = "0"; var zoneId = "0";
            var name = Convert.ToString(Request.Form["Name"]);
            var email = Convert.ToString(Request.Form["Email"]);
            var countryId = Convert.ToString(Request.Form["CountryId"]);
            var countryName = "";
            try
            {
                countryName = UnitOfWork.KoenigDB.MST_COUNTRY.Where(w => w.CountryId == Convert.ToInt32(countryId)).Select(s => s.CountryName).FirstOrDefault();
            }
            catch (Exception ex)
            {
                countryName = "";
            }

            try
            {
                cityId = Convert.ToString(Request.Form["CityId"]);
            }
            catch (Exception)
            {

            }
            try
            {
                zoneId = Convert.ToString(Request.Form["ZoneId"]);
            }
            catch
            {

            }
            var phone = Convert.ToString(Request.Form["Phone"]);
            var course = Convert.ToString(Request.Form["CourseName"]);
            var timezone = Convert.ToString(Request.Form["TimeZone"]);
            var dates = Convert.ToString(Request.Form["Dates"]);
            var location = Convert.ToString(Request.Form["Location"]);

            var price = Convert.ToInt32(Request.Form["Price"]);
            var offeringId = Convert.ToString(Request.Form["OfferingId"]);
            var visitorId = Convert.ToString(Request.Form["VisitorId"]);
            var eventId = Convert.ToString(Request.Form["EventId"]);
            var startDate = Convert.ToDateTime(Request.Form["StartDate"]).ToString("yyyy-MM-dd");
            var Currency = Convert.ToString(Request.Form["Currency"]);
            int BankId = Convert.ToInt32(Convert.ToString(Request.Form["BankId"]));
            //Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_TEST_PLACEHOLDER");
            //Stripe.StripeConf            //Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_USA_PLACEHOLDER");
            //Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_USA_PLACEHOLDER";iguration.ApiKey = "STRIPE_SK_TEST_PLACEHOLDER";


            if (Currency == "INR")
            {
                var Paymentstatus = Convert.ToString(Request.Form["Paymentstatus"]);
                if (Paymentstatus == "succeeded")
                {
                    stripeEmail = email;
                    send_email_PaymentConfirmation(stripeEmail, "", name, course, timezone, dates, location, price, countryName, Currency);

                    var seatleft = GetSeatDetails(offeringId, eventId, startDate);
                    UpdateOffering(offeringId, seatleft);
                    SqlParameter[] enrollmentParameter = {
                new SqlParameter("@type",7),
                new SqlParameter("@visitor_id",visitorId),
                new SqlParameter("@offering_id",offeringId)
                };
                    var checkEnrollment = clsExecuteReader<Enrollment>.ExecuteReader("usp_microsoft_learn_operations", enrollmentParameter);
                    if (string.IsNullOrEmpty(checkEnrollment.userId))
                    {
                        EnrollVisitor(offeringId, visitorId);
                    }
                    else
                    {
                        UpdateEnrollment(offeringId, visitorId);
                    }
                }
                else
                {
                    TempData["FailureCode"] = " Please contact to account team for a refund if your amount deducted.";
                    return RedirectToAction("Failure", "Payment");
                }

            }
            else
            {

                int NewBankId = 57;

                if (BankId > 0)
                {
                    NewBankId = BankId;
                    if (BankId == 67)
                    {

                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_DUBAI_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_DUBAI_PLACEHOLDER";//Stripe Dubai
                    }
                    else if (BankId == 60)
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_SINGAPORE_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_SINGAPORE_PLACEHOLDER"; //Stripe Singapore
                    }
                    else if (BankId == 57)
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_USA_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_USA_PLACEHOLDER";//Stripe USA Account
                    }
                    else if (BankId == 58)
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_UK_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_UK_PLACEHOLDER";//Stripe USA Account
                    }
                    else if (BankId == 62)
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

                    if (Currency.ToLower() == "eur" || Currency.ToLower() == "gbp" || Currency.ToLower() == "aud" || Currency.ToLower() == "sgd" || Currency.ToLower() == "cad")
                    {
                        Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_DUBAI_PLACEHOLDER");
                        Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_DUBAI_PLACEHOLDER";//Stripe Dubai

                    }
                    else if (Currency.ToLower() == "aed")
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
                //Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_TEST_PLACEHOLDER");
                //Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_TEST_PLACEHOLDER";
                var myCharge = new Stripe.ChargeCreateOptions();
                // always set these properties
                myCharge.Amount = price * 100;
                myCharge.Currency = Currency;
                myCharge.ReceiptEmail = stripeEmail;
                myCharge.Description = "Koenig Solutions Pvt. Ltd.";
                myCharge.Source = stripeToken;
                myCharge.Capture = true;
                var chargeService = new Stripe.ChargeService();
                Charge stripeCharge = chargeService.Create(myCharge);
                if (stripeCharge.Status == "succeeded")
                {
                    send_email_PaymentConfirmation(stripeEmail, stripeCharge.ReceiptUrl, name, course, timezone, dates, location, stripeCharge.Amount / 100, countryName, Currency);
                    Stripe.Invoice invoice = new Invoice();
                    invoice.CustomerEmail = stripeEmail;
                    invoice.CustomerName = name;
                    invoice.AmountPaid = stripeCharge.Amount / 100;
                    invoice.Id = stripeCharge.Id;
                    invoice.Currency = stripeCharge.Currency;
                    invoice.CustomerPhone = phone;
                    invoice.AccountCountry = countryId;
                    StripeInDataBase(invoice, cityId, zoneId, offeringId, visitorId);
                    invoice.AmountPaid = stripeCharge.Amount;
                    StripeInDataBase(invoice, 57);
                    var seatleft = GetSeatDetails(offeringId, eventId, startDate);
                    UpdateOffering(offeringId, seatleft);
                    SqlParameter[] enrollmentParameter = {
                new SqlParameter("@type",7),
                new SqlParameter("@visitor_id",visitorId),
                new SqlParameter("@offering_id",offeringId)
                };
                    var checkEnrollment = clsExecuteReader<Enrollment>.ExecuteReader("usp_microsoft_learn_operations", enrollmentParameter);
                    if (string.IsNullOrEmpty(checkEnrollment.userId))
                    {
                        EnrollVisitor(offeringId, visitorId);
                    }
                    else
                    {
                        UpdateEnrollment(offeringId, visitorId);
                    }
                }
                else
                {
                    TempData["FailureCode"] = " Please contact to account team for a refund if your amount deducted.";
                    return RedirectToAction("Failure", "Payment");
                }
            }

            TempData["Name"] = name;
            TempData["PhonNo"] = phone;
            return RedirectToAction("Thankyou", "Home", null);
        }
        public void UpdateEnrollment(string offeringId, string visitorId)
        {
            var jsonContent = Newtonsoft.Json.JsonConvert.SerializeObject(
                   new
                   {
                       statusUpdateDate = DateTime.Now.Date.ToString("yyyy-MM-dd"),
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
                    Method = HttpMethod.Put,
                    RequestUri = new Uri("https://wwliltbvtcore-apimgmt.azure-api.net/manage-enrollments/enrollments/" + visitorId + "/" + offeringId),
                    Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
                };
                var offeringResponse = client.SendAsync(httpRequestMessage);
                var success = offeringResponse.Result.StatusCode;
                if (Convert.ToInt32(success) >= 200 && Convert.ToInt32(success) <= 206)
                {
                    SqlParameter[] enrollmentParameter = {
                    new SqlParameter("@type",9),
                    new SqlParameter("@visitor_id",visitorId),
                    new SqlParameter("@offering_id",offeringId),
                    new SqlParameter("@name","Enrolled")
                };
                    var checkEnrollment = clsExecuteReader<Enrollment>.ExecuteReader("usp_microsoft_learn_operations", enrollmentParameter);
                }

            }
            catch (Exception ex)
            {

            }
        }

        public void UpdateOffering(string offering, int seatLeft)
        {
            if (seatLeft <= 0)
            {
                return;
            }
            else
            {
                seatLeft = seatLeft - 1;
            }
            var jsonContent = Newtonsoft.Json.JsonConvert.SerializeObject(
                   new
                   {
                       offeringId = offering,
                       seatsLeft = seatLeft
                   });
            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT header
                client.DefaultRequestHeaders.Add("x-api-version", "v1");
                client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", "20c54ea8c73b4509b6449433f9f5c19d");
                //client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", "c8621c108dd44d2c87ed96681b4b93a5");
                client.DefaultRequestHeaders.Add("Ocp-Apim-Trace", "true");
                var httpRequestMessage = new HttpRequestMessage
                {
                    Method = HttpMethod.Put,
                    //RequestUri = new Uri("https://wwliltbvtcore-apimgmt.azure-api.net/ilt-scheduling-partners/offerings"),
                    RequestUri = new Uri("https://wwliltprodcore-apimgmt.azure-api.net/ilt-scheduling-partners/offerings"),
                    Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
                };
                var offeringResponse = client.SendAsync(httpRequestMessage);
                var success = offeringResponse.Result.StatusCode;
                //var offeringResponseResult = offeringResponse.Content.ReadAsStringAsync().Result;
                //var result = JsonConvert.DeserializeObject<List<PostedOfferingResponse>>(offeringResponseResult);
            }
            catch (Exception ex)
            {

            }
        }

        public int GetSeatDetails(string offering, string eventId, string startDate)
        {
            try
            {
                //UriBuilder uriBuilder = new UriBuilder("https://wwliltbvtcore-apimgmt.azure-api.net/ilt-scheduling/offerings/");
                UriBuilder uriBuilder = new UriBuilder("https://wwliltprodcore-apimgmt.azure-api.net/ilt-scheduling/offerings/");
                var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                query["eventId"] = eventId;
                query["startDate"] = startDate;
                query["locale"] = "en-us";
                query["top"] = "50";
                uriBuilder.Query = query.ToString();

                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT header
                client.DefaultRequestHeaders.Add("x-api-version", "v1");
                client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", "20c54ea8c73b4509b6449433f9f5c19d");
                //client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", "c8621c108dd44d2c87ed96681b4b93a5");
                client.DefaultRequestHeaders.Add("Ocp-Apim-Trace", "true");
                var httpRequestMessage = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(uriBuilder.ToString()),
                };

                var offeringResponse = client.SendAsync(httpRequestMessage);
                var offeringResponseResult = offeringResponse.Result.Content.ReadAsStringAsync();
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<AllPostedOfferings>(offeringResponseResult.Result);
                var offeringdetails = result.results.Where(x => x.id == offering);
                var seatCount = offeringdetails.ToList()[0].seatsLeft;
                return seatCount;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        [NonAction]
        private void StripeInDataBase(Invoice obj, string cityid, string zoneid, string offeringId, string visitorId)
        {
            try
            {

                SqlCommand cmd = GetCommand();
                cmd.CommandText = "usp_microsoft_learn_operations";
                cmd.Parameters.AddWithValue("@name", obj.CustomerName);
                cmd.Parameters.AddWithValue("@email", obj.CustomerEmail);
                try
                {
                    cmd.Parameters.AddWithValue("@countryId", string.IsNullOrEmpty(obj.AccountCountry) ? 0 : Convert.ToInt32(obj.AccountCountry));
                }
                catch
                {
                    cmd.Parameters.AddWithValue("@countryId", 0);
                }
                try
                {
                    cmd.Parameters.AddWithValue("@cityId", string.IsNullOrEmpty(cityid) ? 0 : Convert.ToInt32(cityid));
                }
                catch
                {
                    cmd.Parameters.AddWithValue("@cityId", 0);
                }
                try
                {
                    cmd.Parameters.AddWithValue("@zoneId", string.IsNullOrEmpty(zoneid) ? 0 : Convert.ToInt32(zoneid));
                }
                catch (Exception)
                {
                    cmd.Parameters.AddWithValue("@zoneId", 0);
                }
                try
                {
                    cmd.Parameters.AddWithValue("@phone", obj.CustomerPhone);
                }
                catch
                {
                    cmd.Parameters.AddWithValue("@phone", 0);
                }
                cmd.Parameters.AddWithValue("@AmountPaid", obj.AmountPaid);
                cmd.Parameters.AddWithValue("@Currency", obj.Currency);
                cmd.Parameters.AddWithValue("@transactionId", obj.Id.ToString());
                cmd.Parameters.AddWithValue("@TransDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@offering_id", offeringId);
                cmd.Parameters.AddWithValue("@visitor_id", visitorId);
                cmd.Parameters.AddWithValue("@type", 2);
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


        public void send_email_PaymentConfirmation(string Email, string paymentreceipt, string name, string course, string timezone, string dates, string location, long amount, string country, string currency)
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
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;mohammad.muqtada@koenig-solutions.com";
                    mail.Cc = "info@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Your Booking for " + course;
                    var InsertIntoStudent = clsEnquiry.InsertIntoStudent(name, Email, country);
                    string lointo = "";
                    string _paymentreceipt = "";
                    if (InsertIntoStudent != null && InsertIntoStudent.SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your Booking, Courseware, Remote Lab, Instructor, CSM, Contacts available in LET :"
                                                + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                  + @"<br/>Login Id:- " + Email
                                                    + @"<br/>Password:- " + InsertIntoStudent.SId.ToString();
                    }
                    if (!string.IsNullOrEmpty(paymentreceipt))
                    {
                        _paymentreceipt = @" <tr style='background: #eee;'>
                                                            <td><b>Payment Receipt:</b></td>
                                                            " + string.Format("<td><a href = '{0}'> Get Receipt </a></td>", paymentreceipt) + @"
                                                        </tr>";
                    }

                    string _country = "";
                    if (!string.IsNullOrEmpty(country))
                    {
                        _country = @" <tr style='background: #eee;'>
                                                            <td><b>Country:</b></td>
                                                            <td>" + country + @"</td>
                                                        </tr>";
                    }
                    mail.Body = @"
                                           <html>
                                                 <body><p></br>We have Booked your course as follows: 
                                                        " + "" + @"</br></p>
                                                        <table style='border-color: #666;' cellpadding='10'>
                                                        <tr style='background: #eee;'>
                                                            <td><b>Name:</b></td>
                                                            <td>" + name + @"</td>
                                                        </tr>"
                                                    + _country +
                                                        @"<tr style='background: #eee;'>
                                                            <td><b>Course:</b></td>
                                                            <td>" + course + @"</td>
                                                        </tr>

                                                        <tr style='background: #eee;'>
                                                            <td><b>Amount:</b></td>
                                                            <td>" + currency + " " + amount.ToString("N0") + @"</td>
                                                        </tr>

                                                        <tr style='background: #eee;'>
                                                            <td><b>Date:</b></td>
                                                            <td>" + dates + @"</td>
                                                        </tr>

                                                        <tr style='background: #eee;'>
                                                            <td><b>Time:</b></td>
                                                            <td>" + timezone + @"</td>
                                                        </tr>
                                                        <tr style='background: #eee;'>
                                                            <td><b>Training Mode:</b></td>
                                                            <td>" + location + @"</td>
                                                        </tr>" + _paymentreceipt + "</table></br>You will shortly be contacted by a Customer Success Manager(CSM) to help with your queries." + lointo + "</body></html>";

                    //mail.Body = @"<html>
                    //            <body>
                    //            <br/>Your Transaction is successfull"
                    //          + @"<br/><br/>find your payment receipt:-<a href=" + paymentreceipt + ">" + paymentreceipt + "<a/>"
                    //          + @"</body>
                    //               </html>";
                    //mail.BodyFormat = MailFormat.Html;
                    MailUtility.PaymentSendEmail4(Email, mail.Subject, mail.Body);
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


        public static SqlCommand GetCommand()
        {
            string CS = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
            SqlConnection con = new SqlConnection(CS);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = con;
            return cmd;
        }
        #endregion
         [OutputCache(Duration = 6000, VaryByParam = "Id")]
        public async Task<ActionResult> VendorFaq(int Id)
      //  public ActionResult VendorFaq(int Id)
        {
            VendorTechnologyFAQModel model = new VendorTechnologyFAQModel();
            ICache _cache = new InMemoryCache();
            //var FAQ = _cache.GetOrSetVendor(() => UnitOfWork.KoenigDB.GetFAQById("Category", Id).Select(r => new vTechnologyFAQ()
            //{
            //    QuestionId = r.QuestionId,
            //    Question = r.Question,
            //    Answer = r.Answer
            //}).ToList(), new { VendorFAQId = Id }, new TimeSpan(24, 0, 0));
            model.FAQList = _cache.GetOrSetVendor(() => UnitOfWork.KoenigDB.GetFAQById("Category", Id).Select(r => new vTechnologyFAQ()
            {
                QuestionId = r.QuestionId,
                Question = r.Question,
                Answer = r.Answer
            }).ToList(), new { VendorFAQId = Id }, new TimeSpan(24, 0, 0));

            model.LinkAutoFAQList = GetAutoFAQ(Id);
            if (model.LinkAutoFAQList == null)
            {
                model.LinkAutoFAQList = new List<AutoFAQModelView>();
            }

            return PartialView(@"~\Views\Vendor\Partial\pvVendorFaq.cshtml", model);

        }
        public List<AutoFAQModelView> GetAutoFAQ(int Id)
        {
            List<AutoFAQModelView> model = new List<AutoFAQModelView>();


            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Id",Id),
                        new System.Data.SqlClient.SqlParameter("@type",1)

            }; model = Utility.clsExecuteReader<AutoFAQModelView>.ExecuteReaderList("PorcGetAutoFAQVT", param);


            return model;

        }
        //  [OutputCache(Duration = 600, VaryByParam = "CourseId;Country")]
        public ActionResult GetCourseFAQ(int CourseId, string country)
        {
            ICache _cache = new InMemoryCache();
            CourseDetailViewModel model = new CourseDetailViewModel();
            model = _cache.GetOrSetVendor(() => CourseFAQList(CourseId, country), new { CourseFAQId = CourseId }, new TimeSpan(24, 0, 0));
            //model = CourseFAQList(CourseId, country);
            return PartialView(@"~\Views\Course\Partial\pvCourseFAQ.cshtml", model);

        }
        public CourseDetailViewModel CourseFAQList(int CourseId, string country)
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
            return model;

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

        //  [OutputCache(Duration = 6000, VaryByParam = "CourseId;Type;Country")]
        public ActionResult GetCourseFeedback(int CourseId, String Type, string Country = "")
        {

            ICache _cache = new InMemoryCache();
            List<ClientFeedBack> model = new List<ClientFeedBack>();
            string Feedback = "";
            //model = _cache.GetOrSetVendor(() => FeedbackList(CourseId, Type, Country), new { CourseStudentFeedbackId = CourseId }, new TimeSpan(24, 0, 0));
            Feedback = _cache.GetOrSetVendor(() => CourseFeedbackList(CourseId, Type, Country), new { CourseStudentFeedbackId = CourseId }, new TimeSpan(24, 0, 0));
            if (!string.IsNullOrEmpty(Feedback))
            {
                model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ClientFeedBack>>(Feedback);

            }

            //return PartialView(model);
            ViewBag.Country = Country;

            if (model != null)
            {

                var feed = model.Where(x => x.TextAnswer.Length > 50).FirstOrDefault();
                if (feed != null)
                {
                    ViewBag.ReviewerName = feed.StudentName;
                    ViewBag.ReviewerFeedback = feed.TextAnswer.Replace("A2.", "").Replace("A1.", "").Replace("A3.", "").Replace("<i>", "").Replace("</i>", "");
                }
            }


            return PartialView(@"~\Views\Widget\Feedback.cshtml", model);
        }
        public string CourseFeedbackList(int CourseId, String Type, string Country = "")
        {

            List<ClientFeedBack> feedbackList = new List<ClientFeedBack>();
            var feedback = string.Empty;
            using (var db = new KoeingEntities())
            {
                DateTime startDate = DateTime.Now.AddDays(-1);
                DateTime endDate = DateTime.Now.AddDays(1);
                feedback = db.Mst_CourseFeedback.Where(x => x.CourseId == CourseId &&
               x.UpdatedDate >= startDate && x.UpdatedDate <= endDate).Select(x => x.FeedBack).FirstOrDefault();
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

            };

                var amt = Utility.clsExecuteReader<ClientFeedbackModel>.ExecuteReader("AddUpdateCourseFeedBack", param);

            }
            //return feedbackList;
            return feedback;
        }

        //[OutputCache(Duration = 6000, VaryByParam = "CourseId;Type;Country")]
        //public ActionResult GetCourseFeedbackasync(int CourseId, String Type, string Country = "")
        //{

        //    ICache _cache = new InMemoryCache();
        //    List<ClientFeedBack> model = new List<ClientFeedBack>();
        //    model = _cache.GetOrSetVendor(() => FeedbackList(CourseId, Type, Country), new { CourseStudentFeedbackId = CourseId }, new TimeSpan(24, 0, 0));

        //    return Json(model, JsonRequestBehavior.AllowGet);
        //    //return PartialView(model);
        //    //ViewBag.Country = Country;

        //    //if (model != null)
        //    //{

        //    //    var feed = model.Where(x => x.TextAnswer.Length > 50).FirstOrDefault();
        //    //    if (feed != null)
        //    //    {
        //    //        ViewBag.ReviewerName = feed.StudentName;
        //    //        ViewBag.ReviewerFeedback = feed.TextAnswer.Replace("A2.", "").Replace("A1.", "").Replace("A3.", "").Replace("<i>", "").Replace("</i>", "");
        //    //    }
        //    //}


        //    // return PartialView(@"~\Views\Widget\Feedback.cshtml", model);
        //}

        // [OutputCache(Duration = 6000, VaryByParam = "VendorId;Type;Country")]
        public async Task<ActionResult> GetVendorFeedback(int VendorId, String Type, string Country = "")
        {

            ICache _cache = new InMemoryCache();
            List<ClientFeedBack> model = new List<ClientFeedBack>();
            model = await _cache.GetOrSetVendor(() => FeedbackList(VendorId, Type, Country), new { VendorStudentFeedbackId = VendorId }, new TimeSpan(24, 0, 0));
            ViewBag.Country = Country;
            //return PartialView(model);
            return PartialView(@"~\Views\Widget\Feedback.cshtml", model);
        }
        public async Task<ActionResult> GetTechFeedback(int Id, String Type, string Country = "")
        {

            ICache _cache = new InMemoryCache();
            List<ClientFeedBack> model = new List<ClientFeedBack>();
            model = await _cache.GetOrSetVendor(() => FeedbackList(Id, Type, Country), new { TechStudentFeedbackId = Id }, new TimeSpan(24, 0, 0));
            ViewBag.Country = Country;
            //return PartialView(model);
            return PartialView(@"~\Views\Widget\Feedback.cshtml", model);
        }
        public async Task<List<ClientFeedBack>> FeedbackList(int CourseId, String Type, string Country = "")
        {

            List<ClientFeedBack> feedbackList = new List<ClientFeedBack>();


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


            return feedbackList;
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

        //[OutputCache(Duration = 7000, VaryByParam = "Contact")]
        [HttpPost]
        [ValidateAntiForgeryToken()]
        [Obsolete]
        [CaptchaValidator(
        ErrorMessage = "Invalid input captcha.",
        RequiredMessage = "The captcha field is required.")]
        public ActionResult EnquiryForm(EnquireFormModel model, bool captchaValid)
        {
            if (captchaValid)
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

                #region SendEmail
                try
                {
                    var pageurl = Request.UrlReferrer.ToString() + gclid + gclid_Session;//GetCurrentUrl();
                    var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, model.Remark, model.VendorId, model.TechId, model.CourseId, model.CountryId, model.CityId, model.IsCallBack, IP, MacIp, model.FormId);
                    MailUtility _mailUtility = new MailUtility();
                    _mailUtility.EnquiryFormMail(model, pageurl);
                }

                catch
                {

                }
                #endregion


                ViewBag.Message = "success";
                TempData["ContactMessage"] = "success";
                TempData["Name"] = model.Name;
                return Json(new { IsStatus = true, Message = "success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                //ViewBag.ErrMessage = "Error: captcha is not valid.";
                return Json(new { IsStatus = false, Message = "Error: captcha is not valid." }, JsonRequestBehavior.AllowGet);
            }

        }
        public ActionResult IsVisitor()
        {
            try
            {
                if (Session["IsVisited"] == null)
                {
                    var MacIp = SelectHelper.GetMacAddress();
                    var IP = SelectHelper.GetIP();
                    var vis = UnitOfWork.KoenigDB.proc_UpdateVisitor(IP, MacIp, "");
                    Session["IsVisited"] = true;

                }
            }
            catch (Exception)
            {


            }

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ReferrerUrl(string Url)
        {
            try
            {
                if (string.IsNullOrEmpty(Url))
                {
                    Url = "Direct";
                }
                if (Session["IsNewUrlReferrer"] == null)
                {
                    var IP = SelectHelper.GetIP();
                    var vis = UnitOfWork.KoenigDB.AddUpdateUrlReferrer(IP, Url);
                    Session["IsNewUrlReferrer"] = IP;
                }
            }
            catch (Exception ex)
            {
                var IP = SelectHelper.GetIP();
                var vis = UnitOfWork.KoenigDB.AddUpdateUrlReferrer(IP, Url);
                MailUtility.ExptionMail(ex, Url + " ,UrlReferrer");

            }

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetCareer(int Id)
        {
            CareerModel model = new CareerModel();
            model.JobId = Id;
            return PartialView(@"~\Views\Home\Partial\pvCareer.cshtml", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken()]
        public ActionResult ApplyNow(CareerModel model)
        {
            string FileName = string.Empty;
            string FilePath = string.Empty;
            bool message = false;
            bool IsStatus = false;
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

            if (ModelState.IsValid)
            {
                try
                {


                    if (model.Resume != null && model.Resume.ContentLength > 0)
                    {

                        string _fileName = System.IO.Path.GetFileName(model.Resume.FileName);
                        string Extention = System.IO.Path.GetExtension(model.Resume.FileName);

                        var Name = string.Empty;
                        if (!string.IsNullOrEmpty(model.Name))
                        {
                            Name = model.Name.Replace(" ", "");
                        }
                        FileName = Name + DateTime.Now.ToString("dd_MM_hh_mm_ss") + Extention;
                        string _path = System.IO.Path.Combine(Server.MapPath("~/CourseContent/CandidateResume/"), FileName);
                        FilePath = string.Concat("https://www.koenig-solutions.com/CourseContent/CandidateResume/", FileName);
                        if (!System.IO.File.Exists(_path))
                        {
                            model.Resume.SaveAs(_path);
                            //  UnitOfWork.KoenigDB.Proc_InsertHiring(model.JobId, model.Name, model.Email, model.Phone, model.Skill, model.CurrentSalary, model.ExpectedSalary, model.RelevantExp, model.CurrentLocation, model.NoticePeriod, FilePath);
                            var pageurl = Request.UrlReferrer.ToString();
                            clsEnquiry.InsertHiring(model.JobId, model.Name, model.Email, model.Phone, model.Skill, model.CurrentSalary ?? 0, model.ExpectedSalary ?? 0, model.RelevantExp ?? 0, model.CurrentLocation, model.NoticePeriod ?? 0, FilePath, model.LinkedinProfile, pageurl);
                            IsStatus = true;
                            var PositionName = UnitOfWork.KoenigDB.GetJobList().Where(x => x.Id == model.JobId).Select(x => x.Position).FirstOrDefault();
                            if (!string.IsNullOrEmpty(PositionName))
                            {
                                MailUtility.careerPageMail(model.Name, PositionName, model.Email, model.Phone, FileName, model.LinkedinProfile);
                            }

                        }
                    }
                    else if (!string.IsNullOrEmpty(model.LinkedinProfile))
                    {


                        string IsUrlReferrer = "";
                        if (Session["IsUrlReferrer"] != null)
                        {
                            IsUrlReferrer = Convert.ToString(Session["IsUrlReferrer"]);
                        }
                        var pageurl = Request.UrlReferrer.ToString() + " IsUrlReferrer" + IsUrlReferrer + " " + gclid + gclid_Session;

                        clsEnquiry.InsertHiring(model.JobId, model.Name, model.Email, model.Phone, model.Skill, model.CurrentSalary ?? 0, model.ExpectedSalary ?? 0, model.RelevantExp ?? 0, model.CurrentLocation, model.NoticePeriod ?? 0, FilePath, model.LinkedinProfile, pageurl);
                        IsStatus = true;
                        var PositionName = UnitOfWork.KoenigDB.GetJobList().Where(x => x.Id == model.JobId).Select(x => x.Position).FirstOrDefault();
                        if (!string.IsNullOrEmpty(PositionName))
                        {
                            MailUtility.careerPageMail(model.Name, PositionName, model.Email, model.Phone, FileName, model.LinkedinProfile);
                        }
                    }
                    else
                    {
                        message = true;
                    }
                }
                catch (Exception ex)
                {

                    IsStatus = false;
                }
            }

            return Json(new { IsStatus, Message = message }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetCareerBottomEnquiry()
        {
            CareerEnquireModel model = new CareerEnquireModel();

            return PartialView(@"~\Views\home\Partial\pvButtomCareer.cshtml", model);
        }
        [AjaxChildActionOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CareerBottomEnquiry(CareerEnquireModel model)
        {
            bool IsVerified = true;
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

                string IsUrlReferrer = "";
                if (Session["IsUrlReferrer"] != null)
                {
                    IsUrlReferrer = Convert.ToString(Session["IsUrlReferrer"]);
                }
                var pageurl = Request.UrlReferrer.ToString() + " IsUrlReferrer" + IsUrlReferrer + " " + gclid + gclid_Session;

                //var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, model.Remark, 0, 0, 0, model.CountryId, CityId, model.IsCallBack, IP, MacIp, model.FormId);
                //IsVerified = a.IsVerified;

                #region SendEmail


                if (model.Resume != null && model.Resume.ContentLength > 0)
                {
                    string FileName = "";
                    string FilePath = "";
                    string Remark = "";
                    string _fileName = System.IO.Path.GetFileName(model.Resume.FileName);
                    string Extention = System.IO.Path.GetExtension(model.Resume.FileName);

                    var Name = string.Empty;
                    if (!string.IsNullOrEmpty(model.Name))
                    {
                        Name = model.Name.Replace(" ", "");
                    }

                    FileName = Name + DateTime.Now.ToString("dd_MM_hh_mm_ss") + Extention;
                    string _path = System.IO.Path.Combine(Server.MapPath("~/CourseContent/CandidateResume/"), FileName);
                    FilePath = string.Concat("https://www.koenig-solutions.com/CourseContent/CandidateResume/", FileName);
                    if (!System.IO.File.Exists(_path))
                    {
                        model.Resume.SaveAs(_path);
                        Remark = model.Remark;
                        if (model.IsCallBack)
                        {
                            Remark = Remark + " Is Call Back Request?: Yes";
                        }
                        try
                        {

                            clsEnquiry.InsertHiring_ButtomEnquery(model.Name, model.Email, model.Phone, FilePath, Remark, model.Country, model.City, pageurl);
                            //  UnitOfWork.KoenigDB.Proc_InsertHiring_ButtomEnquery(model.Name, model.Email, model.Phone, FilePath, Remark, model.Country, model.City);
                            MailUtility.SendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, "", model.IsCallBack, FileName);

                        }
                        catch (Exception ex)
                        {

                            var ss = ex.Message;
                        }


                    }
                }


                #endregion
                TempData["Name"] = model.Name;
                return Json(new { IsStatus = true, IsVerified });
            }
            else
            {
                ViewBag.ErrMessage = "Error: captcha is not valid.";
                return PartialView(model);
            }

            //}
            return PartialView(model);
        }

        #region WebRegForm
        [AjaxChildActionOnly]
        [HttpPost]
        public ActionResult WebRequestRegForm(string country)
        {
            var model = new WebinarRequestModel();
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


            return PartialView(@"~\Views\Home\Partial\pvwebinorRequestRegistraion.cshtml", model);
        }


        [AjaxChildActionOnly]
        [HttpPost]
        public ActionResult WebReqReg(WebinarRequestModel model)
        {
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }

            if (ModelState.IsValid)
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
                var remark = "Topic:" + model.Topic + " Remark" + model.Remark;
                var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.CountryName, pageurl, model.City, remark, null, null, null, model.CountryId, model.CityId, false, IP, MacIp, model.FormId);
                if (_result.IsVerified)
                {

                    TempData["Name"] = model.Name;
                    model.IsVerified = _result.IsVerified;
                }
                else
                {
                    model.IsVerified = _result.IsVerified;
                }

                return Json(new { model }, JsonRequestBehavior.AllowGet);
            }
            else
            {

                return Json(new { IsStatus = false, Message = "Error: captcha is not valid." }, JsonRequestBehavior.AllowGet);
            }


        }
        //[NonAction]
        //public void send_webinar_email_toinfo(WebinarModel model)
        //{

        //    try { SmtpMail.SmtpServer = "LOCALHOST"; }
        //    catch { }
        //    try
        //    {
        //        var webinarDetails = UnitOfWork.KoenigDB.WebinarTables.Where(x => x.WebinarID == model.Id).FirstOrDefault();
        //        if (webinarDetails != null)
        //        {
        //            var Convertdatetime = GetConvertedTime(webinarDetails.Date.GetValueOrDefault(), webinarDetails.Time, webinarDetails.TimeZone, model.CountryName);
        //            var Convertime = Convert.ToDateTime(Convertdatetime.Time);
        //            if (!string.IsNullOrEmpty(webinarDetails.WebinarUrl))
        //            {
        //                string _dur = string.Empty;
        //                if (webinarDetails.Duration > 10)
        //                {
        //                    _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
        //                }
        //                else
        //                {
        //                    if (webinarDetails.Duration == 1)
        //                    {
        //                        _dur = Convert.ToString(Convert.ToInt32(webinarDetails.Duration)) + " Hour";
        //                    }
        //                    else
        //                    {

        //                        _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
        //                    }

        //                }
        //                MailMessage mail = new MailMessage();
        //                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
        //                mail.To = model.Email;
        //                mail.Cc = "info@koenig-solutions.com";
        //                mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
        //                mail.From = "info@koenig-solutions.com";
        //                mail.Subject = "Webinar Registration";
        //                mail.Body = @"<html>
        //                        <body>
        //                        <br/><br/>Dear " + textInfo1.ToTitleCase(model.Name)
        //                                + "<br/><br/>Thanks for the registration in the following Webinar."
        //                                + "<br/><br/>Title : " + textInfo1.ToTitleCase(webinarDetails.Topic)
        //                                + "<br/><br/>Date : " + webinarDetails.Date.GetValueOrDefault().ToString("dd/MM/yyyy")
        //                                + "<br/><br/>Time : " + Convertime.ToString("hh:mm tt") + " " + Convertdatetime.TimeZone
        //                                + "<br/><br/>Duration : " + _dur
        //                                + "<br/><br/>Webinar Link : <a href=" + webinarDetails.WebinarUrl + ">" + webinarDetails.WebinarUrl + "</a>"
        //                                + "<br/><br/>The webinar is limited to max 100 attendant on first -come first-served basis."
        //                                  + "<br/><br/>Hoping to see you at the webinar. "
        //                                  + "<br/><br/>Thanks & Regards"
        //                                  + "<br/>Koenig Solutions"
        //                              + @"</body>
        //                           </html>";
        //                mail.BodyFormat = MailFormat.Html;
        //                SmtpMail.Send(mail);
        //            }
        //            else
        //            {

        //                string _dur = string.Empty;
        //                if (webinarDetails.Duration > 10)
        //                {
        //                    _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
        //                }
        //                else
        //                {
        //                    if (webinarDetails.Duration == 1)
        //                    {
        //                        _dur = Convert.ToString(Convert.ToInt32(webinarDetails.Duration)) + " Hour";
        //                    }
        //                    else
        //                    {

        //                        _dur = Convert.ToString(webinarDetails.Duration) + " Hours";
        //                    }


        //                }

        //                MailMessage mail = new MailMessage();
        //                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
        //                mail.To = model.Email;
        //                mail.Cc = "info@koenig-solutions.com";
        //                mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
        //                mail.From = "info@koenig-solutions.com";
        //                mail.Subject = "Webinar Registration";
        //                mail.Body = @"<html>
        //                        <body>
        //                        <br/><br/>Dear " + textInfo1.ToTitleCase(model.Name)
        //                                + "<br/><br/>Thanks for the registration in the following Webinar."
        //                                + "<br/><br/>Title : " + textInfo1.ToTitleCase(webinarDetails.Topic)
        //                                + "<br/><br/>Date : " + webinarDetails.Date.GetValueOrDefault().ToString("dd/MM/yyyy")
        //                                + "<br/><br/>Time : " + Convertime.ToString("hh:mm tt") + " " + Convertdatetime.TimeZone
        //                                 + "<br/><br/>Duration : " + _dur
        //                                + "<br/><br/>The webinar is limited to max 100 attendant on first -come first-served basis."
        //                                  + "<br/><br/>Hoping to see you at the webinar. "
        //                                  + "<br/><br/>Thanks & Regards"
        //                                  + "<br/>Koenig Solutions"
        //                              + @"</body>
        //                           </html>";
        //                mail.BodyFormat = MailFormat.Html;
        //                SmtpMail.Send(mail);

        //            }
        //        }
        //    }
        //    catch
        //    {

        //    }
        //}

        #endregion

        #region MyRegion

        public ActionResult GetOutstandingFreelancer()
        {
            List<OutstandingFreelancerModel> model = new List<OutstandingFreelancerModel>();
            model = UnitOfWork.KoenigDB.getOutstandingFreelancer(0, "", 0, "", "").Select(x => new OutstandingFreelancerModel { CourseName = x.SUGGESTED, Id = x.Id, StatusName = x.StatusName, TotolCount = x.TotolCount ?? 0 }).ToList();
            return PartialView(@"~\Views\Home\Partial\pvOutstandingFreelancer.cshtml", model);
        }
        public ActionResult GetOutstandingFreelancerPaging(int Index, string Text, string Text1, string Text2)
        {
            List<OutstandingFreelancerModel> model = new List<OutstandingFreelancerModel>();
            model = UnitOfWork.KoenigDB.getOutstandingFreelancer(Index, Text, 0, Text1, Text2).Select(x => new OutstandingFreelancerModel { CourseName = x.SUGGESTED, Id = x.Id, StatusName = x.StatusName, TotolCount = x.TotolCount ?? 0 }).ToList();
            return PartialView(@"~\Views\Home\Partial\pvOutstandingFreelancerlist.cshtml", model);
        }
        public ActionResult GetOutstandingFreelancerSearcText(string Text, string Text1, string Text2)
        {
            List<OutstandingFreelancerModel> model = new List<OutstandingFreelancerModel>();
            model = UnitOfWork.KoenigDB.getOutstandingFreelancer(0, Text, 0, Text1, Text2).Select(x => new OutstandingFreelancerModel { CourseName = x.SUGGESTED, Id = x.Id, StatusName = x.StatusName, TotolCount = x.TotolCount ?? 0 }).ToList();
            return PartialView(@"~\Views\Home\Partial\pvOutstandingFreelancer.cshtml", model);
        }
        public ActionResult GetOutstandingFreelancerCoursename(int Id)
        {
            string Course = "";
            Course = UnitOfWork.KoenigDB.getOutstandingFreelancer(0, "", Id, "", "").Select(x => x.SUGGESTED).FirstOrDefault();
            return Json(new { Course }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetFreelancer()
        {
            FreelancerTrainersModel model = new FreelancerTrainersModel();

            return PartialView(@"~\Views\Home\Partial\pvFreelancer.cshtml", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken()]
        public ActionResult FreelancerApplyNow(FreelancerTrainersModel model)
        {
            string FileName = string.Empty;

            bool IsStatus = false;
            if (ModelState.IsValid)
            {
                try
                {


                    if (model.Resume != null && model.Resume.ContentLength > 0)
                    {

                        string _fileName = System.IO.Path.GetFileName(model.Resume.FileName);
                        string Extention = System.IO.Path.GetExtension(model.Resume.FileName);

                        var Name = string.Empty;
                        if (!string.IsNullOrEmpty(model.Name))
                        { Name = model.Name.Replace(" ", ""); }

                        FileName = Name + DateTime.Now.ToString("dd_MM_hh_mm_ss") + Extention;
                        string _path = System.IO.Path.Combine(Server.MapPath("~/CourseContent/FreelancerTrainersResume/"), FileName);
                        string pageurl = Request.UrlReferrer.ToString().Split('?').FirstOrDefault();
                        if (!System.IO.File.Exists(_path))
                        {
                            model.Resume.SaveAs(_path);
                            IsStatus = true;
                            MailUtility.send_email_for_FreelancerApplyNow(model, pageurl, FileName);

                        }
                    }
                }
                catch (Exception ex)
                {

                    IsStatus = false;
                }
            }

            return Json(new { IsStatus }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetEmpanelFreelancerTrainer(string Cuntry)
        {
            TopFreelancerTrainersModel model = new TopFreelancerTrainersModel();
            model.Country = Cuntry;
            return PartialView(@"~\Views\Home\Partial\pvFreelancerTrainer.cshtml", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken()]
        public ActionResult EmpanelFreelancerTrainer(TopFreelancerTrainersModel model)
        {
            string FileName = string.Empty;

            bool IsStatus = false;
            if (ModelState.IsValid)
            {
                try
                {


                    if (model.TrainerResume != null && model.TrainerResume.ContentLength > 0)
                    {

                        string _fileName = System.IO.Path.GetFileName(model.TrainerResume.FileName);
                        string Extention = System.IO.Path.GetExtension(model.TrainerResume.FileName);

                        var Name = string.Empty;
                        if (!string.IsNullOrEmpty(model.Name))
                        { Name = model.Name.Replace(" ", ""); }

                        FileName = Name + DateTime.Now.ToString("dd_MM_hh_mm_ss") + Extention;
                        string _path = System.IO.Path.Combine(Server.MapPath("~/CourseContent/FreelancerTrainersResume/"), FileName);
                        string pageurl = Request.UrlReferrer.ToString().Split('?').FirstOrDefault();
                        if (!System.IO.File.Exists(_path))
                        {
                            model.TrainerResume.SaveAs(_path);
                            IsStatus = true;
                            MailUtility.send_email_for_FreelancerApply(model, pageurl, FileName);

                        }
                    }
                }
                catch (Exception ex)
                {

                    IsStatus = false;
                }
            }

            return Json(new { IsStatus }, JsonRequestBehavior.AllowGet);
        }
        #endregion


        #region Top Intro
        public async Task<ActionResult> GetHomeIntro(string Continent = "")
        {
            ViewBag.NewContinent = Continent;
            return PartialView(@"~\Views\home\Partial\_pvHomeTopIntro.cshtml");
        }

        public ActionResult IsCookieAccepted()
        {
            bool _IsCookieAccepted = true;
            Koenig.Web.Utility.CustomCookies.IsCookieAccepted = true;
            return Json(new { IsCookieAccepted = _IsCookieAccepted }, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> GetIsCookieAccepted()
        {
            bool _IsCookieAccepted = false;
            _IsCookieAccepted = CustomCookies.IsCookieAccepted;
            return Json(new { IsCookieAccepted = _IsCookieAccepted }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        public ActionResult MicrosoftSecurityWorkhopRegForm(string country)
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
            return PartialView(@"~\Views\Home\Partial\pvMicrosoftSecurityWorkhop.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewBottomEnquiry(ButtomEnquireModel _model)
        {
            var model = _model;
            bool captchaValid = true;
            bool IsVerifed = false;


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
                    string Remark = model.Remark + " " + model.Date;
                    var _result = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, Remark, model.VendorId, model.TechId, model.CourseId, model.CountryId, CityId, model.IsCallBack, IP, MacIp, model.FormId);
                    IsVerifed = _result.IsVerified;

                    if (IsVerifed)
                    {
                        #region SendEmail
                        try
                        {
                            SelectHelper.ValuedClientsSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, model.Date, model.Subject, _result.SId);
                        }
                        catch
                        {

                        }
                        #endregion
                        TempData["Name"] = model.Name;
                        TempData["PhonNo"] = model.Phone;

                        return RedirectToAction("Thankyou", "Home");
                    }
                }
                else
                {
                    TempData["Error1"] = "1";
                    return RedirectToAction("Index", "Error");

                }

            }
            // return Json(new { IsStatus = false, Message = "Error: captcha is required.", IsVerifed }, JsonRequestBehavior.AllowGet);
            TempData["Error1"] = "1";
            return RedirectToAction("Index", "Error");
        }

        public ActionResult Getittrainers()
        {
            ILTrainersModel model = new ILTrainersModel();

            return PartialView(@"~\Views\Home\Partial\pvittrainers.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public ActionResult Postittrainers(ILTrainersModel model)
        {
            string FileName = string.Empty;

            bool IsStatus = false;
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

                    if (model.Resume != null && model.Resume.ContentLength > 0)
                    {

                        string _fileName = System.IO.Path.GetFileName(model.Resume.FileName);
                        string Extention = System.IO.Path.GetExtension(model.Resume.FileName);

                        var Name = string.Empty;
                        if (!string.IsNullOrEmpty(model.Name))
                        { Name = model.Name.Replace(" ", ""); }

                        var pageurl1 = Request.UrlReferrer.ToString() + gclid + gclid_Session;//GetCurrentUrl();
                        var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, "", "", pageurl1, "", model.Remark, 0, 0, 0, 0, 0, false, IP, MacIp, 0);

                        if (a.IsVerified)
                        {
                            FileName = Name + DateTime.Now.ToString("dd_MM_hh_mm_ss") + Extention;
                            string _path = System.IO.Path.Combine(Server.MapPath("~/CourseContent/Ittrainer/"), FileName);
                            string pageurl = Request.UrlReferrer.ToString().Split('?').FirstOrDefault();
                            if (!System.IO.File.Exists(_path))
                            {
                                model.Resume.SaveAs(_path);
                                IsStatus = true;
                                MailUtility.send_email_for_Ittrainer(model, pageurl, FileName);

                            }
                        }
                    }

                    TempData["Name"] = model.Name;
                }
                catch (Exception ex)
                {

                    IsStatus = false;
                }
            }

            return RedirectToAction("Thankyou");
        }

    }
    public class RazorSuccessCallback
    {
        public string razorpay_payment_id { get; set; }
        public string razorpay_order_id { get; set; }
        public string razorpay_signature { get; set; }
    }


}
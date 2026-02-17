using Koenig.Web.Mapping;
using Koenig.Web.Models;
using System;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using Koenig.Web.Helpers;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.Configuration;
using System.Configuration;

namespace Koenig.Web.Controllers
{
    
    public class specializationController : BaseController
    {
        // GET: specialization
        [HttpGet, Route("specialization/{courseUrl}")]
        public ActionResult Index(string courseUrl, string country)
        {
            if (country == null)
            {
                country = SelectHelper.GetCountryName().ToLower();
            }
            if (country == null)
                country = "india";

            var RedirctionData = UnitOfWork.KoenigDB.GetTypeByURL(courseUrl, country).FirstOrDefault();
            if (RedirctionData.Type == "Vendor")
                return View(@"~\Views\Vendor\CourseList.cshtml", GetVendorCourse(RedirctionData.url, "Vendor", country));
            // return RedirectToAction("CourseList", "Vendor", new { vendorUrl = courseUrl }); //vname = "Microsoft" }
            else if (RedirctionData.Type == "Technology")
                return View(@"~\Views\Technology\TechnologyDeatils.cshtml", GetTechnologyCourseView(RedirctionData.url, country));
            else if (RedirctionData.Type == "Certification")
                return View(@"~\Views\Course\CertDetails.cshtml", GetCertificationView(RedirctionData.url, country));
            return RedirectToAction("Index", "Home");
        }
        [NonAction]
        public VendorCourseViewModel GetVendorCourse(string vendorUrl, string vname, String country)
        {
            if (country == null)
                country = "other";
            else
                country = country.ToLower();

            VendorCourseViewModel model = new VendorCourseViewModel();

            var vm = UnitOfWork.KoenigDB.GetVendorDetailsByUrl(vendorUrl + ".aspx").FirstOrDefault();
            if (vm != null)
            {
                DataTable feedDt = CourseDetails.GetClientFeedback(vm.VId, "Category");

                model = new VendorCourseViewModel()
                {
                    VendorId = vm.VId,
                    TopText = vm.TopText,
                    Headline = vm.VendorName,
                    MetaDescription = vm.MetaDescription,
                    MetaTitle = vm.MetaTitle,
                    MetaKeywords = vm.MetaKeywords,
                    BottomText = vm.BottomText,
                    country = country,
                    //Vendor = MappingHelper.Translate(VendorService.GetVendorByVendorId(vm.VendorId)),
                    CourseIdList = UnitOfWork.KoenigDB.GetCourCertByVendorIdOnlyVendor(vm.VId).Select(cl => new VendorCourse()
                    {
                        CourseId = cl.courseId,
                        Ctype = cl.cType,
                        Frequency = cl.Frequency
                    }).ToList(),
                    vTechnologyFAQ = UnitOfWork.KoenigDB.GetFAQById("Category", vm.VId).Select(r => new vTechnologyFAQ()
                    {
                        QuestionId = r.QuestionId,
                        Question = r.Question,
                        Answer = r.Answer
                    }).ToList(),

                    vClientFeedBack = (from DataRow dr in feedDt.Rows
                                       select new vClientFeedBack()
                                       {
                                           StdId = Convert.ToInt32(dr["StdId"]),
                                           StudentName = dr["StudentName"].ToString(),
                                           CountryName = dr["CountryName"].ToString(),
                                           Month = dr["Month"].ToString(),
                                           CourseSDate = dr["CourseSDate"].ToString(),
                                           TextAnswer = dr["TextAnswer"].ToString()
                                       }).ToList(),

                };
            }

            return model;
        }

        [NonAction]
        public TechnologyDetailViewModel GetTechnologyCourseView(string techUrl, string country)
        {
            if (country == null)
                country = "other";
            else
                country = country.ToLower();
            TechnologyDetailViewModel model = new TechnologyDetailViewModel();
            var TechData = UnitOfWork.KoenigDB.GetTechnologyDetailsByTechUrl(techUrl + ".aspx").FirstOrDefault();

            // DataTable feedDt = CourseDetails.GetClientFeedback(TechData.TECHID, "SubCategory");

            model = new TechnologyDetailViewModel
            {
                TECHID = TechData.TECHID,//TechData.TECHID,
                TechName = TechData.TechName,
                TopText = TechData.TopText,
                BottomText = TechData.BottomText,
                country = country,
                MetaTitle = TechData.MetaTitle,
                MetaKeywords = TechData.MetaKeywords,
                MetaDescription = TechData.MetaDescription,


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

            // List<TechnologyViewIndexModel> TechList = new List<TechnologyViewIndexModel>();
            return model;

        }

        [NonAction]
        public CertDetailsModel GetCertificationView(string courseUrl, string country)
        {
            CertDetailsModel model = new CertDetailsModel();
            var CertData = UnitOfWork.KoenigDB.GetCertificationComboByCourseUrl(courseUrl + ".aspx").FirstOrDefault();
            //  country = "United Arab Emirates";
            if (CertData != null)
            {
                bool IsILONotShow = false;
                bool IsDubaiNotShow = false;

                DataTable feedDt = CourseDetails.GetClientFeedback(CertData.CertifID, "Certification");

                IsILONotShow = Technology.proc_CheckGeAuthForVendor(CertData.CertifID, 2, country);
                IsDubaiNotShow = Technology.proc_CheckGeAuthForVendor(CertData.CertifID, 2, "United Arab Emirates");
                model = new CertDetailsModel()
                {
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
                    country = country,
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

                    CertCertificateDate = UnitOfWork.KoenigDB.GetCourse_Cert_Dates(1, CertData.CertifID, "ce").Select(t => new CertCertificateDate()
                    {
                        Location = t.Location,
                        StartDate = t.SDate ?? DateTime.Now,
                        EndDate = t.EDate ?? DateTime.Now,
                    }).ToList(),

                    CertPrice = UnitOfWork.KoenigDB.GetCourse_CertDurationAndPrices(CertData.CertifID, "ce").Select(w => new CertPrice()
                    {
                        Course_id = w.Course_id,
                        Duraion = w.Duraion,
                        PS_Fee = w.PS_Fee,
                        Dubai_Fee = w.Dubai_Fee,
                        ILO_Fee = w.ILO_Fee,
                        India_Fee = w.India_Fee,

                    }).ToList(),

                    CertClientFeedBack = (from DataRow dr in feedDt.Rows
                                          select new CertClientFeedBack()
                                          {
                                              StdId = Convert.ToInt32(dr["StdId"]),
                                              StudentName = dr["StudentName"].ToString(),
                                              CountryName = dr["CountryName"].ToString(),
                                              Month = dr["Month"].ToString(),
                                              CourseSDate = dr["CourseSDate"].ToString(),
                                              TextAnswer = dr["TextAnswer"].ToString()
                                          }).ToList(),

                    CertFAQ = UnitOfWork.KoenigDB.GetFAQById("Certification", CertData.CertifID).Select(r => new CertFAQ()
                    {
                        QuestionId = r.QuestionId,
                        Question = r.Question,
                        Answer = r.Answer
                    }).ToList(),

                };
            }

            return model;
        }


        [OutputCache(Duration = 5600, Location = OutputCacheLocation.Client, VaryByParam = "pageindex;vid;country", NoStore = true)]

        [HttpPost]
        public ActionResult InfiniteScroll_Technology(int pageindex, int TECHID, String country)
        {
            //System.Threading.Thread.Sleep(1000);
            int pagesize = Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]);
            //var tbrow = UnitOfWork.KoenigDB.GetCourCertByVendorIdAlldateCountry(vid, pageindex, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country);


            List<VendorCertCourModel> VendorList = UnitOfWork.KoenigDB.GetCourCertByTechnology(TECHID, pageindex, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country).Select(cl => new VendorCertCourModel()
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
                Country = country


            }).ToList();

            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = VendorList.Count() < pagesize;
            jsonmodel.HTMLString = renderPartialViewtostring("Vendor_table_row", VendorList);
            return Json(jsonmodel);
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

        public class JsonModel
        {
            public string HTMLString { get; set; }
            public bool NoMoredata { get; set; }
        }
        [ChildActionOnly]
        public ActionResult Vendor_table_row(List<VendorCertCourModel> Model)
        {
            return PartialView(Model);
        }

    }
}
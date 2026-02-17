using Koenig.Data;
using Koenig.Web.Models;
using Koenig.Web.RepositoryModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WebApi.OutputCache.V2;
using System.Data.SqlClient;
namespace Koenig.Web.Controllers
{
    [RoutePrefix("api/CourseApi")]
    public class CourseApiController : ApiController
    {

        [HttpGet]
    //    [CacheOutput(ClientTimeSpan = 500, ServerTimeSpan = 500)]
        [Route("GetCourseDetail")]
        public async Task<IHttpActionResult> GetCourseDetail(string courseUrl, string country, string region)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();
            model = await CourseDetailNew(courseUrl, country, region);
            return Ok(model);
        }
        public async Task<CourseDetailViewModel> CourseDetail(string courseUrl, string country, string region)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();

            //using (var db = new KoeingEntities())
            //{
            //    var vm = await Task.Run(() => db.GetCourseByUrlPlus_V13(courseUrl, country, region).FirstOrDefault());
            //    if (vm != null)
            //    {
            //        #region new Code ModifiedDate_15_07_2020
            //        #region New Changes
            //        clsEntityModel clsEntityModel = new clsEntityModel();
            //        var _newversion = clsEntityModel.GetNewCourseVersion(vm.CourseId);
            //        var Currency = string.IsNullOrEmpty(vm.Online_fee) == true ? "" : vm.Online_fee.Split(' ').FirstOrDefault();
            //        #endregion
            //        //var CurrenyWithDisplyFromSS3 = string.IsNullOrEmpty(vm.CurrenyWithDisplyFromSS3) ? new CurrenyWithDisplyFromSS3Model() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CurrenyWithDisplyFromSS3Model>>(vm.CurrenyWithDisplyFromSS3).FirstOrDefault();
            //        model = new CourseDetailViewModel()
            //        {
            //            IsNoIndexNofollow = vm.NoIndex ?? false,
            //            TECHID = vm.TechId ?? 0,
            //            IsFreelancer = vm.IsFreelancer ?? false,
            //            CurrencyId = Currency,
            //            CourseCode = vm.CCode != null ? vm.CCode : "",
            //            VendorName = vm.VName != null ? vm.VName : "",
            //            NewVersionCourseName = _newversion.CourseName,
            //            NewVersionCourseURL = string.IsNullOrEmpty(_newversion.CourseURL) == true ? "" : _newversion.CourseURL.Replace(".aspx", "").Trim(),
            //            CourseId = vm.CourseId,
            //            CourseName = vm.CourseName,
            //            CourseURL = vm.CourseURL,
            //            MetaTitle = vm.MetaTitle,
            //            MetaKeyword = vm.MetaKeyword,
            //            MetaDescription = vm.MetaDescription,
            //            CourseIntro = vm.CourseIntro,
            //            CouseAudience = vm.CouseAudience,
            //            CoursePreRequisites = vm.CoursePreRequisites,
            //            UploadFilePath = (vm.UploadFilePath == null ? "" : vm.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/")),
            //            StDuration = vm.StDuration,
            //            ExamCode = vm.ExamCode,
            //            country = country,
            //            QuestionCount = vm.QuestionCount,
            //            CountryType = vm.CountryType,
            //            IsAuthorized = vm.IsAuthorized,
            //            IsAuthorizedDubai = vm.IsAuthorizedDubai,
            //            //Online_fee = vm.VendorId == 7 ? "" : vm.Online_fee,
            //            Online_fee = vm.Online_fee,
            //            VendorId = vm.VendorId,
            //            Heading = vm.Heading,
            //            TotalNR = vm.TotalNR,
            //            TotalNRForPs_Fee = vm.TotalNRForPs_Fee,
            //            PSFeeAsPerFormula = vm.PSFeeAsPerFormula,
            //            ExamCost = vm.ExamCost,
            //            CertificateLink = vm.CertificateLink,
            //            LogoPath = vm.LogoPath,
            //            CertificateLogo = vm.CertificateLogo,
            //            CourseBreadCrumbs = string.IsNullOrEmpty(vm.BreadCrumbs) ? new List<CourseBreadCrumbs>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseBreadCrumbs>>(vm.BreadCrumbs),
            //            CourseModuleList = String.IsNullOrEmpty(vm.CourseModule) ? new List<CourseModuleListModel>() :
            //            (from c in Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseModuleModel>>(vm.CourseModule)
            //             group c by new
            //             {
            //                 c.ChapteId,
            //                 c.ChapterName,
            //                 c.ChapterSequenceNumber
            //             } into gcs
            //             select new CourseModuleListModel()
            //             {
            //                 ChapteId = gcs.Key.ChapteId,
            //                 ChapterName = gcs.Key.ChapterName,
            //                 ChapterSequenceNumber = gcs.Key.ChapterSequenceNumber,
            //                 TopicList = gcs.Select(x => new CourseModuleModel
            //                 {
            //                     TopicID = x.TopicID,
            //                     Topic = x.Topic,
            //                     TopicSequenceNumber = x.TopicSequenceNumber
            //                 }).ToList()
            //             }).ToList(),

            //        };
            //        #endregion


            //    }

            //}

            return model;

        }

        public async Task<CourseDetailViewModel> CourseDetailNew(string courseUrl, string country, string region)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();

            //using (var db = new KoeingEntities())
            //{
            //    var vm = await Task.Run(() => db.GetCourseByUrlPlus_V14(courseUrl, country, region).FirstOrDefault());
            //    if (vm != null)
            //    {
            //        #region new Code ModifiedDate_15_07_2020
            //        #region New Changes
            //        clsEntityModel clsEntityModel = new clsEntityModel();
            //        var _newversion = clsEntityModel.GetNewCourseVersion(vm.CourseId);
            //        var Currency = string.IsNullOrEmpty(vm.Online_fee) == true ? "" : vm.Online_fee.Split(' ').FirstOrDefault();
            //        #endregion
            //        //var CurrenyWithDisplyFromSS3 = string.IsNullOrEmpty(vm.CurrenyWithDisplyFromSS3) ? new CurrenyWithDisplyFromSS3Model() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CurrenyWithDisplyFromSS3Model>>(vm.CurrenyWithDisplyFromSS3).FirstOrDefault();
            //        model = new CourseDetailViewModel()
            //        {
            //            IsNoIndexNofollow = vm.NoIndex ?? false,
            //            TECHID = vm.TechId ?? 0,
            //            IsFreelancer = vm.IsFreelancer ?? false,
            //            CurrencyId = Currency,
            //            CourseCode = vm.CCode != null ? vm.CCode : "",
            //            VendorName = vm.VName != null ? vm.VName : "",
            //            NewVersionCourseName = _newversion.CourseName,
            //            NewVersionCourseURL = string.IsNullOrEmpty(_newversion.CourseURL) == true ? "" : _newversion.CourseURL.Replace(".aspx", "").Trim(),
            //            CourseId = vm.CourseId,
            //            CourseName = vm.CourseName,
            //            CourseURL = vm.CourseURL,
            //            MetaTitle = vm.MetaTitle,
            //            MetaKeyword = vm.MetaKeyword,
            //            MetaDescription = vm.MetaDescription,
            //            CourseIntro = vm.CourseIntro,
            //            CouseAudience = vm.CouseAudience,
            //            CoursePreRequisites = vm.CoursePreRequisites,
            //            UploadFilePath = (vm.UploadFilePath == null ? "" : vm.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/")),
            //            StDuration = vm.StDuration,
            //            ExamCode = vm.ExamCode,
            //            country = country,
            //            QuestionCount = vm.QuestionCount,
            //            CountryType = vm.CountryType,
            //            IsAuthorized = vm.IsAuthorized,
            //            IsAuthorizedDubai = vm.IsAuthorizedDubai,
            //            //Online_fee = vm.VendorId == 7 ? "" : vm.Online_fee,
            //            Online_fee = vm.Online_fee,
            //            VendorId = vm.VendorId,
            //            Heading = vm.Heading,
            //            TotalNR = vm.TotalNR,
            //            TotalNRForPs_Fee = vm.TotalNRForPs_Fee,
            //            PSFeeAsPerFormula = vm.PSFeeAsPerFormula,
            //            ExamCost = vm.ExamCost,
            //            CertificateLink = vm.CertificateLink,
            //            LogoPath = vm.LogoPath,
            //            CertificateLogo = vm.CertificateLogo,
            //            CourseBreadCrumbs = string.IsNullOrEmpty(vm.BreadCrumbs) ? new List<CourseBreadCrumbs>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseBreadCrumbs>>(vm.BreadCrumbs),
            //            CourseModuleList = String.IsNullOrEmpty(vm.CourseModule) ? new List<CourseModuleListModel>() :
            //            (from c in Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseModuleModel>>(vm.CourseModule)
            //             group c by new
            //             {
            //                 c.ChapteId,
            //                 c.ChapterName,
            //                 c.ChapterSequenceNumber
            //             } into gcs
            //             select new CourseModuleListModel()
            //             {
            //                 ChapteId = gcs.Key.ChapteId,
            //                 ChapterName = gcs.Key.ChapterName,
            //                 ChapterSequenceNumber = gcs.Key.ChapterSequenceNumber,
            //                 TopicList = gcs.Select(x => new CourseModuleModel
            //                 {
            //                     TopicID = x.TopicID,
            //                     Topic = x.Topic,
            //                     TopicSequenceNumber = x.TopicSequenceNumber
            //                 }).ToList()
            //             }).ToList(),
            //            CurrenyWithDisplyFromSS3 = string.IsNullOrEmpty(vm.CurrenyWithDisplyFromSS3) ? new CurrenyWithDisplyFromSS3Model() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<CurrenyWithDisplyFromSS3Model>>(vm.CurrenyWithDisplyFromSS3).FirstOrDefault()
            //        };


            //        if (model.CurrenyWithDisplyFromSS3.Display_Fee_From_SS3 == true)
            //        {
            //            var AutoFeeForSS3 = GetautoFeeForSS3(model.CourseId, model.CurrenyWithDisplyFromSS3.CountryId);
            //            model.BaseAutoFeeForSS3 = AutoFeeForSS3;
            //            if (AutoFeeForSS3.Show_domestic_or_international == "Domestic")
            //            {
            //                if (model.CurrenyWithDisplyFromSS3.Currency == "INR" && model.country == "india")
            //                {
            //                    model.AutoFeeForSS3 = AutoFeeForSS3;// GetautoFeeForSS3(model.CourseId, model.CurrenyWithDisplyFromSS3.CountryId);
            //                }
            //                else
            //                {
            //                    model.AutoFeeForSS3.Ps_Fee_Domestic_GT = Convert.ToDecimal(GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_Domestic_GT), model.CurrenyWithDisplyFromSS3.Currency));
            //                    model.AutoFeeForSS3.Ps_Fee_1On1_Domestic = Convert.ToDecimal(GetConvertedPrice("INR", Convert.ToString(model.BaseAutoFeeForSS3.Ps_Fee_1On1_Domestic), model.CurrenyWithDisplyFromSS3.Currency));
            //                    model.AutoFeeForSS3.Show_domestic_or_international = AutoFeeForSS3.Show_domestic_or_international;
            //                }
            //            }
            //            else
            //            {
            //                // model.AutoFeeForSS3 = AutoFeeForSS3;// GetautoFeeForSS3(model.CourseId, model.CurrenyWithDisplyFromSS3.CountryId);
            //                model.AutoFeeForSS3.ILO_Fee_GT = Convert.ToDecimal(GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_GT), model.CurrenyWithDisplyFromSS3.Currency));
            //                model.AutoFeeForSS3.ILO_Fee_1On1 = Convert.ToDecimal(GetConvertedPrice("USD", Convert.ToString(model.BaseAutoFeeForSS3.ILO_Fee_1On1), model.CurrenyWithDisplyFromSS3.Currency));
            //                model.AutoFeeForSS3.Show_domestic_or_international = AutoFeeForSS3.Show_domestic_or_international;
            //            }

            //        }

            //        #endregion


            //    }

            //}

            return model;

        }
        public AutoFeeForSS3Model GetautoFeeForSS3(int CId, int CountryID)
        {
            SqlParameter[] param = {
               new SqlParameter("@Cid",CId),
               new SqlParameter("@CountryID",CountryID),
            };
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<AutoFeeForSS3Model>.ExecuteReader("proc_autoFeeForSS3", param);
            return _AutoFeeForSS3Model;
        }
        public string GetConvertedPrice(string fromCurrency, string Amount, string ToCurrency)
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
            return Amount;
        }
        [HttpGet]
        [CacheOutput(ClientTimeSpan = 500, ServerTimeSpan = 500)]
        [Route("GetCourseFAQ")]
        public async Task<IHttpActionResult> GetCourseFAQ(int CourseId, string country)
        {
            ICache _cache = new InMemoryCache();
            CourseDetailViewModel model = new CourseDetailViewModel();
            //model = await await _cache.AsyncGetOrSetVendor(() => CourseFAQListAsync(CourseId, country), new { CourseFAQId = CourseId }, new TimeSpan(24, 0, 0));
            model = await CourseFAQListAsync(CourseId, country);
            return Ok(model);
        }
        public async Task<CourseDetailViewModel> CourseFAQListAsync(int CourseId, string country)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            List<Koenig.Web.Models.SEOCalendorModel> calendorList = new List<Koenig.Web.Models.SEOCalendorModel>();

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
                faqQusAns.CourseListByTech = await CoustListTech(_faqTech.TECHID, country, CourseId);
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
                    faqQusAns.Cost = faqExamCost.MRP;
                    faqQusAns.Symbol = faqBeforeSymbol;
                    faqQusAns.CurrencyId = faqExamCost.CurrIDForMRP;
                    fqaList.Add(faqQusAns);
                }
            }

            #endregion

            using (var db = new KoeingEntities())
            {
                model = new CourseDetailViewModel()
                {

                    AllExamCode = AllExamcode,
                    TECHID = TECHID,
                    AutoFQAList = fqaList,
                    CourseId = CourseId,
                    country = country,
                    FaqQusAnsList = await Task.Run(() => db.GetFAQByCourseId(CourseId).Select(q => new FaqQusAns()
                    {
                        CourseId = q.CourseId,
                        QuestionId = q.QuestionId,
                        Question = q.Question,
                        Answer = q.Answer
                    }).ToList()),



                };
            }
            return model;

        }
        public async Task<List<VendorCertCourModel>> CoustListTech(int TECHID, String country, int CId)
        {
            int pagesize = Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]);
            List<VendorCertCourModel> VendorList = new List<VendorCertCourModel>();
            using (var db = new KoeingEntities())
            {
                VendorList = await Task.Run(() => db.GetAllCourCertByTechId_Ver_After_change(TECHID, 1, Convert.ToInt32(ConfigurationManager.AppSettings["PageSize"]), country, null).Where(x => x.courseId != CId).Select(cl => new VendorCertCourModel()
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
                }).ToList());

            }


            return VendorList;
        }

        [HttpGet]
        [CacheOutput(ClientTimeSpan = 500, ServerTimeSpan = 500)]
        [Route("GetGroupTrainingAssignment")]
        public async Task<IHttpActionResult> GetGroupTrainingAssignment(int CourseId, string country, string region = "")
        {
            List<GroupTrainingAssignmentModel> GroupTrainingAssignment = new List<GroupTrainingAssignmentModel>();
            ICache _cache = new InMemoryCache();

            var Id = country + Convert.ToString(CourseId);
            //    GroupTrainingAssignment = _cache.GetOrSetVendor(() => GetGroupTrainingAssignmentDate(CourseId, country), new { CourseSheduleDateAvailableId = Id }, new TimeSpan(24, 0, 0));
            GroupTrainingAssignment = await _cache.AsyncGetOrSetVendor(() => GetGroupTrainingAssignmentDate(CourseId, country, region), new { CourseSheduleDateAvailableId = Id }, new TimeSpan(24, 0, 0));

            //ViewBag.CourseId = CourseId;
            //ViewBag.Duration = Duration;
            // return PartialView(@"~\Views\Course\Partial\pv_GroupTrainingAssignment.cshtml", GroupTrainingAssignment);
            return Ok(GroupTrainingAssignment);
        }
        public List<GroupTrainingAssignmentModel> GetGroupTrainingAssignmentDate(int CourseId, string country, string region)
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
                        new System.Data.SqlClient.SqlParameter("@Country",country),
                        new System.Data.SqlClient.SqlParameter("@region",region)
            };
            var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV1", param2);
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





        [HttpGet]
        [CacheOutput(ClientTimeSpan = 500, ServerTimeSpan = 500)]
        [Route("GetOnlineSchedule")]
        public async Task<IHttpActionResult> GetOnlineSchedule(int CourseId, string country, int Duration, int VendorId = 0)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();

            if (VendorId == 7)
            {
                using (var db = new KoeingEntities())
                {
                    model.SsTable3 = await Task.Run(() => db.GetWeekDateWebCountry(CourseId, country).Select(z => new CourseSsTable3()
                    {
                        Location = z.Location,
                        StartDate = z.SDate ?? DateTime.Now,
                        EndDate = z.EDate,
                    }).ToList());

                    model.WeekEndDate = await Task.Run(() => db.GetWeekendbatch_plus(1, CourseId, country).Select(w => new WeekendBatch()
                    {
                        CityName = w.CityName,
                        StartDate = w.start_date ?? DateTime.Now,
                        EndDate = w.end_date ?? DateTime.Now,
                        Lot = w.lot,
                        FullyBooked = w.fully_booked
                    }).ToList());

                }
            }
            else
            {
                using (var db = new KoeingEntities())
                {
                    model.SsTable1 = await Task.Run(() => db.GetWeekDateWebCountry(CourseId, country).Select(z => new CourseSsTable1()
                    {
                        Location = z.Location,
                        StartDate = z.SDate ?? DateTime.Now,
                        EndDate = z.EDate ?? DateTime.Now,
                    }).ToList());
                    model.WeekEndDate = await Task.Run(() => db.GetWeekendbatch_plus(1, CourseId, country).Select(w => new WeekendBatch()
                    {
                        CityName = w.CityName,
                        StartDate = w.start_date ?? DateTime.Now,
                        EndDate = w.end_date ?? DateTime.Now,
                        Lot = w.lot,
                        FullyBooked = w.fully_booked
                    }).ToList());
                }


            }

            //model.StDuration = Duration;
            //model.VendorId = VendorId;

            //return PartialView(@"~\Views\Course\Partial\pvCourseCalendor.cshtml", model);

            return Ok(model);
        }




        [HttpGet]
        //[CacheOutput(ClientTimeSpan = 500, ServerTimeSpan = 500)]
        [Route("GetGroupTrainingAssignmentv1")]
        public async Task<IHttpActionResult> GetGroupTrainingAssignmentv1(int CourseId, string country, string region = "")
        {
            List<GroupTrainingAssignmentModel> GroupTrainingAssignment = new List<GroupTrainingAssignmentModel>();
            ICache _cache = new InMemoryCache();
            var Id = country + "v1" + Convert.ToString(CourseId);
            //GroupTrainingAssignment = await _cache.AsyncGetOrSetVendor(() => GetGroupTrainingAssignmentDatev1(CourseId, country, region), new { CourseSheduleDateAvailableId = Id }, new TimeSpan(24, 0, 0));
            GroupTrainingAssignment = GetGroupTrainingAssignmentDatev1(CourseId, country, region);

            return Ok(GroupTrainingAssignment);
        }
        public List<GroupTrainingAssignmentModel> GetGroupTrainingAssignmentDatev1(int CourseId, string country, string region)
        {
            List<GroupTrainingAssignmentModel> GroupTrainingAssignment = new List<GroupTrainingAssignmentModel>();


            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@CId",CourseId),
                         new System.Data.SqlClient.SqlParameter("@Country",country),
            };

            var assignmentlist = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetGroupTrainingAssignment_V1", param);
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
                 
                var GroupTrainingAssignment_Ten = assignmentlist.Select(x => new GroupTrainingAssignmentModel
                {

                    TrainerBatchId = x.TrainerBatchId,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    ToatlHour = x.ToatlHour,
                    TimeZone = x.TimeZone,
                    SCStatus = "Tentative",

                }).ToList();


                GroupTrainingAssignment.AddRange(GroupTrainingAssignment_Ten);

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

                if (country.ToLower() == "india")
                {
                    var GTRDate = assignmentlist_SheduleDate.Where(x => x.SCStatus == "GTR").ToList();
                    if (GTRDate != null && GTRDate.Count > 0)
                    {
                        var _GTRDate = GTRDate.Select(x => new GroupTrainingAssignmentModel
                        {

                            TrainerBatchId = x.TrainerBatchId,
                            StartDate = x.StartDate,
                            EndDate = x.EndDate,
                            StartTime = "09:00 AM",
                            EndTime = "05:00 PM",
                            ToatlHour = "08",
                            TimeZone = x.TimeZone,
                            SCStatus = "NotTentative",

                        }).ToList();
                        GroupTrainingAssignment.AddRange(_GTRDate);
                    }
                }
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

                    }).Where(x=>x.SCStatus!="GTR").ToList()
                };
                GroupTrainingAssignment.Add(ScheduleDate);
            }

            return GroupTrainingAssignment;

        }
    }
}

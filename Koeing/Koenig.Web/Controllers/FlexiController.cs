using Koenig.Data;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class FlexiController : BaseController
    {
        string MacIp = "";
        string IP = "";

        public FlexiController()
        {
            MacIp = SelectHelper.GetMacAddress();
            IP = SelectHelper.GetIP();
        }

        [HttpGet, Route("flexi/{url}")]
        public async Task<ActionResult> IndexAsync(string url, string country)
        {
            FlexiModel model = new FlexiModel();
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
            if (url.ToLower().Contains("-self-paced-training-courses"))
            {
                string Vendor = url.Replace("-self-paced-training-courses", "");
                Vendor = Vendor.Replace("-", " ");
                ViewBag.Vendor = Vendor;
                List<ILORecordingCourseModel> _model = GetVendorFlexiCourseList(Vendor, country);
                if (_model == null || _model.Count == 0)
                {
                    return Redirect("/");

                }
                ViewBag.Vendor = _model.Select(x => x.VName).FirstOrDefault();
                return View("VendorFlexiList", _model);
            }
            using (var db = new KoeingEntities())
            {
                System.Data.SqlClient.SqlParameter[] param1 = {
                        new System.Data.SqlClient.SqlParameter("@Url",url),
                        new System.Data.SqlClient.SqlParameter("@Country",country)
                };
                var fm = Utility.clsExecuteReader<proc_GetFlexiDetail_Result>.ExecuteReader("proc_GetFlexiDetail", param1);
                if (fm != null && fm.CId > 0)
                {

                    model = new FlexiModel()
                    {
                        GHLCount=fm.GHLCount,
                        is_flexi_Avail_upcomming = fm.is_flexi_Avail_upcomming ?? false,
                        Future_assignment_LastDate = fm.Future_assignment_LastDate,
                        NewUploadFilePath = fm.NewUploadFilePath,
                        UploadFilePath = fm.UploadFilePath,
                        DCLeadTimeToBook = fm.DCLeadTimeToBook,
                        CWLeadTimeToBook = fm.CWLeadTimeToBook,
                        QubitsPaperSet = fm.QubitsPaperSet ?? 0,
                        CWId = fm.CWId ?? 0,
                        DCId = fm.DCId ?? 0,
                        Country = country,
                        VName = fm.VName,
                        CCode = fm.CCode,
                        CouserId = fm.CId,
                        TotalQuestions = fm.TotalQuestions ?? 0,
                        FlexiSampleUrl = fm.flexi_sample_url,
                        VendorId = fm.VendorId ?? 0,
                        IsFreelancer = fm.IsFreelancer ?? false,
                        CourseName = fm.CName,
                        Assignment_ID_For_Video = fm.Assignment_ID_For_Video ?? 0,
                        VideoDuration = fm.VideoDuration,
                        AssignmentModule = fm.AssignmentModule,
                        Cost = fm.Cost ?? 0,
                        RemotLabCost = fm.RemotLabCost ?? 0,
                        Currency = fm.Currency,
                        FlexiCost = fm.FlexiCost ?? 0,
                        StDuration = fm.StDuration ?? 0,
                        CostInUSD = fm.CostInUSD ?? 0,
                        RemotLabCostUSD = fm.RemotLabCostUSD ?? 0,
                        LogoPath = fm.LogoPath,
                        CourseModuleList = String.IsNullOrEmpty(fm.CourseModule) ? new List<CourseModuleListModel>() :
                               (from c in Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseModuleModel>>(fm.CourseModule)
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
                        RecordingDetails = !string.IsNullOrEmpty(fm.AssignmentModule) ? Newtonsoft.Json.JsonConvert.DeserializeObject<List<RecordingDetails>>(fm.AssignmentModule).FirstOrDefault() : new RecordingDetails()
                    };
                    if (model != null && model.Assignment_ID_For_Video > 0)
                    {
                        System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@AssignmentId",model.Assignment_ID_For_Video)};
                        var EmapDetails = Utility.clsExecuteReader<EmapDetails_Result>.ExecuteReader("proc_GetEmapDetail", param);
                        if (EmapDetails != null)
                        {

                            try
                            {
                                model.EmapDetail = !string.IsNullOrEmpty(EmapDetails.EmpDetail) ? Newtonsoft.Json.JsonConvert.DeserializeObject<List<EmapDetails>>(EmapDetails.EmpDetail).FirstOrDefault() : new EmapDetails();
                                model.EmapCertification = !string.IsNullOrEmpty(EmapDetails.Certification) ? Newtonsoft.Json.JsonConvert.DeserializeObject<List<EmapCertifications>>(EmapDetails.Certification) : new List<EmapCertifications>();
                                model.EmapSkill = !string.IsNullOrEmpty(EmapDetails.Skill) ? Newtonsoft.Json.JsonConvert.DeserializeObject<List<EmapSkills>>(EmapDetails.Skill) : new List<EmapSkills>();
                            }
                            catch (Exception ex)
                            {


                            }

                        }
                    }


                }
                else
                {
                    return Redirect("/");
                }
            }

            System.Data.SqlClient.SqlParameter[] param2 = {
                        new System.Data.SqlClient.SqlParameter("@Id",model.CouserId),
                        new System.Data.SqlClient.SqlParameter("@type",3)

            }; 
            ViewBag.FlexiFAQ = Utility.clsExecuteReader<AutoFAQModelView>.ExecuteReaderList("PorcGetAutoFAQVT", param2);
            return View("FlexiDetail", model);
        }
        public async Task<FlexiModel> fnFlexiDetailAsync(string url, string country)
        {
            FlexiModel model = new FlexiModel();
            try
            {



                using (var db = new KoeingEntities())
                {
                    var fm = await Task.Run(() => db.proc_GetFlexiDetail(url, country).FirstOrDefault());
                    if (fm != null)
                    {
                        model = new FlexiModel()
                        {
                            UploadFilePath = fm.NewUploadFilePath,
                            DCLeadTimeToBook = fm.DCLeadTimeToBook,
                            CWLeadTimeToBook = fm.CWLeadTimeToBook,
                            QubitsPaperSet = fm.QubitsPaperSet ?? 0,
                            CWId = fm.CWId ?? 0,
                            DCId = fm.DCId ?? 0,
                            Country = country,
                            VName = fm.VName,
                            CCode = fm.CCode,
                            CouserId = fm.CId,
                            TotalQuestions = fm.TotalQuestions ?? 0,
                            FlexiSampleUrl = fm.flexi_sample_url,
                            VendorId = fm.VendorId ?? 0,
                            IsFreelancer = fm.IsFreelancer ?? false,
                            CourseName = fm.CName,
                            Assignment_ID_For_Video = fm.Assignment_ID_For_Video ?? 0,
                            VideoDuration = fm.VideoDuration,
                            AssignmentModule = fm.AssignmentModule,
                            Cost = fm.Cost ?? 0,
                            RemotLabCost = fm.RemotLabCost ?? 0,
                            Currency = fm.Currency,
                            FlexiCost = fm.FlexiCost ?? 0,
                            StDuration = fm.StDuration ?? 0,
                            CostInUSD = fm.CostInUSD ?? 0,
                            RemotLabCostUSD = fm.RemotLabCostUSD ?? 0,
                            CourseModuleList = String.IsNullOrEmpty(fm.CourseModule) ? new List<CourseModuleListModel>() :
                                   (from c in Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseModuleModel>>(fm.CourseModule)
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
                            RecordingDetails = !string.IsNullOrEmpty(fm.AssignmentModule) ? Newtonsoft.Json.JsonConvert.DeserializeObject<List<RecordingDetails>>(fm.AssignmentModule).FirstOrDefault() : new RecordingDetails()
                        };
                        if (model != null && model.Assignment_ID_For_Video > 0)
                        {
                            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@AssignmentId",model.Assignment_ID_For_Video)};
                            var EmapDetails = Utility.clsExecuteReader<EmapDetails_Result>.ExecuteReader("proc_GetEmapDetail", param);
                            if (EmapDetails != null)
                            {

                                try
                                {
                                    model.EmapDetail = !string.IsNullOrEmpty(EmapDetails.EmpDetail) ? Newtonsoft.Json.JsonConvert.DeserializeObject<List<EmapDetails>>(EmapDetails.EmpDetail).FirstOrDefault() : new EmapDetails();
                                    model.EmapCertification = !string.IsNullOrEmpty(EmapDetails.Certification) ? Newtonsoft.Json.JsonConvert.DeserializeObject<List<EmapCertifications>>(EmapDetails.Certification) : new List<EmapCertifications>();
                                    model.EmapSkill = !string.IsNullOrEmpty(EmapDetails.Skill) ? Newtonsoft.Json.JsonConvert.DeserializeObject<List<EmapSkills>>(EmapDetails.Skill) : new List<EmapSkills>();
                                }
                                catch (Exception ex)
                                {


                                }

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var ss = ex;
            }
            return model;
        }

        //[OutputCache(Duration = 604800, VaryByParam = "Vname,Country")]
        public List<ILORecordingCourseModel> GetVendorFlexiCourseList(string Vname, string Country)
        {
            List<ILORecordingCourseModel> model = new List<ILORecordingCourseModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter("@Country", Country), new SqlParameter("@vendor", Vname) };
                model = Utility.clsExecuteReader<ILORecordingCourseModel>.ExecuteReaderList("proc_GetVendorFlexiCourseList", param);

            }
            catch (Exception ex)
            {


            }
               return model;
            //return PartialView("pv_CourseFlexiList", model);

        }
    }
}
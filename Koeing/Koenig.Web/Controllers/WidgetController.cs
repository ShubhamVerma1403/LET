using Koenig.AppService;
using Koenig.Web.Helpers;
using Koenig.Web.Mapping;
using Koenig.Web.Models;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using CaptchaMvc.HtmlHelpers;
using System.IO;
using iTextSharp.tool.xml;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Data.SqlClient;
using Koenig.Dal;
using TimeZoneNames;
using System.Globalization;
using System.Web.Mail;
using Koenig.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using Koenig.Web.Filter;

namespace Koenig.Web.Controllers
{
    public class WidgetController : BaseController
    {
        #region Dependency

        [Dependency]
        public ICourseService CourseService { get; set; }
        [Dependency]
        public IVendorService VendorService { get; set; }
        [Dependency]
        public ICaegoryListService CaegoryListService { get; set; }

        #endregion Dependency

        // GET: Widget

        string MacIp = "";
        string IP = "";

        public WidgetController()
        {
            MacIp = SelectHelper.GetMacAddress();
            IP = SelectHelper.GetIP();
        }

        [OutputCache(Duration = 43200, VaryByParam = "type;id")]
        public async Task<ActionResult> WidgetJob(int type, int id)
        {
            var model = await GetJobAsync(type, id);
            return PartialView(model);
        }

        //[OutputCache(Duration = 43200, VaryByParam = "CourseId;Type;Country")]
        [OutputCache(Duration = 6000, VaryByParam = "CourseId;Type;Country")]
        public async Task<ActionResult> Feedback(int CourseId, String Type, string Country = "")
        {
            List<ClientFeedBack> feedbackList = new List<ClientFeedBack>();

            if (!string.IsNullOrEmpty(Country))
            {
                List<ClientFeedBack> feedbackTop = new List<ClientFeedBack>();
                List<ClientFeedBack> feedbackMeddil = new List<ClientFeedBack>();
                List<ClientFeedBack> feedbackListButtom = new List<ClientFeedBack>();
                var model = await GetFeedbackAsync(CourseId, Type);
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
                var model = await GetFeedbackAsync(CourseId, Type);
                feedbackList = model;
            }

            //return PartialView(model);
            return PartialView(feedbackList);
        }

        [OutputCache(Duration = 43200, VaryByParam = "type;id")]
        public Task<List<JobModel>> GetJobAsync(int type, int courseId)
        {
            List<JobModel> model = UnitOfWork.KoenigDB.ProcGetJobs(type, courseId).Select(x => new JobModel()
            {
                CourseId = x.CourseId,
                CourseName = x.CourseName,
                ContactName = x.ContactName,
                CompanyName = x.CompanyName,
                EmailAddress = x.EmailAddress,
                PhoneNumber = x.PhoneNumber
            }).ToList();

            return Task.FromResult(model);

        }
        [OutputCache(Duration = 6000, VaryByParam = "CourseId;Type;Country")]
        public Task<List<ClientFeedBack>> GetFeedbackAsync(int CourseId, String Type)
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

            return Task.FromResult(model);
        }


        //public ActionResult BottomEnquiry()
        //{
        //    return PartialView();
        //}
        [AjaxChildActionOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BottomEnquiry(EnquireModel model)
        {
            bool IsVerified = true;
            int id = 0;
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
            if (ModelState.IsValid)
            {
                //if (this.IsCaptchaValid("Captcha is not valid"))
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


                var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session; ;//GetCurrentUrl();
                if ("https://www.koenig-solutions.com/microsoft-webinar".ToLower() != pageurl.ToLower())
                {
                    if ("https://www.koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "https://koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "http://www.koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower() || "http://koenig-solutions.com/Widget/BottomEnquiry".ToLower() == pageurl.ToLower())
                    {

                    }
                    else
                    {
                        var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, model.Remark, 0, 0, 0, model.CountryId, CityId, model.IsCallBack, IP, MacIp, model.FormId);
                        IsVerified = a.IsVerified;
                        id = a.SId;
                        if(model.FormType==32)
                        {
                            clsEnquiry.UpdateFormType(a.Id ?? 0, 32);
                        }
                        
                    }


                }
                #region SendEmail

                if (IsVerified)
                {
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

        [AjaxChildActionOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MSCBottomEnquiry(MicrosoftCampaignEnquireModel model)
        {
            if (model.CountryId != 93)
            {
                this.ModelState.Remove("CityId");
            }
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

                    var remark = model.Remark + " LinkedIn Profile Link:-" + model.LinkedInprofilelink;
                    string IsUrlReferrer = string.Empty;
                    if (Session["IsUrlReferrer"] != null)
                    {
                        IsUrlReferrer = Convert.ToString(Session["IsUrlReferrer"]);
                    }

                    //var a = UnitOfWork.KoenigDB.InsertIntoEnquiry(model.Name, model.Email, model.Phone, model.Country, pageurl, City, remark, null, null, null, model.CountryId, CityId, model.IsCallBack, IP, MacIp, IsUrlReferrer);
                    var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, remark, null, null, null, model.CountryId, CityId, model.IsCallBack, IP, MacIp, 0);
                    #region SendEmail
                    try
                    {
                        if (a.IsVerified)
                        {
                            SelectHelper.MSWSendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, "", model.IsCallBack, model.LinkedInprofilelink, a.SId);
                        }
                    }
                    catch
                    {

                    }
                    #endregion
                    return Json(true);
                }
                else
                {
                    ViewBag.ErrMessage = "Error: captcha is not valid.";
                    return PartialView("BottomEnquirymsweb", model);
                }

            }
            return PartialView("BottomEnquirymsweb", model);
        }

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

        [OutputCache(Duration = 43200, VaryByParam = "MenuDropDownList")]
        public ActionResult MenuDropDownList()
        {
            List<MenuViewModel> model = new List<MenuViewModel>();

            var categorylist = MappingHelper.Translate(CaegoryListService.GetCategoryVendorList());
            var vendorList = MappingHelper.Translate(VendorService.GetVendors().Where(x => x.IsActive == true).OrderByDescending(o => o.frequency).Take(10).ToList());
            var query = from cat in categorylist
                        join vendor in vendorList
                         on cat.VendorId
                         equals vendor.VId
                        select new
                        {
                            cat.VendorId,
                            cat.CUrl,
                            vendor.VName,
                            vendor.frequency
                        };
            model = query.Select(x => new MenuViewModel()
            {
                VendorName = x.VName,
                VendorUrl = x.CUrl.Replace(".aspx", ""),
                frequency = x.frequency,
                CourseUrl = CourseService.GetCourseListByVenderId(x.VendorId).OrderByDescending(z => z.Frequency).Take(15).Select(y => new MenuCourseModel()
                {
                    CourseName = y.CName,
                    CourseUrl = y.CourseURL.Replace(".aspx", "")

                }).ToList()
            }).OrderByDescending(d => d.frequency).ToList();
            return PartialView("~/Views/Widget/ManuList.cshtml", model);
        }

        #region AutoResume
        //public async Task<ActionResult> FooterLatestBlogPosts()
        //{
        //    List<ArticleDTO> articleDTOs = await articleTask.GetAllAsync();
        //    return PartialView(articleDTOs);
        //}

        //public async Task<ActionResult> PossibleTrainer(int CourseId)
        //{
        //    SqlParameter param1 = new SqlParameter("@CourseId", CourseId);
        //    var PossibleTrainer = await UnitOfWork.KoenigDB.Database.SqlQuery<PossibleTrainerModel>("ProcGetPossibleTrainer @CourseId", param1).ToListAsync();
        //    return PartialView("pvPossibleTrainer", PossibleTrainer);
        //}

        [Obsolete]
        public async Task<ActionResult> AutoResume(int Id, int EmpId = 0)
        {

            AutoResumeModel model = new AutoResumeModel();
            try
            {
                string key = "";
                ViewBag.key = key;
                // var _Id = Koenig.Web.ControllerFactory.CryptorEngine.Decrypt(key, true);
                // int EmpId = 0;
                int Courseid = Id;
                //int.TryParse(_Id.Split('_')[0], out EmpId);
                //int.TryParse(_Id.Split('_')[1], out Courseid);
                //if (_Id.Contains("_"))
                //{
                //    int.TryParse(_Id.Split('_')[0], out EmpId);
                //    int.TryParse(_Id.Split('_')[1], out Courseid);
                //}
                //var IP = SelectHelper.GetIP();
                //var _TrainerResumeViewsId = UnitOfWork.KoenigDB.tblTrainerResumeViews.Where(x => x.EmpId == EmpId && x.CourseId == Courseid && DbFunctions.TruncateTime(x.ViewDate) == EntityFunctions.TruncateTime(DateTime.Now) && x.IPAddress == IP).FirstOrDefault();
                //if (_TrainerResumeViewsId != null)
                //{
                //    var TrainerResumeViews = UnitOfWork.KoenigDB.tblTrainerResumeViews.Where(x => x.Id == _TrainerResumeViewsId.Id).FirstOrDefault();
                //    TrainerResumeViews.ViewCount = TrainerResumeViews.ViewCount + 1;
                //    UnitOfWork.KoenigDB.SaveChanges();
                //}
                //else
                //{
                //    tblTrainerResumeView tblTrainerResumeView = new tblTrainerResumeView();
                //    tblTrainerResumeView.ViewCount = 1;
                //    tblTrainerResumeView.ViewDate = DateTime.Now;
                //    tblTrainerResumeView.EmpId = EmpId;
                //    tblTrainerResumeView.CourseId = Courseid;
                //    tblTrainerResumeView.IsActive = true;
                //    tblTrainerResumeView.IPAddress = IP;
                //    UnitOfWork.KoenigDB.tblTrainerResumeViews.Add(tblTrainerResumeView);
                //    UnitOfWork.KoenigDB.SaveChanges();

                //}

                clsEntityModel clsEntityModel = new clsEntityModel();
                var VT = clsEntityModel.GetVendorTech(Courseid);

                SqlParameter[] parameters0 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 31},
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                var venodrModelsList = await UnitOfWork.KoenigDB.Database.SqlQuery<venodrModel>("Exec ProcGetAutoResume @type, @empcode", parameters0.ToArray()).ToListAsync();

                if (venodrModelsList.Count > 0)
                {
                    SqlParameter[] parameters1 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 6 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.EmployeeDetaill = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeModel>("Exec ProcGetAutoResume @type, @empcode", parameters1.ToArray()).FirstOrDefaultAsync();
                    SqlParameter[] parameters2 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 55 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };

                    var SummaryExperience = CourseDetails.SummaryExperience(24, EmpId, VT.VendorId.GetValueOrDefault(), VT.TechId.GetValueOrDefault());

                    if (SummaryExperience.Rows.Count > 0)
                    {
                        model.SummaryExperience = (from DataRow dr in SummaryExperience.Rows
                                                   select new EmployeeSummaryExperienceModel()
                                                   {
                                                       //Years = dr["Years"].ToString(),
                                                       //Months = dr["Months"].ToString(),
                                                       AcadQualification = dr["AcadQualification"].ToString(),
                                                       autoSummary = dr["autoSummary"].ToString(),
                                                       auroPreExperience = dr["auroPreExperience"].ToString(),

                                                   }).FirstOrDefault();

                    }
                    else
                    {
                        var _SummaryExperience = CourseDetails.SummaryExperience(40, EmpId, VT.VendorId.GetValueOrDefault(), VT.TechId.GetValueOrDefault());
                        model.SummaryExperience = (from DataRow dr in _SummaryExperience.Rows
                                                   select new EmployeeSummaryExperienceModel()
                                                   {
                                                       Years = dr["Years"].ToString(),
                                                       Months = dr["Months"].ToString(),
                                                       AcadQualification = dr["AcadQualification"].ToString(),
                                                       autoSummary = dr["autoSummary"].ToString(),
                                                       auroPreExperience = dr["auroPreExperience"].ToString(),

                                                   }).FirstOrDefault();

                    }

                    SqlParameter[] parameters3 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 56 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.EmployeeLogoList = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeCertificationModel>("Exec ProcGetAutoResume @type, @empcode", parameters3.ToArray()).ToListAsync();

                    SqlParameter[] parameters4 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 29 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.TrainingDelivered = await UnitOfWork.KoenigDB.Database.SqlQuery<TrainingDeliveredModel>("Exec ProcGetAutoResume @type, @empcode", parameters4.ToArray()).ToListAsync();


                    SqlParameter[] parameters5 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 33 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.Skills = await UnitOfWork.KoenigDB.Database.SqlQuery<SkillsModel>("Exec ProcGetAutoResume @type, @empcode", parameters5.ToArray()).ToListAsync();

                    SqlParameter[] parameters6 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 59 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.CorporatesClients = await UnitOfWork.KoenigDB.Database.SqlQuery<CorporatesClientsModel>("Exec ProcGetAutoResume @type, @empcode", parameters6.ToArray()).ToListAsync();

                }
                else
                {
                    SqlParameter[] parameters1 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 6 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.EmployeeDetaill = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeModel>("Exec ProcGetAutoResume @type, @empcode", parameters1.ToArray()).FirstOrDefaultAsync();
                    SqlParameter[] parameters2 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 55 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    //   model.EmployeeLogoList = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeCertificationModel>("Exec ProcGetAutoResume @type, @empcode", parameters2.ToArray()).ToListAsync();

                    var SummaryExperience = CourseDetails.SummaryExperience(40, EmpId, VT.VendorId.GetValueOrDefault(), VT.TechId.GetValueOrDefault());
                    model.SummaryExperience = (from DataRow dr in SummaryExperience.Rows
                                               select new EmployeeSummaryExperienceModel()
                                               {
                                                   Years = dr["Years"].ToString(),
                                                   Months = dr["Months"].ToString(),
                                                   AcadQualification = dr["AcadQualification"].ToString(),
                                                   autoSummary = dr["autoSummary"].ToString(),
                                                   auroPreExperience = dr["auroPreExperience"].ToString(),

                                               }).FirstOrDefault();
                    //model.StudentFeedback = UnitOfWork.KoenigDB.ProcGetStudentFeedbackForTrainer(0, EmpId, 0).Select(x => new StudentFeedbackModel
                    //{
                    //    CountryName = x.CountryName,
                    //    CourseSDate = x.CourseSDate,
                    //    StudentName = x.StudentName,
                    //    TextAnswer = x.TextAnswer
                    //}).ToList();

                    SqlParameter[] parameters3 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 56 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.EmployeeLogoList = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeCertificationModel>("Exec ProcGetAutoResume @type, @empcode", parameters3.ToArray()).ToListAsync();

                    SqlParameter[] parameters4 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 29 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.TrainingDelivered = await UnitOfWork.KoenigDB.Database.SqlQuery<TrainingDeliveredModel>("Exec ProcGetAutoResume @type, @empcode", parameters4.ToArray()).ToListAsync();


                    SqlParameter[] parameters5 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 33 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.Skills = await UnitOfWork.KoenigDB.Database.SqlQuery<SkillsModel>("Exec ProcGetAutoResume @type, @empcode", parameters5.ToArray()).ToListAsync();

                    SqlParameter[] parameters6 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 59 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.CorporatesClients = await UnitOfWork.KoenigDB.Database.SqlQuery<CorporatesClientsModel>("Exec ProcGetAutoResume @type, @empcode", parameters6.ToArray()).ToListAsync();

                }
                model.StudentFeedback = UnitOfWork.KoenigDB.ProcGetStudentFeedbackForTrainer(0, EmpId, 0).Select(x => new StudentFeedbackModel
                {
                    CountryName = x.CountryName,
                    CourseSDate = x.CourseSDate,
                    StudentName = x.StudentName,
                    TextAnswer = x.TextAnswer
                }).ToList();
            }
            catch (Exception ex)
            {

                var exs = ex;
            }


            return View(model);
        }

        //public async Task<ActionResult> AutoResume(string key)
        //{

        //    AutoResumeModel model = new AutoResumeModel();
        //    try
        //    {
        //        ViewBag.key = key;
        //        var _Id = Koenig.Web.ControllerFactory.CryptorEngine.Decrypt(key, true);
        //        int EmpId = 0;
        //        int Courseid = 0;
        //        if (_Id.Contains("_"))
        //        {
        //            int.TryParse(_Id.Split('_')[0], out EmpId);
        //            int.TryParse(_Id.Split('_')[1], out Courseid);
        //        }
        //        //var IP = SelectHelper.GetIP();
        //        //var _TrainerResumeViewsId = UnitOfWork.KoenigDB.tblTrainerResumeViews.Where(x => x.EmpId == EmpId && x.CourseId == Courseid && DbFunctions.TruncateTime(x.ViewDate) == EntityFunctions.TruncateTime(DateTime.Now) && x.IPAddress == IP).FirstOrDefault();
        //        //if (_TrainerResumeViewsId != null)
        //        //{
        //        //    var TrainerResumeViews = UnitOfWork.KoenigDB.tblTrainerResumeViews.Where(x => x.Id == _TrainerResumeViewsId.Id).FirstOrDefault();
        //        //    TrainerResumeViews.ViewCount = TrainerResumeViews.ViewCount + 1;
        //        //    UnitOfWork.KoenigDB.SaveChanges();
        //        //}
        //        //else
        //        //{
        //        //    tblTrainerResumeView tblTrainerResumeView = new tblTrainerResumeView();
        //        //    tblTrainerResumeView.ViewCount = 1;
        //        //    tblTrainerResumeView.ViewDate = DateTime.Now;
        //        //    tblTrainerResumeView.EmpId = EmpId;
        //        //    tblTrainerResumeView.CourseId = Courseid;
        //        //    tblTrainerResumeView.IsActive = true;
        //        //    tblTrainerResumeView.IPAddress = IP;
        //        //    UnitOfWork.KoenigDB.tblTrainerResumeViews.Add(tblTrainerResumeView);
        //        //    UnitOfWork.KoenigDB.SaveChanges();

        //        //}

        //        clsEntityModel clsEntityModel = new clsEntityModel();
        //        var VT = clsEntityModel.GetVendorTech(Courseid);

        //        SqlParameter[] parameters0 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 31},
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //        var venodrModelsList = await UnitOfWork.KoenigDB.Database.SqlQuery<venodrModel>("Exec ProcGetAutoResume @type, @empcode", parameters0.ToArray()).ToListAsync();

        //        if (venodrModelsList.Count > 0)
        //        {
        //            SqlParameter[] parameters1 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 6 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //            model.EmployeeDetaill = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeModel>("Exec ProcGetAutoResume @type, @empcode", parameters1.ToArray()).FirstOrDefaultAsync();
        //            SqlParameter[] parameters2 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 55 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };

        //            var SummaryExperience = CourseDetails.SummaryExperience(24, EmpId, VT.VendorId.GetValueOrDefault(), VT.TechId.GetValueOrDefault());

        //            if (SummaryExperience.Rows.Count > 0)
        //            {
        //                model.SummaryExperience = (from DataRow dr in SummaryExperience.Rows
        //                                           select new EmployeeSummaryExperienceModel()
        //                                           {
        //                                               //Years = dr["Years"].ToString(),
        //                                               //Months = dr["Months"].ToString(),
        //                                               AcadQualification = dr["AcadQualification"].ToString(),
        //                                               autoSummary = dr["autoSummary"].ToString(),
        //                                               auroPreExperience = dr["auroPreExperience"].ToString(),

        //                                           }).FirstOrDefault();

        //            }
        //            else
        //            {
        //                var _SummaryExperience = CourseDetails.SummaryExperience(40, EmpId, VT.VendorId.GetValueOrDefault(), VT.TechId.GetValueOrDefault());
        //                model.SummaryExperience = (from DataRow dr in _SummaryExperience.Rows
        //                                           select new EmployeeSummaryExperienceModel()
        //                                           {
        //                                               Years = dr["Years"].ToString(),
        //                                               Months = dr["Months"].ToString(),
        //                                               AcadQualification = dr["AcadQualification"].ToString(),
        //                                               autoSummary = dr["autoSummary"].ToString(),
        //                                               auroPreExperience = dr["auroPreExperience"].ToString(),

        //                                           }).FirstOrDefault();

        //            }

        //            SqlParameter[] parameters3 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 56 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //            model.EmployeeLogoList = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeCertificationModel>("Exec ProcGetAutoResume @type, @empcode", parameters3.ToArray()).ToListAsync();

        //            SqlParameter[] parameters4 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 29 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //            model.TrainingDelivered = await UnitOfWork.KoenigDB.Database.SqlQuery<TrainingDeliveredModel>("Exec ProcGetAutoResume @type, @empcode", parameters4.ToArray()).ToListAsync();


        //            SqlParameter[] parameters5 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 33 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //            model.Skills = await UnitOfWork.KoenigDB.Database.SqlQuery<SkillsModel>("Exec ProcGetAutoResume @type, @empcode", parameters5.ToArray()).ToListAsync();

        //            SqlParameter[] parameters6 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 59 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //            model.CorporatesClients = await UnitOfWork.KoenigDB.Database.SqlQuery<CorporatesClientsModel>("Exec ProcGetAutoResume @type, @empcode", parameters6.ToArray()).ToListAsync();

        //        }
        //        else
        //        {
        //            SqlParameter[] parameters1 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 6 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //            model.EmployeeDetaill = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeModel>("Exec ProcGetAutoResume @type, @empcode", parameters1.ToArray()).FirstOrDefaultAsync();
        //            SqlParameter[] parameters2 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 55 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //            //   model.EmployeeLogoList = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeCertificationModel>("Exec ProcGetAutoResume @type, @empcode", parameters2.ToArray()).ToListAsync();

        //            var SummaryExperience = CourseDetails.SummaryExperience(40, EmpId, VT.VendorId.GetValueOrDefault(), VT.TechId.GetValueOrDefault());
        //            model.SummaryExperience = (from DataRow dr in SummaryExperience.Rows
        //                                       select new EmployeeSummaryExperienceModel()
        //                                       {
        //                                           Years = dr["Years"].ToString(),
        //                                           Months = dr["Months"].ToString(),
        //                                           AcadQualification = dr["AcadQualification"].ToString(),
        //                                           autoSummary = dr["autoSummary"].ToString(),
        //                                           auroPreExperience = dr["auroPreExperience"].ToString(),

        //                                       }).FirstOrDefault();
        //            //model.StudentFeedback = UnitOfWork.KoenigDB.ProcGetStudentFeedbackForTrainer(0, EmpId, 0).Select(x => new StudentFeedbackModel
        //            //{
        //            //    CountryName = x.CountryName,
        //            //    CourseSDate = x.CourseSDate,
        //            //    StudentName = x.StudentName,
        //            //    TextAnswer = x.TextAnswer
        //            //}).ToList();

        //            SqlParameter[] parameters3 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 56 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //            model.EmployeeLogoList = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeCertificationModel>("Exec ProcGetAutoResume @type, @empcode", parameters3.ToArray()).ToListAsync();

        //            SqlParameter[] parameters4 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 29 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //            model.TrainingDelivered = await UnitOfWork.KoenigDB.Database.SqlQuery<TrainingDeliveredModel>("Exec ProcGetAutoResume @type, @empcode", parameters4.ToArray()).ToListAsync();


        //            SqlParameter[] parameters5 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 33 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //            model.Skills = await UnitOfWork.KoenigDB.Database.SqlQuery<SkillsModel>("Exec ProcGetAutoResume @type, @empcode", parameters5.ToArray()).ToListAsync();

        //            SqlParameter[] parameters6 ={
        //        new SqlParameter("@type", SqlDbType.Int) { Value = 59 },
        //        new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
        //        };
        //            model.CorporatesClients = await UnitOfWork.KoenigDB.Database.SqlQuery<CorporatesClientsModel>("Exec ProcGetAutoResume @type, @empcode", parameters6.ToArray()).ToListAsync();

        //        }
        //        model.StudentFeedback = UnitOfWork.KoenigDB.ProcGetStudentFeedbackForTrainer(0, EmpId, 0).Select(x => new StudentFeedbackModel
        //        {
        //            CountryName = x.CountryName,
        //            CourseSDate = x.CourseSDate,
        //            StudentName = x.StudentName,
        //            TextAnswer = x.TextAnswer
        //        }).ToList();
        //    }
        //    catch (Exception ex)
        //    {

        //        var exs = ex;
        //    }


        //    return View(model);
        //}
        #endregion
        public void Pdf(string key)
        {
            //Controller controller = this;
            AutoResumeModel model = new AutoResumeModel();
            try
            {
                var _Id = Koenig.Web.ControllerFactory.CryptorEngine.Decrypt(key, true);
                int EmpId = 0;
                int Courseid = 0;
                if (_Id.Contains("_"))
                {
                    int.TryParse(_Id.Split('_')[0], out EmpId);
                    int.TryParse(_Id.Split('_')[1], out Courseid);
                }

                clsEntityModel clsEntityModel = new clsEntityModel();
                var VT = clsEntityModel.GetVendorTech(Courseid);

                SqlParameter[] parameters0 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 31},
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                var venodrModelsList = UnitOfWork.KoenigDB.Database.SqlQuery<venodrModel>("Exec ProcGetAutoResume @type, @empcode", parameters0.ToArray()).ToList();

                if (venodrModelsList.Count > 0)
                {
                    SqlParameter[] parameters1 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 6 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.EmployeeDetaill = UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeModel>("Exec ProcGetAutoResume @type, @empcode", parameters1.ToArray()).FirstOrDefault();
                    SqlParameter[] parameters2 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 55 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    //   model.EmployeeLogoList = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeCertificationModel>("Exec ProcGetAutoResume @type, @empcode", parameters2.ToArray()).ToListAsync();

                    var SummaryExperience = CourseDetails.SummaryExperience(40, EmpId, VT.VendorId.GetValueOrDefault(), VT.TechId.GetValueOrDefault());
                    if (SummaryExperience.Rows.Count > 0)
                    {
                        model.SummaryExperience = (from DataRow dr in SummaryExperience.Rows
                                                   select new EmployeeSummaryExperienceModel()
                                                   {
                                                       //Years = dr["Years"].ToString(),
                                                       //Months = dr["Months"].ToString(),
                                                       AcadQualification = dr["AcadQualification"].ToString(),
                                                       autoSummary = dr["autoSummary"].ToString(),
                                                       auroPreExperience = dr["auroPreExperience"].ToString(),

                                                   }).FirstOrDefault();

                    }
                    else
                    {
                        var _SummaryExperience = CourseDetails.SummaryExperience(40, EmpId, VT.VendorId.GetValueOrDefault(), VT.TechId.GetValueOrDefault());
                        model.SummaryExperience = (from DataRow dr in _SummaryExperience.Rows
                                                   select new EmployeeSummaryExperienceModel()
                                                   {
                                                       Years = dr["Years"].ToString(),
                                                       Months = dr["Months"].ToString(),
                                                       AcadQualification = dr["AcadQualification"].ToString(),
                                                       autoSummary = dr["autoSummary"].ToString(),
                                                       auroPreExperience = dr["auroPreExperience"].ToString(),

                                                   }).FirstOrDefault();

                    }


                    SqlParameter[] parameters3 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 56 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.EmployeeLogoList = UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeCertificationModel>("Exec ProcGetAutoResume @type, @empcode", parameters3.ToArray()).ToList();

                    SqlParameter[] parameters4 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 29 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.TrainingDelivered = UnitOfWork.KoenigDB.Database.SqlQuery<TrainingDeliveredModel>("Exec ProcGetAutoResume @type, @empcode", parameters4.ToArray()).ToList();


                    SqlParameter[] parameters5 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 33 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.Skills = UnitOfWork.KoenigDB.Database.SqlQuery<SkillsModel>("Exec ProcGetAutoResume @type, @empcode", parameters5.ToArray()).ToList();

                    SqlParameter[] parameters6 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 59 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.CorporatesClients = UnitOfWork.KoenigDB.Database.SqlQuery<CorporatesClientsModel>("Exec ProcGetAutoResume @type, @empcode", parameters6.ToArray()).ToList();


                }
                else
                {
                    SqlParameter[] parameters1 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 6 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.EmployeeDetaill = UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeModel>("Exec ProcGetAutoResume @type, @empcode", parameters1.ToArray()).FirstOrDefault();
                    SqlParameter[] parameters2 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 55 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    //   model.EmployeeLogoList = await UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeCertificationModel>("Exec ProcGetAutoResume @type, @empcode", parameters2.ToArray()).ToListAsync();

                    var SummaryExperience = CourseDetails.SummaryExperience(40, EmpId, VT.VendorId.GetValueOrDefault(), VT.TechId.GetValueOrDefault());
                    model.SummaryExperience = (from DataRow dr in SummaryExperience.Rows
                                               select new EmployeeSummaryExperienceModel()
                                               {
                                                   Years = dr["Years"].ToString(),
                                                   Months = dr["Months"].ToString(),
                                                   AcadQualification = dr["AcadQualification"].ToString(),
                                                   autoSummary = dr["autoSummary"].ToString(),
                                                   auroPreExperience = dr["auroPreExperience"].ToString(),

                                               }).FirstOrDefault();
                    //model.StudentFeedback = UnitOfWork.KoenigDB.ProcGetStudentFeedbackForTrainer(0, EmpId, 0).Select(x => new StudentFeedbackModel
                    //{
                    //    CountryName = x.CountryName,
                    //    CourseSDate = x.CourseSDate,
                    //    StudentName = x.StudentName,
                    //    TextAnswer = x.TextAnswer
                    //}).ToList();

                    SqlParameter[] parameters3 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 56 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.EmployeeLogoList = UnitOfWork.KoenigDB.Database.SqlQuery<EmployeeCertificationModel>("Exec ProcGetAutoResume @type, @empcode", parameters3.ToArray()).ToList();

                    SqlParameter[] parameters4 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 29 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.TrainingDelivered = UnitOfWork.KoenigDB.Database.SqlQuery<TrainingDeliveredModel>("Exec ProcGetAutoResume @type, @empcode", parameters4.ToArray()).ToList();


                    SqlParameter[] parameters5 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 33 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.Skills = UnitOfWork.KoenigDB.Database.SqlQuery<SkillsModel>("Exec ProcGetAutoResume @type, @empcode", parameters5.ToArray()).ToList();

                    SqlParameter[] parameters6 ={
                new SqlParameter("@type", SqlDbType.Int) { Value = 59 },
                new SqlParameter("@empcode", SqlDbType.Int) { Value = EmpId },
                };
                    model.CorporatesClients = UnitOfWork.KoenigDB.Database.SqlQuery<CorporatesClientsModel>("Exec ProcGetAutoResume @type, @empcode", parameters6.ToArray()).ToList();

                }

                model.StudentFeedback = UnitOfWork.KoenigDB.ProcGetStudentFeedbackForTrainer(0, EmpId, 0).Select(x => new StudentFeedbackModel
                {
                    CountryName = x.CountryName,
                    CourseSDate = x.CourseSDate,
                    StudentName = x.StudentName,
                    TextAnswer = x.TextAnswer
                }).ToList();






                var sbcurrent = RazorViewToStringFormat.RenderRazorViewToString(this, "pvResumeDownload", model);
                #region Convert PDF 
                MemoryStream stream = new System.IO.MemoryStream();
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
                Response.AddHeader("Content-Disposition", "attachment; filename=" + model.EmployeeDetaill.FirstName + ".pdf");
                Response.Buffer = true;
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.BinaryWrite(bytes);
                Response.End();
                Response.Close();
                #endregion

            }
            catch (Exception ex)
            {

            }
            //return View("pvResumeDownload", model);
        }
        public ActionResult UnlimitedTraining()
        {

            var cname = SelectHelper.GetCountryName();
            UnlimitedTrainingModel model = new UnlimitedTrainingModel();
            var countryList = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.TimeZoneName != null && x.TimeZoneName != "").Select(x => new { x.CountryId, x.CountryName, x.TimeZoneName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();

            var Cid = countryList.Where(x => x.CountryName.ToLower() == cname.ToLower()).Select(x => x.CountryId).FirstOrDefault();
            var ZoneId = TimeZoneList.Where(x => x.CountryId == Cid).FirstOrDefault();
            model.CountryId = Cid;
            model.EnCountryId = Cid;
            model.ddlCountry = new SelectList(countryList, "CountryId", "CountryName", Cid);
            if (ZoneId != null)
            {
                model.TimeZoneId = ZoneId.Id;
                model.TimeZone = ZoneId.TimeZoneAbbreviation;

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
                            model.TimeZoneId = TimeZoneAbbreviations1.Id;
                            model.TimeZone = TimeZoneAbbreviations1.TimeZoneAbbreviation;

                        }
                    }
                    if (string.IsNullOrEmpty(model.TimeZone))
                    {
                        var _TimeZone = lst.Select(x => new TimeZoneAbbreviationModel { TimeZoneAbbreviation = x.TimeZoneAbbreviation, Id = x.Id }).OrderBy(qu => Guid.NewGuid()).FirstOrDefault();

                        model.TimeZoneId = _TimeZone.Id;
                        model.TimeZone = _TimeZone.TimeZoneAbbreviation;
                    }
                }
            }

            model.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", ZoneId);
            model.Country = cname;
            return View(model);
        }
        public void DownloadUnlimitedTraining(UnlimitedTrainingModel model)
        {
            string StartDate = model.GetStartDate;
            string EndDate = model.GetEndDate;
            DateTime _Date = DateTime.Now;
            DateTime _Date1 = DateTime.Now;
            DateTime.TryParse(StartDate, out _Date);
            DateTime.TryParse(EndDate, out _Date1);
            var Data = UnitOfWork.KoenigDB.ProcGetUnlimitedTraining(_Date, _Date1, model.CId, model.VId, model.Country, model.PDfTimeZoneId).ToList()
                .Select(x => new UnlimitedTrainingModel
                {
                    CCode = x.CCode,
                    CId = x.CId,
                    CName = x.CName,
                    CourseURL = x.CourseURL,
                    EndDate = x.EndDate,
                    StartDate = x.StartDate,
                    StDuration = x.StDuration.GetValueOrDefault(),
                    Frequency = x.Frequency,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    PS_Fee = x.PS_Fee
                }).ToList();

            var vm = (from c in Data
                      group c by new
                      {
                          c.CId,
                          c.CName,
                          c.CourseURL,
                          c.StDuration,
                          c.Frequency,
                          c.PS_Fee
                      } into gcs
                      select new UnlimitedTrainingModel()
                      {
                          CId = gcs.Key.CId,
                          CName = gcs.Key.CName,
                          CourseURL = gcs.Key.CourseURL,
                          StDuration = gcs.Key.StDuration,
                          StartDate = _Date,
                          EndDate = _Date1,
                          Frequency = gcs.Key.Frequency,
                          PS_Fee = gcs.Key.PS_Fee,
                          TimeZone = model.TimeZone,
                          Country = model.Country,
                          DateList = gcs.Select(x => new UnlimitedTrainingModelDateList
                          {
                              EndDate = x.EndDate,
                              StartDate = x.StartDate,
                              CId = x.CId,
                              StartTime = x.StartTime,
                              EndTime = x.EndTime
                          }).ToList()
                      }).OrderByDescending(x => x.Frequency).ToList();

            var sbcurrent = RazorViewToStringFormat.RenderRazorViewToString(this, "pvUnlimitedTrainingDownload", vm);
            #region Convert PDF 
            MemoryStream stream = new System.IO.MemoryStream();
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
            Response.AddHeader("Content-Disposition", "attachment; filename=" + _Date.ToString("dd-MMM-yyyy") + ".pdf");
            Response.Buffer = true;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(bytes);
            Response.End();
            Response.Close();
            #endregion

            //  return View("pvUnlimitedTrainingDownload", vm);
        }
        public ActionResult GetUnlimitedTraining(string StartDate, string EndDate, int? CId = 0, int? VId = 0, string Country = "", string TimeZone = "", int? TimeZoneId = 0)
        {
            DateTime _Date = DateTime.Now;
            DateTime _Date1 = DateTime.Now;
            DateTime.TryParse(StartDate, out _Date);
            DateTime.TryParse(EndDate, out _Date1);
            var Data = UnitOfWork.KoenigDB.ProcGetUnlimitedTraining(_Date, _Date1, CId, VId, Country, TimeZoneId).ToList()
                .Select(x => new UnlimitedTrainingModel
                {
                    CCode = x.CCode,
                    CId = x.CId,
                    CName = x.CName,
                    CourseURL = x.CourseURL,
                    EndDate = x.EndDate,
                    StartDate = x.StartDate,
                    StDuration = x.StDuration.GetValueOrDefault(),
                    Frequency = x.Frequency,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    PS_Fee = x.PS_Fee,
                    ToatlHour = x.ToatlHour
                }).ToList();

            var vm = (from c in Data
                      group c by new
                      {
                          c.CId,
                          c.CName,
                          c.CourseURL,
                          c.StDuration,
                          c.Frequency,
                          c.PS_Fee
                      } into gcs
                      select new UnlimitedTrainingModel()
                      {
                          CId = gcs.Key.CId,
                          CName = gcs.Key.CName,
                          CourseURL = gcs.Key.CourseURL,
                          StDuration = gcs.Key.StDuration,
                          StartDate = _Date,
                          EndDate = _Date1,
                          Frequency = gcs.Key.Frequency,
                          PS_Fee = gcs.Key.PS_Fee,
                          Country = Country,
                          TimeZone = TimeZone,
                          TimeZoneId = TimeZoneId.GetValueOrDefault(),
                          DateList = gcs.Select(x => new UnlimitedTrainingModelDateList
                          {
                              EndDate = x.EndDate,
                              StartDate = x.StartDate,
                              CId = x.CId,
                              StartTime = x.StartTime,
                              EndTime = x.EndTime,
                              ToatlHour = x.ToatlHour
                          }).ToList()
                      }).OrderByDescending(x => x.Frequency).ToList();

            var HTMLString = renderPartialViewtostring("pvUnlimitedTraining", vm);
            return Json(new { HTMLString }, JsonRequestBehavior.AllowGet);
            // return PartialView("pvUnlimitedTraining", Data);
        }
        public ActionResult GetCourse(string prefix, int? VId = 0)
        {
            using (var db = new CourseMasterDBEntities())
            {
                if (VId == 0)
                {
                    var result = db.MST_Course.Where(x => (x.CName.Contains(prefix) || x.CCode.Contains(prefix)) && x.IsDuplicate == false && x.IsDiscontinued == false && x.StDuration <= 5 && x.CourseURL != null && x.CourseURL != "" && x.CourseStatus == "standard").Take(10).Select(x => new { x.CId, x.CName }).AsQueryable().ToList();
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var result = db.MST_Course.Where(x => (x.CName.Contains(prefix) || x.CCode.Contains(prefix)) && x.IsDuplicate == false && x.IsDiscontinued == false && x.StDuration <= 5 && x.CourseURL != null && x.CourseURL != "" && x.CourseStatus == "standard" && x.VendorId == VId).Take(10).Select(x => new { x.CId, x.CName }).AsQueryable().ToList();
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
        }

        public ActionResult GetNewCourse(string prefix)
        {
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@prefix",prefix),


                   };

            var result = Utility.clsExecuteReader<CourseCheckAvailibility>.ExecuteReaderList("Proc_GetCourseCheckAvailibility", param);

            //using (var db = new CourseMasterDBEntities())
            //{
            //    var result = db.MST_Course.Where(x => (x.CName.Contains(prefix) || x.CCode.Contains(prefix)) && x.IsDuplicate == false && x.IsDiscontinued == false && x.StDuration <= 5 && x.CourseURL != null && x.CourseURL != "" && x.CourseStatus == "standard" && x.IsFreelancer == false).Take(10).Select(x => new { x.CId, x.CName }).AsQueryable().ToList();
            //    return Json(result, JsonRequestBehavior.AllowGet);
            //}

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetQNewCourse(string prefix)
        {
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@text",prefix)
            };
            var result = Utility.clsExecuteReader<Coursequbits>.ExecuteReaderList("Proc_get_website_CLT_Search", param);
            if (result != null)
            {
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            else
            {
                result = new List<Coursequbits>();
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }
        public ActionResult GetVendor(string prefix)
        {
            using (var db = new CourseMasterDBEntities())
            {
                var result = db.MST_VENDOR.Where(x => x.VName.Contains(prefix)).Take(10).Select(x => new { x.VId, x.VName }).AsQueryable().ToList();
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public ActionResult GetTimeZone(int Id)
        {
            TimeZoneAbbreviationModel TimeZoneName = new TimeZoneAbbreviationModel();
            TimeZoneName = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Where(x => x.CountryId == Id).Select(x => new TimeZoneAbbreviationModel { TimeZoneAbbreviation = x.TimeZoneAbbreviation, Id = x.Id }).FirstOrDefault();

            if (TimeZoneName == null)
            {
                var cst = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryId == Id).Select(x => x.CountryName).FirstOrDefault();
                var lst = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.ToList();
                char[] _TimeZoneName = cst.ToCharArray();
                if (_TimeZoneName.Length > 0)
                {
                    string searchKey = string.Empty;

                    for (int i = 0; i < _TimeZoneName.Length - 1; i++)
                    {
                        searchKey = searchKey + Convert.ToString(_TimeZoneName[i]);
                        var TimeZoneAbbreviations1 = lst.Where(x => x.TimeZoneAbbreviation.StartsWith(searchKey)).FirstOrDefault();
                        if (TimeZoneAbbreviations1 != null)
                        {
                            TimeZoneName = new TimeZoneAbbreviationModel();
                            TimeZoneName.TimeZoneAbbreviation = TimeZoneAbbreviations1.TimeZoneAbbreviation;
                            TimeZoneName.Id = TimeZoneAbbreviations1.Id;
                            break;
                        }
                    }
                }
                if (TimeZoneName == null)
                {
                    TimeZoneName = lst.Select(x => new TimeZoneAbbreviationModel { TimeZoneAbbreviation = x.TimeZoneAbbreviation, Id = x.Id }).OrderBy(qu => Guid.NewGuid()).FirstOrDefault();
                }
            }

            //return Json(new { TimeZone = TimeZoneName }, JsonRequestBehavior.AllowGet);
            return Json(TimeZoneName, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetTimeZonebyId(int Id, int CId)
        {
            TimeZoneAbbreviationModel TimeZoneName = new TimeZoneAbbreviationModel();

            TimeZoneName = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Where(x => x.Id == Id).Select(x => new TimeZoneAbbreviationModel { TimeZoneAbbreviation = x.TimeZoneAbbreviation, Id = x.Id, CountryId = x.CountryId, CountryName = x.MST_COUNTRY.CountryName }).FirstOrDefault();
            if (string.IsNullOrEmpty(TimeZoneName.CountryName))
            {
                var cntry = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryId == CId).FirstOrDefault();
                if (cntry != null)
                {
                    TimeZoneName.CountryId = cntry.CountryId;
                    TimeZoneName.CountryName = cntry.CountryName;

                }
            }

            //return Json(new { TimeZone = TimeZoneName }, JsonRequestBehavior.AllowGet);
            return Json(TimeZoneName, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public ActionResult UnlimitedTraining(UnlimitedTrainingModel vm)
        {
            if (this.IsCaptchaValid("Captcha is not valid"))
            {
                #region SendEmail
                try
                {
                    var Country = UnitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryId == vm.EnCountryId).Select(x => x.CountryName).FirstOrDefault();

                    var pageurl = Request.UrlReferrer.ToString();//GetCurrentUrl();

                    string IsUrlReferrer = string.Empty;
                    if (Session["IsUrlReferrer"] != null)
                    {
                        IsUrlReferrer = Convert.ToString(Session["IsUrlReferrer"]);
                    }
                    //var a = UnitOfWork.KoenigDB.InsertIntoEnquiry(vm.Name, vm.Email, null, null, pageurl, null, vm.Message, null, null, null, 0, 0, vm.IsCallBack, IP, MacIp, IsUrlReferrer);
                    var a = clsEnquiry.InsertIntoEnquiry_Result(vm.Name, vm.Email, null, null, pageurl, null, vm.Message, null, null, null, 0, 0, vm.IsCallBack, IP, MacIp, 0);
                    if (a.IsVerified)
                    {
                        SelectHelper.SendEnqurymail(pageurl, vm.Name, vm.Email, "", vm.Country, "", vm.Message, "", vm.IsCallBack, a.SId);
                    }

                }
                catch
                {
                }
                #endregion

                ModelState.Clear();
                ViewBag.Message = "Request";
                TempData["Message"] = "Request";
                //return View(new UnlimitedTrainingModel());
                TempData["vm"] = new UnlimitedTrainingModel();
                return RedirectToAction("Details", "Course", new { courseUrl = "filo" });
                //.Action("Details","Course",new {courseUrl="about-koenig" })

            }
            else
            {
                ViewBag.ErrMessage = "Error: captcha is not valid.";
                //  return View(vm);
                TempData["vm"] = vm;
                TempData["ErrMessage"] = "Error: captcha is not valid.";
                return RedirectToAction("Details", "Course", new { courseUrl = "filo" });
            }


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

    }
    public class RazorViewToStringFormat
    {
        /// <summary>  
        /// Render razorview to string   
        /// </summary>  
        /// <param name="controller"></param>  
        /// <param name="viewName"></param>  
        /// <param name="model"></param>  
        /// <returns></returns>  
        public static string RenderRazorViewToString(Controller controller, string viewName, object model)
        {
            controller.ViewData.Model = model;
            var viewResult = ViewEngines.Engines.FindPartialView(controller.ControllerContext, viewName);
            // checking the view inside the controller  
            if (viewResult.View != null)
            {
                using (var sw = new StringWriter())
                {
                    var viewContext = new ViewContext(controller.ControllerContext, viewResult.View, controller.ViewData, controller.TempData, sw);
                    viewResult.View.Render(viewContext, sw);
                    viewResult.ViewEngine.ReleaseView(controller.ControllerContext, viewResult.View);
                    return sw.GetStringBuilder().ToString();
                }
            }
            else
                return "View cannot be found.";
        }
    }


}
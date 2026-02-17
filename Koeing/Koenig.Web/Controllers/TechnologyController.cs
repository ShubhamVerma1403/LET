using Koenig.AppService;
using Koenig.Web.Helpers;
using Koenig.Web.Mapping;
using Koenig.Web.Models;
//using Koenig.Web.Models;
//using Koenig.Web.Security;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using dto = Koenig.AppService.Dto;
using System.Data;
using System.Data.SqlClient;
using DataTables.Mvc;
using Koenig.Web.Models.Enum;
using Koenig.Web.RepositoryModel;
using System.Globalization;

namespace Koenig.Web.Controllers
{
    // [RoutePrefix("Technology")]
    //[RoutePrefix("")]
    //[Route("{controller}")]
    public class TechnologyController : BaseController
    {
        // GET: Technology


        //[Route("{action}")]
        public ActionResult Index()
        {

            DataTable dtTechList = Technology.GetTechnologyList();
            List<TechnologyViewIndexModel> TechList = new List<TechnologyViewIndexModel>();
            TechList = (from DataRow dr in dtTechList.Rows
                        select new TechnologyViewIndexModel()
                        {
                            TechName = dr["TechName"].ToString(),
                            CUrl = dr["CUrl"].ToString().Replace(".aspx", "")
                        }).ToList();
            return View(TechList);
        }

        public ActionResult TechnologyDeatils(string techUrl, string country)
        {
            if (country == null)
                country = "india";
            else
                country = country.ToLower();
            TechnologyDetailViewModel model = new TechnologyDetailViewModel();
            var TechData = UnitOfWork.KoenigDB.GetTechnologyDetailsByUrl(techUrl + ".aspx").FirstOrDefault();

            DataTable feedDt = CourseDetails.GetClientFeedback(TechData.TECHID, "SubCategory");

            model = new TechnologyDetailViewModel
            {
                TECHID = TechData.TECHID,//TechData.TECHID,
                TechName = TechData.TechName,
                TopText = TechData.TopText,
                BottomText = TechData.BottomText,
                country = country,
                TechnologyClientFeedBack = (from DataRow dr in feedDt.Rows
                                            select new TechnologyClientFeedBack()
                                            {
                                                StdId = Convert.ToInt32(dr["StdId"]),
                                                StudentName = dr["StudentName"].ToString(),
                                                CountryName = dr["CountryName"].ToString(),
                                                Month = dr["Month"].ToString(),
                                                CourseSDate = dr["CourseSDate"].ToString(),
                                                TextAnswer = dr["TextAnswer"].ToString()
                                            }).ToList(),

                TechnologyFAQ = UnitOfWork.KoenigDB.GetFAQById("SubCategory", TechData.TECHID).Select(r => new TechnologyFAQ()
                {
                    QuestionId = r.QuestionId,
                    Question = r.Question,
                    Answer = r.Answer
                }).ToList(),

                TechSertificationList = UnitOfWork.KoenigDB.GetCourseListWithoutCategory(TechData.TECHID).Select(t => new TechnologyCourseSertification()
                {
                    Id = t.CourseId,
                    Ctype = t.Type,
                    Name = t.CourseName,
                    Frequency = t.Frequency
                }).ToList(),

            };

            List<TechnologyViewIndexModel> TechList = new List<TechnologyViewIndexModel>();

            //  }
            return View("TechnologyDeatils", model);
        }
        public ActionResult SubTechnologyCorseSertifactionById(int technologyId, string country)
        {
            List<SubTechnology> model = UnitOfWork.KoenigDB.GetSubTechnologyByTechnologyId(technologyId).Select(z => new SubTechnology()
            {
                Id = z.Id,
                Name = z.Name,
                TypeC = z.TypeC,
                CourseURL = z.CourseURL,
                Frequency = z.Frequency,
                Country = country,
                CourseAndCertification = UnitOfWork.KoenigDB.GetCourseCertListByTechnologyId(Convert.ToInt32(z.Id)).Select(y => new CourseAndCertification()
                {
                    CourseId = y.CourseId,
                    CourseName = y.CourseName,
                    TypeC = y.TypeC,
                    CourseURL = y.CourseURL,
                    NewKey = y.NewKey,
                    Frequency = y.Frequency,
                }).ToList().OrderByDescending(g => g.Frequency).Take(7).ToList(),
            }).ToList();

            return PartialView(@"~\Views\Technology\Partial\_SubTechnologyCourseSertification.cshtml", model);
        }

        public ActionResult CorseSertifactionById(int courseId, string type, string country)
        {
            CourseAndCertificationWithOutSubTechnology model = new CourseAndCertificationWithOutSubTechnology();
            var vm = UnitOfWork.KoenigDB.GetCourCertDetails(courseId, type).SingleOrDefault();//CourseService.GetCourseByCourseId(courseId);

            if (vm != null)
            {
                model = new CourseAndCertificationWithOutSubTechnology()
                {

                    CourseId = vm.courseId,
                    CourseName = vm.CName,
                    Type = vm.cType,
                    CourseURL = vm.CourseURL,
                    Frequency = vm.Frequency,
                    CourseIntro = vm.CourseIntro,
                    UploadFilePath = vm.UploadFilePath,
                    StDuration = vm.StDuration,
                    Country = country,
                    CouserCertificateDate = UnitOfWork.KoenigDB.GetCourse_Cert_Dates(country == "india" ? 1 : 2, vm.courseId, vm.cType).Select(t => new CouserCertificateDate()
                    {
                        Location = t.Location,
                        StartDate = t.SDate ?? DateTime.Now,
                        EndDate = t.EDate ?? DateTime.Now,
                    }).ToList(),

                    TechnologyWeekendBatch = UnitOfWork.KoenigDB.GetWeekendbatch(1, country == "india" ? vm.courseId : -12).Select(w => new TechnologyWeekendBatch()
                    {
                        CityName = w.CityName,
                        StartDate = w.start_date ?? DateTime.Now,
                        EndDate = w.end_date ?? DateTime.Now,
                        Lot = w.lot,
                        FullyBooked = w.fully_booked
                    }).ToList(),

                    CouserCertificatePrice = UnitOfWork.KoenigDB.GetCourse_CertDurationAndPrices(vm.courseId, vm.cType).Select(w => new CouserCertificatePrice()
                    {
                        Course_id = w.Course_id,
                        Duraion = w.Duraion,
                        PS_Fee = w.PS_Fee,
                        Dubai_Fee = w.Dubai_Fee,
                        ILO_Fee = w.ILO_Fee,
                        India_Fee = w.India_Fee,

                    }).ToList(),
                };
            }

            return PartialView(@"~\Views\Technology\Partial\_CourseCertification.cshtml", model);
        }

        #region GetData
        [HttpPost]
        public JsonResult GetData(IDataTablesRequest requestModel, int Key1, string Key2, string Key3)
        {
            try
            {

                int SrNo = requestModel.Start + 1;
                int PageSize = requestModel.Length;
                int Start = requestModel.Start;


                AllCourseModel[] data;

                data = SearchInList(requestModel.Search.Value, Start, PageSize, Key1, Key2, Key3).ToArray();

                var orderColumn = requestModel.Columns.FirstOrDefault(c => c.IsOrdered);

                if (orderColumn != null)
                {
                    AllCoursesEnum columnName;
                    Enum.TryParse(orderColumn.Data, out columnName);
                    var direction = Column.OrderDirection.Ascendant == orderColumn.SortDirection ? true : false;
                    data = AscedingOrDescending(columnName, direction, data);
                }

                var cntr = SrNo;

                var array = data.Select(a => new
                {

                    SNo = cntr++,
                    CoursesCertifications = a.CoursesCertifications,
                    CourseContents = a.CourseContents,
                    Dates = a.Dates,
                    Duration = a.Duration,
                    Fee = a.Fee,
                    Ctype = a.Ctype,
                    Id = a.Id,
                    CourseUrl = a.CourseUrl

                }).ToArray();//.Skip(requestModel.Start).Take(requestModel.Length).ToArray();
                return new JsonResult()
                {
                    Data = new DataTablesResponse(requestModel.Draw, array, data.Select(x => x.TotalCount).FirstOrDefault(), data.Select(x => x.TotalCount).FirstOrDefault()),
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    MaxJsonLength = int.MaxValue
                };
            }
            catch (Exception ex)
            {
                Data.KException _ex = new Data.KException();
                _ex.Message = ex.Message + "StackMessage" + ex.StackTrace;
                UnitOfWork.KoenigDB.KExceptions.Add(_ex);
                UnitOfWork.KoenigDB.SaveChanges();

                return new JsonResult
                {
                    Data = ex.ToString(),
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
        }
        public List<AllCourseModel> SearchInList(string value, int Start, int PageSize, int TechId, string Country, string Currency)
        {
            //if (!string.IsNullOrEmpty(value))
            //{
            //    value = value.ToLower();

            //    return GetList().Where(s =>
            //        s.CourseContents.ToLower().Contains(value)
            //        || s.CoursesCertifications.ToLower().Contains(value)
            //        || s.Fee.Contains(value)


            //        ).ToList();
            //}
            //else
            //{
            //    return GetList(string value, int Start, int PageSize).ToList();
            //}
            return GetList(value, Start, PageSize, TechId, Country, Currency).ToList();
        }
        public AllCourseModel[] AscedingOrDescending(AllCoursesEnum column, bool direction, AllCourseModel[] list)
        {
            switch (column)
            {
                case AllCoursesEnum.CoursesCertifications:
                    list = (direction ? list.OrderBy(o => o.CoursesCertifications) : list.OrderByDescending(o => o.CoursesCertifications)).ToArray();
                    break;
                case AllCoursesEnum.CourseContents:
                    list = (direction ? list.OrderBy(o => o.CourseContents) : list.OrderByDescending(o => o.CourseContents)).ToArray();
                    break;
                case AllCoursesEnum.Duration:
                    list = (direction ? list.OrderBy(o => o.Duration) : list.OrderByDescending(o => o.Duration)).ToArray();
                    break;
                case AllCoursesEnum.Fee:
                    list = (direction ? list.OrderBy(o => o.Fee) : list.OrderByDescending(o => o.Fee)).ToArray();
                    break;
                case AllCoursesEnum.Dates:
                    list = (direction ? list.OrderBy(o => o.Dates) : list.OrderByDescending(o => o.Dates)).ToArray();
                    break;
            }
            return list;

        }
        public List<AllCourseModel> GetList(string value, int Start, int PageSize, int TechId, string Country, string Currency)
        {
            List<AllCourseModel> list = new List<AllCourseModel>();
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
            SqlParameter[] param = {
                        new SqlParameter("@TechId",TechId),
                        new SqlParameter("@PageIndex",Start),
                        new SqlParameter("@PageSize",PageSize),
                         new SqlParameter("@country",Country),
                  new SqlParameter("@ChangeCurrency",Currency),
            new SqlParameter("@Value", value),
              new SqlParameter("@region", region),

                   };
            //var _list = Utility.clsExecuteReader<VendorCertCourModel>.ExecuteReaderList("GetAllCourCertByTechId_V1", param);
            var _list = Utility.clsExecuteReader<VendorCertCourModel>.ExecuteReaderList("GetAllCourCertByTechId_V2", param);
            bool Display_Fee_From_SS3 = false;

            if (_list != null)
            {
                if (Request.UrlReferrer.Query != null && Request.UrlReferrer.Query.Contains("country"))
                {
                    Display_Fee_From_SS3 = SelectHelper.GeturCountryNameAsync(Country);
                }
                else if (Session["Display_Fee_From_SS3"] != null)
                {
                    Display_Fee_From_SS3 = Convert.ToBoolean(Session["Display_Fee_From_SS3"]);
                }
                var _curreny = GetCurrenyWithDisplyFromSS3(Country);
                string _Updatecurreny = "";
                if (!string.IsNullOrEmpty(Currency))
                {
                    _Updatecurreny = Currency;
                }
                else
                {


                    if (_curreny != null)
                    {
                        _Updatecurreny = _curreny.Currency;
                    }
                }


                foreach (var x in _list)
                {
                    string File = "";

                    AllCourseModel allCourseModel = new AllCourseModel();
                    allCourseModel.Ctype = x.cType;
                    allCourseModel.Id = x.courseId.GetValueOrDefault();
                    if (x.cType.ToLower() == "co")
                    {
                        if (Display_Fee_From_SS3)
                        {
                            var feess3 = GetautoFeeForSS3(x.courseId ?? 0, Country);
                            if (feess3 != null)
                            {
                                if (string.IsNullOrEmpty(x.Formated_fee))
                                {
                                    if (feess3.Show_domestic_or_international == "Domestic")
                                    {
                                        if (feess3.Ps_Fee_Domestic_GT > 0)
                                        {
                                            // allCourseModel.Fee = "INR " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);
                                            allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                        }
                                        else
                                        {
                                            allCourseModel.Fee = "On Request";
                                        }

                                    }
                                    else
                                    {
                                        if (feess3.ILO_Fee_GT > 0)
                                        {
                                            //allCourseModel.Fee = "USD " + FormatPrice(feess3.ILO_Fee_GT);
                                            allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("USD", feess3.ILO_Fee_GT.ToString(), _Updatecurreny);
                                        }
                                        else
                                        {
                                            allCourseModel.Fee = "On Request";
                                        }

                                    }
                                    //allCourseModel.Fee = //string.IsNullOrEmpty(x.Formated_fee) ? "On Request" : x.Formated_fee.Replace("INR", "₹");
                                }
                                else
                                {
                                    if (feess3.Show_domestic_or_international == "Domestic")
                                    {
                                        if (feess3.Ps_Fee_1On1_Domestic > 0)
                                        {
                                            var fee = x.Formated_fee.Split(' ').LastOrDefault();
                                            decimal Formated_fee = 0;
                                            if (fee != null)
                                            {
                                                decimal.TryParse(fee.Replace(",", ""), out Formated_fee);
                                            }

                                            if (Formated_fee > feess3.Ps_Fee_Domestic_GT)
                                            {
                                                allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                            }
                                            else
                                            {
                                                allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                                //allCourseModel.Fee = "<s>" + x.Formated_fee + "</s> " + "INR " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);
                                            }
                                        }
                                        else
                                        {
                                            allCourseModel.Fee = "On Request";
                                        }


                                    }
                                    else
                                    {
                                        if (feess3.ILO_Fee_GT > 0)
                                        {

                                            var fee = x.Formated_fee.Split(' ').LastOrDefault();

                                            decimal Formated_fee = 0;
                                            if (fee != null)
                                            {
                                                decimal.TryParse(fee.Replace(",", ""), out Formated_fee);
                                            }
                                            if (Formated_fee > feess3.ILO_Fee_GT)
                                            {
                                                //allCourseModel.Fee = x.Formated_fee;// "USD " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);
                                                allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("USD", feess3.ILO_Fee_GT.ToString(), _Updatecurreny);

                                            }
                                            else
                                            {

                                                allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("USD", feess3.ILO_Fee_GT.ToString(), _Updatecurreny);
                                            }
                                            // allCourseModel.Fee = "USD " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);

                                        }
                                        else
                                        {
                                            allCourseModel.Fee = "On Request";

                                        }
                                    }

                                }
                            }
                            else
                            {
                                allCourseModel.Fee = string.IsNullOrEmpty(x.Formated_fee) ? "On Request" : x.Formated_fee;//.Replace("INR", "₹");
                            }
                        }
                        else
                        {
                            allCourseModel.Fee = string.IsNullOrEmpty(x.Formated_fee) ? "On Request" : x.Formated_fee;//.Replace("INR", "₹");
                        }
                    }
                    else
                    {
                        
                        var feess3 = GetautoFeeForSS3_Certification(x.courseId ?? 0, Country);
                        if (feess3 != null)
                        {
                            if (feess3.Show_domestic_or_international == "Domestic")
                            {
                                if (feess3.Ps_Fee_1On1_Domestic > 0)
                                {
                                    //var fee = x.Formated_fee.Split(' ').LastOrDefault();
                                    //decimal Formated_fee = 0;
                                    //if (fee != null)
                                    //{
                                    //    decimal.TryParse(fee.Replace(",", ""), out Formated_fee);
                                    //}

                                    if (feess3.Ps_Fee_Domestic_GT >0)
                                    {
                                        allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                    }
                                    else
                                    {
                                        allCourseModel.Fee = "On Request";
                                       // allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                        //allCourseModel.Fee = "<s>" + x.Formated_fee + "</s> " + "INR " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);
                                    }

                                    //if (Formated_fee > feess3.Ps_Fee_Domestic_GT)
                                    //{
                                    //    allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                    //}
                                    //else
                                    //{
                                    //    allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                    //    //allCourseModel.Fee = "<s>" + x.Formated_fee + "</s> " + "INR " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);
                                    //}
                                }
                                else
                                {
                                    allCourseModel.Fee = "On Request";
                                }


                            }
                            else
                            {
                                if (feess3.ILO_Fee_GT > 0)
                                {

                                    //var fee = x.Formated_fee.Split(' ').LastOrDefault();

                                    //decimal Formated_fee = 0;
                                    //if (fee != null)
                                    //{
                                    //    decimal.TryParse(fee.Replace(",", ""), out Formated_fee);
                                    //}
                                    if (feess3.ILO_Fee_GT > 0)
                                    {
                                        
                                        allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("USD", feess3.ILO_Fee_GT.ToString(), _Updatecurreny);

                                    }
                                    else
                                    {
                                        allCourseModel.Fee = "On Request";
                                        //allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("USD", feess3.ILO_Fee_GT.ToString(), _Updatecurreny);
                                    }
                                    //if (Formated_fee > feess3.ILO_Fee_GT)
                                    //{
                                    //    //allCourseModel.Fee = x.Formated_fee;// "USD " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);
                                    //    allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("USD", feess3.ILO_Fee_GT.ToString(), _Updatecurreny);

                                    //}
                                    //else
                                    //{

                                    //    allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("USD", feess3.ILO_Fee_GT.ToString(), _Updatecurreny);
                                    //}
                                    // allCourseModel.Fee = "USD " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);

                                }
                                else
                                {
                                    allCourseModel.Fee = "On Request";

                                }
                            }
                        }
                        else
                        {
                            allCourseModel.Fee = "On Request";
                        }
                     //   allCourseModel.Fee = string.IsNullOrEmpty(x.Formated_fee) ? "On Request" : x.Formated_fee;//.Replace("INR", "₹");
                    }


                    if (x.Duraion != null)
                    {
                        if (x.Duraion == 1)
                        {
                            //allCourseModel.Duration = "1 Day";
                            allCourseModel.Duration = "8 Hours";
                        }
                        else
                        {
                            //allCourseModel.Duration = Convert.ToString(x.Duraion) + " Days";
                            allCourseModel.Duration = Convert.ToString(x.Duraion * 8) + " Hours";
                        }

                    }
                    else
                    {
                        allCourseModel.Duration = "On Request";
                    }
                    //allCourseModel.CourseContents = "<a href='" + x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                    //if (x.VendorId == 25)
                    //{
                    //    File = "<a rel='nofollow' href='" + x.ExternalLink + "'target='_blank'><i class='fa fa-link' aria-hidden='true'></i></a>";
                    //}
                    //else
                    //{
                    //    if (!string.IsNullOrWhiteSpace(x.UploadFilePath))
                    //    {
                    //        if (x.cType.ToLower() == "co")
                    //        {
                    //            File = "<a rel='nofollow' href='" + x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                    //        }
                    //        else
                    //        {
                    //            string[] ListUploadFilePath = x.UploadFilePath.Split('#');

                    //            foreach (string Uploaditem in ListUploadFilePath)
                    //            {
                    //                File = File + "<a rel='nofollow' href='" + Uploaditem.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                    //            }
                    //        }
                    //    }
                    //}

                    if (x.VendorId == 25)
                    {
                        if (!string.IsNullOrEmpty(x.ExternalLink))
                        {
                            File = "<a rel='nofollow' href='" + x.ExternalLink + "'target='_blank'><i class='fa fa-link' aria-hidden='true'></i></a>";
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(x.UploadFilePath))
                        {
                            if (x.cType.ToLower() == "co")
                            {
                                File = "<a rel='nofollow' href='" + x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                            }
                            else
                            {
                                string[] ListUploadFilePath = x.UploadFilePath.Split('#');

                                foreach (string Uploaditem in ListUploadFilePath)
                                {
                                    File = File + "<a rel='nofollow' href='" + Uploaditem.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                                }
                            }
                        }
                    }

                    allCourseModel.CourseContents = File;
                    //allCourseModel.CoursesCertifications = x.CName;
                    allCourseModel.CoursesCertifications = "<a href='" + x.CourseURL + "'>" + x.CName + "</a>"; ;
                    allCourseModel.TotalCount = x.TotalCount;
                    allCourseModel.Dates = "<button type='button' class='btn btn-warning btn-sm' onclick='openVendorPopupSchdule(" + x.courseId + ",'" + x.Country + "', '" + x.cType + "', ''); '>View Dates</button>";
                    allCourseModel.CourseUrl = x.CourseURL;
                    list.Add(allCourseModel);
                }
            }




            //list = _list.Select(x => new AllCourseModel
            //{
            //    Fee = x.Formated_fee,
            //    Duration = x.Duraion,
            //    CourseContents = "<a href='" + x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>"
            //    ,
            //    CoursesCertifications = x.CName,
            //    TotalCount = x.TotalCount,
            //    Dates = "<button type='button' class='btn btn-warning btn-sm' onclick='openVendorPopupSchdule(" + x.courseId + ",'" + x.Country + "', '" + x.cType + "', ''); '>View Dates</button>"


            //}).ToList();


            return list;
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
        public AutoFeeForSS3Model GetautoFeeForSS3(int CId, string country)
        {
            AutoFeeForSS3Model _AutoFeeForSS3Model = null;
            try
            {
                SqlParameter[] param = {
               new SqlParameter("@Cid",CId),
               new SqlParameter("@Country",country),
            };
                _AutoFeeForSS3Model = Utility.clsExecuteReader<AutoFeeForSS3Model>.ExecuteReader("proc_autoFeeForSS3_ForTechVendor", param);
            }
            catch (Exception)
            {

                
            }
           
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
        public string FormatPrice(decimal price)
        {

            string value = price.ToString("N2").Split('.').FirstOrDefault();
            // Int32 number = 123456789;
            //String temp = String.Format(new CultureInfo("en-IN"), "{0:C0}", price);            
            //String indianFormatNumber = temp.Substring(3);
            return value;
        }
        public CurrenyWithDisplyFromSS3Model GetCurrenyWithDisplyFromSS3(string country)
        {
            SqlParameter[] param = {

               new SqlParameter("@country",country),
            };
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<CurrenyWithDisplyFromSS3Model>.ExecuteReader("proc_GetCurrenyWithDisplyFromSS3", param);
            return _AutoFeeForSS3Model;
        }
        public async Task<List<AllCourseModel>> GetPrelodList(string value, int Start, int PageSize, int TechId, string Country, string Currency)
        {
            List<AllCourseModel> list = new List<AllCourseModel>();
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
            SqlParameter[] param = {
                        new SqlParameter("@TechId",TechId),
                        new SqlParameter("@PageIndex",Start),
                        new SqlParameter("@PageSize",PageSize),
                         new SqlParameter("@country",Country),
                  new SqlParameter("@ChangeCurrency",Currency),
            new SqlParameter("@Value", value),
              new SqlParameter("@region", region),

                   };

            var _list = Utility.clsExecuteReader<VendorCertCourModel>.ExecuteReaderList("GetAllCourCertByTechId_V2", param);

            if (_list != null)
            {

                foreach (var x in _list)
                {
                    string File = "";

                    AllCourseModel allCourseModel = new AllCourseModel();
                    allCourseModel.Ctype = x.cType;
                    allCourseModel.Id = x.courseId.GetValueOrDefault();
                    allCourseModel.Fee = string.IsNullOrEmpty(x.Formated_fee) ? "On Request" : x.Formated_fee.Replace("INR", "₹");
                    // allCourseModel.Duration = x.Duraion != null ? (x.Duraion == 1 ? "1 Day" : Convert.ToString(x.Duraion)) + " Days" : "On Request";
                    if (x.Duraion != null)
                    {
                        if (x.Duraion == 1)
                        {
                            allCourseModel.Duration = "1 Day";
                        }
                        else
                        {
                            allCourseModel.Duration = Convert.ToString(x.Duraion) + " Days";
                        }

                    }
                    else
                    {
                        allCourseModel.Duration = "On Request";
                    }
                    //allCourseModel.CourseContents = "<a href='" + x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                    //if (!string.IsNullOrWhiteSpace(x.UploadFilePath))
                    //{
                    //    if (x.cType.ToLower() == "co")
                    //    {
                    //        File = "<a href='" + x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                    //    }
                    //    else
                    //    {
                    //        string[] ListUploadFilePath = x.UploadFilePath.Split('#');

                    //        foreach (string Uploaditem in ListUploadFilePath)
                    //        {
                    //            File = File + "<a href='" + Uploaditem.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                    //        }
                    //    }
                    //}
                    if (x.VendorId == 25)
                    {
                        if (!string.IsNullOrEmpty(x.ExternalLink))
                        {
                            File = "<a rel='nofollow' href='" + x.ExternalLink + "'target='_blank'><i class='fa fa-link' aria-hidden='true'></i></a>";
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(x.UploadFilePath))
                        {
                            if (x.cType.ToLower() == "co")
                            {
                                File = "<a rel='nofollow' href='" + x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                            }
                            else
                            {
                                string[] ListUploadFilePath = x.UploadFilePath.Split('#');

                                foreach (string Uploaditem in ListUploadFilePath)
                                {
                                    File = File + "<a rel='nofollow' href='" + Uploaditem.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                                }
                            }
                        }
                    }


                    allCourseModel.CourseContents = File;
                    //allCourseModel.CoursesCertifications = x.CName;
                    allCourseModel.CoursesCertifications = "<a href='" + x.CourseURL + "'>" + x.CName + "</a>"; ;
                    allCourseModel.TotalCount = x.TotalCount;
                    allCourseModel.Dates = "<button type='button' class='btn btn-warning btn-sm' onclick='openVendorPopupSchdule(" + x.courseId + ",'" + x.Country + "', '" + x.cType + "', ''); '>View Dates</button>";
                    list.Add(allCourseModel);
                }
            }



            return list;
        }
        #endregion
        #region CatchData

        [OutputCache(Duration = 6000, VaryByParam = "TechId;Country")]
        public async Task<ActionResult> GetTechList(int TechId, string Country = "")
        {
            ICache _cache = new InMemoryCache();
            List<AllCourseModel> model = new List<AllCourseModel>();
            model = await _cache.GetOrSetVendor(() => GetPrelodList(null, 1, 10, TechId, Country, "INR"), new { TechListId = TechId }, new TimeSpan(24, 0, 0));
            return PartialView(@"~\Views\Vendor\pvDataRow.cshtml", model);
        }
        #endregion

        #region CraftedCourse

        public ActionResult GetCraftedCourse(string Country, string _Updatecurreny)
        {
            List<KoenigCraftedCourseModel> model = new List<KoenigCraftedCourseModel>();
            var _list = UnitOfWork.KoenigDB.Proc_GetKoenigCraftedCourse(Country,false).ToList();
            var _curreny = GetCurrenyWithDisplyFromSS3(Country);

            if (_curreny != null)
            {
                _Updatecurreny = _curreny.Currency;
            }
            else
            {
                _Updatecurreny = "INR";
            }

            if (_list != null && _list.Count > 0)
            {
                foreach (var item in _list)
                {
                    var SS3 = GetautoFeeForSS3(item.CId, Country);
                    var modelItme = new KoenigCraftedCourseModel();
                    modelItme.BaseCourseId = item.BaseCourseId;
                    modelItme.BaseCourseName = item.BaseCourseName;
                    modelItme.BaseCourseNameURL = item.BaseCourseNameURL;
                    modelItme.CId = item.CId;
                    modelItme.CraftedCourseName = item.CraftedCourseName;
                    modelItme.CraftedCourseUrl = item.CraftedCourseUrl;
                    //  modelItme.Online_fee = item.Online_fee;
                    modelItme.UploadFilePath = item.UploadFilePath;
                    modelItme.StDuration = item.StDuration;
                    modelItme.VName = item.VName;
                    modelItme.Date = KoenigCraftedDateList(item.CId);
                    if (SS3.Show_domestic_or_international == "Domestic")
                    {
                        if (SS3.Ps_Fee_Domestic_GT > 0)
                        {
                            modelItme.GtFee = _Updatecurreny + " " + GetConvertedPrice("INR", SS3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                        }
                        else
                        {
                            modelItme.GtFee = "On Request";
                        }

                    }
                    else
                    {
                        if (SS3.ILO_Fee_GT > 0)
                        {
                            modelItme.GtFee = _Updatecurreny + " " + GetConvertedPrice("INR", SS3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                        }
                        else
                        {
                            modelItme.GtFee = "On Request";
                        }

                    }

                    model.Add(modelItme);
                }
            }


            return PartialView(@"~\Views\Home\Partial\pvKoenigCraftedCourse.cshtml", model);
        }
        public ActionResult GetCraftedCourseList(string Country, bool isComboType)
        {
            List<KoenigCraftedCourseModel> model = new List<KoenigCraftedCourseModel>();
            var _list = UnitOfWork.KoenigDB.Proc_GetKoenigCraftedCourse(Country, isComboType).ToList();
            var _curreny = GetCurrenyWithDisplyFromSS3(Country);
            string _Updatecurreny;
            if (_curreny != null)
            {
                _Updatecurreny = _curreny.Currency;
            }
            else
            {
                _Updatecurreny = "INR";
            }

            if (_list != null && _list.Count > 0)
            {
                foreach (var item in _list)
                {
                    var SS3 = GetautoFeeForSS3(item.CId, Country);
                    var modelItme = new KoenigCraftedCourseModel();
                    modelItme.BaseCourseId = item.BaseCourseId;
                    modelItme.BaseCourseName = item.BaseCourseName;
                    modelItme.BaseCourseNameURL = item.BaseCourseNameURL;
                    modelItme.CId = item.CId;
                    modelItme.CraftedCourseName = item.CraftedCourseName;
                    modelItme.CraftedCourseUrl = item.CraftedCourseUrl;
                    //  modelItme.Online_fee = item.Online_fee;
                    modelItme.UploadFilePath = item.UploadFilePath;
                    modelItme.StDuration = item.StDuration;
                    modelItme.VName = item.VName;
                    modelItme.Date = KoenigCraftedDateList(item.CId);
                    if (SS3.Show_domestic_or_international == "Domestic")
                    {
                        if (SS3.Ps_Fee_Domestic_GT > 0)
                        {
                            modelItme.GtFee = _Updatecurreny + " " + GetConvertedPrice("INR", SS3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                        }
                        else
                        {
                            modelItme.GtFee = "On Request";
                        }

                    }
                    else
                    {
                        if (SS3.ILO_Fee_GT > 0)
                        {
                            modelItme.GtFee = _Updatecurreny + " " + GetConvertedPrice("INR", SS3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                        }
                        else
                        {
                            modelItme.GtFee = "On Request";
                        }

                    }

                    model.Add(modelItme);
                }
            }


            return PartialView(@"~\Views\Home\Partial\pvKoenigCraftedCourseList.cshtml", model);
        }

        public List<KoenigCraftedCoursDateeModel> KoenigCraftedDateList(int id)
        {
            SqlParameter[] param = {
               new SqlParameter("@CertId",id) };
            var MoDates = Utility.clsExecuteReader<KoenigCraftedCoursDateeModel>.ExecuteReaderList("Proc_GetGTForESI", param);

            List<KoenigCraftedCoursDateeModel> DateFees = new List<KoenigCraftedCoursDateeModel>();

            if (MoDates != null)
            {
                DateFees = MoDates.Select(z => new KoenigCraftedCoursDateeModel
                {

                    Duration = Convert.ToInt32(z.Duration),
                    CourseSDate = z.CourseSDate ?? DateTime.Now,
                    CourseEDate = z.CourseEDate ?? DateTime.Now,
                    DeliveryName = z.DeliveryName,
                    SesSTime = z.SesSTime
                }).ToList();
                var dateList = DateFees.Select(x => x.CourseSDate.GetValueOrDefault().Month).ToList();
                var AoutoDate = UnitOfWork.KoenigDB.GetWeekDateWebCountry(id, "india").ToList().Where(x => !dateList.Contains(x.SDate.GetValueOrDefault().Month)).Select(z => new CourseSsTable1()
                {
                    Location = z.Location,
                    StartDate = z.SDate ?? DateTime.Now,
                    EndDate = z.EDate ?? DateTime.Now,
                }).ToList();
                if (AoutoDate != null)
                {
                    var _DateFees = AoutoDate.Select(z => new KoenigCraftedCoursDateeModel
                    {
                        CourseSDate = z.StartDate,
                        CourseEDate = z.EndDate
                    }).ToList();

                    DateFees.AddRange(_DateFees);

                }
            }
            else
            {
                var AoutoDate = UnitOfWork.KoenigDB.GetWeekDateWebCountry(id, "india").ToList().Select(z => new CourseSsTable1()
                {
                    Location = z.Location,
                    StartDate = z.SDate ?? DateTime.Now,
                    EndDate = z.EDate ?? DateTime.Now,
                }).ToList();
                if (AoutoDate != null)
                {
                    var _DateFees = AoutoDate.Select(z => new KoenigCraftedCoursDateeModel
                    {
                        CourseSDate = z.StartDate,
                        CourseEDate = z.EndDate
                    }).ToList();

                    DateFees.AddRange(_DateFees);

                }

            }
            return DateFees;
        }

        #endregion


        #region NewChanges

        public async Task<ActionResult> GetNewTechnology(int Id, string Cuntry)
        {
            List<NewTechnologyModel> model = new List<NewTechnologyModel>();
            ICache _cache = new InMemoryCache();
            model = await GetTechnilogyVendorList(Id, Cuntry);
            ViewBag.Cuntry = Cuntry;
            ViewBag.TechId = Id;
            return PartialView(@"~\Views\Technology\Partial\pv_NewTechnologyVendorList.cshtml", model);
        }
        public async Task<List<NewTechnologyModel>> GetTechnilogyVendorList(int Id, string Cuntry)
        {

            System.Data.SqlClient.SqlParameter[] param = {
                new System.Data.SqlClient.SqlParameter("@TechId",Id)
            };
            List<NewTechnologyModel> List = Utility.clsExecuteReader<NewTechnologyModel>.ExecuteReaderList("Proc_GetVendorbyTechnology", param);
            List<NewTechnologyModel> TechList = new List<NewTechnologyModel>();
            foreach (var x in List)
            {
                var Tech = new NewTechnologyModel
                {
                    TECHID = x.TECHID,
                    TECHNAME = x.TECHNAME,
                    Url = x.Url,
                    Type = x.Type,
                    VendorId = x.VendorId
                };
                TechList.Add(Tech);
            }
            return TechList;
        }

        public async Task<ActionResult> GetNewCourseListFirstPage(int Id, string Date, string Cuntry)
        {
            var _date = Convert.ToDateTime(Date);
            ViewBag.Date = _date;
            var model = new List<CourseDetailViewModel>();
            ICache _cache = new InMemoryCache();

            string CacheId = Cuntry + Convert.ToString(Id);
            //model = await _cache.GetOrSetVendor(() => GetCourseList(Id, Date, Cuntry), new { VendorListId = CacheId }, new TimeSpan(24, 0, 0));
            model = await GetCourseList(Id, Date, Cuntry);

            int TotalCount = model.Select(x => x.TotalCount).FirstOrDefault();
            ViewBag.TotalCount = TotalCount;
            ViewBag.Cuntry = Cuntry;
            return PartialView(@"~\Views\Technology\Partial\pv_CourseListFirstPage.cshtml", model);

        }
        public async Task<ActionResult> GetTEventSchema(int Id, string Date, string Cuntry)
        {
            var _date = Convert.ToDateTime(Date);
            ViewBag.Date = _date;
            var model = new List<CourseDetailViewModel>();
            ICache _cache = new InMemoryCache();

            string CacheId = Cuntry + Convert.ToString(Id);
            model = await _cache.GetOrSetVendor(() => GetCourseList(Id, Date, Cuntry), new { TechListId = CacheId }, new TimeSpan(24, 0, 0));
          //  model = await GetCourseList(Id, Date, Cuntry);

            int TotalCount = model.Select(x => x.TotalCount).FirstOrDefault();
            ViewBag.TotalCount = TotalCount;
            ViewBag.Cuntry = Cuntry;
            return PartialView(@"~\Views\Technology\Partial\TEventSchema.cshtml", model);

        }

        public async Task<List<CourseDetailViewModel>> GetCourseList(int Id, string Date, string Cuntry)
        {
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

            var _date = Convert.ToDateTime(Date);
            var model = new List<CourseDetailViewModel>();
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@TechId",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry),
                 new System.Data.SqlClient.SqlParameter("@PageIndex",1),
                new System.Data.SqlClient.SqlParameter("@PageSize","4"),
                new System.Data.SqlClient.SqlParameter("@region",region)
            };
            //var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetAllCourCertByTechId_V3", param);
            var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetAllCourCertByTechId_V4", param);
            if (List != null)
            {
                foreach (var item in List)
                {
                    if (item.VendorId == 32)
                    {
                        TempData["BlockVendorId"] = item.VendorId;
                    }                    
                    CourseDetailViewModel courseDetailViewModel = new CourseDetailViewModel();
                    courseDetailViewModel = item;
                    courseDetailViewModel.country = Cuntry;
                    
                    if(item.cType == "co")
                    {
                        courseDetailViewModel.AutoFeeForSS3 = GetautoFeeForSS3(item.CourseId, Cuntry);

                    }
                    else
                    {
                        courseDetailViewModel.AutoFeeForSS3 = clsCourseHelper.GetautoFeeForSS3_Certification(item.CourseId, Cuntry);
                    }



                    try
                    {
                        System.Data.SqlClient.SqlParameter[] param3 = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",item.CourseId),

            };
                        var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingListAssignmentModel>.ExecuteReaderList("proc_CheckAMOAlerts", param3);

                        System.Data.SqlClient.SqlParameter[] param2 = {
                            new System.Data.SqlClient.SqlParameter("@CourseId",item.CourseId),
                            new System.Data.SqlClient.SqlParameter("@Country",Cuntry),
                            new System.Data.SqlClient.SqlParameter("@region",region)
                };


                        //var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV3", param2);
                        var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV6", param2);
                        if (SheduleDate != null && SheduleDate.Count > 0)
                        {
                            courseDetailViewModel.SsTable1 = new List<CourseSsTable1>();
                            foreach (var item1 in SheduleDate)
                            {
                                var _CourseSsTable1 = new CourseSsTable1();

                                _CourseSsTable1.StartDate = item1.StartDate ?? DateTime.Now;
                                _CourseSsTable1.EndDate = item1.EndDate ?? DateTime.Now;
                                _CourseSsTable1.StartTime = item1.StartTime ?? DateTime.Now;
                                _CourseSsTable1.EndTime = item1.EndTime ?? DateTime.Now;
                                courseDetailViewModel.SsTable1.Add(_CourseSsTable1);
                            }

                        }

                        if (SheduleDate == null)
                        {
                            courseDetailViewModel.IsMO = false;
                        }
                        else if (SheduleDate.ToList().Where(x => x.Type == "NotTentative").Any())
                        {
                            courseDetailViewModel.IsMO = true;
                        }
                        else
                        {
                            courseDetailViewModel.IsMO = false;

                        }

                        //if (SheduleDate == null && assignmentlist_SheduleDate == null)
                        //{
                        //    courseDetailViewModel.IsMO = false;
                        //    courseDetailViewModel.IsMoAlert = false;
                        //}
                        //else if (SheduleDate != null && SheduleDate.ToList().Where(x => x.Type == "NotTentative").FirstOrDefault() == null && assignmentlist_SheduleDate == null)
                        //{
                        //    courseDetailViewModel.IsMO = false;
                        //    courseDetailViewModel.IsMoAlert = false;
                        //} 
                        //else
                        //{
                        //    courseDetailViewModel.IsMO = true;
                        //    courseDetailViewModel.IsMoAlert = true;
                        //}

                    }
                    catch (Exception ex)
                    {

                        var x = ex;
                    }
                    model.Add(courseDetailViewModel);

                }

            }
            return model;
        }

        public string GetvendorConvertedPrice(string fromCurrency, string Amount, string ToCurrency)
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

        public string GetCurrency(string country)
        {
            string currency = "";
            SqlParameter[] param = {
               new SqlParameter("@country",country),

            };
            var amt = Utility.clsExecuteReader<GetExamCostByCourseIdResult>.ExecuteReader("GetCurreny", param);
            if (amt != null)
            {
                currency = amt.csymbol;
            }
            return currency;
        }

        public async Task<ActionResult> GetNewCourseListFirstPageByText(int Id, string Cuntry, string SearchText)
        {

            var model = new List<CourseDetailViewModel>();
            model = await GetCourseListV1(Id, Cuntry, SearchText);
            int TotalCount = model.Select(x => x.TotalCount).FirstOrDefault();
            ViewBag.TotalCount = TotalCount;
            ViewBag.Cuntry = Cuntry;
            return PartialView(@"~\Views\Technology\Partial\pv_CourseListFirstPage.cshtml", model);

        }

        public async Task<List<CourseDetailViewModel>> GetCourseListV1(int Id, string Cuntry, string SearchText)
        {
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


            var model = new List<CourseDetailViewModel>();
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@TechId",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry),
                 new System.Data.SqlClient.SqlParameter("@PageIndex",1),
                new System.Data.SqlClient.SqlParameter("@PageSize","4"),
                new System.Data.SqlClient.SqlParameter("@region",region),
                new System.Data.SqlClient.SqlParameter("@Value",SearchText)
            };
            //var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetAllCourCertByTechId_V3", param);
            var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetAllCourCertByTechId_V4", param);
            if (List != null)
            {
                foreach (var item in List)
                {
                    CourseDetailViewModel courseDetailViewModel = new CourseDetailViewModel();
                    courseDetailViewModel = item;
                    courseDetailViewModel.country = Cuntry;
                    courseDetailViewModel.AutoFeeForSS3 = GetautoFeeForSS3(item.CourseId, Cuntry);

                    try
                    {


                        System.Data.SqlClient.SqlParameter[] param2 = {
                            new System.Data.SqlClient.SqlParameter("@CourseId",item.CourseId),
                            new System.Data.SqlClient.SqlParameter("@Country",Cuntry),
                            new System.Data.SqlClient.SqlParameter("@region",region)
                };
                        //var SheduleDate = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV1", param2);
                        //if (SheduleDate != null && SheduleDate.Count > 0)
                        //{
                        //    courseDetailViewModel.SsTable1 = new List<CourseSsTable1>();
                        //    foreach (var item1 in SheduleDate)
                        //    {
                        //        var _CourseSsTable1 = new CourseSsTable1();

                        //        _CourseSsTable1.StartDate = item1.StartDate ?? DateTime.Now;
                        //        _CourseSsTable1.EndDate = item1.EndDate ?? DateTime.Now;
                        //        courseDetailViewModel.SsTable1.Add(_CourseSsTable1);
                        //    }

                        //}
                        System.Data.SqlClient.SqlParameter[] param3 = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",item.CourseId),

            };
                        var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingListAssignmentModel>.ExecuteReaderList("proc_CheckAMOAlerts", param3);

                        //var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV3", param2);
                        var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV6", param2);
                        if (SheduleDate != null && SheduleDate.Count > 0)
                        {
                            courseDetailViewModel.SsTable1 = new List<CourseSsTable1>();
                            foreach (var item1 in SheduleDate)
                            {
                                var _CourseSsTable1 = new CourseSsTable1();

                                _CourseSsTable1.StartDate = item1.StartDate ?? DateTime.Now;
                                _CourseSsTable1.EndDate = item1.EndDate ?? DateTime.Now;
                                _CourseSsTable1.StartTime = item1.StartTime ?? DateTime.Now;
                                _CourseSsTable1.EndTime = item1.EndTime ?? DateTime.Now;
                                courseDetailViewModel.SsTable1.Add(_CourseSsTable1);
                            }

                        }


                        if (SheduleDate == null)
                        {
                            courseDetailViewModel.IsMO = false;
                        }
                        else if (SheduleDate.ToList().Where(x => x.Type == "NotTentative").Any())
                        {
                            courseDetailViewModel.IsMO = true;
                        }
                        else
                        {
                            courseDetailViewModel.IsMO = false;

                        }

                        //if (SheduleDate == null && assignmentlist_SheduleDate == null)
                        //{
                        //    courseDetailViewModel.IsMO = false;
                        //    courseDetailViewModel.IsMoAlert = false;
                        //}
                        //else if (SheduleDate != null && SheduleDate.ToList().Where(x => x.Type == "NotTentative").FirstOrDefault() == null && assignmentlist_SheduleDate == null)
                        //{
                        //    courseDetailViewModel.IsMO = false;
                        //    courseDetailViewModel.IsMoAlert = false;
                        //}
                        //else
                        //{
                        //    courseDetailViewModel.IsMO = true;
                        //    courseDetailViewModel.IsMoAlert = true;
                        //}
                    }
                    catch (Exception)
                    {


                    }
                    model.Add(courseDetailViewModel);

                }

            }
            return model;
        }
        public ActionResult GetNewCourseListPageV1(int Id, int PageIndex, string Cuntry, string SearchText = "")
        {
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


            var model = new List<CourseDetailViewModel>();
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@TechId",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry),
                 new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex),
                new System.Data.SqlClient.SqlParameter("@PageSize","4"),
                new System.Data.SqlClient.SqlParameter("@region",region),
                new System.Data.SqlClient.SqlParameter("@Value",SearchText)
            };
            //var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetAllCourCertByTechId_V3", param);
            var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetAllCourCertByTechId_V4", param);
            if (List != null)
            {
                foreach (var item in List)
                {
                    CourseDetailViewModel courseDetailViewModel = new CourseDetailViewModel();
                    courseDetailViewModel = item;
                    courseDetailViewModel.country = Cuntry;
                    courseDetailViewModel.AutoFeeForSS3 = GetautoFeeForSS3(item.CourseId, Cuntry);
                    try
                    {



                        System.Data.SqlClient.SqlParameter[] param2 = {
                            new System.Data.SqlClient.SqlParameter("@CourseId",item.CourseId),
                            new System.Data.SqlClient.SqlParameter("@Country",Cuntry),
                            new System.Data.SqlClient.SqlParameter("@region",region)
                };
                        //var SheduleDate = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV1", param2);
                        //if (SheduleDate != null && SheduleDate.Count > 0)
                        //{
                        //    courseDetailViewModel.SsTable1 = new List<CourseSsTable1>();
                        //    foreach (var item1 in SheduleDate)
                        //    {
                        //        var _CourseSsTable1 = new CourseSsTable1();

                        //        _CourseSsTable1.StartDate = item1.StartDate ?? DateTime.Now;
                        //        _CourseSsTable1.EndDate = item1.EndDate ?? DateTime.Now;
                        //        courseDetailViewModel.SsTable1.Add(_CourseSsTable1);
                        //    }

                        //}

                        System.Data.SqlClient.SqlParameter[] param3 = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",item.CourseId),

            };
                        var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingListAssignmentModel>.ExecuteReaderList("proc_CheckAMOAlerts", param3);
                        //var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV3", param2);
                        var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV6", param2);
                        if (SheduleDate != null && SheduleDate.Count > 0)
                        {
                            courseDetailViewModel.SsTable1 = new List<CourseSsTable1>();
                            foreach (var item1 in SheduleDate)
                            {
                                var _CourseSsTable1 = new CourseSsTable1();

                                _CourseSsTable1.StartDate = item1.StartDate ?? DateTime.Now;
                                _CourseSsTable1.EndDate = item1.EndDate ?? DateTime.Now;
                                _CourseSsTable1.StartTime = item1.StartTime ?? DateTime.Now;
                                _CourseSsTable1.EndTime = item1.EndTime ?? DateTime.Now;
                                courseDetailViewModel.SsTable1.Add(_CourseSsTable1);
                            }

                        }

                        if (SheduleDate == null)
                        {
                            courseDetailViewModel.IsMO = false;
                        }
                        else if (SheduleDate.ToList().Where(x => x.Type == "NotTentative").Any())
                        {
                            courseDetailViewModel.IsMO = true;
                        }
                        else
                        {
                            courseDetailViewModel.IsMO = false;

                        }

                        //if (SheduleDate == null && assignmentlist_SheduleDate == null)
                        //{
                        //    courseDetailViewModel.IsMO = false;
                        //    courseDetailViewModel.IsMoAlert = false;
                        //}
                        //else if (SheduleDate != null && SheduleDate.ToList().Where(x => x.Type == "NotTentative").FirstOrDefault() == null && assignmentlist_SheduleDate == null)
                        //{
                        //    courseDetailViewModel.IsMO = false;
                        //    courseDetailViewModel.IsMoAlert = false;
                        //}
                        //else
                        //{
                        //    courseDetailViewModel.IsMO = true;
                        //    courseDetailViewModel.IsMoAlert = true;
                        //}
                    }
                    catch (Exception)
                    {

                        throw;
                    }
                    model.Add(courseDetailViewModel);

                }

            }
            ViewBag.Cuntry = Cuntry;
            return PartialView(@"~\Views\Technology\Partial\pv_CourseList.cshtml", model);
        }

        [HttpPost]
        public ActionResult GetNewCourse(int Id, string Cuntry, int? Type = 1)
        {
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@id",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry),
                new System.Data.SqlClient.SqlParameter("@Type",Type)
            };
            List<NewTechnologyCourseModel> CourseList = Utility.clsExecuteReader<NewTechnologyCourseModel>.ExecuteReaderList("GetAllCourCertByTechIdV2", param);

            return PartialView(@"~\Views\Vendor\Partial\pv_NewCourseList.cshtml", CourseList);
        }
        #endregion
    }
}
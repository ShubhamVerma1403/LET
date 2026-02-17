using DataTables.Mvc;
using Koenig.AppService;
using Koenig.Data;
using Koenig.Web.Filter;
using Koenig.Web.Helpers;
using Koenig.Web.Mapping;
using Koenig.Web.Models;
using Koenig.Web.Models.Enum;
using Koenig.Web.RepositoryModel;
using Koenig.Web.Utility;
//using Koenig.Web.Models;
//using Koenig.Web.Security;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.UI;

namespace Koenig.Web.Controllers
{
    public class VendorController : BaseController
    {
        SessionHelper _SessionHelper;
        string MacIp = "";
        string IP = "";
        public VendorController()
        {
            _SessionHelper = new SessionHelper();
            MacIp = SelectHelper.GetMacAddress();
            IP = SelectHelper.GetIP();
        }
        #region Dependency

        [Dependency]
        public ICourseService CourseService { get; set; }
        [Dependency]
        public ISsTable2Service SsTable2Service { get; set; }
        [Dependency]
        public IMrgOpportCoursService MrgOpportCoursService { get; set; }
        [Dependency]
        public IVendorService VendorService { get; set; }
        [Dependency]
        public ICaegoryListService CaegoryListService { get; set; }

        #endregion Dependency

        // GET: Vendor
        [HttpGet]
        [Route("Vendor/Index")]
        public ActionResult Index()
        {
            var categorylist = MappingHelper.Translate(CaegoryListService.GetCategoryVendorList());
            var vendorList = MappingHelper.Translate(VendorService.GetVendors().Where(x => x.IsActive == true).ToList());
            var query = from cat in categorylist
                        join vendor in vendorList
                         on cat.VendorId
                                equals vendor.VId
                        select new
                        {
                            cat.CUrl,
                            vendor.VName
                        };

            List<VendorViewIndexModel> VendorList = query.Select(x => new VendorViewIndexModel()
            {
                VName = x.VName,
                CUrl = x.CUrl.Replace(".aspx", "")
            }).ToList();
            return View(VendorList);
        }

        //[OutputCache(Duration = 3000, VaryByParam = "vendorUrl")]
        // [HttpGet, Route("{vname}/{vendorUrl}")]
        public ActionResult CourseList(string vendorUrl, string vname, String country)
        {
            if (country == null)
                country = "other";
            else
                country = country.ToLower();

            VendorCourseViewModel model = new VendorCourseViewModel();

            var vm = UnitOfWork.KoenigDB.GetVendorDetailsByUrl(vendorUrl + ".aspx").FirstOrDefault();
            if (vm != null)
            {
                //DataTable feedDt = CourseDetails.GetClientFeedback(Convert.ToInt32(vm.VId), "Category");

                model = new VendorCourseViewModel()
                {
                    VendorId = vm.VId,
                    TopText = vm.TopText,
                    Headline = vm.VendorName,
                    MetaDescription = vm.MetaDescription,
                    MetaTitle = vm.MetaTitle,
                    BottomText = vm.BottomText,
                    country = country,
                    Vendor = MappingHelper.Translate(VendorService.GetVendorByVendorId(vm.VId)),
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

                    //vClientFeedBack = (from DataRow dr in feedDt.Rows
                    //                            select new vClientFeedBack()
                    //                            {
                    //                                StdId = Convert.ToInt32(dr["StdId"]),
                    //                                StudentName = dr["StudentName"].ToString(),
                    //                                CountryName = dr["CountryName"].ToString(),
                    //                                Month = dr["Month"].ToString(),
                    //                                CourseSDate = dr["CourseSDate"].ToString(),
                    //                                TextAnswer = dr["TextAnswer"].ToString()
                    //                            }).ToList(),

                };
            }
            return View(model);
        }

        public ActionResult CourseDetailsById(int? courseId, string ctype, String country)
        {
            CourseDetailViewModel model = new CourseDetailViewModel();
            var vm = UnitOfWork.KoenigDB.GetCourCertDetails(courseId, ctype).SingleOrDefault();//CourseService.GetCourseByCourseId(courseId);
            String Exam = CourseDetails.GetExamCode(vm.courseId);
            model = new CourseDetailViewModel()
            {
                CourseId = vm.courseId,
                country = country,
                CourseName = vm.CName,
                CourseURL = vm.CourseURL,
                MetaTitle = vm.MetaTitle,
                MetaKeyword = vm.MetaKeyword,
                MetaDescription = vm.MetaDescription,
                CourseIntro = vm.CourseIntro,
                StDuration = vm.StDuration,
                cType = vm.cType,

                UploadFilePath = (vm.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/")),

                SsTable1 = UnitOfWork.KoenigDB.GetCourse_Cert_Dates(country == "india" ? 1 : 2, vm.courseId, vm.cType).Select(z => new CourseSsTable1()
                {
                    Location = z.Location,
                    StartDate = z.SDate ?? DateTime.Now,
                    EndDate = z.EDate ?? DateTime.Now,
                }).ToList(),

                WeekEndDate = UnitOfWork.KoenigDB.GetWeekendbatch(1, country == "india" ? vm.courseId : -12).Select(w => new WeekendBatch()
                {
                    CityName = w.CityName,
                    StartDate = w.start_date ?? DateTime.Now,
                    EndDate = w.end_date ?? DateTime.Now,
                    Lot = w.lot,
                    FullyBooked = w.fully_booked
                }).ToList(),

                vCouserCertificatePrice = UnitOfWork.KoenigDB.GetCourse_CertDurationAndPrices(vm.courseId, vm.cType).Select(w => new vCouserCertificatePrice()
                {
                    Course_id = w.Course_id,
                    Duraion = w.Duraion,
                    PS_Fee = w.PS_Fee,
                    Dubai_Fee = w.Dubai_Fee,
                    ILO_Fee = w.ILO_Fee,
                    India_Fee = w.India_Fee,
                    London_Fee = w.London_Fee

                }).ToList(),

            };

            return PartialView(@"~\Views\Vendor\Partial\_CourseDetail.cshtml", model);
        }

        [HttpGet]
        public ActionResult CouseDetail(CourseDetailViewModel model)
        {
            return PartialView(@"~\Views\Vendor\Partial\_CourseDetail.cshtml", model);
        }

        #region GetData
        [HttpPost]
        // [OutputCache(Duration = 5600, Location = OutputCacheLocation.Server, VaryByParam = "vendorUrl,Key1,Key2,Key3")]
        public JsonResult GetData(IDataTablesRequest requestModel, int Key1, string Key2, string Key3)
        {
            try
            {
                // int Start = requestModel.Draw; // + 1;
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
        public List<AllCourseModel> SearchInList(string value, int Start, int PageSize, int Vid, string Country, string Currency)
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
            return GetList(value, Start, PageSize, Vid, Country, Currency).ToList();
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
        public List<AllCourseModel> GetList(string value, int Start, int PageSize, int Vid, string Country, string Currency)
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

            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Vid",Vid),
                        new System.Data.SqlClient.SqlParameter("@PageIndex",Start),
                        new System.Data.SqlClient.SqlParameter("@PageSize",PageSize),
                         new System.Data.SqlClient.SqlParameter("@country",Country),
                  new System.Data.SqlClient.SqlParameter("@ChangeCurrency",Currency),
            new System.Data.SqlClient.SqlParameter("@Value", value),
            new System.Data.SqlClient.SqlParameter("@region", region),

                   };
            //var _list = Utility.clsExecuteReader<VendorCertCourModel>.ExecuteReaderList("GetAllCourCertByVendorId_V1", param);


            var _list = Utility.clsExecuteReader<VendorCertCourModel>.ExecuteReaderList("GetAllCourCertByVendorId_V4", param);
            bool Display_Fee_From_SS3 = false;
            try
            {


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


                        string NewFee = "";
                        if (x.cType == "co")
                        {
                            var FeeFromSS3 = GetautoFeeForSS3(x.courseId ?? 0, Country);




                            bool IsMO = false;
                            bool IsMoAlert = false;

                            System.Data.SqlClient.SqlParameter[] param3 = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",x.courseId),};
                            var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingListAssignmentModel>.ExecuteReaderList("proc_CheckAMOAlerts", param3);

                            System.Data.SqlClient.SqlParameter[] param2 = {
                            new System.Data.SqlClient.SqlParameter("@CourseId",x.courseId),
                            new System.Data.SqlClient.SqlParameter("@Country",Country),
                            new System.Data.SqlClient.SqlParameter("@region",region)
                        };
                            //var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV6", param2);

                            //if (SheduleDate == null && assignmentlist_SheduleDate == null)
                            //{
                            //    IsMO = false;
                            //    IsMoAlert = false;
                            //}
                            //else if (SheduleDate != null && SheduleDate.ToList().Where(y => y.Type == "NotTentative").FirstOrDefault() == null && assignmentlist_SheduleDate == null)
                            //{
                            //    IsMO = false;
                            //    IsMoAlert = false;
                            //}
                            //else
                            //{
                            //    IsMO = true;
                            //    IsMoAlert = true;
                            //}

                            if (Display_Fee_From_SS3)
                            {
                                if (FeeFromSS3.Show_domestic_or_international == "Domestic")
                                {
                                    if (FeeFromSS3.Ps_Fee_1On1_Domestic > 0)
                                    {


                                        //if (IsMoAlert && IsMO && Country.ToLower() == "india")
                                        //{
                                        //    NewFee = _Updatecurreny + " " + GetvendorConvertedPrice("INR", FeeFromSS3.Ps_Fee_1On1_Domestic.ToString(), _Updatecurreny);

                                        //}
                                        //else
                                        //{
                                        //    NewFee = _Updatecurreny + " " + GetvendorConvertedPrice("INR", FeeFromSS3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                        //}
                                        NewFee = _Updatecurreny + " " + GetvendorConvertedPrice("INR", FeeFromSS3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                    }
                                    else
                                    {
                                        NewFee = "On Request";

                                    }
                                }
                                else
                                {
                                    if (FeeFromSS3.ILO_Fee_GT > 0)
                                    {
                                        NewFee = _Updatecurreny + " " + GetvendorConvertedPrice("USD", FeeFromSS3.ILO_Fee_GT.ToString(), _Updatecurreny);
                                    }
                                    else
                                    {
                                        NewFee = "On Request";

                                    }
                                }
                            }
                            else
                            {
                                NewFee = "On Request";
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

                                        if (feess3.Ps_Fee_Domestic_GT > 0)
                                        {
                                            NewFee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                        }
                                        else
                                        {
                                            NewFee = "On Request";
                                            
                                        }
                                         
                                    }
                                    else
                                    {
                                        NewFee = "On Request";
                                    }


                                }
                                else
                                {
                                    if (feess3.ILO_Fee_GT > 0)
                                    {

                                        if (feess3.ILO_Fee_GT > 0)
                                        {

                                            NewFee = _Updatecurreny + " " + GetConvertedPrice("USD", feess3.ILO_Fee_GT.ToString(), _Updatecurreny);

                                        }
                                        else
                                        {
                                            NewFee = "On Request";
                                           
                                        } 
                                    }
                                    else
                                    {
                                        NewFee = "On Request";

                                    }
                                }
                            }
                            else
                            {
                                NewFee = "On Request";
                            }
                            //if (!string.IsNullOrEmpty(x.Formated_fee))
                            //{
                            //    NewFee = x.Formated_fee.Replace(Currency, "").Trim();
                            //}
                        }


                        allCourseModel.Fee = NewFee;

                        if (x.Duraion != null)
                        {
                            if (x.Duraion == 1)
                            {
                                //allCourseModel.Duration = "1 Day";
                                allCourseModel.Duration = "8 Hours";
                            }
                            else
                            {
                                //  allCourseModel.Duration = Convert.ToString(x.Duraion) + " Days";
                                allCourseModel.Duration = Convert.ToString(x.Duraion * 8) + " Hours";
                            }

                        }
                        else
                        {
                            allCourseModel.Duration = "On Request";
                        }
                        //allCourseModel.CourseContents = "<a href='" + x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";

                        if (Vid == 25)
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
                        //allCourseModel.Dates = "<button type='button' class='btn btn-warning btn-sm' onclick='openVendorPopupSchdule(" + x.courseId + ",'" + x.Country + "', '" + x.cType + "', ''); '>View Dates</button>";
                        allCourseModel.Dates = "<button type='button' class='btn btn-warning btn-sm' onclick='openVendorPopupSchdule(" + x.courseId + ",'" + x.Country + "', '" + x.cType + "', ''); '>Choose To Enquire Now</button>";
                        allCourseModel.CourseUrl = x.CourseURL;
                        list.Add(allCourseModel);
                    }
                }

            }
            catch (Exception ex)
            {

                var ex1 = ex;
            }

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
        public async Task<List<AllCourseModel>> GetPreloadList(string value, int Start, int PageSize, int Vid, string Country, string Currency)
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

            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Vid",Vid),
                        new System.Data.SqlClient.SqlParameter("@PageIndex",Start),
                        new System.Data.SqlClient.SqlParameter("@PageSize",PageSize),
                         new System.Data.SqlClient.SqlParameter("@country",Country),
                  new System.Data.SqlClient.SqlParameter("@ChangeCurrency",Currency),
            new System.Data.SqlClient.SqlParameter("@Value", value),
            new System.Data.SqlClient.SqlParameter("@region", region),

                   };
            //var _list = Utility.clsExecuteReader<VendorCertCourModel>.ExecuteReaderList("GetAllCourCertByVendorId_V1", param);


            var _list = Utility.clsExecuteReader<VendorCertCourModel>.ExecuteReaderList("GetAllCourCertByVendorId_V4", param);

            if (_list != null)
            {

                foreach (var x in _list)
                {
                    string File = "";

                    AllCourseModel allCourseModel = new AllCourseModel();
                    allCourseModel.Ctype = x.cType;
                    allCourseModel.Id = x.courseId.GetValueOrDefault();
                    //allCourseModel.Fee = Vid == 7 ? "On Request" : (string.IsNullOrEmpty(x.Formated_fee) ? "On Request" : x.Formated_fee.Replace("INR", "₹"));
                    allCourseModel.Fee = string.IsNullOrEmpty(x.Formated_fee) ? "On Request" : x.Formated_fee.Replace("INR", "₹");
                    // allCourseModel.Duration = x.Duraion!=null? (x.Duraion==1? "1 Day" : Convert.ToString(x.Duraion))+ " Days" : "On Request";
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
                    if (!string.IsNullOrWhiteSpace(x.UploadFilePath))
                    {
                        if (x.cType.ToLower() == "co")
                        {
                            File = "<a href='" + x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                        }
                        else
                        {
                            string[] ListUploadFilePath = x.UploadFilePath.Split('#');

                            foreach (string Uploaditem in ListUploadFilePath)
                            {
                                File = File + "<a href='" + Uploaditem.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                            }
                        }
                    }
                    allCourseModel.CourseContents = File;
                    //allCourseModel.CoursesCertifications = x.CName;
                    allCourseModel.CoursesCertifications = "<a href='" + x.CourseURL + "'>" + x.CName + "</a>"; ;
                    allCourseModel.TotalCount = x.TotalCount;
                    //allCourseModel.Dates = "<button type='button' class='btn btn-warning btn-sm' onclick='openVendorPopupSchdule(" + x.courseId + ",'" + x.Country + "', '" + x.cType + "', ''); '>View Dates</button>";
                    allCourseModel.Dates = "<button type='button' class='btn btn-warning btn-sm' onclick='openVendorPopupSchdule(" + x.courseId + ",'" + x.Country + "', '" + x.cType + "', ''); '>Choose To Enquire Now</button>";
                    list.Add(allCourseModel);
                }
            }

            return list;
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
                Amount = amt.PriceStraing;
            }
            return Amount;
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
        public string FormatPrice(decimal price)
        {

            string value = price.ToString("N2").Split('.').FirstOrDefault();
            // Int32 number = 123456789;
            //String temp = String.Format(new CultureInfo("en-IN"), "{0:C0}", price);            
            //String indianFormatNumber = temp.Substring(3);
            return value;
        }


        #endregion
        #region CatchData
        [OutputCache(Duration = 6000, VaryByParam = "Vid;Country")]
        public async Task<ActionResult> GetVendorList(int Vid, string Country = "")
        {
            ICache _cache = new InMemoryCache();
            List<AllCourseModel> model = new List<AllCourseModel>();
            model = await _cache.GetOrSetVendor(() => GetPreloadList(null, 1, 10, Vid, Country, "INR"), new { VendorListId = Vid }, new TimeSpan(24, 0, 0));
            return PartialView(@"~\Views\Vendor\pvDataRow.cshtml", model);
        }
        #endregion

        #region GetSheule
        // [OutputCache(Duration = 600, VaryByParam = "CourseId;country;Duration")]
        public ActionResult GetGroupTrainingAssignment(int CourseId, string country, int Duration, bool IsFourHoursShow)
        {
            List<GroupTrainingAssignmentModel> GroupTrainingAssignment = new List<GroupTrainingAssignmentModel>();
            ICache _cache = new InMemoryCache();
            var _id = country + Convert.ToString(CourseId);
            // GroupTrainingAssignment = _cache.GetOrSetVendor(() => GetGroupTrainingAssignmentDate(CourseId, country), new { CourseSheduleDateAvailableId = _id }, new TimeSpan(24, 0, 0));
            GroupTrainingAssignment = GetGroupTrainingAssignmentDatev1(CourseId, country);
            ViewBag.CourseId = CourseId;
            ViewBag.Duration = Duration;
            ViewBag.IsFourHoursShow = IsFourHoursShow;

            //if (CourseId % 2 == 0)
            //{
            //    return PartialView(@"~\Views\VendorTech\pv_GroupTrainingAssignment.cshtml", GroupTrainingAssignment);

            //}
            //else
            //{
            return PartialView(@"~\Views\VendorTech\pv_GroupTrainingAssignmentAB.cshtml", GroupTrainingAssignment);
            //}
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

        public List<GroupTrainingAssignmentModel> GetGroupTrainingAssignmentDatev1(int CourseId, string country)
        {
            List<GroupTrainingAssignmentModel> GroupTrainingAssignment = new List<GroupTrainingAssignmentModel>();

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
            var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV1", param2);
            if (assignmentlist_SheduleDate != null)
            {
                var _GroupTrainingList = GroupTrainingAssignment.Select(x => x.Month).ToList();
                var GTRDate = assignmentlist_SheduleDate.Where(x => x.SCStatus == "GTR" && !_GroupTrainingList.Contains(x.Month)).ToList();
                if (GTRDate != null && GTRDate.Count > 0)
                {
                    var _GTRDate = GTRDate.Select(x => new GroupTrainingAssignmentModel
                    {

                        TrainerBatchId = x.TrainerBatchId,
                        StartDate = x.StartDate,
                        EndDate = x.EndDate,
                        StartTime = x.StartTime,
                        EndTime = x.EndTime,
                        ToatlHour = "08",
                        TimeZone = x.TimeZone,
                        SCStatus = "NotTentative",
                        IsGTR = x.IsGTR,
                        IsReseller = x.IsReseller

                    }).ToList();
                    GroupTrainingAssignment.AddRange(_GTRDate);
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

                    }).ToList().Where(x => x.SCStatus != "GTR").ToList()
                };
                GroupTrainingAssignment.Add(ScheduleDate);
            }

            return GroupTrainingAssignment;

        }

        [HttpGet]
        [AjaxChildActionOnly]
        public ActionResult ScheduleBookYourSet(int courseId, String country, String type, string TrainingType, string ChangeCurrency = "", bool IsChangeCurrency = false, string PageName = "", string Amount = "", string Duration = "")
        {
            country = country.Replace("_", " ");
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();
            ReserveOneOnOneSetModel model = new ReserveOneOnOneSetModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();

            string OneOnOnePrice = "";
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",courseId),
                         new System.Data.SqlClient.SqlParameter("@Country",country),
            };

            var assignmentlist = Utility.clsExecuteReader<clsprice>.ExecuteReaderList("Proc_GetOneOneConvertedPrice", param);
            if (assignmentlist != null && assignmentlist.Count > 0)
            {
                OneOnOnePrice = assignmentlist.Select(x => x.PSFeeAsPerFormula).FirstOrDefault();
            }

            var VId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == courseId).Select(x => x.VendorId).FirstOrDefault();

            if (type.ToLower() == "co")
            {
                model = new ReserveOneOnOneSetModel()
                {
                    PageName = PageName,
                    ActuallCountry = country,
                    CourseId = courseId,
                    VendorId = VId ?? 0,
                    CourseName = vm.cname,
                    Country = country,
                    Type = type,
                    CourseURL = vm.CourseURL,
                    UploadFilePath = vm.UploadFilePath,
                    TrainingType = TrainingType,
                    ZoneId = Zone.ZoneById,
                    Amount = Amount,
                    DurationPerDay = Duration,
                    IsFourHoursShow = vm.IsFourHoursshow ?? false,
                    ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById)
                };

                if (country == "india")
                {
                    if (!string.IsNullOrEmpty(OneOnOnePrice))
                    {
                        int Pric1 = 0;
                        int Pric2 = 0;
                        int.TryParse(OneOnOnePrice.Replace(",", ""), out Pric1);
                        int.TryParse(Amount.Replace(",", ""), out Pric2);
                        decimal Percentage = 0;
                        Percentage = (((Pric2 - Pric1) / ((Pric1 + Pric2) / 2)) * 100);
                        if (Percentage > 10)
                        {
                            model.OneOnOnePrice = OneOnOnePrice;
                        }
                        else
                        {
                            model.OneOnOnePrice = Amount;
                        }

                    }
                }
                else
                {
                    model.OneOnOnePrice = Amount;
                }
            }


            model.ContinentName = SelectHelper.GetContinentName(country);
            model.ChangeCurency = ChangeCurrency;
            model.IsChangeCurency = IsChangeCurrency;

            return PartialView(@"~\Views\VendorTech\_ScheduleBookYourSet.cshtml", model);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ScheduleBookYourSet(ReserveOneOnOneSetModel model)
        {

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
                            if (model.IsWeekEnd)
                            {
                                obj.amount = obj.amount + (obj.amount * 20 / 100);
                                obj.amount = obj.amount + (obj.amount * 18 / 100);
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
                        }
                        else
                        {
                            if (model.IsWeekEnd)
                            {
                                obj.amount = obj.amount + (obj.amount * 20 / 100);
                                _razorpayOrder.amount = (int)obj.amount + (int)(obj.amount * 20 / 100);
                            }
                            else
                            {
                                _razorpayOrder.amount = (int)obj.amount;
                            }
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.currency = obj.currency;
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



                remark = "Date:-" + model.DateRange + "Training Type" + model.Type + "FormId" + Convert.ToString(model.FormId);
                if (!string.IsNullOrEmpty(model.EmployerName) && !string.IsNullOrEmpty(model.EmployerEmail))
                {
                    remark = remark + " Bill by Employer, EmployerName:-" + model.EmployerName + " EmployerEmail:-" + model.EmployerEmail;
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
                    TempData["Name"] = model.Name;
                    Session["Schedule"] = model;
                    Session["country"] = country;
                    Session["City"] = City;
                    Session["pageurl"] = pageurl;
                    TempData["Name"] = model.Name;
                    MailUtility.send_email_toinfo(model, country, City, pageurl, _result.Id.GetValueOrDefault(), _result.SId);

                    if (amount > 0)
                    {
                        if (model.PaymentType1 != "SATV" && model.PaymentType1 != "CLC")
                        {
                            if (_razorpayOrder.PaymentType == "Rozor")
                            {
                                _razorpayOrder.IsStatus = true;
                                return Json(_razorpayOrder);
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(_razorpayOrder.StripHTMLString))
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
        #endregion

        #region NewVendorUpgrad
        //[HttpPost]
        //[AjaxChildActionOnly]
        // [OutputCache(Duration = 6000, VaryByParam = "Id;Country")]
        public async Task<ActionResult> GetNewTechnology(int Id, string Cuntry)
        {
            List<NewTechnologyModel> model = new List<NewTechnologyModel>();
            ICache _cache = new InMemoryCache();

            //model = await _cache.GetOrSetVendor(() => GetTechnilogyList(Id, Cuntry), new { VendorListTechId = Id }, new TimeSpan(24, 0, 0));
            model = await GetTechnilogyList(Id, Cuntry);
            ViewBag.Cuntry = Cuntry;
            ViewBag.VId = Id;
            var IsFelxi = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.VendorId == Id && x.IsILORecording == true).Select(x => x.IsILORecording).FirstOrDefault();
            TempData["IsFelxi"] = IsFelxi;
            TempData["Baner"] = await GetBaner(Id);

            return PartialView(@"~\Views\Vendor\Partial\pv_NewTechnologyList.cshtml", model);
        }
        public async Task<List<NewTechnologyModel>> GetTechnilogyList(int Id, string Cuntry)
        {
            int count = 0;
            System.Data.SqlClient.SqlParameter[] param = {
                new System.Data.SqlClient.SqlParameter("@VendorId",Id)
            };
            List<NewTechnologyModel> List = Utility.clsExecuteReader<NewTechnologyModel>.ExecuteReaderList("Proc_GetTechnologyByVendorV1", param);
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
                        Type = x.Type,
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
                        Type = x.Type,
                        VendorId = x.VendorId
                    };
                    TechList.Add(Tech);
                }
                count++;
            }
            return TechList;
        }
        public async Task<List<proc_GetBaner_Result>> GetBaner(int Id)
        {
            List<proc_GetBaner_Result> GetBaner = new List<proc_GetBaner_Result>();
            try
            {

                System.Data.SqlClient.SqlParameter[] param = {
                new System.Data.SqlClient.SqlParameter("@Id",Id)
            };
                var _GetBaner = Utility.clsExecuteReader<proc_GetBaner_Result>.ExecuteReaderList("proc_GetBaner", param);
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
        public async Task<ActionResult> GetNewCourseDetail(int Id, string Cuntry, string type)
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

        public async Task<ActionResult> GetNewCourseListFirstPage(int Id, string Date, string Cuntry)
        {
            var _date = Convert.ToDateTime(Date);
            ViewBag.Date = _date;
            var model = new List<CourseDetailViewModel>();
            ICache _cache = new InMemoryCache();
            // model = _cache.GetOrSetList((int Id1, string Id2, string Id3) =>  GetCourseList(Id1, Id2, Id3), Id, Date, Cuntry, new { VendorCourseListVendorId = Id }, new TimeSpan(24, 0, 0));
            string CacheId = Cuntry + Convert.ToString(Id);
            // model = await _cache.GetOrSetVendor(() => GetCourseList(Id, Date, Cuntry), new { VendorListId = CacheId }, new TimeSpan(24, 0, 0));
            model = await GetCourseList(Id, Date, Cuntry);
            int TotalCount = model.Select(x => x.TotalCount).FirstOrDefault();
            ViewBag.TotalCount = TotalCount;
            ViewBag.Cuntry = Cuntry;
            ViewBag.VendorId = Id;
            return PartialView(@"~\Views\Vendor\Partial\pv_CourseListFirstPage.cshtml", model);

        }
        public async Task<ActionResult> GetVEventSchema(int Id, string Date, string Cuntry)
        {
            var _date = Convert.ToDateTime(Date);
            ViewBag.Date = _date;
            var model = new List<CourseDetailViewModel>();
            ICache _cache = new InMemoryCache();
           
            string CacheId = Cuntry + Convert.ToString(Id);
             model = await _cache.GetOrSetVendor(() => GetCourseList(Id, Date, Cuntry), new { VendorListId = CacheId }, new TimeSpan(24, 0, 0));
           // model = await GetCourseList(Id, Date, Cuntry);
            int TotalCount = model.Select(x => x.TotalCount).FirstOrDefault();
            ViewBag.TotalCount = TotalCount;
            ViewBag.Cuntry = Cuntry;
            ViewBag.VendorId = Id;
            return PartialView(@"~\Views\Vendor\Partial\VEventSchema.cshtml", model);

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
               new System.Data.SqlClient.SqlParameter("@Id",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry),
                 new System.Data.SqlClient.SqlParameter("@PageIndex",1),
                new System.Data.SqlClient.SqlParameter("@PageSize","4"),
                new System.Data.SqlClient.SqlParameter("@region",region)
            };
            var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetCourseByVendorId", param);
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
                    catch (Exception)
                    {


                    }
                    model.Add(courseDetailViewModel);

                }

            }
            return model;
        }
        #endregion

        public ActionResult ChangeCurrencyalert(string fromCurrency, string toCurrency)
        {
            var pageurl = Request.UrlReferrer.ToString().TrimEnd('?');
            var visitor = UnitOfWork.KoenigDB.GetVisitorDetails(IP, null).FirstOrDefault();
            MailUtility mailUtility = new MailUtility();
            if (visitor != null)
            {

                mailUtility.visitorsChangeCurrency(fromCurrency, toCurrency, visitor.name, visitor.emailid, pageurl);
            }
            else
            {
                mailUtility.visitorsChangeCurrency(fromCurrency, toCurrency, null, null, pageurl);
            }
            return Json(true);
        }
        [HttpPost]
        [AjaxChildActionOnly]
        public ActionResult GetNewCourseListPage(int Id, int PageIndex, string Date, string Cuntry)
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
            if (List != null)
            {
                foreach (var item in List)
                {
                    CourseDetailViewModel courseDetailViewModel = new CourseDetailViewModel();
                    courseDetailViewModel = item;
                    courseDetailViewModel.country = Cuntry;
                    courseDetailViewModel.AutoFeeForSS3 = GetautoFeeForSS3(item.CourseId, Cuntry);
                    System.Data.SqlClient.SqlParameter[] param1 = {
               new System.Data.SqlClient.SqlParameter("@courseId",item.CourseId),
                new System.Data.SqlClient.SqlParameter("@Country",Cuntry),
                 new System.Data.SqlClient.SqlParameter("@DateTime",_date),

            };
                    var ssDate = Utility.clsExecuteReader<GetWeekDateWebCountry_Result>.ExecuteReaderList("GetWeekDateWebCountryWithMonth", param1);
                    if (ssDate != null)
                    {
                        courseDetailViewModel.SsTable1 = new List<CourseSsTable1>();
                        foreach (var item1 in ssDate)
                        {
                            var _CourseSsTable1 = new CourseSsTable1();
                            _CourseSsTable1.Location = item1.Location;
                            _CourseSsTable1.StartDate = item1.SDate ?? DateTime.Now;

                            if (!string.IsNullOrEmpty(region) && region.ToLower() == "british columbia")
                            {


                                if (item1.EDate != null && item1.SDate != null && (item1.EDate.GetValueOrDefault() - item1.SDate.GetValueOrDefault()).Days == 4)
                                {
                                    _CourseSsTable1.EndDate = (item1.EDate ?? DateTime.Now).AddDays(-1);
                                }
                                else
                                {
                                    _CourseSsTable1.EndDate = item1.EDate ?? DateTime.Now;
                                }


                            }
                            else
                            {
                                _CourseSsTable1.EndDate = item1.EDate ?? DateTime.Now;
                            }
                            courseDetailViewModel.SsTable1.Add(_CourseSsTable1);



                        }

                    }

                    model.Add(courseDetailViewModel);

                }
            }

            return PartialView(@"~\Views\Vendor\Partial\pv_CourseList.cshtml", model);
        }
        public async Task<ActionResult> GetNewCourseListFirstPageByText(int Id, string Cuntry, int PageIndex, string SearchText)
        {

            var model = new List<CourseDetailViewModel>();
            ICache _cache = new InMemoryCache();
            // model = _cache.GetOrSetList((int Id1, string Id2, string Id3) =>  GetCourseList(Id1, Id2, Id3), Id, Date, Cuntry, new { VendorCourseListVendorId = Id }, new TimeSpan(24, 0, 0));
            string CacheId = Cuntry + Convert.ToString(Id);
            model = await GetCourseListV1(Id, Cuntry, PageIndex, SearchText);
            //   model = aw GetCourseList(Id, Date, Cuntry);
            int TotalCount = model.Select(x => x.TotalCount).FirstOrDefault();
            ViewBag.TotalCount = TotalCount;
            ViewBag.Cuntry = Cuntry;
            ViewBag.VendorId = Id;
            return PartialView(@"~\Views\Vendor\Partial\pv_CourseListFirstPage.cshtml", model);

        }
        public async Task<List<CourseDetailViewModel>> GetCourseListV1(int Id, string Cuntry, int PageIndex, string SearchText)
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
               new System.Data.SqlClient.SqlParameter("@Id",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry),
                 new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex),
                new System.Data.SqlClient.SqlParameter("@PageSize","4"),
                new System.Data.SqlClient.SqlParameter("@region",region),
                new System.Data.SqlClient.SqlParameter("@SerachText",SearchText)
            };
            var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetCourseByVendorId_V1", param);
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
                                if (item1.Type == "IsGTR")
                                {
                                    _CourseSsTable1.IsGTR = 1;
                                }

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
                new System.Data.SqlClient.SqlParameter("@PageSize","4"),
                  new SqlParameter("@region", region),
                    new System.Data.SqlClient.SqlParameter("@SerachText",SearchText)
            };

            var List = Utility.clsExecuteReader<CourseDetailViewModel>.ExecuteReaderList("GetCourseByVendorId_V1", param);
            if (List != null)
            {
                foreach (var item in List)
                {
                    CourseDetailViewModel courseDetailViewModel = new CourseDetailViewModel();
                    courseDetailViewModel = item;
                    courseDetailViewModel.country = Cuntry;



                    courseDetailViewModel.AutoFeeForSS3 = GetautoFeeForSS3(item.CourseId, Cuntry);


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

                    try
                    {

                        System.Data.SqlClient.SqlParameter[] param2 = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",item.CourseId),
                        new System.Data.SqlClient.SqlParameter("@Country",Cuntry),
                        new System.Data.SqlClient.SqlParameter("@region",region)
            };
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
                                if (item1.Type == "IsGTR")
                                {
                                    _CourseSsTable1.IsGTR = 1;
                                }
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


                    }
                    model.Add(courseDetailViewModel);

                }
            }
            ViewBag.VendorId = Id;
            return PartialView(@"~\Views\Vendor\Partial\pv_CourseList.cshtml", model);
        }
        public ActionResult GetNewCourseDatePageV1(int CourseId, string Cuntry, int Day, string Curency, int Duration, string Amount)
        {
            var model = new List<CourseSsTable1>();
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
            System.Data.SqlClient.SqlParameter[] param2 = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",CourseId),
                        new System.Data.SqlClient.SqlParameter("@Country",Cuntry),
                        new System.Data.SqlClient.SqlParameter("@region",region),
                        new System.Data.SqlClient.SqlParameter("@Day",Day)
            };

            //var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV4", param2);
            var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV7", param2);
            if (SheduleDate != null && SheduleDate.Count > 0)
            {
                foreach (var item1 in SheduleDate)
                {
                    var _CourseSsTable1 = new CourseSsTable1();
                    _CourseSsTable1.StartDate = item1.StartDate ?? DateTime.Now;
                    _CourseSsTable1.EndDate = item1.EndDate ?? DateTime.Now;
                    _CourseSsTable1.StartTime = item1.StartTime ?? DateTime.Now;
                    _CourseSsTable1.EndTime = item1.EndTime ?? DateTime.Now;
                    model.Add(_CourseSsTable1);
                }

            }
            ViewBag.Amount = Amount;
            ViewBag.Curency = Curency;
            ViewBag.Duration = Duration;
            ViewBag.CourseId = CourseId;
            ViewBag.Cuntry = Cuntry;

            var Date = renderPartialViewtostring(@"~\Views\Vendor\Partial\SheduleDate.cshtml", model);
            var Month = renderPartialViewtostring(@"~\Views\Vendor\Partial\SheduleMonth.cshtml", model);

            return Json(new { Date, Month });
        }
        [HttpPost]
        [AjaxChildActionOnly]
        public ActionResult GetNewCourse(int Id, string Cuntry, int? VId = 0, int? Type = 1)
        {
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@TechId",Id),
                new System.Data.SqlClient.SqlParameter("@country",Cuntry),
                new System.Data.SqlClient.SqlParameter("@VendorId",VId),
                new System.Data.SqlClient.SqlParameter("@Type",Type)
            };
            List<NewTechnologyCourseModel> CourseList = Utility.clsExecuteReader<NewTechnologyCourseModel>.ExecuteReaderList("GetAllCourCertByTechIdV1", param);

            return PartialView(@"~\Views\Vendor\Partial\pv_NewCourseList.cshtml", CourseList);
        }
        public ActionResult VendordateBook(int courseId, String country, String type, string TrainingType, string Curency = "", int Duration = 0, string Amount = "", string DateRange = "")
        {
            country = country.Replace("_", " ");
            var vm = UnitOfWork.KoenigDB.GetCourseCertName_plus(courseId, type).SingleOrDefault();
            VendorDateBookModel model = new VendorDateBookModel();
            var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName }).ToList();
            var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
            model.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
            model.ddlTimeZone = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);
            int VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == courseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
            if (type.ToLower() == "co")
            {
                model = new VendorDateBookModel()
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
                    DateRange = DateRange
                };

            }
            else
            {
                model = new VendorDateBookModel()
                {
                    DateRange = DateRange,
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
            model.Curency = Curency;

            return PartialView(@"~\Views\Vendor\Partial\pvVendorDateBook.cshtml", model);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult VendordateBookNow(VendorDateBookModel model)
        {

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
                Currency = model.Curency;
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
                        }
                        else
                        {
                            _razorpayOrder.name = model.Name;
                            _razorpayOrder.currency = obj.currency;
                            _razorpayOrder.amount = (int)obj.amount;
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



                remark = "Date:-" + model.DateRange + "Training Type" + model.Type + "FormId" + Convert.ToString(model.FormId);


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
                    TempData["Name"] = model.Name;
                    MailUtility.send_email_Vendortoinfo(model, country, City, pageurl, _result.Id.GetValueOrDefault(), _result.SId);

                    if (amount > 0)
                    {
                        if (model.PaymentType1 != "SATV" && model.PaymentType1 != "CLC")
                        {
                            if (_razorpayOrder.PaymentType == "Rozor")
                            {
                                _razorpayOrder.IsStatus = true;
                                return Json(_razorpayOrder);
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(_razorpayOrder.StripHTMLString))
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

        public ActionResult VendorFormatPage()
        {
            TempData["VendorFormat"] = Convert.ToString(Request.Form["Format"]);
            var _Url = Convert.ToString(Request.Form["Url"]);
            Session["VendorFormatPage"] = Convert.ToString(Request.Form["VendorPage"]);
            if(Convert.ToString(Request.Form["Format"]).Contains("OldFormat"))
            {
                clsEnquiry.InsertSearchTrack(_Url, 0, 4, 0, IP);
            }
            else
            {
                clsEnquiry.InsertSearchTrack(_Url, 0, 5, 0, IP);
            }
           
            return RedirectToAction("Details", "Course", new { courseUrl = _Url });
        }

        public ActionResult TechNologyFormatPage()
        {
            Session["TechFormat"] = Convert.ToString(Request.Form["Format"]);
            var _Url = Convert.ToString(Request.Form["Url"]);
            Session["TechFormatPage"] = Convert.ToString(Request.Form["TechFormatPage"]);
            if (Convert.ToString(Request.Form["Format"]).Contains("OldFormat"))
            {
                clsEnquiry.InsertSearchTrack(_Url, 0, 6, 0, IP);
            }
            else
            {
                clsEnquiry.InsertSearchTrack(_Url, 0, 7, 0, IP);
            }
            return RedirectToAction("Details", "Course", new { courseUrl = _Url });
        }
    }
}
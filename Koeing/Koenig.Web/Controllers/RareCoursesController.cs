using DataTables.Mvc;
using Koenig.AppService;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Koenig.Web.Models.Enum;
using Koenig.Web.RepositoryModel;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
namespace Koenig.Web.Controllers
{
    public class RareCoursesController : BaseController
    {
        SessionHelper _SessionHelper;
        public RareCoursesController()
        {
            _SessionHelper = new SessionHelper();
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
        // GET: RareCourses
        public ActionResult Index()
        {
            return View();
        }
        #region GetData
        [HttpPost]
        public JsonResult GetData(IDataTablesRequest requestModel, string Key1, string Key2, string Key3, string Key4, string Key5, string Key6, string Key7)
        {
            try
            {
                int Start = requestModel.Start;
                int SrNo = requestModel.Start + 1;
                int PageSize = requestModel.Length;

                AllCourseModel[] data;

                data = SearchInList(requestModel.Search.Value, Start, PageSize, Key1, Key2, Key3, Key4, Key5, Key6, Key7).ToArray();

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
                    CourseUrl = a.CourseUrl,
                    ExamCode = a.ExamCode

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
        public List<AllCourseModel> SearchInList(string value, int Start, int PageSize, string Country, string Currency, string Vid, string TId, string fromDate, string toDate, string IsGTR)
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
            return GetList(value, Start, PageSize, Country, Currency, Vid, TId, fromDate, toDate, IsGTR).ToList();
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
        public List<AllCourseModel> GetList(string value, int Start, int PageSize, string Country, string Currency, string Vid, string Tid, string fromDate, string toDate, string isGTR)
        {
            List<AllCourseModel> list = new List<AllCourseModel>();
            string region;
            string _Vid = "";
            string _Tid = "";
            string proc_Name = "";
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

             

            proc_Name = "create_all_course_cert_rare_V4";

            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@PageIndex",Start),
                        new System.Data.SqlClient.SqlParameter("@PageSize",PageSize),
                         new System.Data.SqlClient.SqlParameter("@country",Country),
                  new System.Data.SqlClient.SqlParameter("@ChangeCurrency",Currency),
            new System.Data.SqlClient.SqlParameter("@Value", value),
             new System.Data.SqlClient.SqlParameter("@VId", _Vid),
              new System.Data.SqlClient.SqlParameter("@TId", _Tid),
                 new System.Data.SqlClient.SqlParameter("@IsGTR", isGTR),
            new SqlParameter("@region", region),

                   };
            var _list = Utility.clsExecuteReader<VendorCertCourModel>.ExecuteReaderList(proc_Name, param);
            bool Display_Fee_From_SS3 = false;
            if (_list != null)
            {
                if (Request.UrlReferrer != null && Request.UrlReferrer.Query.Contains("country"))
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
                    bool IsMO = false;
                    bool IsMoAlert = false;
                    string Date = "";
                  

                    if (x.VendorId == 4 && (Country.ToLower() == "australia" || Country.ToLower() == "canada" || Country.ToLower() == "united kingdom".ToLower() || Country.ToLower() == "united states" || Country.ToLower() == "australia".ToLower() || Country.ToLower() == "united arab emirates"))
                    {
                        allCourseModel.Fee = "On Request";
                    }
                    else
                    {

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
                                            if (!IsMO && !IsMoAlert && Country.ToLower() == "india")
                                            {

                                                if (feess3.Ps_Fee_Domestic_GT > 0)
                                                {
                                                    // allCourseModel.Fee = "INR " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);
                                                    allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_1On1_Domestic.ToString(), _Updatecurreny);
                                                }
                                                else
                                                {
                                                    allCourseModel.Fee = "On Request";
                                                }
                                            }
                                            else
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


                                                if (!IsMO && !IsMoAlert && Country.ToLower() == "india")
                                                {

                                                    if (Formated_fee > feess3.Ps_Fee_Domestic_GT)
                                                    {
                                                        allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_1On1_Domestic.ToString(), _Updatecurreny);
                                                    }
                                                    else
                                                    {
                                                        allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_1On1_Domestic.ToString(), _Updatecurreny);

                                                    }
                                                }
                                                else
                                                {

                                                    if (Formated_fee > feess3.Ps_Fee_Domestic_GT)
                                                    {

                                                        if (feess3.Ps_Fee_Domestic_GT > 0)
                                                        {
                                                            allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                                        }
                                                        else
                                                        {
                                                            allCourseModel.Fee = "On Request";
                                                        }

                                                    }
                                                    else
                                                    {
                                                        if (feess3.Ps_Fee_Domestic_GT > 0)
                                                        {
                                                            allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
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
                                                    if (feess3.ILO_Fee_GT > 0)
                                                    {
                                                        allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("USD", feess3.ILO_Fee_GT.ToString(), _Updatecurreny);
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
                                                        allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("USD", feess3.ILO_Fee_GT.ToString(), _Updatecurreny);
                                                    }
                                                    else
                                                    {
                                                        allCourseModel.Fee = "On Request";
                                                    }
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
                            allCourseModel.Fee = string.IsNullOrEmpty(x.Formated_fee) ? "On Request" : x.Formated_fee;//.Replace("INR", "₹");
                        }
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
                            allCourseModel.Duration = Convert.ToString(x.Duraion * 8) + " Hours";
                        }

                    }
                    else
                    {
                        allCourseModel.Duration = "On Request";
                    }
                    //allCourseModel.Duration = x.Duraion != null ? (x.Duraion == 1 ? "1 Day" : Convert.ToString(x.Duraion)) + " Days" : "On Request";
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

                    allCourseModel.CoursesCertifications = "<a href='" + x.CourseURL + "'>" + x.CName + "</a><br />" + Date;
                    allCourseModel.TotalCount = x.TotalCount;
                    allCourseModel.Dates = "<button type='button' class='btn btn-warning btn-sm' onclick='openVendorPopupSchdule(" + x.courseId + ",'" + x.Country + "', '" + x.cType + "', ''); '>View Dates</button>";
                    allCourseModel.CourseUrl = x.CourseURL;
                    allCourseModel.ExamCode = x.ExamCode;
                    list.Add(allCourseModel);
                }
            }
             


            return list;
        }
        #endregion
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
                Amount = amt.PriceStraing.Replace(",", "");
            }
            return FormatPrice(Convert.ToDecimal(Amount));
        }
        public string FormatPrice(decimal price)
        {

            string value = price.ToString("N2").Split('.').FirstOrDefault();
            // Int32 number = 123456789;
            //String temp = String.Format(new CultureInfo("en-IN"), "{0:C0}", price);            
            //String indianFormatNumber = temp.Substring(3);
            return value;
        }
    }
}
using DataTables.Mvc;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using Koenig.AppService;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Koenig.Web.Models.Enum;
using Koenig.Web.RepositoryModel;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class AllCourseController : BaseController
    {
        SessionHelper _SessionHelper;
        public AllCourseController()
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

        // GET: AllCourse
        public ActionResult Index()
        {
            return View();
        }

        #region GetData
        [HttpPost]
        public JsonResult GetData(IDataTablesRequest requestModel, string Key1, string Key2, string Key3, string Key4, string Key5, string Key6, string Key7, string Key8, string Key9)
        {
            try
            {
                int Start = requestModel.Start;
                int SrNo = requestModel.Start + 1;
                int PageSize = requestModel.Length;

                AllCourseModel[] data;

                data = SearchInList(requestModel.Search.Value, Start, PageSize, Key1, Key2, Key3, Key4, Key5, Key6, Key7, Key8, Key9).ToArray();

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
        public List<AllCourseModel> SearchInList(string value, int Start, int PageSize, string Country, string Currency, string Vid, string TId, string fromDate, string toDate, string IsGTR, string IsILT, string ILTCity)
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
            return GetList(value, Start, PageSize, Country, Currency, Vid, TId, fromDate, toDate, IsGTR, IsILT, ILTCity).ToList();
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
        public List<AllCourseModel> GetList(string value, int Start, int PageSize, string Country, string Currency, string Budget, string Duration, string fromDate, string toDate, string isGTR, string IsILT, string ILTCity)
        {
            List<AllCourseModel> list = new List<AllCourseModel>();
            string region;
            int _Budget = 0;
            string _Duration = "";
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

            if (!string.IsNullOrEmpty(Budget))
            {
                int.TryParse(Budget.Replace(",",""), out _Budget);
                //_Budget = Budget;

            }
            if (!string.IsNullOrEmpty(Duration))
            {
                _Duration = Duration;

            }

            //if (!string.IsNullOrEmpty(Vid) || !string.IsNullOrEmpty(Tid))
            //{
            //    proc_Name = "create_all_course_cert_V5";
            //}
            //else
            //{
            //    proc_Name = "create_all_course_cert_V4";
            //}
            proc_Name = "create_all_course_cert_V4";

            if (isGTR == "IsGTR")
            {
                proc_Name = "create_all_course_cert_V5";
            }
            if (IsILT == "IsILT")
            {
                proc_Name = "create_all_course_cert_V6";
            }
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@PageIndex",Start),
                        new System.Data.SqlClient.SqlParameter("@PageSize",PageSize),
                         new System.Data.SqlClient.SqlParameter("@country",Country),
                  new System.Data.SqlClient.SqlParameter("@ChangeCurrency",Currency),
            new System.Data.SqlClient.SqlParameter("@Value", value),
             new System.Data.SqlClient.SqlParameter("@Budget", _Budget),
              new System.Data.SqlClient.SqlParameter("@Duration", _Duration),
                 new System.Data.SqlClient.SqlParameter("@IsGTR", isGTR),
                  new System.Data.SqlClient.SqlParameter("@StartDate", fromDate),
                 new System.Data.SqlClient.SqlParameter("@EndDate", toDate),
                 new System.Data.SqlClient.SqlParameter("@IsILT", IsILT),
                 new System.Data.SqlClient.SqlParameter("@ILTCity", ILTCity),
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
                    string _File = "";

                    AllCourseModel allCourseModel = new AllCourseModel();
                    allCourseModel.Ctype = x.cType;
                    allCourseModel.Id = x.courseId.GetValueOrDefault();
                    //bool IsMO = false;
                    //bool IsMoAlert = false;
                    string Date = "";
                    if (isGTR == "IsGTR")
                    {
                        if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                        {

                            System.Data.SqlClient.SqlParameter[] param2 = {
                            new System.Data.SqlClient.SqlParameter("@CourseId",x.courseId),
                            new System.Data.SqlClient.SqlParameter("@Country",Country),
                            new System.Data.SqlClient.SqlParameter("@region",region)};
                            var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV6", param2);
                            if (SheduleDate != null && SheduleDate.Count > 0)
                            {
                                var _SheduleDate = SheduleDate.Where(y => y.StartDate >= Convert.ToDateTime(fromDate) && y.StartDate <= Convert.ToDateTime(toDate) && y.Type == "NotTentative").ToList();
                                foreach (var item in _SheduleDate)
                                {
                                    if (string.IsNullOrEmpty(Date))
                                    {
                                        if (item.StartDate.GetValueOrDefault().Date == item.EndDate.GetValueOrDefault().Date)
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                        if (item.StartDate.GetValueOrDefault().Month == item.EndDate.GetValueOrDefault().Month)
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd") + " - " + item.EndDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd-MMM") + " - " + item.EndDate.GetValueOrDefault().ToString("dd-MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }

                                    }
                                    else
                                    {
                                        if (item.StartDate.GetValueOrDefault().Date == item.EndDate.GetValueOrDefault().Date)
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                          if (item.StartDate.GetValueOrDefault().Month == item.EndDate.GetValueOrDefault().Month)
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd") + " - " + item.EndDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + " </b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd-MMM") + " - " + item.EndDate.GetValueOrDefault().ToString("dd-MMM") + (item.Type == "NotTentative" ? " GTR" : "") + " </b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                    }
                                }

                            }
                        }
                        else
                        {
                            System.Data.SqlClient.SqlParameter[] param2 = {
                            new System.Data.SqlClient.SqlParameter("@CourseId",x.courseId),
                            new System.Data.SqlClient.SqlParameter("@Country",Country),
                            new System.Data.SqlClient.SqlParameter("@region",region)};
                            var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV6", param2);
                            if (SheduleDate != null && SheduleDate.Count > 0)
                            {
                                foreach (var item in SheduleDate.Where(y => y.Type == "NotTentative"))
                                {

                                    if (string.IsNullOrEmpty(Date))
                                    {
                                        if (item.StartDate.GetValueOrDefault().Date == item.EndDate.GetValueOrDefault().Date)
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                        if (item.StartDate.GetValueOrDefault().Month == item.EndDate.GetValueOrDefault().Month)
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd") + " - " + item.EndDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd-MMM") + " - " + item.EndDate.GetValueOrDefault().ToString("dd-MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }

                                    }
                                    else
                                    {
                                        if (item.StartDate.GetValueOrDefault().Date == item.EndDate.GetValueOrDefault().Date)
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                          if (item.StartDate.GetValueOrDefault().Month == item.EndDate.GetValueOrDefault().Month)
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd") + " - " + item.EndDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + " </b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd-MMM") + " - " + item.EndDate.GetValueOrDefault().ToString("dd-MMM") + (item.Type == "NotTentative" ? " GTR" : "") + " </b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                    }
                                }

                            }
                        }
                    }
                    else if (IsILT == "IsILT")
                    {
                        if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                        {

                            System.Data.SqlClient.SqlParameter[] param2 = {
                            new System.Data.SqlClient.SqlParameter("@CId",x.courseId),
                            new System.Data.SqlClient.SqlParameter("@Country",Country),
                            new System.Data.SqlClient.SqlParameter("@Location",ILTCity)
                            };
                            var SheduleDate = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetGroupTrainingAssignmentILT_V1", param2);
                            if (SheduleDate != null && SheduleDate.Count > 0)
                            {
                                var _SheduleDate = SheduleDate.Where(y => y.StartDate >= Convert.ToDateTime(fromDate) && y.StartDate <= Convert.ToDateTime(toDate)).ToList();
                                foreach (var item in _SheduleDate)
                                {
                                    if (string.IsNullOrEmpty(Date))
                                    {
                                        if (item.StartDate.GetValueOrDefault().Date == item.EndDate.GetValueOrDefault().Date)
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd MMM") + " " + item.Location + "</b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }
                                        else
                                        if (item.StartDate.GetValueOrDefault().Month == item.EndDate.GetValueOrDefault().Month)
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd") + " - " + item.EndDate.GetValueOrDefault().ToString("dd MMM") + " " + item.Location + "</b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }
                                        else
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd-MMM") + " - " + item.EndDate.GetValueOrDefault().ToString("dd-MMM") + " " + item.Location + "</b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }

                                    }
                                    else
                                    {
                                        if (item.StartDate.GetValueOrDefault().Date == item.EndDate.GetValueOrDefault().Date)
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd MMM") + " " + item.Location + "</b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }
                                        else
                                          if (item.StartDate.GetValueOrDefault().Month == item.EndDate.GetValueOrDefault().Month)
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd") + " - " + item.EndDate.GetValueOrDefault().ToString("dd MMM") + " " + item.Location + " </b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }
                                        else
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd-MMM") + " - " + item.EndDate.GetValueOrDefault().ToString("dd-MMM") + " " + item.Location + " </b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }
                                    }
                                }

                            }
                        }
                        else
                        {

                            System.Data.SqlClient.SqlParameter[] param2 = {
                            new System.Data.SqlClient.SqlParameter("@CId",x.courseId),
                            new System.Data.SqlClient.SqlParameter("@Country",Country),
                             new System.Data.SqlClient.SqlParameter("@Location",ILTCity)
                            };
                            var SheduleDate = Utility.clsExecuteReader<GroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetGroupTrainingAssignmentILT_V1", param2);
                            if (SheduleDate != null && SheduleDate.Count > 0)
                            {
                                foreach (var item in SheduleDate)
                                {

                                    if (string.IsNullOrEmpty(Date))
                                    {
                                        if (item.StartDate.GetValueOrDefault().Date == item.EndDate.GetValueOrDefault().Date)
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd MMM") + " " + item.Location + "</b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }
                                        else
                                        if (item.StartDate.GetValueOrDefault().Month == item.EndDate.GetValueOrDefault().Month)
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd") + " - " + item.EndDate.GetValueOrDefault().ToString("dd MMM") + " " + item.Location + "</b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }
                                        else
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd-MMM") + " - " + item.EndDate.GetValueOrDefault().ToString("dd-MMM") + " " + item.Location + "</b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }

                                    }
                                    else
                                    {
                                        if (item.StartDate.GetValueOrDefault().Date == item.EndDate.GetValueOrDefault().Date)
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd MMM") + " " + item.Location + "</b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }
                                        else
                                          if (item.StartDate.GetValueOrDefault().Month == item.EndDate.GetValueOrDefault().Month)
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd") + " - " + item.EndDate.GetValueOrDefault().ToString("dd MMM") + " " + item.Location + " </b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }
                                        else
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd-MMM") + " - " + item.EndDate.GetValueOrDefault().ToString("dd-MMM") + " " + item.Location + " </b><br />" + item.StartTime + " - " + item.EndTime + " " + item.TimeZone;
                                        }
                                    }
                                }

                            }
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                        {

                            System.Data.SqlClient.SqlParameter[] param2 = {
                            new System.Data.SqlClient.SqlParameter("@CourseId",x.courseId),
                            new System.Data.SqlClient.SqlParameter("@Country",Country),
                            new System.Data.SqlClient.SqlParameter("@region",region)};
                            var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV6", param2);
                            if (SheduleDate != null && SheduleDate.Count > 0)
                            {
                                var _SheduleDate = SheduleDate.Where(y => y.StartDate >= Convert.ToDateTime(fromDate) && y.EndDate <= Convert.ToDateTime(toDate)).ToList();
                                foreach (var item in _SheduleDate)
                                {
                                    if (string.IsNullOrEmpty(Date))
                                    {
                                        if (item.StartDate.GetValueOrDefault().Date == item.EndDate.GetValueOrDefault().Date)
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                        if (item.StartDate.GetValueOrDefault().Month == item.EndDate.GetValueOrDefault().Month)
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd") + " - " + item.EndDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                        {
                                            Date = "<b>" + item.StartDate.GetValueOrDefault().ToString("dd-MMM") + " - " + item.EndDate.GetValueOrDefault().ToString("dd-MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }

                                    }
                                    else
                                    {
                                        if (item.StartDate.GetValueOrDefault().Date == item.EndDate.GetValueOrDefault().Date)
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + "</b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                          if (item.StartDate.GetValueOrDefault().Month == item.EndDate.GetValueOrDefault().Month)
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd") + " - " + item.EndDate.GetValueOrDefault().ToString("dd MMM") + (item.Type == "NotTentative" ? " GTR" : "") + " </b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                        else
                                        {
                                            Date = Date + "<br /><b>" + item.StartDate.GetValueOrDefault().ToString("dd-MMM") + " - " + item.EndDate.GetValueOrDefault().ToString("dd-MMM") + (item.Type == "NotTentative" ? " GTR" : "") + " </b><br />" + item.StartTime.GetValueOrDefault().ToString("hh:mm tt") + " - " + item.EndTime.GetValueOrDefault().ToString("hh:mm tt") + " " + item.TimeZone;
                                        }
                                    }
                                }

                            }
                        }

                    }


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
                                            if (feess3.Ps_Fee_Domestic_GT > 0)
                                            {
                                                // allCourseModel.Fee = "INR " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);
                                                allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_1On1_Domestic.ToString(), _Updatecurreny);
                                            }
                                            else
                                            {
                                                allCourseModel.Fee = "On Request";
                                            }

                                            //if (!IsMO && !IsMoAlert && Country.ToLower() == "india")
                                            //{

                                            //    if (feess3.Ps_Fee_Domestic_GT > 0)
                                            //    {
                                            //        // allCourseModel.Fee = "INR " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);
                                            //        allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_1On1_Domestic.ToString(), _Updatecurreny);
                                            //    }
                                            //    else
                                            //    {
                                            //        allCourseModel.Fee = "On Request";
                                            //    }
                                            //}
                                            //else
                                            //{
                                            //    if (feess3.Ps_Fee_Domestic_GT > 0)
                                            //    {
                                            //        // allCourseModel.Fee = "INR " + FormatPrice(feess3.Ps_Fee_1On1_Domestic);
                                            //        allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                            //    }
                                            //    else
                                            //    {
                                            //        allCourseModel.Fee = "On Request";
                                            //    }
                                            //}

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
                                                    allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_1On1_Domestic.ToString(), _Updatecurreny);
                                                }
                                                else
                                                {
                                                    allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_1On1_Domestic.ToString(), _Updatecurreny);

                                                }
                                                //if (!IsMO && !IsMoAlert && Country.ToLower() == "india")
                                                //{

                                                //    if (Formated_fee > feess3.Ps_Fee_Domestic_GT)
                                                //    {
                                                //        allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_1On1_Domestic.ToString(), _Updatecurreny);
                                                //    }
                                                //    else
                                                //    {
                                                //        allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_1On1_Domestic.ToString(), _Updatecurreny);

                                                //    }
                                                //}
                                                //else
                                                //{

                                                //    if (Formated_fee > feess3.Ps_Fee_Domestic_GT)
                                                //    {

                                                //        if (feess3.Ps_Fee_Domestic_GT > 0)
                                                //        {
                                                //            allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                                //        }
                                                //        else
                                                //        {
                                                //            allCourseModel.Fee = "On Request";
                                                //        }

                                                //    }
                                                //    else
                                                //    {
                                                //        if (feess3.Ps_Fee_Domestic_GT > 0)
                                                //        {
                                                //            allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("INR", feess3.Ps_Fee_Domestic_GT.ToString(), _Updatecurreny);
                                                //        }
                                                //        else
                                                //        {
                                                //            allCourseModel.Fee = "On Request";
                                                //        }


                                                //    }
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
                            File = "<a rel='nofollow' href='" + x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                            _File = x.UploadFilePath.Split('/').LastOrDefault();
                        }
                        else
                        {
                            string[] ListUploadFilePath = x.UploadFilePath.Split('#');

                            foreach (string Uploaditem in ListUploadFilePath)
                            {
                                _File = _File+"#"+ x.UploadFilePath.Split('/').LastOrDefault();
                                File = File + "<a rel='nofollow' href='" + Uploaditem.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                            }
                        }
                    }
                    allCourseModel.CourseContents = File;
                    allCourseModel.FileCourseContents = _File;
                    //allCourseModel.CoursesCertifications = x.CName;

                    string flexi = "";
                    if (x.IsILORecording == true)
                    {
                        if (IsILT == "IsILT")
                        {
                            flexi = "<br /><a href='/flexi' style='text-decoration: underline;'>Flexi Available</a>";
                        }
                        else
                        {
                            flexi = "<br /><a href='/flexi/" + x.CourseURL + "' style='text-decoration: underline;'>Flexi Available</a>";
                        }
                    }

                    allCourseModel.CoursesCertifications = "<a href='" + x.CourseURL + "'>" + x.CName + "</a>" + flexi + "<br />" + Date;
                    allCourseModel.TotalCount = x.TotalCount;
                    allCourseModel.Dates = "<button type='button' class='btn btn-warning btn-sm' onclick='openVendorPopupSchdule(" + x.courseId + ",'" + x.Country + "', '" + x.cType + "', ''); '>View Dates</button>";
                    allCourseModel.CourseUrl = x.CourseURL;
                    allCourseModel.ExamCode = string.IsNullOrEmpty(x.ExamCode) ? "-" : x.ExamCode;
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


        [HttpPost]
        public void GeneratePdf()
        {
            #region Convert PDF 
                   
            var Country = Convert.ToString(Request.Form["Country"]);
            var Currency = Convert.ToString(Request.Form["Currency"]);
            var fromDate = Convert.ToString(Request.Form["PTDate"]);
            var toDate = Convert.ToString(Request.Form["PFdate"]);
            var PGTBatch = Convert.ToString(Request.Form["PGTBatch"]);
            var PILTGTBatch = Convert.ToString(Request.Form["PILTGTBatch"]);
            var PBudget = Convert.ToString(Request.Form["PBudget"]);
            var PCity = Convert.ToString(Request.Form["PCity"]);
            var PDuration = Convert.ToString(Request.Form["PDuration"]);
            
            List<AllCourseModel> List = new List<AllCourseModel>();
            List = GetList("", 0, 2200, Country, Currency, PBudget, PDuration, fromDate, toDate, PGTBatch, PILTGTBatch, PCity);
            MemoryStream stream = new System.IO.MemoryStream();
            var sbcurrent = RazorViewToStringFormat.RenderRazorViewToString(this, "AllCoursepvGeneratePDF", List);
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

        #endregion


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
                                           }).Take(20).AsQueryable().ToList();
            return model;
        }
        [NonAction]
        public async Task<List<TechnologyViewModel>> FnTechnology_V1()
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

        [OutputCache(Duration = 6000)]
        public async Task<ActionResult> GetTechVendorAsync()
        {
            HomeListViewModel model = new HomeListViewModel();

            try
            {

                model.VendorList = await FnTopVendor_V1Async();
                model.TechnologyList = await FnTechnology_V1();

            }
            catch (Exception ex)
            {

            }
            return PartialView(@"~\Views\Vendor\Partial\_pvFilter.cshtml", model);
        }

        public CurrenyWithDisplyFromSS3Model GetCurrenyWithDisplyFromSS3(string country)
        {
            SqlParameter[] param = {

               new SqlParameter("@country",country),
            };
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<CurrenyWithDisplyFromSS3Model>.ExecuteReader("proc_GetCurrenyWithDisplyFromSS3", param);
            return _AutoFeeForSS3Model;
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
        #region CatchData
        // [OutputCache(Duration = 6000, VaryByParam = "Country")]
        public ActionResult GetVendorList(string Country = "")
        {

            ICache _cache = new InMemoryCache();
            List<AllCourseModel> model = new List<AllCourseModel>();
            model = _cache.GetOrSetVendor(() => GetList(null, 1, 10, Country, "INR", "", "", "", "", "", "", ""), new { AllVendorListId = Country }, new TimeSpan(24, 0, 0));

            //return PartialView(model);
            return PartialView(@"~\Views\Vendor\pvDataRow.cshtml", model);
        }
        #endregion
        #region New Format

        public async Task<ActionResult> GetNewCourseListFirstPage(string Cuntry)
        {
            //var _date = Convert.ToDateTime(Date);
            //ViewBag.Date = _date;
            var model = new List<AllCourseModel>();
            ICache _cache = new InMemoryCache();
            // model = _cache.GetOrSetList((int Id1, string Id2, string Id3) =>  GetCourseList(Id1, Id2, Id3), Id, Date, Cuntry, new { VendorCourseListVendorId = Id }, new TimeSpan(24, 0, 0));
            //string CacheId = Cuntry + Convert.ToString(Id);
            // model = await _cache.GetOrSetVendor(() => GetCourseList(Id, Date, Cuntry), new { VendorListId = CacheId }, new TimeSpan(24, 0, 0));
            model = await GetCourseList(Cuntry, "", "", 0, "");
            int TotalCount = model.Select(x => x.TotalCount).FirstOrDefault();
            ViewBag.TotalCount = TotalCount;
            ViewBag.Cuntry = Cuntry;
            // ViewBag.VendorId = Id;
            return PartialView(@"~\Views\AllCourse\pv_CourseListFirstPage.cshtml", model);

        }
        public async Task<ActionResult> GetCourseListPerPage(string Cuntry, int PageIndex, string SearchText, string Vid = "", string Tid = "")
        {
            var model = new List<AllCourseModel>();
            model = await GetCourseList(Cuntry, Vid, Tid, PageIndex, SearchText);
            ViewBag.Cuntry = Cuntry;
            return PartialView(@"~\Views\AllCourse\pvCourseListPerPage.cshtml", model);

        }

        public async Task<ActionResult> GetCourseListPageByText(string Cuntry, string SearchText, string Vid = "", string Tid = "")
        {

            var model = new List<AllCourseModel>();
            model = await GetCourseList(Cuntry, Vid, Tid, 0, SearchText);
            int TotalCount = model.Select(x => x.TotalCount).FirstOrDefault();
            ViewBag.TotalCount = TotalCount;
            ViewBag.Cuntry = Cuntry;

            return PartialView(@"~\Views\AllCourse\pv_CourseListFirstPage.cshtml", model);

        }

        public async Task<List<AllCourseModel>> GetCourseList(string Country, string Vid, string Tid, int index, string value)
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

            if (!string.IsNullOrEmpty(Vid))
            {
                _Vid = Vid;

            }
            if (!string.IsNullOrEmpty(Tid))
            {
                _Tid = Tid;

            }

            if (!string.IsNullOrEmpty(Vid) || !string.IsNullOrEmpty(Tid))
            {
                proc_Name = "create_all_course_cert_V5";
            }
            else
            {
                proc_Name = "create_all_course_cert_V4";
            }

            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@PageIndex",index),
                        new System.Data.SqlClient.SqlParameter("@PageSize",10),
                         new System.Data.SqlClient.SqlParameter("@country",Country),
            new System.Data.SqlClient.SqlParameter("@Value", value),
             new System.Data.SqlClient.SqlParameter("@VId", _Vid),
              new System.Data.SqlClient.SqlParameter("@TId", _Tid),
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
                string _Updatecurreny = _curreny.Currency;

                foreach (var x in _list)
                {
                    string File = "";

                    AllCourseModel allCourseModel = new AllCourseModel();
                    allCourseModel.Ctype = x.cType;
                    allCourseModel.Id = x.courseId.GetValueOrDefault();
                    allCourseModel.country = Country;
                    allCourseModel.StDuration = x.Duraion ?? 0;
                    bool IsMO = false;
                    bool IsMoAlert = false;

                    if (Country.ToLower() == "india")
                    {
                        System.Data.SqlClient.SqlParameter[] param2 = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",x.courseId),
                        new System.Data.SqlClient.SqlParameter("@Country",Country),
                        new System.Data.SqlClient.SqlParameter("@region",region)
            };
                        System.Data.SqlClient.SqlParameter[] param3 = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",x.courseId),

            };
                        var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingListAssignmentModel>.ExecuteReaderList("proc_CheckAMOAlerts", param3);

                        var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV3", param2);

                        if (SheduleDate == null && assignmentlist_SheduleDate == null)
                        {
                            IsMO = false;
                            IsMoAlert = false;
                        }
                        else if (SheduleDate != null && SheduleDate.ToList().Where(y => y.Type == "NotTentative").FirstOrDefault() == null && assignmentlist_SheduleDate == null)
                        {
                            IsMO = false;
                            IsMoAlert = false;
                        }
                        else
                        {
                            IsMO = true;
                            IsMoAlert = true;
                        }

                    }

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
                                    if (feess3.Show_domestic_or_international == "Domestic")
                                    {
                                        if (!IsMO && !IsMoAlert && Country.ToLower() == "india")
                                        {

                                            if (feess3.Ps_Fee_Domestic_GT > 0)
                                            {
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
                                            allCourseModel.Fee = _Updatecurreny + " " + GetConvertedPrice("USD", feess3.ILO_Fee_GT.ToString(), _Updatecurreny);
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
                            }
                            else
                            {
                                allCourseModel.Fee = "On Request";// string.IsNullOrEmpty(x.Formated_fee) ?  : x.Formated_fee;//.Replace("INR", "₹");
                            }
                        }
                        else
                        {
                            allCourseModel.Fee = "On Request";// string.IsNullOrEmpty(x.Formated_fee) ? "On Request" : x.Formated_fee;//.Replace("INR", "₹");
                        }
                    }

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

                    if (x.cType == "co")
                    {

                        try
                        {



                            System.Data.SqlClient.SqlParameter[] param3 = {
                        new System.Data.SqlClient.SqlParameter("@CourseId",x.courseId),

            };
                            var assignmentlist_SheduleDate = Utility.clsExecuteReader<GroupTrainingListAssignmentModel>.ExecuteReaderList("proc_CheckAMOAlerts", param3);




                            System.Data.SqlClient.SqlParameter[] param2 = {
                            new System.Data.SqlClient.SqlParameter("@CourseId",x.courseId),
                            new System.Data.SqlClient.SqlParameter("@Country",Country),
                            new System.Data.SqlClient.SqlParameter("@region",region)
                };

                            var SheduleDate = Utility.clsExecuteReader<NewGroupTrainingAssignmentModel>.ExecuteReaderList("Proc_GetSheduleDateV6", param2);
                            if (SheduleDate != null && SheduleDate.Count > 0)
                            {
                                allCourseModel.SsTable1 = new List<CourseSsTable1>();
                                foreach (var item1 in SheduleDate)
                                {
                                    var _CourseSsTable1 = new CourseSsTable1();

                                    _CourseSsTable1.StartDate = item1.StartDate ?? DateTime.Now;
                                    _CourseSsTable1.EndDate = item1.EndDate ?? DateTime.Now;
                                    _CourseSsTable1.StartTime = item1.StartTime ?? DateTime.Now;
                                    _CourseSsTable1.EndTime = item1.EndTime ?? DateTime.Now;
                                    allCourseModel.SsTable1.Add(_CourseSsTable1);
                                }

                            }


                        }
                        catch (Exception)
                        {


                        }

                    }


                    if (!string.IsNullOrWhiteSpace(x.UploadFilePath))
                    {
                        if (x.cType.ToLower() == "co")
                        {
                            File = x.UploadFilePath;// = "<a href='" + x.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                        }
                        //else
                        //{
                        //    string[] ListUploadFilePath = x.UploadFilePath.Split('#');

                        //    foreach (string Uploaditem in ListUploadFilePath)
                        //    {
                        //        File = File + "<a href='" + Uploaditem.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/coursecontent/custom/") + "'target='_blank'><img src='/images/download.png' /></a>";
                        //    }
                        //}
                    }
                    allCourseModel.CourseContents = File;
                    allCourseModel.CoursesCertifications = x.CName;
                    allCourseModel.TotalCount = x.TotalCount;
                    allCourseModel.Dates = "<button type='button' class='btn btn-warning btn-sm' onclick='openVendorPopupSchdule(" + x.courseId + ",'" + x.Country + "', '" + x.cType + "', ''); '>View Dates</button>";
                    allCourseModel.CourseUrl = x.CourseURL;
                    allCourseModel.ExamCode = x.ExamCode;
                    list.Add(allCourseModel);
                }
            }



            return list;
        }

        public ActionResult AllCourseFormatPage()
        {
            TempData["AllCourseFormat"] = Convert.ToString(Request.Form["AllCourseFormat"]);
            var _Url = Convert.ToString(Request.Form["Url"]);
            return RedirectToAction("Details", "Course", new { courseUrl = _Url });
        }

        #endregion

    }
}
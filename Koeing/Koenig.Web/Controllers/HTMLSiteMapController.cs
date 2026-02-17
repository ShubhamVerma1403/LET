using Koenig.AppService;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class HTMLSiteMapController : BaseController
    {
        SessionHelper _SessionHelper;
        string MacIp = "";
        string IP = "";
        public HTMLSiteMapController()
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

        // GET: HTMLSiteMap
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetVendorList()
        {
            List<VendorSiteMapModel> model = new List<VendorSiteMapModel>();
            var List = Utility.clsExecuteReader<VendorSiteMapModel>.ExecuteReaderList("GetSiteMapVendor", null);

            if (List != null)
            {
                foreach (var item in List)
                {
                    var _model = new VendorSiteMapModel();
                    _model.Frequency = item.Frequency;
                    _model.Url = item.Url;
                    _model.VName = item.VName;
                    _model.VendorId = item.VendorId;
                    if (!string.IsNullOrEmpty(item.TechModule))
                    {
                        var TechList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<TechSiteMapModel>>(item.TechModule);
                        _model.TechList = new List<TechSiteMapModel>();
                        if (TechList != null && TechList.Count > 0)
                        {
                            foreach (var item1 in TechList)
                            {
                                System.Data.SqlClient.SqlParameter[] param1 = {
                                    new System.Data.SqlClient.SqlParameter("@TechId",item1.TECHID),
                                     new System.Data.SqlClient.SqlParameter("@country","india"),
                                        new System.Data.SqlClient.SqlParameter("@VendorId",item.VendorId) };


                                var _sumodel = new TechSiteMapModel();
                                _sumodel.TECHID = item1.TECHID;
                                _sumodel.TECHNAME = item1.TECHNAME;
                                _sumodel.Url = item1.Url;
                                _sumodel.CourseList = Utility.clsExecuteReader<NewTechnologyCourseModel>.ExecuteReaderList("GetAllCourCertByTechId", param1);
                                _model.TechList.Add(_sumodel);
                            }


                        }
                    }
                    if (!string.IsNullOrEmpty(item.CourseModul))
                    {
                        _model.CourseList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseSiteMapModel>>(item.CourseModul);
                    }

                    model.Add(_model);
                }

            }
            return PartialView(@"~\Views\HTMLSiteMap\Partial\pv_VendorTechList.cshtml", model);
        }
        public ActionResult GetTechList(int Id, int PageIndex)
        {
            List<TechSiteMapModel> model = new List<TechSiteMapModel>();
            System.Data.SqlClient.SqlParameter[] param = {
                                    new System.Data.SqlClient.SqlParameter("@Id",Id),

                                        new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex) };


            var List = Utility.clsExecuteReader<TechSiteMapModel>.ExecuteReaderList("GetTechForSiteMap", param);
            if (List != null)
            {
                foreach (var item1 in List)
                {
                    System.Data.SqlClient.SqlParameter[] param1 = {
                                    new System.Data.SqlClient.SqlParameter("@TechId",item1.TECHID),
                                     new System.Data.SqlClient.SqlParameter("@country","india"),
                                        new System.Data.SqlClient.SqlParameter("@VendorId",Id) };


                    var _sumodel = new TechSiteMapModel();
                    _sumodel.TECHID = item1.TECHID;
                    _sumodel.TECHNAME = item1.TECHNAME;
                    _sumodel.Url = item1.Url;
                    _sumodel.CourseList = Utility.clsExecuteReader<NewTechnologyCourseModel>.ExecuteReaderList("GetAllCourCertByTechId", param1);
                    model.Add(_sumodel);
                }
            }
            return PartialView(@"~\Views\HTMLSiteMap\Partial\pv_TechList.cshtml", model);
        }
        public ActionResult GetVendorListbyIndex(int PageIndex)
        {
            List<VendorSiteMapModel> model = new List<VendorSiteMapModel>();
            System.Data.SqlClient.SqlParameter[] pa = {
                                    new System.Data.SqlClient.SqlParameter("@Index",PageIndex),
                                     };

            var List = Utility.clsExecuteReader<VendorSiteMapModel>.ExecuteReaderList("GetSiteMapVendorByIndex", pa);

            if (List != null)
            {
                foreach (var item in List)
                {
                    var _model = new VendorSiteMapModel();
                    _model.Frequency = item.Frequency;
                    _model.Url = item.Url;
                    _model.VName = item.VName;
                    _model.VendorId = item.VendorId;
                    if (!string.IsNullOrEmpty(item.TechModule))
                    {
                        var TechList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<TechSiteMapModel>>(item.TechModule);
                        _model.TechList = new List<TechSiteMapModel>();
                        if (TechList != null && TechList.Count > 0)
                        {
                            foreach (var item1 in TechList)
                            {
                                System.Data.SqlClient.SqlParameter[] param1 = {
                                    new System.Data.SqlClient.SqlParameter("@TechId",item1.TECHID),
                                     new System.Data.SqlClient.SqlParameter("@country","india")
                                        //new System.Data.SqlClient.SqlParameter("@VendorId",item.VendorId)
                                };


                                var _sumodel = new TechSiteMapModel();
                                _sumodel.TECHID = item1.TECHID;
                                _sumodel.TECHNAME = item1.TECHNAME;
                                _sumodel.Url = item1.Url;
                                _sumodel.CourseList = Utility.clsExecuteReader<NewTechnologyCourseModel>.ExecuteReaderList("GetAllCourCertByTechId", param1);
                                _model.TechList.Add(_sumodel);
                            }


                        }

                        
                    }
                    if (!string.IsNullOrEmpty(item.CourseModul))
                    {
                        _model.CourseList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<CourseSiteMapModel>>(item.CourseModul);
                    }
                    model.Add(_model);
                }
                return PartialView(@"~\Views\HTMLSiteMap\Partial\pv_IndexVendorTechList.cshtml", model);

            }
            else
            {
                List<TechnicalQuestionsAnswersMedel> qbitsListModei = new List<TechnicalQuestionsAnswersMedel>();
                System.Data.SqlClient.SqlParameter[] param1 = {
                                    new System.Data.SqlClient.SqlParameter("@PageSize",600),
                                
                                };
                qbitsListModei = Utility.clsExecuteReader<TechnicalQuestionsAnswersMedel>.ExecuteReaderList("proc_GetTechnicalQuestionsAnswers", param1);
                return PartialView(@"~\Views\HTMLSiteMap\Partial\pv_QubitsVendorTechList.cshtml", qbitsListModei);
            }
           
        }

    }
}
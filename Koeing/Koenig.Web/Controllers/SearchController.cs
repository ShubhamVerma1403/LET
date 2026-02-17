using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class SearchController : Controller
    {
        // GET: Search
       [HttpGet, Route("search/{url}")]
        public ActionResult Index(string url)
        {
            List<Proc_SearchQubits_Result> SearchQubits_Result = new List<Proc_SearchQubits_Result>();
            System.Data.SqlClient.SqlParameter[] param = {
                                new System.Data.SqlClient.SqlParameter("@Url",url)
                    };
            SearchQubits_Result = Utility.clsExecuteReader<Proc_SearchQubits_Result>.ExecuteReaderList("Proc_SearchKeywordQuiz", param);
            ViewBag.QuizUrl = url;
            return View(SearchQubits_Result);
        }
        [HttpPost, Route("search/GetSearchQuiz")]
        public ActionResult GetSearchQuizResult(string prefix, int PageIndex)
        {
            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Url",prefix),
                          new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex),
                       
            };

            List<Proc_SearchQubits_Result> list = new List<Proc_SearchQubits_Result>();
            var _list = Utility.clsExecuteReader<Proc_SearchQubits_Result>.ExecuteReaderList("Proc_SearchKeywordQuiz", param);
            if (_list != null && _list.Count > 0)
            {
                list = _list;
            }
            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = list.Count() > 0 ? false : true;
            jsonmodel.HTMLString = renderPartialViewtostring("Qubits_Search_row", list);
            return Json(jsonmodel, JsonRequestBehavior.AllowGet);
        }
        [HttpPost, Route("search/GettechnicalCourseListPage")]
        public ActionResult GettechnicalCourseListPage(int PageIndex)
        {
            List<TechnicalQuestionsAnswersMedel> model = new List<TechnicalQuestionsAnswersMedel>();
            try
            {
                System.Data.SqlClient.SqlParameter[] param = {

                          new System.Data.SqlClient.SqlParameter("@PageIndex",PageIndex),
                           
            };


                var _list = Utility.clsExecuteReader<TechnicalQuestionsAnswersMedel>.ExecuteReaderList("proc_GetKeywordTechnicalQuestionsAnswers", param);
                if (_list != null && _list.Count > 0)
                {
                    model = _list;
                }
            }
            catch (Exception ex)
            {


            }

            JsonModel jsonmodel = new JsonModel();
            jsonmodel.NoMoredata = model.Count() > 0 ? false : true;
            jsonmodel.HTMLString = renderPartialViewtostring("TechnicalQuestionsAnswers_Result_row", model);
            return Json(jsonmodel, JsonRequestBehavior.AllowGet);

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
}
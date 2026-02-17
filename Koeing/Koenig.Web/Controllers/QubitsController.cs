using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
 

namespace Koenig.Web.Controllers
{
    //public class QubitsController : BaseController
    //{
    //    string MacIp = "";
    //    string IP = "";

    //    public QubitsController()
    //    {
    //        MacIp = SelectHelper.GetMacAddress();
    //        IP = SelectHelper.GetIP();
    //    }
    //    // GET: Qubits
    //    [HttpGet, Route("qubits/{id}")]
    //    public async Task<ActionResult> Index(string id)
    //    {


    //        //   List<QubitsModel> model = new List<QubitsModel>();
    //        Coursequbits result = new Coursequbits();
    //        string no = "20";
    //        id = id.Replace("-exam-practice-mock-test", "").Trim();
    //        result = GetQNewCourse(id);
    //        if (result != null && result.total_question > 0)
    //        {
    //            if (result.total_question < 21)
    //            {
    //                no = result.total_question.ToString();
    //            }
    //        }
    //        string PaperSet = await GetPaperSetAsync(result.CId.ToString(), no);
    //        var Wordle = TotalNoOfWordle(Convert.ToInt32(PaperSet));
    //        //model = await QubitsNonAttamptedQuestionAsync(result.CId.ToString(), PaperSet);
    //        ViewBag.no = no;
    //        if (Wordle != null)
    //        {
    //            ViewBag.Wordle = Wordle.TotalNoOfWordle;
    //        }
    //        ViewBag.cid = result.CId.ToString();
    //        ViewBag.PaperSet = PaperSet;
    //        // ViewBag.StId = getStId().StdId;
    //        return View(result);
    //    }
    //    [HttpGet, Route("qubits-test/thanks")]
    //    public async Task<ActionResult> thanks()
    //    {
    //        QubitsThanksModel model = new QubitsThanksModel();
    //        string Sid = ""; string PaperSet = ""; string cid = "";
    //        if (Session["Stid"] != null)
    //        {
    //            Sid = Convert.ToString(Session["Stid"]);
    //            Session["Stid"] = null;
    //        }
    //        if (Session["PaperSet"] != null)
    //        {
    //            PaperSet = Convert.ToString(Session["PaperSet"]);
    //            Session["PaperSet"] = null;
    //        }
    //        if (Session["cid"] != null)
    //        {
    //            cid = Convert.ToString(Session["cid"]);
    //            Session["cid"] = null;
    //        }
    //        if(string.IsNullOrEmpty(cid))
    //        {
    //            return Redirect("/technical-questions-and-answers");
    //        }
    //        model.ResultData = GetResultDataAsync(Sid, PaperSet, cid);
    //        model.ResultDataDetail = GetResultDataDetailAsync(Sid, PaperSet, cid);
    //        return View(model);
    //    }

    //    [HttpGet, Route("qubits-question-result/questionresultset")]
    //    public async Task<ActionResult> questionresultset(int CId, int PaperSet,int no)
    //    {
    //        List<QubitsModel> model = new List<QubitsModel>();
    //        // string PaperSet = await GetPaperSetAsync(CId.ToString(), no.ToString());
         
    //        model = await QubitsNonAttamptedQuestionAsync(CId.ToString(), PaperSet.ToString());
           
    //        ViewBag.no = no.ToString();
    //        ViewBag.cid = CId.ToString();
    //        StudentCoursequbits studentCoursequbits = new StudentCoursequbits();
    //        studentCoursequbits = await getStId();
    //        if (studentCoursequbits != null)
    //        {
    //            ViewBag.StId = studentCoursequbits.StdId;
    //        }
    //        ViewBag.PaperSet = PaperSet.ToString();
    //        string HTMLString = "";
    //        HTMLString = renderPartialViewtostring(@"~\Views\Qubits\QubitsResultSet.cshtml", model);
    //        //  return View("QubitsResultSet", model);
    //        return Json(new { HTMLString }, JsonRequestBehavior.AllowGet);
    //    }
    //    protected string renderPartialViewtostring(string Viewname, object model)
    //    {
    //        if (string.IsNullOrEmpty(Viewname))

    //            Viewname = ControllerContext.RouteData.GetRequiredString("action");
    //        ViewData.Model = model;
    //        using (StringWriter sw = new StringWriter())
    //        {
    //            ViewEngineResult viewresult = ViewEngines.Engines.FindPartialView(ControllerContext, Viewname);
    //            ViewContext viewcontext = new ViewContext(ControllerContext, viewresult.View, ViewData, TempData, sw);
    //            viewresult.View.Render(viewcontext, sw);
    //            return sw.GetStringBuilder().ToString();
    //        }

    //    }
    //    public List<QubitsAnswerStatus> GetResultDataDetailAsync(string Sid, string PaperSet, string cid)
    //    {


    //        List<QubitsAnswerStatus> model = new List<QubitsAnswerStatus>();
    //        try
    //        {
    //            HttpClient client = new HttpClient();
    //            client.BaseAddress = new Uri("http://koshish.koenig-solutions.com");
    //            string url = string.Concat("/api/Nishant/Qubits/GetResultDataDetail?cid=", cid, "&paperset=", PaperSet, "&clientId=", Sid);
    //            HttpResponseMessage responseMessage = client.GetAsync(url).GetAwaiter().GetResult();
    //            if (responseMessage.IsSuccessStatusCode)
    //            {
    //                var responseData = responseMessage.Content.ReadAsStringAsync().Result;
    //                model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<QubitsAnswerStatus>>(responseData);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            model = new List<QubitsAnswerStatus>();
    //        }
    //        return model;
    //    }
    //    public List<ResultDataDetailModel> GetResultDataAsync(string Sid, string PaperSet, string cid)
    //    {


    //        List<ResultDataDetailModel> model = new List<ResultDataDetailModel>();


    //        try
    //        {
    //            HttpClient client = new HttpClient();
    //            client.BaseAddress = new Uri("http://koshish.koenig-solutions.com");
    //            string url = string.Concat("/api/Nishant/Qubits/GetResultData?cid=", cid, "&paperset=", PaperSet, "&clientId=", Sid);
    //            HttpResponseMessage responseMessage = client.GetAsync(url).GetAwaiter().GetResult();
    //            if (responseMessage.IsSuccessStatusCode)
    //            {
    //                var responseData = responseMessage.Content.ReadAsStringAsync().Result;
    //                model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ResultDataDetailModel>>(responseData);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            model = new List<ResultDataDetailModel>();
    //        }

    //        return model;
    //    }
    //    public Coursequbits GetQNewCourse(string prefix)
    //    {
    //        Coursequbits result = new Coursequbits();
    //        System.Data.SqlClient.SqlParameter[] param = {
    //                    new System.Data.SqlClient.SqlParameter("@Id",prefix)
    //        };
    //        result = Utility.clsExecuteReader<Coursequbits>.ExecuteReader("Proc_get_website_CLT_Search_new", param);

    //        return result;
    //    }
    //    public Coursequbits TotalNoOfWordle(int prefix)
    //    {
    //        Coursequbits result = new Coursequbits();
    //        System.Data.SqlClient.SqlParameter[] param = {
    //                    new System.Data.SqlClient.SqlParameter("@Id",prefix)
    //        };
    //        result = Utility.clsExecuteReader<Coursequbits>.ExecuteReader("Proc_get_website_CLT_Search_new_Wordal", param);

    //        return result;
    //    }
    //    public async Task<string> GetPaperSetAsync(string c_id, string no)
    //    {
    //        string PaperSet = "";
    //        try
    //        {
    //            HttpClient client = new HttpClient();
    //            client.BaseAddress = new Uri("http://api.koenig-solutions.com:8182");
    //            string url = string.Concat("/api/qubits/get_random_qubit_question?c_id=", c_id, "&no=", no);// " / api/CourseApi/GetCourseDetail?courseUrl=microsoft-azure-administrator-training&country=india&region=delhi";
    //            HttpResponseMessage responseMessage = await client.GetAsync(url);
    //            if (responseMessage.IsSuccessStatusCode)
    //            {
    //                var responseData = responseMessage.Content.ReadAsStringAsync().Result;
    //                PaperSet = Newtonsoft.Json.JsonConvert.DeserializeObject<string>(responseData);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            PaperSet = "0";


    //        }
    //        return PaperSet;
    //    }
    //    public async Task<List<QubitsModel>> QubitsNonAttamptedQuestionAsync(string c_id, string PaperSet)
    //    {
    //        QubitsTestModel qubitsTestModel = new QubitsTestModel();
    //        qubitsTestModel.c_id = c_id;
    //        qubitsTestModel.paperset = PaperSet;
    //        List<QubitsModel> model = new List<QubitsModel>();

    //        try
    //        {
    //            HttpClient client = new HttpClient();
    //            client.BaseAddress = new Uri("http://koshish.koenig-solutions.com");
    //            string url = "/api/Nishant/Qubits/QubitsNonAttamptedQuestion";
    //            var payload = JsonConvert.SerializeObject(qubitsTestModel);
    //            HttpContent Content = new StringContent(payload, Encoding.UTF8, "application/json");
    //            HttpResponseMessage responseMessage = await client.PostAsync(url, Content);
    //            if (responseMessage.IsSuccessStatusCode)
    //            {
    //                var responseData = responseMessage.Content.ReadAsStringAsync().Result;
    //                model = Newtonsoft.Json.JsonConvert.DeserializeObject<List<QubitsModel>>(responseData);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            PaperSet = "0";


    //        }
    //        return model;
    //    }
    //    public async Task<StudentCoursequbits>getStId()
    //    {
    //        StudentCoursequbits studentCoursequbits = new StudentCoursequbits();

    //        try
    //        {

    //            using (SqlConnection con = GetSMSConnection())
    //            {
    //                using (SqlCommand cmd = new SqlCommand())
    //                {


    //                    con.Open();
    //                    cmd.Connection = con;
    //                    cmd.CommandTimeout = 0;
    //                    cmd.CommandText = "qubit_getClientIdByEmail_NOtReg_Website";
    //                    cmd.CommandType = CommandType.StoredProcedure;

    //                    using (var reader = cmd.ExecuteReader())
    //                    {
    //                        while (reader.Read())
    //                        {
    //                            studentCoursequbits.StdId = reader.GetInt32(0);
    //                            studentCoursequbits.Email = reader.GetString(1);

    //                        }
    //                    }
    //                    con.Close();
    //                }

    //            }
    //        }
    //        catch (Exception ex)
    //        {


    //        }


    //        return studentCoursequbits;



    //    }
    //    public static SqlConnection GetSMSConnection()
    //    {

    //        string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;

    //        SqlConnection con = new SqlConnection(constring);
    //        return con;
    //    }



    //}
}
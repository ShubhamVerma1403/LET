using DocumentFormat.OpenXml.Office2010.Excel;
using Koenig.AppService;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Koenig.Web.Utility;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web.Mail;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    [Filter.LoginFilter]
    public class StudentController : BaseController
    {
        #region Dependency

        [Dependency]
        public ICourseService CourseService { get; set; }

        [Dependency]
        public ISsTable2Service SsTable2Service { get; set; }
        [Dependency]
        public IVendorService VendorService { get; set; }
        [Dependency]
        public ICaegoryListService CaegoryListService { get; set; }

        #endregion Dependency

        // GET: Student

        public async Task<ActionResult> Index()
        {
            StudentModel model = new StudentModel();
            try
            {
                #region variable declaration
                ViewBag.EnquiredList = new List<SelectListItem>();

                string _ency_dnd_val = string.Empty;
                // bool IsEnquiryLogin = true;
                SessionHelper _SessionHelper = new SessionHelper();
                int StdId = 0;
                int UserLoginType = 0;
                string Email = string.Empty;
                string pwd = string.Empty;
                string requestId = string.Empty;
                string stdId_Decrypt = LET_Helper.DecryptString(_SessionHelper.Cid); //stdid

                int.TryParse(stdId_Decrypt, out StdId);
                int.TryParse(_SessionHelper.UserLoginType, out UserLoginType);

                Email = _SessionHelper.Email.ToString();
                model.StudentLoginType = UserLoginType;
                model.ProfilePath = _SessionHelper.ProfilePath;
                model.CompanyName = _SessionHelper.CompanyName;
                model.Designation = _SessionHelper.Designation;
                model.IsSecondTimeLogin = _SessionHelper.IsSecondTimeLogin;
                model.SecondaryEmail = _SessionHelper.SecondaryEmail;
                model.IsFirstTimeLogin = _SessionHelper.IsFirstTimeLogin;
                model.ClientEmail = Email;
                model.ClientId = StdId;
                model.ListCountry = new List<SelectListItem>
                {
                    new SelectListItem { Text = "Select Country", Value = "-1" }

                };
                var countries =   SelectHelper.ListCountry();
                if(countries != null && countries.Count > 0)
                {
                    try
                    {
                        string opt = _SessionHelper.STCountry.ToString();

                        model.ListCountry.AddRange(countries);

                        foreach (var item in model.ListCountry)
                        {
                            if (item.Text == opt)
                            {
                                item.Selected = true;
                                break;
                            }
                            
                        }

                    }
                    catch
                    {
                        model.ListCountry.Add(new SelectListItem { Text = "Select Country", Value = "-1", Selected = true });
                    }
                }
               


                pwd = LET_Helper.DecryptString(_SessionHelper._salt.ToString());
                requestId = _SessionHelper.RequestId.ToString();

                #endregion

                model.AssistantList = get_assistant_list();
                if (UserLoginType == 1) //assignment / flexi
                {
                    string AssignmentId_For_LOG = "0";

                    #region get list of assignment with client Id
                    DataSet dsList = new DataSet();
                    string constringList = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection conList = new SqlConnection(constringList);
                    SqlCommand cmdList = new SqlCommand();
                    cmdList.Connection = conList;
                    cmdList.CommandType = CommandType.StoredProcedure;
                    cmdList.CommandText = "proc_LET_student_Assignment_List_v6"; // "Proc_Get_StudentAssignmen_Web_V6"; //
                    cmdList.Parameters.AddWithValue("@type", 1);
                    cmdList.Parameters.AddWithValue("@StdId", StdId);
                    cmdList.Parameters.AddWithValue("@Email", Email);
                    cmdList.CommandTimeout = 0;
                    SqlDataAdapter adpList = new SqlDataAdapter(cmdList);
                    adpList.Fill(dsList);
                    conList.Close();
                    #endregion

                    model.IsEnquiryLogin = false;
                    model.ClientId = StdId;
                    model.StudentAssignmentList = new List<StudentAssignmentModel>();
                    

                    int sequence_Id = 0;
                    #region extract all data

                    for (int i = 0; i < dsList.Tables[0].Rows.Count; i++)
                    {
                        sequence_Id = int.Parse(dsList.Tables[0].Rows[i]["SequenceId"].ToString());
                        _ency_dnd_val = LET_Helper.EncryptString(dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + "|" + dsList.Tables[0].Rows[i]["Mode"].ToString() + "|" + dsList.Tables[0].Rows[i]["IsTC"].ToString() + "|" + i + "|" + UserLoginType + "|" + StdId + "|" + sequence_Id);

                        _ency_dnd_val = _ency_dnd_val + "_" + i + "_" + dsList.Tables[0].Rows[i]["IsTC"].ToString();

                        StudentAssignmentModel obj = new StudentAssignmentModel();
                        obj.SequenceId = sequence_Id;
                        if (dsList.Tables[0].Rows[i]["IsTC"].ToString() == "1")
                        {
                            obj.IsTC = true;
                        }
                        else
                        {
                            obj.IsTC = false;
                        }
                        model.IsMSTC = Convert.ToBoolean(dsList.Tables[0].Rows[i]["ISMSTC"].ToString());

                        obj.Mode = dsList.Tables[0].Rows[i]["Mode"].ToString();
                        obj.TrainerBatchId = int.Parse(dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString());
                        obj.ClientId = StdId;
                        obj.SCID = int.Parse(dsList.Tables[0].Rows[i]["SCID"].ToString());
                        obj.StartDate = Convert.ToDateTime(dsList.Tables[0].Rows[i]["s_date"].ToString()).Date;
                        obj.EndDate = Convert.ToDateTime(dsList.Tables[0].Rows[i]["e_date"].ToString()).Date;
                        obj.CName = dsList.Tables[0].Rows[i]["CName"].ToString();

                        obj.abbre = dsList.Tables[0].Rows[i]["abbre"].ToString();

                        obj.searchkey = _ency_dnd_val;

                        obj.sno = i;
                        obj.pax = String.IsNullOrEmpty(dsList.Tables[0].Rows[i]["pax"].ToString()) ? 0 : int.Parse(dsList.Tables[0].Rows[i]["pax"].ToString());
                       
                        if (dsList.Tables[0].Rows[i]["trainer_role_list"].ToString().Contains('4'))
                        {
                            obj.IsAdditionalTrainer = true;
                        }
                        else
                        {
                            obj.IsAdditionalTrainer = false;
                        }

                        if (dsList.Tables[0].Rows[i]["trainer_role_list"].ToString().Contains('2'))
                        {
                            obj.IsTeachingAssistant = true;
                        }
                        else
                        {
                            obj.IsTeachingAssistant = false;
                        }
                        model.StudentAssignmentList.Add(obj);
                    }
                    #endregion

                    #region  Select  Password (Assignment Id) as default
                    int numericValue = 0;
                    bool isNumber = int.TryParse(pwd, out numericValue);
                    int DefaultId = 0;
                    if (isNumber == true)
                    {
                        DefaultId = model.StudentAssignmentList.Where(x => x.TrainerBatchId == numericValue).Select(x => x.TrainerBatchId).FirstOrDefault();

                        if (DefaultId == 0)
                        {
                            DefaultId = model.StudentAssignmentList.Where(x => x.StartDate.GetValueOrDefault().Date <= DateTime.Now.Date && DateTime.Now.Date <= x.EndDate.GetValueOrDefault().Date).Select(x => x.TrainerBatchId).FirstOrDefault();
                        }
                    }
                    else
                    {
                        DefaultId = model.StudentAssignmentList.Where(x => x.StartDate.GetValueOrDefault().Date <= DateTime.Now.Date && DateTime.Now.Date <= x.EndDate.GetValueOrDefault().Date).Select(x => x.TrainerBatchId).FirstOrDefault();
                    }

                    #endregion

                    // get current assignment.

                    model.StudentAssignment = new StudentAssignmentModel();

                    if (DefaultId == 0)
                    {
                        #region selected default
                        ///this modififed by rajpal 17//06/2023
                        if (dsList != null && dsList.Tables[0] != null && dsList.Tables[0].Rows.Count > 0)
                        {
                            sequence_Id = int.Parse(dsList.Tables[0].Rows[0]["SequenceId"].ToString());

                            _ency_dnd_val = LET_Helper.EncryptString(dsList.Tables[0].Rows[0]["TrainerBatchId"].ToString() + "|" + dsList.Tables[0].Rows[0]["Mode"].ToString() + "|" + dsList.Tables[0].Rows[0]["IsTC"].ToString() + "|" + 0 + "|" + UserLoginType + "|" + StdId + "|" + sequence_Id);

                            _ency_dnd_val = _ency_dnd_val + "_" + 0 + "_" + dsList.Tables[0].Rows[0]["IsTC"].ToString();

                            model.StudentAssignment.SequenceId = sequence_Id;
                            model.StudentAssignment.TrainerBatchId = int.Parse(dsList.Tables[0].Rows[0]["TrainerBatchId"].ToString());  // client Id
                            model.StudentAssignment.ClientId = StdId;
                            model.StudentAssignment.Mode = dsList.Tables[0].Rows[0]["Mode"].ToString();  // client id
                            model.StudentAssignment.CName = dsList.Tables[0].Rows[0]["CName"].ToString();  // client id
                            model.StudentAssignment.searchkey = _ency_dnd_val;
                            model.StudentAssignment.abbre = dsList.Tables[0].Rows[0]["abbre"].ToString();


                            if (dsList.Tables[0].Rows[0]["IsTC"].ToString() == "1")
                            {
                                model.StudentAssignment.IsTC = true;
                            }
                            else
                            {
                                model.StudentAssignment.IsTC = false;
                            }

                            try
                            {
                                AssignmentId_For_LOG = dsList.Tables[0].Rows[0]["TrainerBatchId"].ToString();
                                model.StudentAssignment.StartDate = Convert.ToDateTime(dsList.Tables[0].Rows[0]["s_date"].ToString()).Date;
                                model.StudentAssignment.EndDate = Convert.ToDateTime(dsList.Tables[0].Rows[0]["e_date"].ToString()).Date;
                            }
                            catch
                            {
                            }
                            model.StudentAssignment.sno = 0;
                            model.pax = String.IsNullOrEmpty(dsList.Tables[0].Rows[0]["pax"].ToString()) ? 0 : int.Parse(dsList.Tables[0].Rows[0]["pax"].ToString());

                            if (dsList.Tables[0].Rows[0]["trainer_role_list"].ToString().Contains('4'))
                            {
                                model.IsAdditionalTrainer = true;
                            }
                            else
                            {
                                model.IsAdditionalTrainer = false;
                            }

                            if (dsList.Tables[0].Rows[0]["trainer_role_list"].ToString().Contains('2'))
                            {
                                model.IsTeachingAssistant = true;
                            }
                            else
                            {
                                model.IsTeachingAssistant = false;
                            }


                        }
                        #endregion
                    }
                    else
                    {
                        #region select assignment id
                        foreach (var vv in model.StudentAssignmentList)
                        {
                            if (DefaultId == vv.TrainerBatchId)
                            {
                                model.StudentAssignment.SequenceId = vv.SequenceId;
                                model.StudentAssignment.TrainerBatchId = vv.TrainerBatchId;
                                model.StudentAssignment.ClientId = StdId;
                                model.StudentAssignment.Mode = vv.Mode.ToString();
                                model.StudentAssignment.CName = vv.CName;  // client id
                                model.StudentAssignment.StartDate = vv.StartDate;
                                model.StudentAssignment.EndDate = vv.EndDate;
                                model.StudentAssignment.searchkey = vv.searchkey;
                                model.StudentAssignment.abbre = vv.abbre;

                                if (vv.IsTC == true)
                                {
                                    model.StudentAssignment.IsTC = true;
                                }
                                else
                                {
                                    model.StudentAssignment.IsTC = false;
                                }
                                try
                                {
                                    AssignmentId_For_LOG = dsList.Tables[0].Rows[0]["TrainerBatchId"].ToString();
                                }
                                catch
                                {
                                }

                                model.StudentAssignment.sno = vv.sno;
                                model.StudentAssignment.pax = vv.pax;
                                model.IsAdditionalTrainer = vv.IsAdditionalTrainer;
                                model.IsTeachingAssistant = vv.IsTeachingAssistant;

                                model.StudentAssignment.searchkey = vv.searchkey;
                            }
                        }
                        #endregion
                    }

                    model.StudentAssignment.StdEmail = Email;

                    #region dropdown code

                    List<SelectListItem> ObjItem = new List<SelectListItem>();
                    Dictionary<string, string> modeDetails = new Dictionary<string, string>();

                    for (int i = 0; i < dsList.Tables[0].Rows.Count; i++)
                    {
                        sequence_Id = int.Parse(dsList.Tables[0].Rows[i]["SequenceId"].ToString());

                        _ency_dnd_val = LET_Helper.EncryptString(dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + "|" + dsList.Tables[0].Rows[i]["Mode"].ToString() + "|" + dsList.Tables[0].Rows[i]["IsTC"].ToString() + "|" + i + "|" + UserLoginType + "|" + StdId + "|" + sequence_Id);

                        _ency_dnd_val = _ency_dnd_val + "_" + i + "_" + dsList.Tables[0].Rows[i]["IsTC"].ToString();

                        if (DefaultId == int.Parse(dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString().Trim()))
                        {
                            if (dsList.Tables[0].Rows[i]["IsTC"].ToString() == "True" || dsList.Tables[0].Rows[i]["IsTC"].ToString() == "1")
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ") - " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["StartDate"]).ToString("dd MMM yyyy") + " to " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["EndDate"]).ToString("dd MMM yyyy") + " - " + dsList.Tables[0].Rows[i]["abbre"].ToString(), Value = _ency_dnd_val, Selected = true });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                            else
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ")", Value = _ency_dnd_val, Selected = true });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                        }
                        else if (i == 0 && DefaultId == 0)
                        {
                            if (dsList.Tables[0].Rows[i]["IsTC"].ToString() == "True" || dsList.Tables[0].Rows[i]["IsTC"].ToString() == "1")
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ") - " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["StartDate"]).ToString("dd MMM yyyy") + " to " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["EndDate"]).ToString("dd MMM yyyy") + " - " + dsList.Tables[0].Rows[i]["abbre"].ToString(), Value = _ency_dnd_val, Selected = true });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                            else
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ")", Value = _ency_dnd_val, Selected = true });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                        }
                        else
                        {
                            if (dsList.Tables[0].Rows[i]["IsTC"].ToString() == "True" || dsList.Tables[0].Rows[i]["IsTC"].ToString() == "1")
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ") - " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["StartDate"]).ToString("dd MMM yyyy") + " to " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["EndDate"]).ToString("dd MMM yyyy") + " - " + dsList.Tables[0].Rows[i]["abbre"].ToString(), Value = _ency_dnd_val, Selected = false });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                            else
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ")", Value = _ency_dnd_val, Selected = false });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                        }
                    }

                    #endregion


                    #region login LOG

                    try
                    {
                        if (model.StudentAssignment.IsTC == true)
                        {
                            // insert LOG
                            LOG_COMMON(model.StudentAssignment.TrainerBatchId.ToString(), StdId.ToString(), model.StudentAssignment.CourseId.ToString(), model.StudentAssignment.SCID.ToString(), "LET-TC", Email, pwd, "");
                        }
                        else
                        {
                            // insert LOG
                            LOG_COMMON(model.StudentAssignment.TrainerBatchId.ToString(), StdId.ToString(), model.StudentAssignment.CourseId.ToString(), model.StudentAssignment.SCID.ToString(), "STUDENT", Email, pwd, "");
                        }
                    }
                    catch
                    {
                    }

                    #endregion
                    if (dsList.Tables.Count > 3 && dsList.Tables[3].Rows.Count > 0)
                    {
                        DataRow row = dsList.Tables[3].Rows[0];

                        model.AnnualFlexiCourseStartDate = row["AnnualFlexiCourseStartDate"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(row["AnnualFlexiCourseStartDate"].ToString());
                    }
                    ViewBag.ListItem = ObjItem;
                    ViewBag.ModeDetails = modeDetails;
                    Session["StudentAssignmentList"] = model.StudentAssignmentList;

                   
                    //System.Web.HttpContext.Current.Session["TempSelectedAssignment"] = model.StudentAssignment.TrainerBatchId;
                    //System.Web.HttpContext.Current.Session["TempAssignmentList"] = ObjItem;
                    //System.Web.HttpContext.Current.Session["TempIsTC"] = model.StudentAssignment.IsTC;
                    //System.Web.HttpContext.Current.Session["modelInitialObj"] = model;

                    if (model.StudentAssignment.IsTC == true)
                    {
                        try
                        {

                            if (dsList.Tables.Count > 1)
                            {
                                ViewBag.tcTXT = dsList.Tables[1].Rows[0]["para"].ToString();
                            }
                            else
                            {
                                ViewBag.tcTXT = "";
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                        if (model.IsMSTC)
                        {
                            return View("index", model);
                        }
                        else
                        {
                            return View("indexTC", model);
                        }
                    }
                    else
                    {

                        try
                        {
                            if (dsList.Tables.Count > 2)
                            {
                                ViewBag.News = dsList.Tables[2].Rows[0]["para"].ToString();
                            }
                            else
                            {
                                ViewBag.News = "";
                            }
                        }
                        catch (Exception ex)
                        {

                        }

                    // Check if user should see Learnova UI
                    //if (Helpers.LearnovaHelper.ShouldUseLearnovaUI(model.StudentAssignment?.ClientId ?? 0, model.StudentAssignment?.Mode))
                    //{
                    //    return View("~/Views/Learnova/Index.cshtml", model);
                    //}

                    return View("index", model);

                        //return View("index", model);
                    }
                }
                else if (UserLoginType == 2)   // Enquiry Login
                {
                    model.IsEnquiryLogin = true;
                    model.ClientId = StdId;

                    model.StudentAssignment = new StudentAssignmentModel();
                    model.StudentAssignment.TrainerBatchId = StdId;  // client id
                    model.StudentAssignment.ClientId = StdId;  // client id
                    model.StudentAssignment.StdEmail = Email;


                    #region login LOG

                    try
                    {
                        // insert LOG
                        LOG_COMMON("0", StdId.ToString(), "0", "0", "ENQUIRY", CustomCookies.UserName.ToString(), CustomCookies.UserPassword.ToString(), "");
                    }
                    catch
                    {
                    }

                    #endregion

                    return View("index", model);
                }
                else if (UserLoginType == 3)   // Qubits Login
                {
                    model.IsEnquiryLogin = false;
                    model.ClientId = StdId;
                    model.StudentAssignment = new StudentAssignmentModel();
                    model.StudentAssignment.TrainerBatchId = 0;  // client id
                    model.StudentAssignment.StdEmail = Email;

                    List<SelectListItem> ObjItem = new List<SelectListItem>();
                    ViewBag.ListItem = ObjItem;

                    #region login LOG

                    try
                    {
                        // insert LOG
                        LOG_COMMON("0", StdId.ToString(), "0", "0", "QUBITS", CustomCookies.UserName.ToString(), CustomCookies.UserPassword.ToString(), "");
                    }
                    catch
                    {
                    }

                    #endregion


                    return View("index", model);
                }
                else if (UserLoginType == 4)   // Webinar Login
                {
                    model.IsEnquiryLogin = false;
                    model.ClientId = StdId;
                    model.StudentAssignment = new StudentAssignmentModel();
                    model.StudentAssignment.TrainerBatchId = 0;  // client id
                    model.StudentAssignment.StdEmail = Email;

                    List<SelectListItem> ObjItem = new List<SelectListItem>();
                    ViewBag.ListItem = ObjItem;

                    #region login LOG

                    try
                    {
                        // insert LOG
                        LOG_COMMON("0", StdId.ToString(), "0", "0", "WEBINAR", CustomCookies.UserName.ToString(), CustomCookies.UserPassword.ToString(), "");
                    }
                    catch
                    {
                    }

                    #endregion


                    return View("index", model);
                }
                else if (UserLoginType == 5) //webinar TC
                {
                    string AssignmentId_For_LOG = "0";

                    #region get list of webinars
                    DataSet dsList = new DataSet();
                    string constringList = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection conList = new SqlConnection(constringList);
                    SqlCommand cmdList = new SqlCommand();
                    cmdList.Connection = conList;
                    cmdList.CommandType = CommandType.StoredProcedure;
                    cmdList.CommandText = "Proc_GetWebinarListTC"; // "Proc_Get_StudentAssignmen_Web_V6"; //
                    cmdList.Parameters.AddWithValue("@type", 0);
                    cmdList.Parameters.AddWithValue("@StdId", StdId);
                   // cmdList.Parameters.AddWithValue("@Email", Email);
                    cmdList.CommandTimeout = 0;
                    SqlDataAdapter adpList = new SqlDataAdapter(cmdList);
                    adpList.Fill(dsList);
                    conList.Close();
                    #endregion

                    model.IsEnquiryLogin = false;
                    model.ClientId = StdId;
                    model.StudentAssignmentList = new List<StudentAssignmentModel>();


                    int sequence_Id = 0;
                    #region extract all data

                    for (int i = 0; i < dsList.Tables[0].Rows.Count; i++)
                    {
                        sequence_Id = int.Parse(dsList.Tables[0].Rows[i]["SequenceId"].ToString());
                        _ency_dnd_val = LET_Helper.EncryptString(dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + "|" + dsList.Tables[0].Rows[i]["Mode"].ToString() + "|" + dsList.Tables[0].Rows[i]["IsTC"].ToString() + "|" + i + "|" + UserLoginType + "|" + StdId + "|" + sequence_Id);

                        _ency_dnd_val = _ency_dnd_val + "_" + i + "_" + dsList.Tables[0].Rows[i]["IsTC"].ToString();

                        StudentAssignmentModel obj = new StudentAssignmentModel();
                        obj.SequenceId = sequence_Id;
                        if (dsList.Tables[0].Rows[i]["IsTC"].ToString() == "1")
                        {
                            obj.IsTC = true;
                        }
                        else
                        {
                            obj.IsTC = false;
                        }

                        obj.Mode = dsList.Tables[0].Rows[i]["Mode"].ToString();
                        obj.TrainerBatchId = int.Parse(dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString());
                        obj.ClientId = StdId;
                        obj.SCID = int.Parse(dsList.Tables[0].Rows[i]["SCID"].ToString());
                        obj.StartDate = Convert.ToDateTime(dsList.Tables[0].Rows[i]["s_date"].ToString()).Date;
                        obj.EndDate = Convert.ToDateTime(dsList.Tables[0].Rows[i]["e_date"].ToString()).Date;
                        obj.CName = dsList.Tables[0].Rows[i]["CName"].ToString();

                        obj.abbre = dsList.Tables[0].Rows[i]["abbre"].ToString();

                        obj.searchkey = _ency_dnd_val;

                        obj.sno = i;
                        obj.pax = String.IsNullOrEmpty(dsList.Tables[0].Rows[i]["pax"].ToString()) ? 0 : int.Parse(dsList.Tables[0].Rows[i]["pax"].ToString());

                        if (dsList.Tables[0].Rows[i]["trainer_role_list"].ToString().Contains('4'))
                        {
                            obj.IsAdditionalTrainer = true;
                        }
                        else
                        {
                            obj.IsAdditionalTrainer = false;
                        }

                        if (dsList.Tables[0].Rows[i]["trainer_role_list"].ToString().Contains('2'))
                        {
                            obj.IsTeachingAssistant = true;
                        }
                        else
                        {
                            obj.IsTeachingAssistant = false;
                        }
                        model.StudentAssignmentList.Add(obj);
                    }
                    #endregion

                    #region  Select  Password (Assignment Id) as default
                    int numericValue = 0;
                    bool isNumber = int.TryParse(pwd, out numericValue);
                    int DefaultId = 0;
                    if (isNumber == true)
                    {
                        DefaultId = model.StudentAssignmentList.Where(x => x.TrainerBatchId == numericValue).Select(x => x.TrainerBatchId).FirstOrDefault();

                        if (DefaultId == 0)
                        {
                            DefaultId = model.StudentAssignmentList.Where(x => x.StartDate.GetValueOrDefault().Date <= DateTime.Now.Date && DateTime.Now.Date <= x.EndDate.GetValueOrDefault().Date).Select(x => x.TrainerBatchId).FirstOrDefault();
                        }
                    }
                    else
                    {
                        DefaultId = model.StudentAssignmentList.Where(x => x.StartDate.GetValueOrDefault().Date <= DateTime.Now.Date && DateTime.Now.Date <= x.EndDate.GetValueOrDefault().Date).Select(x => x.TrainerBatchId).FirstOrDefault();
                    }

                    #endregion

                    model.StudentAssignment = new StudentAssignmentModel();

                    if (DefaultId == 0)
                    {
                        #region selected default
                        ///this modififed by rajpal 17//06/2023
                        if (dsList != null && dsList.Tables[0] != null && dsList.Tables[0].Rows.Count > 0)
                        {
                            sequence_Id = int.Parse(dsList.Tables[0].Rows[0]["SequenceId"].ToString());

                            _ency_dnd_val = LET_Helper.EncryptString(dsList.Tables[0].Rows[0]["TrainerBatchId"].ToString() + "|" + dsList.Tables[0].Rows[0]["Mode"].ToString() + "|" + dsList.Tables[0].Rows[0]["IsTC"].ToString() + "|" + 0 + "|" + UserLoginType + "|" + StdId + "|" + sequence_Id);

                            _ency_dnd_val = _ency_dnd_val + "_" + 0 + "_" + dsList.Tables[0].Rows[0]["IsTC"].ToString();

                            model.StudentAssignment.SequenceId = sequence_Id;
                            model.StudentAssignment.TrainerBatchId = int.Parse(dsList.Tables[0].Rows[0]["TrainerBatchId"].ToString());  // client Id
                            model.StudentAssignment.ClientId = StdId;
                            model.StudentAssignment.Mode = dsList.Tables[0].Rows[0]["Mode"].ToString();  // client id
                            model.StudentAssignment.CName = dsList.Tables[0].Rows[0]["CName"].ToString();  // client id
                            model.StudentAssignment.searchkey = _ency_dnd_val;
                            model.StudentAssignment.abbre = dsList.Tables[0].Rows[0]["abbre"].ToString();


                            if (dsList.Tables[0].Rows[0]["IsTC"].ToString() == "1")
                            {
                                model.StudentAssignment.IsTC = true;
                            }
                            else
                            {
                                model.StudentAssignment.IsTC = false;
                            }

                            try
                            {
                                AssignmentId_For_LOG = dsList.Tables[0].Rows[0]["TrainerBatchId"].ToString();
                                model.StudentAssignment.StartDate = Convert.ToDateTime(dsList.Tables[0].Rows[0]["s_date"].ToString()).Date;
                                model.StudentAssignment.EndDate = Convert.ToDateTime(dsList.Tables[0].Rows[0]["e_date"].ToString()).Date;
                            }
                            catch
                            {
                            }
                            model.StudentAssignment.sno = 0;
                            model.pax = String.IsNullOrEmpty(dsList.Tables[0].Rows[0]["pax"].ToString()) ? 0 : int.Parse(dsList.Tables[0].Rows[0]["pax"].ToString());

                            if (dsList.Tables[0].Rows[0]["trainer_role_list"].ToString().Contains('4'))
                            {
                                model.IsAdditionalTrainer = true;
                            }
                            else
                            {
                                model.IsAdditionalTrainer = false;
                            }

                            if (dsList.Tables[0].Rows[0]["trainer_role_list"].ToString().Contains('2'))
                            {
                                model.IsTeachingAssistant = true;
                            }
                            else
                            {
                                model.IsTeachingAssistant = false;
                            }


                        }
                        #endregion
                    }
                    else
                    {
                        #region select assignment id
                        foreach (var vv in model.StudentAssignmentList)
                        {
                            if (DefaultId == vv.TrainerBatchId)
                            {
                                model.StudentAssignment.SequenceId = vv.SequenceId;
                                model.StudentAssignment.TrainerBatchId = vv.TrainerBatchId;
                                model.StudentAssignment.ClientId = StdId;
                                model.StudentAssignment.Mode = vv.Mode.ToString();
                                model.StudentAssignment.CName = vv.CName;  // client id
                                model.StudentAssignment.StartDate = vv.StartDate;
                                model.StudentAssignment.EndDate = vv.EndDate;
                                model.StudentAssignment.searchkey = vv.searchkey;
                                model.StudentAssignment.abbre = vv.abbre;

                                if (vv.IsTC == true)
                                {
                                    model.StudentAssignment.IsTC = true;
                                }
                                else
                                {
                                    model.StudentAssignment.IsTC = false;
                                }
                                try
                                {
                                    AssignmentId_For_LOG = dsList.Tables[0].Rows[0]["TrainerBatchId"].ToString();
                                }
                                catch
                                {
                                }

                                model.StudentAssignment.sno = vv.sno;
                                model.StudentAssignment.pax = vv.pax;
                                model.IsAdditionalTrainer = vv.IsAdditionalTrainer;
                                model.IsTeachingAssistant = vv.IsTeachingAssistant;

                                model.StudentAssignment.searchkey = vv.searchkey;
                            }
                        }
                        #endregion
                    }

                    model.StudentAssignment.StdEmail = Email;

                    #region dropdown code

                    List<SelectListItem> ObjItem = new List<SelectListItem>();
                    Dictionary<string, string> modeDetails = new Dictionary<string, string>();

                    for (int i = 0; i < dsList.Tables[0].Rows.Count; i++)
                    {
                        sequence_Id = int.Parse(dsList.Tables[0].Rows[i]["SequenceId"].ToString());

                        _ency_dnd_val = LET_Helper.EncryptString(dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + "|" + dsList.Tables[0].Rows[i]["Mode"].ToString() + "|" + dsList.Tables[0].Rows[i]["IsTC"].ToString() + "|" + i + "|" + UserLoginType + "|" + StdId + "|" + sequence_Id);

                        _ency_dnd_val = _ency_dnd_val + "_" + i + "_" + dsList.Tables[0].Rows[i]["IsTC"].ToString();

                        if (DefaultId == int.Parse(dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString().Trim()))
                        {
                            if (dsList.Tables[0].Rows[i]["IsTC"].ToString() == "True" || dsList.Tables[0].Rows[i]["IsTC"].ToString() == "1")
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ") - " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["StartDate"]).ToString("dd MMM yyyy") + " to " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["EndDate"]).ToString("dd MMM yyyy") + " - " + dsList.Tables[0].Rows[i]["abbre"].ToString(), Value = _ency_dnd_val, Selected = true });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                            else
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ")", Value = _ency_dnd_val, Selected = true });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                        }
                        else if (i == 0 && DefaultId == 0)
                        {
                            if (dsList.Tables[0].Rows[i]["IsTC"].ToString() == "True" || dsList.Tables[0].Rows[i]["IsTC"].ToString() == "1")
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ") - " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["StartDate"]).ToString("dd MMM yyyy") + " to " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["EndDate"]).ToString("dd MMM yyyy") + " - " + dsList.Tables[0].Rows[i]["abbre"].ToString(), Value = _ency_dnd_val, Selected = true });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                            else
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ")", Value = _ency_dnd_val, Selected = true });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                        }
                        else
                        {
                            if (dsList.Tables[0].Rows[i]["IsTC"].ToString() == "True" || dsList.Tables[0].Rows[i]["IsTC"].ToString() == "1")
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ") - " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["StartDate"]).ToString("dd MMM yyyy") + " to " + Convert.ToDateTime(dsList.Tables[0].Rows[i]["EndDate"]).ToString("dd MMM yyyy") + " - " + dsList.Tables[0].Rows[i]["abbre"].ToString(), Value = _ency_dnd_val, Selected = false });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                            else
                            {
                                ObjItem.Add(new SelectListItem { Text = dsList.Tables[0].Rows[i]["CName"].ToString() + " (" + dsList.Tables[0].Rows[i]["TrainerBatchId"].ToString() + ")", Value = _ency_dnd_val, Selected = false });
                                modeDetails.Add(_ency_dnd_val, dsList.Tables[0].Rows[i]["Mode"].ToString());
                            }
                        }
                    }

                    #endregion


                    #region login LOG

                    try
                    {
                        if (model.StudentAssignment.IsTC == true)
                        {
                            // insert LOG
                            LOG_COMMON(model.StudentAssignment.TrainerBatchId.ToString(), StdId.ToString(), model.StudentAssignment.CourseId.ToString(), model.StudentAssignment.SCID.ToString(), "LET-Webinar-TC", Email, pwd, "");
                        }
                        else
                        {
                            // insert LOG
                            LOG_COMMON(model.StudentAssignment.TrainerBatchId.ToString(), StdId.ToString(), model.StudentAssignment.CourseId.ToString(), model.StudentAssignment.SCID.ToString(), "Webinar", Email, pwd, "");
                        }
                    }
                    catch
                    {
                    }

                    #endregion

                    ViewBag.ListItem = ObjItem;
                    ViewBag.ModeDetails = modeDetails;
                    Session["StudentAssignmentList"] = model.StudentAssignmentList;

                    if (model.StudentAssignment.IsTC == true)
                    {
                        try
                        {

                            if (dsList.Tables.Count > 1)
                            {
                                ViewBag.tcTXT = dsList.Tables[1].Rows[0]["para"].ToString();
                            }
                            else
                            {
                                ViewBag.tcTXT = "";
                            }
                        }
                        catch (Exception ex)
                        {

                        }

                        return View("Index", model);
                    }
                    else
                    {

                        try
                        {
                            if (dsList.Tables.Count > 2)
                            {
                                ViewBag.News = dsList.Tables[2].Rows[0]["para"].ToString();
                            }
                            else
                            {
                                ViewBag.News = "";
                            }
                        }
                        catch (Exception ex)
                        {

                        }


                        return View("index", model);
                    }
                }
                else
                {
                    model.IsEnquiryLogin = false;
                    model.ClientId = StdId;
                    model.StudentAssignment = new StudentAssignmentModel();
                    model.StudentAssignment.TrainerBatchId = 0;  // client id
                    model.StudentAssignment.StdEmail = Email;

                    List<SelectListItem> ObjItem = new List<SelectListItem>();
                    ViewBag.ListItem = ObjItem;

                    #region login LOG
                    try
                    {
                        // insert LOG
                        LOG_COMMON("0", StdId.ToString(), "0", "0", "OTHER", CustomCookies.UserName.ToString(), CustomCookies.UserPassword.ToString(), "");
                    }
                    catch
                    {
                    }
                    #endregion

                    return View("index", model);
                }

            }
            catch (Exception ex)
            {
                model.error = "1";
                ExceptionMail("avishek.singh@koenig-solutions.com", "LET DD Exception", ex.Message.ToString() + "Index()");
                return Redirect("/student/index");
            }
        }

        private void LOG_COMMON(string assignmentId, string clientId, string courseId, string scid, string LoginType, string email, string password, string exceptionMsg)
        {
            try
            {
                // insert feeback from user
                try
                {
                    string IP = LET_Helper.GetIPAddress();
                    string browserDetail = LET_Helper.GetBrowserDetails();

                    DataTable dt = new DataTable();
                    string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con = new SqlConnection(constring);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "proc_LOG_Management";
                    cmd.Parameters.AddWithValue("@type", 7);
                    cmd.Parameters.AddWithValue("@clientid", clientId);
                    cmd.Parameters.AddWithValue("@assignmentId", assignmentId);
                    cmd.Parameters.AddWithValue("@courseId", courseId);
                    cmd.Parameters.AddWithValue("@scid", scid);
                    cmd.Parameters.AddWithValue("@TrackerType", "LOGIN");
                    cmd.Parameters.AddWithValue("@Activity", "LOGIN");
                    cmd.Parameters.AddWithValue("@LoginType", LoginType);
                    cmd.Parameters.AddWithValue("@mode", 0);
                    cmd.Parameters.AddWithValue("@remark", exceptionMsg + "UserName :" + email + "| Password :" + password);
                    cmd.Parameters.AddWithValue("@IP", IP);
                    cmd.Parameters.AddWithValue("@browserDetail", browserDetail);
                    cmd.Parameters.AddWithValue("@website", "LET");

                    cmd.CommandTimeout = 0;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(dt);
                    con.Close();

                    // select* from MST_STUDENTDETAILS where is_affliate_required = 1

                }
                catch (Exception ex)
                {
                    ExceptionMail("avishek.singh@koenig-solutions.com", "LET Login Error :level 2", "Invalid Login : " + email + " and " + password);
                    ModelState.AddModelError("", "Invalid login attempt.");
                }
            }
            catch
            {
            }

        }


        private void LOG_Student_Login(string assignmentId, string clientId, string courseId, string LoginType)
        {
            try
            {
                // insert feeback from user
                try
                {
                    DataTable dt = new DataTable();
                    string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con = new SqlConnection(constring);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "proc_LOG_Management";
                    cmd.Parameters.AddWithValue("@type", 2);
                    cmd.Parameters.AddWithValue("@assignmentId", assignmentId);
                    cmd.Parameters.AddWithValue("@clientid", clientId);
                    cmd.Parameters.AddWithValue("@courseId", courseId);
                    cmd.Parameters.AddWithValue("@LoginType", LoginType);

                    cmd.CommandTimeout = 0;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(dt);
                    con.Close();
                    // select* from MST_STUDENTDETAILS where is_affliate_required = 1
                }
                catch (Exception ex)
                {
                    ErrorEmail("avishek.singh@koenig-solutions.com", "avishek.singh@koenig-solutions.com", "Error in Feedback", "Error while inserting LOG ");
                }
            }
            catch
            {
            }
        }

        // for testing
        public ActionResult Index1(string Id)
        {
            StudentModel model = new StudentModel();

            try
            {
                bool IsEnquiryLogin = true;
                // SessionHelper _SessionHelper = new SessionHelper();
                int StdId = int.Parse(Id);

                // int.TryParse(_SessionHelper.UserId, out StdId);

                #region check UserType 1-Student , 2-Enquiry ,3 -TC (Training coordinator)

                //DataSet ds2 = new DataSet();
                //string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                //SqlConnection con2 = new SqlConnection(constring);
                //SqlCommand cmd2 = new SqlCommand();
                //cmd2.Connection = con2;
                //cmd2.CommandType = CommandType.StoredProcedure;
                //cmd2.CommandText = "app_generate_certificate";
                //cmd2.Parameters.AddWithValue("@stdid", StdId);
                //cmd2.CommandTimeout = 0;
                //SqlDataAdapter adp2 = new SqlDataAdapter(cmd2);
                //adp2.Fill(ds2);
                //con2.Close();

                #endregion

                // var Democodelist = UnitOfWork.KoenigDB.proc_get_student_assignmnet_web(StdId).FirstOrDefault();
                // var StudentAssignmentList = UnitOfWork.KoenigDB.Proc_Get_StudentAssignmen_Web(StdId).ToList();                          
                // get from azure -- non assignment 
                DataSet ds3 = new DataSet();
                string constring3 = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con3 = new SqlConnection(constring3);
                SqlCommand cmd3 = new SqlCommand();
                cmd3.Connection = con3;
                cmd3.CommandType = CommandType.StoredProcedure;
                cmd3.CommandText = "Proc_Get_StudentAssignmen_Web_V4_Azure"; // "Proc_Get_StudentAssignmen_Web_V6"; //
                cmd3.Parameters.AddWithValue("@type", 0);
                cmd3.Parameters.AddWithValue("@StudentId", StdId);
                cmd3.CommandTimeout = 0;
                SqlDataAdapter adp3 = new SqlDataAdapter(cmd3);
                adp3.Fill(ds3);
                con3.Close();

                // Assignment
                var StudentAssignmentList = UnitOfWork.KoenigDB.Proc_Get_StudentAssignmen_Web_V1(StdId, 0).ToList();

                // Mandatory field for index  
                // IsEnquiryLogin,ClientId,SCID,CourseId,TrainerBatchId,

                if (StudentAssignmentList.Count() > 0)
                {
                    IsEnquiryLogin = false;
                }

                if (ds3.Tables.Count > 0)
                {
                    if (ds3.Tables[0].Rows.Count > 0)
                    {
                        IsEnquiryLogin = false;
                    }
                }

                //if (StudentAssignmentList.Count() > 0 || ds3.Tables.Count > 0)
                if (IsEnquiryLogin == false)
                {
                    //update in 172  -- LIVE uncomment and upload
                    DataSet ds1 = new DataSet();
                    string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con1 = new SqlConnection(constring);
                    SqlCommand cmd1 = new SqlCommand();
                    cmd1.Connection = con1;
                    cmd1.CommandType = CommandType.StoredProcedure;
                    cmd1.CommandText = "app_generate_certificate";
                    cmd1.Parameters.AddWithValue("@stdid", StdId);
                    cmd1.CommandTimeout = 0;
                    SqlDataAdapter adp1 = new SqlDataAdapter(cmd1);
                    adp1.Fill(ds1);
                    con1.Close();

                    if (StudentAssignmentList.Count() > 0)
                    {
                        #region code1
                        model.StudentAssignmentList = StudentAssignmentList.Select(x => new StudentAssignmentModel
                        {
                            //ClientId = x.ClientId,
                            ClientId = StdId,
                            CName = x.CName,
                            EndDate = x.EndDate,
                            EndTime = x.EndTime,
                            ILOManagerEmail = x.ILOManagerEmail,
                            ILOManagerName = x.ILOManagerName,
                            ilo_manager_id = x.ilo_manager_id,
                            KoeFBTaken = x.KoeFBTaken,
                            StartDate = x.StartDate,
                            StartTime = x.StartTime,
                            StdEmail = x.StdEmail,
                            StdLoginId = x.StdLoginId,
                            StdName = x.StdName,
                            StdPwd = x.StdPwd,
                            TrainerBatchId = x.TrainerBatchId,
                            TrainerEmail = x.TrainerEmail,
                            TrainerName = x.TrainerName,
                            CWId = x.CWId,
                            CourseId = x.CId,
                            CoursePreRequisites = x.CoursePreRequisites,
                            DeliveryName = x.DeliveryName,
                            Mode = x.Mode,
                            //TimeZone = SelectHelper.GetStandardName(x.TimeZone),
                            TimeZone = x.TimeZone,
                            MittingLink = "",
                            // not required at this stage
                            //UnitOfWork.KoenigDB.ZoomAllocations.Where(y => y.AssignmentID == x.TrainerBatchId).Select(y => y.StudentUrl).AsQueryable().FirstOrDefault(),
                            IloWhatsApp = x.IloWhatsApp,
                            TrainerWhatAppNo = x.TrainerWhatAppNo,
                            SCID = x.SCId ?? 0,
                            CCEmail = x.CCEmail,
                            CCEName = x.CceName,
                            IsKoenigDc = Convert.ToBoolean(x.IsKoenigDc),
                            IsFeedbackGiven = Convert.ToBoolean(x.IsFeedbackGiven),
                            CceContactNumber = x.CceContactNumber,
                            is_affliate_required = x.is_affliate_required.GetValueOrDefault(),
                            TrainerEmpId = x.TrainerEmpId.GetValueOrDefault(),
                            ILORecordingList = null,
                            // not required at this stage
                            // UnitOfWork.KoenigDB.ILO_Recordings.Where(y => y.AssignmentId == x.TrainerBatchId && //
                            //y.IsActive == 1).Select(y => new ILORecordingModel
                            //{
                            //    AssignmentId = y.AssignmentId,
                            //    Date = y.Date,
                            //    ILO_Id = y.ILO_Id,
                            //    Sequence = y.Sequence,
                            //    URL = y.URL
                            //}).ToList()
                        }).ToList();  //.Where(x => x.StartDate.GetValueOrDefault().Date <= DateTime.Now.Date || x.EndDate.GetValueOrDefault().Date >= DateTime.Now.Date).FirstOrDefault();

                        #region LIVE - not required at this stage 09-06-2021

                        //var MapDetails = UnitOfWork.KoenigDB.proc_get_GoogleMap(StdId).FirstOrDefault();
                        //if (model.StudentAssignment != null)
                        //{
                        //    model.StudentDetial = GetStudentDetial(StdId);
                        //    model._dataTable = getTodayAssignmentTrainer(StdId);

                        //    //model.StudentAssignment.DMOCCode = Democodelist != null ? Democodelist.codes : string.Empty;

                        //    if (MapDetails != null)
                        //    {
                        //        if (!string.IsNullOrEmpty(MapDetails.Latitude))
                        //        {
                        //            if (MapDetails.LocationId == 6)
                        //            {

                        //                if (MapDetails.Longitude != "")
                        //                {
                        //                    var linkGoogleMap = "https://www.google.com/maps/?q=" + MapDetails.Latitude.ToString().Trim() + "," + MapDetails.Longitude.ToString().Trim();
                        //                    model.Map = "<a target='_blank' href='" + linkGoogleMap + "' >Google Map  </a>";

                        //                }
                        //                else
                        //                {
                        //                    var linkGoogleMap = "https://goo.gl/maps/JMkqTHnUgHReuYDf9";
                        //                    model.Map = "<a target='_blank' href='" + linkGoogleMap + "' >Google Map  </a>";
                        //                }
                        //            }
                        //            else if (MapDetails.LocationId == 74)
                        //            {

                        //                var linkGoogleMap = "https://goo.gl/maps/KG7xy4sEKTKdajDfA";
                        //                model.Map = "<a href='" + linkGoogleMap + "' >Google Map</a>";

                        //            }

                        //            else if (MapDetails.LocationId == 1)
                        //            {

                        //                var linkGoogleMap = "https://goo.gl/maps/5DUV3ScYtKRRXw3UA";
                        //                model.Map = "<a target='_blank' href='" + linkGoogleMap + "' >Google Map </a>";

                        //            }

                        //            else if (MapDetails.LocationId == 5)
                        //            {
                        //                if (MapDetails.idOfBuld == 11)
                        //                {

                        //                    var linkGoogleMap = "https://goo.gl/maps/jKNADHetLWt";
                        //                    model.Map = "<a target='_blank' href='" + linkGoogleMap + "' >Google Map  </a>";
                        //                }
                        //                else
                        //                {

                        //                    var linkGoogleMap = "https://maps.app.goo.gl/gLA6G5PNvnCGuR6AA";
                        //                    model.Map = "<a target='_blank' href='" + linkGoogleMap + "' >Google Map  </a>";
                        //                }
                        //            }
                        //        }
                        //    }
                        //    else
                        //    {
                        //        var linkGoogleMap = "https://maps.app.goo.gl/gLA6G5PNvnCGuR6AA";
                        //        model.Map = "<a target='_blank' href='" + linkGoogleMap + "' >Google Map  </a>";
                        //    }

                        //}
                        //if (model.StudentAssignment == null)
                        //{
                        //    model.StudentAssignment = new StudentAssignmentModel();
                        //    var linkGoogleMap = "https://maps.app.goo.gl/gLA6G5PNvnCGuR6AA";
                        //    model.Map = "<a target='_blank' href='" + linkGoogleMap + "' >Google Map  </a>";
                        //}

                        #endregion


                        if (ds3.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < ds3.Tables[0].Rows.Count; i++)
                            {
                                #region assign value
                                if (ds3.Tables[0].Rows[i]["Mode"].ToString() == "21")
                                {
                                    StudentAssignmentModel rec = new StudentAssignmentModel();
                                    rec.ClientId = StdId;
                                    rec.CName = ds3.Tables[0].Rows[i]["CName"].ToString();
                                    rec.EndDate = Convert.ToDateTime(ds3.Tables[0].Rows[i]["EndDate"].ToString());
                                    rec.EndTime = ds3.Tables[0].Rows[i]["EndTime"].ToString();
                                    rec.ILOManagerEmail = ds3.Tables[0].Rows[i]["ILOManagerEmail"].ToString();
                                    rec.ILOManagerName = ds3.Tables[0].Rows[i]["ILOManagerName"].ToString();
                                    rec.ilo_manager_id = !String.IsNullOrEmpty(ds3.Tables[0].Rows[i]["ilo_manager_id"].ToString()) ? int.Parse(ds3.Tables[0].Rows[i]["ilo_manager_id"].ToString()) : 0;
                                    rec.KoeFBTaken = ds3.Tables[0].Rows[i]["KoeFBTaken"].ToString();
                                    rec.StartDate = !String.IsNullOrEmpty(ds3.Tables[0].Rows[i]["StartDate"].ToString()) ? Convert.ToDateTime(ds3.Tables[0].Rows[i]["StartDate"].ToString()) : Convert.ToDateTime("1900-01-01");
                                    rec.StartTime = ds3.Tables[0].Rows[i]["StartTime"].ToString();
                                    rec.StdEmail = ds3.Tables[0].Rows[i]["StdEmail"].ToString();
                                    rec.StdLoginId = ds3.Tables[0].Rows[i]["StdLoginId"].ToString();
                                    rec.StdName = ds3.Tables[0].Rows[i]["StdName"].ToString();
                                    rec.StdPwd = ds3.Tables[0].Rows[i]["StdPwd"].ToString();
                                    rec.TrainerBatchId = !String.IsNullOrEmpty(ds3.Tables[0].Rows[i]["TrainerBatchId"].ToString()) ? int.Parse(ds3.Tables[0].Rows[i]["TrainerBatchId"].ToString()) : 0;
                                    rec.TrainerEmail = ds3.Tables[0].Rows[i]["TrainerEmail"].ToString();
                                    rec.TrainerName = ds3.Tables[0].Rows[i]["TrainerName"].ToString();
                                    rec.CWId = int.Parse(ds3.Tables[0].Rows[i]["CWId"].ToString());
                                    rec.CourseId = int.Parse(ds3.Tables[0].Rows[i]["CId"].ToString());
                                    rec.CoursePreRequisites = ds3.Tables[0].Rows[i]["CoursePreRequisites"].ToString();
                                    rec.DeliveryName = ds3.Tables[0].Rows[i]["DeliveryName"].ToString();
                                    rec.Mode = ds3.Tables[0].Rows[i]["Mode"].ToString();
                                    rec.TimeZone = ds3.Tables[0].Rows[i]["TimeZone"].ToString();
                                    rec.MittingLink = "";
                                    rec.IloWhatsApp = ds3.Tables[0].Rows[i]["IloWhatsApp"].ToString();
                                    rec.TrainerWhatAppNo = ds3.Tables[0].Rows[i]["TrainerWhatAppNo"].ToString();
                                    rec.SCID = Convert.ToInt32(ds3.Tables[0].Rows[i]["SCId"].ToString());
                                    rec.CCEmail = ds3.Tables[0].Rows[i]["CCEmail"].ToString();
                                    rec.CCEName = ds3.Tables[0].Rows[i]["CceName"].ToString();
                                    rec.IsKoenigDc = ds3.Tables[0].Rows[i]["IsKoenigDc"].ToString() == "1" ? true : false;    //true or false
                                    rec.IsFeedbackGiven = int.Parse(ds3.Tables[0].Rows[i]["IsFeedbackGiven"].ToString()) > 0 ? true : false;
                                    rec.CceContactNumber = !String.IsNullOrEmpty(ds3.Tables[0].Rows[i]["CceContactNumber"].ToString()) ? ds3.Tables[0].Rows[i]["CceContactNumber"].ToString() : "0";
                                    rec.is_affliate_required = ds3.Tables[0].Rows[i]["is_affliate_required"].ToString() == "False" ? false : true;
                                    rec.TrainerEmpId = !String.IsNullOrEmpty(ds3.Tables[0].Rows[i]["TrainerEmpId"].ToString()) ? int.Parse(ds3.Tables[0].Rows[i]["TrainerEmpId"].ToString().Trim()) : 0;
                                    rec.ILORecordingList = null;
                                    rec.isNonAssignmentScid = true;
                                    model.StudentAssignmentList.Add(rec);
                                }
                                #endregion
                            }
                        }

                        #endregion

                    }
                    else if (ds3.Tables[0].Rows.Count > 0)
                    {
                        #region code 2

                        model.StudentAssignmentList = new List<StudentAssignmentModel>();
                        for (int i = 0; i < ds3.Tables[0].Rows.Count; i++)
                        {
                            #region assign value
                            if (ds3.Tables[0].Rows[i]["Mode"].ToString() == "21")
                            {
                                StudentAssignmentModel rec = new StudentAssignmentModel();
                                rec.ClientId = StdId;
                                rec.CName = ds3.Tables[0].Rows[i]["CName"].ToString();
                                rec.EndDate = Convert.ToDateTime(ds3.Tables[0].Rows[i]["EndDate"].ToString());
                                rec.EndTime = ds3.Tables[0].Rows[i]["EndTime"].ToString();
                                rec.ILOManagerEmail = ds3.Tables[0].Rows[i]["ILOManagerEmail"].ToString();
                                rec.ILOManagerName = ds3.Tables[0].Rows[i]["ILOManagerName"].ToString();
                                rec.ilo_manager_id = !String.IsNullOrEmpty(ds3.Tables[0].Rows[i]["ilo_manager_id"].ToString()) ? int.Parse(ds3.Tables[0].Rows[i]["ilo_manager_id"].ToString()) : 0;
                                rec.KoeFBTaken = ds3.Tables[0].Rows[i]["KoeFBTaken"].ToString();
                                rec.StartDate = !String.IsNullOrEmpty(ds3.Tables[0].Rows[i]["StartDate"].ToString()) ? Convert.ToDateTime(ds3.Tables[0].Rows[i]["StartDate"].ToString()) : Convert.ToDateTime("1900-01-01");
                                rec.StartTime = ds3.Tables[0].Rows[i]["StartTime"].ToString();
                                rec.StdEmail = ds3.Tables[0].Rows[i]["StdEmail"].ToString();
                                rec.StdLoginId = ds3.Tables[0].Rows[i]["StdLoginId"].ToString();
                                rec.StdName = ds3.Tables[0].Rows[i]["StdName"].ToString();
                                rec.StdPwd = ds3.Tables[0].Rows[i]["StdPwd"].ToString();
                                rec.TrainerBatchId = !String.IsNullOrEmpty(ds3.Tables[0].Rows[i]["TrainerBatchId"].ToString()) ? int.Parse(ds3.Tables[0].Rows[i]["TrainerBatchId"].ToString()) : 0;
                                rec.TrainerEmail = ds3.Tables[0].Rows[i]["TrainerEmail"].ToString();
                                rec.TrainerName = ds3.Tables[0].Rows[i]["TrainerName"].ToString();
                                rec.CWId = int.Parse(ds3.Tables[0].Rows[i]["CWId"].ToString());
                                rec.CourseId = int.Parse(ds3.Tables[0].Rows[i]["CId"].ToString());
                                rec.CoursePreRequisites = ds3.Tables[0].Rows[i]["CoursePreRequisites"].ToString();
                                rec.DeliveryName = ds3.Tables[0].Rows[i]["DeliveryName"].ToString();
                                rec.Mode = ds3.Tables[0].Rows[i]["Mode"].ToString();
                                rec.TimeZone = ds3.Tables[0].Rows[i]["TimeZone"].ToString();
                                rec.MittingLink = "";
                                rec.IloWhatsApp = ds3.Tables[0].Rows[i]["IloWhatsApp"].ToString();
                                rec.TrainerWhatAppNo = ds3.Tables[0].Rows[i]["TrainerWhatAppNo"].ToString();
                                rec.SCID = Convert.ToInt32(ds3.Tables[0].Rows[i]["SCId"].ToString());
                                rec.CCEmail = ds3.Tables[0].Rows[i]["CCEmail"].ToString();
                                rec.CCEName = ds3.Tables[0].Rows[i]["CceName"].ToString();
                                rec.IsKoenigDc = ds3.Tables[0].Rows[i]["IsKoenigDc"].ToString() == "1" ? true : false;    //true or false
                                rec.IsFeedbackGiven = int.Parse(ds3.Tables[0].Rows[i]["IsFeedbackGiven"].ToString()) > 0 ? true : false;
                                rec.CceContactNumber = !String.IsNullOrEmpty(ds3.Tables[0].Rows[i]["CceContactNumber"].ToString()) ? ds3.Tables[0].Rows[i]["CceContactNumber"].ToString() : "0";
                                rec.is_affliate_required = ds3.Tables[0].Rows[i]["is_affliate_required"].ToString() == "False" ? false : true;
                                rec.TrainerEmpId = !String.IsNullOrEmpty(ds3.Tables[0].Rows[i]["TrainerEmpId"].ToString()) ? int.Parse(ds3.Tables[0].Rows[i]["TrainerEmpId"].ToString().Trim()) : 0;
                                rec.ILORecordingList = null;
                                rec.isNonAssignmentScid = true;
                                model.StudentAssignmentList.Add(rec);
                            }
                            #endregion
                        }
                        #endregion
                    }

                    if (model != null)
                    {
                        if (model.StudentAssignmentList != null)
                        {
                            model.StudentAssignmentList.OrderByDescending(x => x.StartDate);

                            StudentAssignmentModel rec1 = new StudentAssignmentModel();
                            rec1.ClientId = StdId;
                            rec1.CName = model.StudentAssignmentList[0].CName;
                            rec1.EndDate = model.StudentAssignmentList[0].EndDate;
                            rec1.EndTime = model.StudentAssignmentList[0].EndTime;
                            rec1.ILOManagerEmail = model.StudentAssignmentList[0].ILOManagerEmail;
                            rec1.ILOManagerName = model.StudentAssignmentList[0].ILOManagerName;
                            rec1.ilo_manager_id = model.StudentAssignmentList[0].ilo_manager_id;
                            rec1.KoeFBTaken = model.StudentAssignmentList[0].KoeFBTaken;
                            rec1.StartDate = model.StudentAssignmentList[0].StartDate;
                            rec1.StartTime = model.StudentAssignmentList[0].StartTime;
                            rec1.StdEmail = model.StudentAssignmentList[0].StdEmail;
                            rec1.StdLoginId = model.StudentAssignmentList[0].StdLoginId;
                            rec1.StdName = model.StudentAssignmentList[0].StdName;
                            rec1.StdPwd = model.StudentAssignmentList[0].StdPwd;
                            rec1.TrainerBatchId = model.StudentAssignmentList[0].TrainerBatchId;
                            rec1.TrainerEmail = model.StudentAssignmentList[0].TrainerEmail;
                            rec1.TrainerName = model.StudentAssignmentList[0].TrainerName;
                            rec1.CWId = model.StudentAssignmentList[0].CWId;
                            rec1.CourseId = model.StudentAssignmentList[0].CourseId;
                            rec1.CoursePreRequisites = model.StudentAssignmentList[0].CoursePreRequisites;
                            rec1.DeliveryName = model.StudentAssignmentList[0].DeliveryName;
                            rec1.Mode = model.StudentAssignmentList[0].Mode;
                            rec1.TimeZone = model.StudentAssignmentList[0].TimeZone;
                            rec1.MittingLink = "";
                            rec1.IloWhatsApp = model.StudentAssignmentList[0].IloWhatsApp;
                            rec1.TrainerWhatAppNo = model.StudentAssignmentList[0].TrainerWhatAppNo;
                            rec1.SCID = model.StudentAssignmentList[0].SCID;
                            rec1.CCEmail = model.StudentAssignmentList[0].CCEmail;
                            rec1.CCEName = model.StudentAssignmentList[0].CCEName;
                            rec1.IsKoenigDc = model.StudentAssignmentList[0].IsKoenigDc;
                            rec1.IsFeedbackGiven = model.StudentAssignmentList[0].IsFeedbackGiven;
                            rec1.CceContactNumber = model.StudentAssignmentList[0].CceContactNumber;
                            rec1.is_affliate_required = model.StudentAssignmentList[0].is_affliate_required;
                            rec1.TrainerEmpId = model.StudentAssignmentList[0].TrainerEmpId;
                            rec1.ILORecordingList = null;

                            model.StudentAssignment = new StudentAssignmentModel();
                            model.StudentAssignment = rec1;

                            if (model.StudentAssignmentList.Count() > 0)
                            {
                                List<SelectListItem> ObjItem = new List<SelectListItem>();

                                for (int i = 0; i < model.StudentAssignmentList.Count(); i++)
                                {
                                    if (model.StudentAssignment.TrainerBatchId == model.StudentAssignmentList[i].TrainerBatchId)
                                    {
                                        ObjItem.Add(new SelectListItem { Text = model.StudentAssignmentList[i].CName.ToString(), Value = model.StudentAssignmentList[i].TrainerBatchId.ToString() + "|" + model.StudentAssignmentList[i].Mode, Selected = true });
                                    }
                                    else
                                    {
                                        ObjItem.Add(new SelectListItem { Text = model.StudentAssignmentList[i].CName.ToString(), Value = model.StudentAssignmentList[i].TrainerBatchId.ToString() + "|" + model.StudentAssignmentList[i].Mode });
                                    }
                                }
                                ViewBag.ListItem = ObjItem;
                            }
                        }
                    }
                    else
                    {
                        List<SelectListItem> ObjItem = new List<SelectListItem>();
                        ViewBag.ListItem = ObjItem;
                    }
                    model.error = "0";
                    model.IsEnquiryLogin = false;
                    model.ClientId = StdId;
                }
                else
                {
                    model.IsEnquiryLogin = true;
                    model.ClientId = StdId;

                    model.StudentAssignment = new StudentAssignmentModel();
                    model.StudentAssignment.TrainerBatchId = StdId;  // client id
                    model.StudentAssignment.StdEmail = "";
                }
            }
            catch (Exception ex)
            {
                model.error = "1";
                ExceptionMail("avishek.singh@koenig-solutions.com", "LET DD Exception", ex.Message.ToString() + "Index()");
            }
            return View(model);
        }

        public string GetStudentDetial(int Stdid)
        {
            DataTable dt = new DataTable();
            dt = getTodayAssignmentTrainer(Stdid);
            string stdetisl = string.Empty;

            if (dt.Rows.Count > 0)
            {
                int i;
                for (i = 0; i < dt.Rows.Count; i++)
                {
                    string whatapmsg = string.Empty;
                    string s = string.Empty;
                    string[] mailContent = new string[8];

                    //if (string.IsNullOrEmpty(dt.Rows[i]["whatsapp"].ToString()))
                    //    whatapmsg = string.Empty;
                    //else
                    //    whatapmsg = ", Whatsapp No: " + dt.Rows[i]["whatsapp"].ToString();

                    DateTime stTime = Convert.ToDateTime(dt.Rows[i]["stTime"].ToString());
                    DateTime endTime = Convert.ToDateTime(dt.Rows[i]["edTime"].ToString());
                    TimeSpan t = endTime - stTime;
                    if (Convert.ToInt32(dt.Rows[i]["NoOfDaysCourse"].ToString()) > 4)
                    {
                        if (Convert.ToInt32(t.Hours) == 4)
                        {
                            try
                            {

                                s = s + "<div>";
                                s = s + "";

                                //s = s + "I am happy to inform you that " + System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[i]["ILOManagerName"].ToString()) + " (" + dt.Rows[i]["ILOManagerEmail"].ToString() + whatapmsg + ") will be the manager for the ILO session starting on " + Convert.ToDateTime(dt.Rows[i]["SDate"].ToString()).ToString("dd-MMM-yyyy") + ".";
                                //s = s + "<br /> During the ILO session there can be need for support beyond what the trainer can offer.  " + System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[i]["ILOManagerName"].ToString()) + " will be there to help you in this regard.";

                                //if (dt.Rows[i]["isilodoubleduration"].ToString().ToLower().Equals("true"))
                                //{

                                //    s = s + "<br /><br /> You have registered for 4-hour instrutor-led-online class. As per our past experiences, the course covergae in a 4-hours per day format is almost the same as for 8-hours.Currently the duration of your class is " + dt.Rows[i]["NoOfDaysCourse"].ToString() + " days. Will you like to save few days?";
                                //}

                                s = s + "<br><br /> For your upcoming training, here are a few suggestions : <br />";
                                s = s + "<br /><ol>";
                                s = s + "<li> Report issues (if any). </li>";
                                s = s + "<li> Book your exam on 2nd day </li>";
                                s = s + "<li> Attempt daily tests given by the trainer. </li>";
                                s = s + "<li> Mark your attendance via app. </li>";
                                s = s + "</ol>";

                                s = s + "<br /> Your success is our success. All Koenig resources will be made available to you to help you succeed.";
                                //s = s + "<br><br> We strongly recommend that you download the Koenig App. Using this you can: <br>";
                                //s = s + "<ol>";
                                //s = s + "<li>Take daily Qubits tests </li>";
                                //s = s + "<li>Contact CCE/trainer</li>";
                                //s = s + "<li>Check schedule of training</li>";
                                //s = s + "<li>Book Exams</li>";
                                //s = s + "<li>Download participation certificate</li>";
                                //s = s + "<li>Mark attendance</li>";
                                //s = s + "<li>Submit feedback</li>";
                                //s = s + "</ol>";
                                //s = s + "Download Koenig app using below links : <br>";
                                //s = s + "For (ios) = <a href='https://itunes.apple.com/us/app/koenig/id1437090598?ls=1&mt=8'>https://itunes.apple.com/us/app/koenig/id1437090598?ls=1&mt=8</a> <br>  For (android): <a href='https://play.google.com/store/apps/details?id=com.koenigapp_react&pcampaignid=pcampaignidMKT-Other-global-all-co-prtnr-py-PartBadge-Mar2515-1'><img alt='Get it on Google Play' src='https://play.google.com/intl/en_us/badges/static/images/badges/en_badge_web_generic.png' /></a> <br><br>";

                                if (dt.Rows[i]["StdLoginId"].ToString() != string.Empty && dt.Rows[i]["StdPwd"].ToString() != string.Empty)
                                {
                                    s = s + "Your login credentials are below: <br>";
                                    s = s + "Login Id  : " + dt.Rows[i]["StdLoginId"].ToString() + "<br>";
                                    s = s + "Password  : " + dt.Rows[i]["StdPwd"].ToString() + "<br>";
                                }
                                else
                                {
                                    string id = dt.Rows[i]["StdEmail"].ToString();
                                    string s1 = string.Empty;
                                    Random rand = new Random();
                                    for (int ii = 1; ii <= 10; ii++)
                                    {
                                        s1 = dt.Rows[i]["StdName"].ToString();
                                        DateTime now = DateTime.Now;
                                       // s1 = s1 + Convert.ToString(now).Substring(0, 2) + rand.Next(10, 100) + "ko";
                                    }

                                    int stdid = Convert.ToInt32(dt.Rows[i]["ClientId"].ToString());

                                    int d = GetData12(id, s1, stdid);
                                    if (d > 0)
                                    {
                                        s = s + " Your login credentials are below: <br>";
                                        s = s + "Login Id  : " + id + "<br>";
                                        s = s + "Password  : " + s1 + "<br>";
                                    }
                                }
                                //s = s + "<br>";

                                //s = s + "<br>Looking forward to a great learning session for you.";
                                //s = s + "<br> Regards <br> ";
                                //s = s + "<p style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; color:#0089d0;'>Koenig Solutions Pvt. Ltd.</p>";
                                //s = s + "<p style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; color:#0089d0;'>Web: <a href='http://www.koenig-solutions.com'>www.koenig-solutions.com</a></p>";


                            }
                            catch (Exception ex)
                            {
                                throw ex;
                            }
                        }
                        else if (Convert.ToInt32(t.Hours) == 8)
                        {
                            try
                            {

                                s = s + "<div>";
                                s = s + "";

                                // s = s + "Dear " + System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[i]["clientname"].ToString()) + ",  <br><br>";

                                //s = s + "I am happy to inform you that " + System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[i]["ILOManagerName"].ToString()) + " (" + dt.Rows[i]["ILOManagerEmail"].ToString() + whatapmsg + ") will be the manager for the ILO session starting on " + Convert.ToDateTime(dt.Rows[i]["SDate"].ToString()).ToString("dd-MMM-yyyy") + ".";
                                //s = s + "<br> During the ILO session there can be need for support beyond what the trainer can offer.  " + System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[i]["ILOManagerName"].ToString()) + " will be there to help you in this regard.";


                                if ((dt.Rows[i]["noofparticipants"].ToString().Equals("1")) && (dt.Rows[i]["Track"].ToString().ToLower().Equals("group training")))
                                {
                                    s = s + "<br><br> I have  good news for you. Your training on " + dt.Rows[i]["CName"].ToString() + " will be 1-on-1. ";

                                    s = s + "1-on-1 allows a faster pace of training. If you wish, we can cover the contents of 5 days in of 3/4 days. Are you interested in this option? ";
                                }

                                s = s + "<br><br> For your upcoming training, here are a few suggestions : <br>";
                                s = s + "<br><ol>";
                                s = s + "<li> Report issues (if any). </li>";
                                s = s + "<li> Book your exam on 2nd day </li>";
                                s = s + "<li> Attempt daily tests given by the trainer. </li>";
                                s = s + "<li> Mark your attendance via app. </li>";
                                s = s + "</ol>";

                                s = s + "<br> Your success is our success. All Koenig resources will be made available to you to help you succeed.";
                                //s = s + "<br><br> We strongly recommend that you download the Koenig App. Using this you can: <br>";
                                //s = s + "<ol>";
                                //s = s + "<li>Take daily Qubits tests </li>";
                                //s = s + "<li>Contact CCE/trainer</li>";
                                //s = s + "<li>Check schedule of training</li>";
                                //s = s + "<li>Books Exams</li>";
                                //s = s + "<li>Download participation certificate</li>";
                                //s = s + "<li>Mark attendance</li>";
                                //s = s + "<li>Submit feedback</li>";
                                //s = s + "</ol>";
                                //s = s + "Download Koenig app using below links : <br>";
                                //s = s + "For (ios) = <a href='https://itunes.apple.com/us/app/koenig/id1437090598?ls=1&mt=8'>https://itunes.apple.com/us/app/koenig/id1437090598?ls=1&mt=8</a> <br>  For (android) :<a href='https://play.google.com/store/apps/details?id=com.koenigapp_react&pcampaignid=pcampaignidMKT-Other-global-all-co-prtnr-py-PartBadge-Mar2515-1'><img alt='Get it on Google Play' src='https://play.google.com/intl/en_us/badges/static/images/badges/en_badge_web_generic.png' /></a> <br><br>";

                                if (dt.Rows[i]["StdLoginId"].ToString() != string.Empty && dt.Rows[i]["StdPwd"].ToString() != string.Empty)
                                {
                                    s = s + "Your login credentials are below: <br>";
                                    s = s + "Login Id  : " + dt.Rows[i]["StdLoginId"].ToString() + "<br>";
                                    s = s + "Password  : " + dt.Rows[i]["StdPwd"].ToString() + "<br>";
                                }
                                else
                                {
                                    string id = dt.Rows[i]["StdEmail"].ToString();
                                    string s1 = string.Empty;
                                    Random rand = new Random();
                                    for (int ii = 1; ii <= 10; ii++)
                                    {
                                        s1 = dt.Rows[i]["StdName"].ToString().Substring(0, 5);
                                        DateTime now = DateTime.Now;
                                        s1 = s1 + Convert.ToString(now).Substring(0, 2) + rand.Next(10, 100) + "ko";
                                    }

                                    int stdid = Convert.ToInt32(dt.Rows[i]["ClientId"].ToString());

                                    int d = GetData12(id, s1, stdid);
                                    if (d > 0)
                                    {
                                        s = s + " Your login credentials are below: <br>";
                                        s = s + "Login Id  : " + id + "<br>";
                                        s = s + "Password  : " + s1 + "<br>";
                                    }
                                }
                                //s = s + "<br>";

                                //s = s + "<br>Looking forward to a great learning session for you.";
                                //s = s + "<br> Regards <br> ";
                                //s = s + "<p style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; color:#0089d0;'>Koenig Solutions Pvt. Ltd.</p>";
                                //s = s + "<p style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; color:#0089d0;'>Web: <a href='http://www.koenig-solutions.com'>www.koenig-solutions.com</a></p>";

                            }
                            catch (Exception ex)
                            {
                                throw ex;
                            }
                        }
                    }
                    else
                    {
                        try
                        {

                            s = s + "<div>";
                            s = s + "";

                            // s = s + "Dear " + System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[i]["clientname"].ToString().ToLower()) + ",<br><br>";

                            //s = s + "I am happy to inform you that " + System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[i]["ILOManagerName"].ToString()) + " (" + dt.Rows[i]["ILOManagerEmail"].ToString() + whatapmsg + ") will be the manager for the ILO session starting on " + Convert.ToDateTime(dt.Rows[i]["SDate"].ToString()).ToString("dd-MMM-yyyy") + ".";
                            //s = s + "<br> During the ILO session there can be need for support beyond what the trainer can offer.  " + System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dt.Rows[i]["ILOManagerName"].ToString()) + " will be there to help you in this regard.";


                            s = s + "<br><br> For your upcoming training, here are a few suggestions : <br>";
                            s = s + "<br><ol>";
                            s = s + "<li> Report issues (if any). </li>";
                            s = s + "<li> Book your exam on 2nd day </li>";
                            s = s + "<li> Attempt daily tests given by the trainer. </li>";
                            s = s + "<li> Mark your attendance via app. </li>";
                            s = s + "</ol>";

                            s = s + "<br> Your success is our success. All Koenig resources will be made available to you to help you succeed.";
                            //s = s + "<br><br> We strongly recommend that you download the Koenig App. Using this you can: <br>";
                            //s = s + "<ol>";
                            //s = s + "<li>Take daily Qubits tests </li>";
                            //s = s + "<li>Contact CCE/trainer</li>";
                            //s = s + "<li>Check schedule of training</li>";
                            //s = s + "<li>Book Exams</li>";
                            //s = s + "<li>Download participation certificate</li>";
                            //s = s + "<li>Mark attendance</li>";
                            //s = s + "<li>Submit feedback</li>";
                            //s = s + "</ol>";
                            //s = s + "Download Koenig app using below links : <br>";
                            //s = s + "For (ios) = <a href='https://itunes.apple.com/us/app/koenig/id1437090598?ls=1&mt=8'>https://itunes.apple.com/us/app/koenig/id1437090598?ls=1&mt=8</a> <br>  For (android) : <a href='https://play.google.com/store/apps/details?id=com.koenigapp_react&pcampaignid=pcampaignidMKT-Other-global-all-co-prtnr-py-PartBadge-Mar2515-1'><img alt='Get it on Google Play' src='https://play.google.com/intl/en_us/badges/static/images/badges/en_badge_web_generic.png' /></a> <br><br>";

                            if (dt.Rows[i]["StdLoginId"].ToString() != string.Empty && dt.Rows[i]["StdPwd"].ToString() != string.Empty)
                            {
                                s = s + "Your login credentials are below: <br>";
                                s = s + "Login Id  : " + dt.Rows[i]["StdLoginId"].ToString() + "<br>";
                                s = s + "Password  : " + dt.Rows[i]["StdPwd"].ToString() + "<br>";
                            }
                            else
                            {
                                string id = dt.Rows[i]["StdEmail"].ToString();
                                string s1 = string.Empty;
                                Random rand = new Random();
                                for (int ii = 0; ii <= 10; ii++)
                                {
                                    s1 = dt.Rows[i]["StdName"].ToString().Substring(0, 4);
                                    DateTime now = DateTime.Now;
                                    s1 = s1 + Convert.ToString(now).Substring(0, 2) + rand.Next(10, 100) + "ko";
                                }

                                int stdid = Convert.ToInt32(dt.Rows[i]["ClientId"].ToString());

                                int d = GetData12(id, s1, stdid);
                                if (d > 0)
                                {
                                    s = s + " Your login credentials are below: <br>";
                                    s = s + "Login Id  : " + id + "<br>";
                                    s = s + "Password  : " + s1 + "<br>";
                                }
                            }
                            //s = s + "<br>";

                            //s = s + "<br>Looking forward to a great learning session for you.";
                            //s = s + "<br> Regards <br> ";
                            //s = s + "<p style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; color:#0089d0;'>Koenig Solutions Pvt. Ltd.</p>";
                            //s = s + "<p style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; color:#0089d0;'>Web: <a href='http://www.koenig-solutions.com'>www.koenig-solutions.com</a></p>";


                        }
                        catch (Exception ex)
                        {
                            throw ex;
                        }
                    }

                    stdetisl = s.ToString() + "</div>";

                }
            }
            return stdetisl;
        }

        public DataTable getTodayAssignmentTrainer(int Stid)
        {
            string procName = "sp_someSuggestionForYouILO_Web";
            DataTable dt = new DataTable();

            var connectionString = UnitOfWork.KoenigDB.Database.Connection.ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandTimeout = 0;
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = procName;
                    cmd.Parameters.AddWithValue("@type", 2);
                    cmd.Parameters.AddWithValue("@Stdid", Stid);
                    con.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                    con.Close();
                }
            }

            return dt;
        }

        public int GetData12(string id, string pass, int stdid)
        {
            try
            {
                var connectionString = UnitOfWork.KoenigDB.Database.Connection.ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        DataTable ds = new DataTable();
                        cmd.Connection = con;

                        cmd.CommandText = "sp_SomeSuggestionForTraining";
                        cmd.Parameters.AddWithValue("@type", 2);
                        cmd.Parameters.AddWithValue("@stdloginid", id);
                        cmd.Parameters.AddWithValue("@stdpassword", pass);
                        cmd.Parameters.AddWithValue("@stdid", stdid);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 0;
                        con.Open();
                        int y = cmd.ExecuteNonQuery();
                        if (y > 0)
                        {
                            return 1;

                        }
                        else
                        {
                            return 0;
                        }

                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public bool CheckExamIncluded(int CourseId)
        {
            clsEntityModel clsEntityModel = new clsEntityModel();
            if (clsEntityModel.GetAutoFAQExam(CourseId).Any())
            {
                return true;
            }
            return false;
        }

        public JsonResult SendLabRequest()
        {
            //SessionHelper _SessionHelper = new SessionHelper();
            string msg = "";
            //  int StdId = 0;
            // int.TryParse(_SessionHelper.UserId, out StdId);

            int StdId = Convert.ToInt32(Request.Form["lab-stdid"]);


            var model = UnitOfWork.KoenigDB.Proc_Get_StudentAssignmen_Web(StdId).Where(x => Convert.ToDateTime(x.EndDate).ToString("dd MMM yyy") == Convert.ToDateTime(DateTime.Now).ToString("dd MMM yyyy")).Select(x => new StudentAssignmentModel
            {
                ClientId = x.ClientId,
                CName = x.CName,
                EndDate = x.EndDate,
                EndTime = x.EndTime,
                ILOManagerEmail = x.ILOManagerEmail,
                ILOManagerName = x.ILOManagerName,
                ilo_manager_id = x.ilo_manager_id,
                KoeFBTaken = x.KoeFBTaken,
                StartDate = x.StartDate,
                StartTime = x.StartTime,
                StdEmail = x.StdEmail,
                StdLoginId = x.StdLoginId,
                StdName = x.StdName,
                StdPwd = x.StdPwd,
                TrainerBatchId = x.TrainerBatchId,
                TrainerEmail = x.TrainerEmail,
                TrainerName = x.TrainerName,
                CWId = x.CWId,
                CourseId = x.CId,
                CoursePreRequisites = x.CoursePreRequisites,
                DeliveryName = x.DeliveryName,
                Mode = x.Mode,
                CCEmail = x.CCEmail,
                CCEName = x.CceName,
                TrainerEmpId = x.TrainerEmpId ?? 0,
                QuoteId = x.QuoteId ?? 0
            }).FirstOrDefault();

            string extendLabdayTill = Request.Form["datepicker_Lab"];
            string courseEndDate_Y = Request.Form["lab-enddate-Y"];
            string courseEndDate_M = Request.Form["lab-enddate-M"];
            string courseEndDate_D = Request.Form["lab-enddate-D"];

            int days = 0;
            if (String.IsNullOrEmpty(extendLabdayTill.Trim()))
            {
                // invalid date
                msg = "Date Required !!!!";
            }
            else
            {
                int flag = 0;
                if (extendLabdayTill.Contains('/'))
                {
                    string[] strDate = extendLabdayTill.Split('/');
                    DateTime dt = new DateTime(int.Parse(strDate[2].ToString()), int.Parse(strDate[0].ToString()), int.Parse(strDate[1].ToString()));
                    DateTime endDt = new DateTime(int.Parse(courseEndDate_Y), int.Parse(courseEndDate_M), int.Parse(courseEndDate_D));
                    days = (dt - endDt).Days;
                    flag = 1;
                }

                if (model != null && flag == 1)
                {
                    //string extendLabday = Request.Form["extendLabday"];                
                    int extendLabday = days;
                    //int.TryParse(extendLabday, out _extendLabday);               
                    msg = ExtendLab(model.TrainerBatchId, StdId, Convert.ToInt32(model.QuoteId), model.CourseId, model.TrainerEmpId, model.EndDate.GetValueOrDefault().ToString("MM/dd/yyyy"), Convert.ToInt32(extendLabday), "mohammad.muqtada@koenig-solutions.com", "mohammad.muqtada@koenig-solutions.com");
                    //msg = "Success";  // TEST
                }
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public string ExtendLab(int a_id, int stdid, int QuoteId, int CourseId, int EmpId, string a_EndDate, int a_extends, string TrainerEmail, string CCE_Email)
        {
            var result = "Oops! Some error occured";
            try
            {
                //var status = UnitOfWork.KoenigDB.sp_extendLab(stdid, CourseId, QuoteId, a_EndDate, a_extends, EmpId, a_id).Select(x => new { x.Result, x.Name, x.Email, x.Course, x.From, x.To }).FirstOrDefault();

                string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                DataTable dt = new DataTable();
                //string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_extendLab";
                cmd.Parameters.AddWithValue("@ClientID", stdid);
                cmd.Parameters.AddWithValue("@CourseId", CourseId);
                cmd.Parameters.AddWithValue("@QuotationId", QuoteId);
                cmd.Parameters.AddWithValue("@FromDate", a_EndDate);
                cmd.Parameters.AddWithValue("@ExtendDays", a_extends);
                cmd.Parameters.AddWithValue("@EmployeeId", EmpId);
                cmd.Parameters.AddWithValue("@AssignmentId", a_id);

                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(dt);
                con.Close();

                if (dt.Rows.Count > 0)
                {
                    //string C_T_Dc_MailBody = "<p>Hi,</p><br/><p>Below is lab extention request details:</p><p><table border='1'><tr><th>Name</th><th>Email</th><th>Course</th><th>From</th><th>To</th></tr><tr><td>" +  dt.Rows[0]["Name"].ToString() + "</td><td>" + dt.Rows[0]["Email"].ToString()  + "</td><td>" + dt.Rows[0]["Course"].ToString()  + "</td><td>" + dt.Rows[0]["From"].ToString()  + "</td><td>" + dt.Rows[0]["To"].ToString() + "</td></tr></table></p><br/><p>Thanks.</p>";

                    //SendMail_ForLabExtention("Lab Extention Request.", "info@koenig-solutions.com", (TrainerEmail + ";" + CCE_Email + ";dc@koenig-solutions.com;"), C_T_Dc_MailBody);

                    string StdMailBody = "<p>Dear " + (dt.Rows[0]["Name"].ToString() != "" ? dt.Rows[0]["Name"].ToString() : "Student") + ",</p><br/><p>Your lab is extended for '" + dt.Rows[0]["Course"].ToString() + "' from " + dt.Rows[0]["From"].ToString() + " to " + dt.Rows[0]["To"].ToString() + ".</p><br/><p>Thanks.</p><br/>";
                    SendMail_ForLabExtention("Lab Extended.", "info@koenig-solutions.com", dt.Rows[0]["Email"].ToString(), StdMailBody);

                    result = "Lab extended successfully.";
                }


                //if (status.Result == "Success")
                //{
                //    string C_T_Dc_MailBody = "<p>Hi,</p><br/><p>Below is lab extention request details:</p><p><table border='1'><tr><th>Name</th><th>Email</th><th>Course</th><th>From</th><th>To</th></tr><tr><td>" + status.Name.ToString() + "</td><td>" + status.Email.ToString() + "</td><td>" + status.Course.ToString() + "</td><td>" + status.From.ToString() + "</td><td>" + status.To.ToString() + "</td></tr></table></p><br/><p>Thanks.</p>";

                //    SendMail_ForLabExtention("Lab Extention Request.", "info@koenig-solutions.com", (TrainerEmail + ";" + CCE_Email + ";dc@koenig-solutions.com;"), C_T_Dc_MailBody);

                //    string StdMailBody = "<p>Dear " + (status.Name.ToString() != "" ? status.Name.ToString() : "Student") + ",</p><br/><p>Your lab extended for '" + status.Course.ToString() + "' from " + status.From.ToString() + " to " + status.To.ToString() + ".</p><br/><p>Thanks.</p>";
                //    SendMail_ForLabExtention("Lab Extended.", "info@koenig-solutions.com", status.Email.ToString(), StdMailBody);

                //    result = "Lab extended successfully.";
                //}
            }
            catch (Exception ex)
            {
                return result;
            }

            return result;
        }

        void SendMail_ForLabExtention(string mailSubject, string mailFrom, string mailTo, string mailBody)
        {
            //try { SmtpMail.SmtpServer = "LOCALHOST"; }
            //catch { }

            try
            {
                //MailMessage mail = new MailMessage();
                //mail.To = mailTo;
                //mail.From = mailFrom;//"sms@koenig-solutions.com";
                // mail.Bcc = "mohammad.muqtada@koenig-solutions.com;avishek.singh@koenig-solutions.com;";
                //mail.Subject = mailSubject;
                //mail.Body = "<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional//EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'><html xmlns='http://www.w3.org/1999/xhtml'><head><meta http-equiv='Content-Type' content='text/html; charset=utf-8' /><title>Untitled Document</title><style>table, th, td {border:1px solid black;}</style></head><body>" + mailBody + "</body></html>";
                //mail.BodyFormat = MailFormat.Html;

                //SmtpMail.Send(mail);

                string subject = mailSubject;
                string html = "<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional//EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'><html xmlns='http://www.w3.org/1999/xhtml'><head><meta http-equiv='Content-Type' content='text/html; charset=utf-8' /><title>Untitled Document</title><style>table, th, td {border:1px solid black;}</style></head><body>" + mailBody + "</body></html>";

                string toEmail = mailTo;
                String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    if (toEmail.Contains(";"))
                    {
                        string[] split = toEmail.Split(';');
                        for (int i = 0; i < split.Count(); i++)
                        {
                            if (!String.IsNullOrEmpty(split[i].ToString()))
                            {
                                mail.To.Add(new System.Net.Mail.MailAddress(split[i].ToString()));
                            }
                        }
                    }
                    else
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    }

                    mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                    // mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("mohammad.muqtada@koenig-solutions.com"));

                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = html;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }

            }
            catch (Exception ex)
            {
                MailMessage mail = new MailMessage();
                mail.To = "mohammad.muqtada@koenig-solutions.com;avishek.singh@koenig-solutions.com;";
                mail.From = "facts@koenig-solutions.com";

                mail.Subject = "error In " + mailSubject;
                mail.Body = mailBody.ToString() + " " + ex.ToString();
                mail.BodyFormat = MailFormat.Html;
                SmtpMail.Send(mail);
            }
        }


        public ActionResult GetExamOnlyCourses(int Id)
        {
            return PartialView(@"~\Views\Student\pv_examOnlySc.cshtml");
        }


        public JsonResult MeetingPreference(int Id, string name, string email)
        {
            if (SendPreferenceEmail(Id, name, email))
            {
                return Json(new { Status = "Success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult ConnectivityTest(int Id, string Email)
        {
            if (SendConnectivityTestEmail(Id, Email))
            {
                return Json(new { Status = "Success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult RequestForAffiliate(string cceName, string cceEmail, string clientName, string clientEmail, string assignmentId, string IlomEmail)
        {
            if (TriggerAffliateEmail(cceName, cceEmail, clientName, clientEmail, assignmentId, IlomEmail))
            {
                try
                {
                    // update flag - is_affliate_required
                    DataTable dt = new DataTable();
                    string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con = new SqlConnection(constring);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Proc_LET_V1";
                    cmd.Parameters.AddWithValue("@clientEmail", clientEmail);
                    cmd.Parameters.AddWithValue("@type", 0);
                    cmd.CommandTimeout = 0;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(dt);
                    con.Close();

                    //select* from MST_STUDENTDETAILS where is_affliate_required = 1
                }
                catch
                {

                }
                return Json(new { Status = "Success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }

        public bool TriggerAffliateEmail(string cceName, string cceEmail, string clientName, string clientEmail, string assignmentid, string IlomEmail)
        {
            try
            {
                //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                //catch { return false; }

                try
                {
                    //MailMessage mail = new MailMessage();
                    //mail.To = cceEmail;

                    //if (!String.IsNullOrEmpty(IlomEmail))
                    //{
                    //    mail.Cc = IlomEmail;
                    //}
                    // mail.Bcc = "mohammad.muqtada@koenig-solutions.com;deepak.goel@koenig-solutions.com;avishek.singh@koenig-solutions.com";
                    //  mail.From = "info@koenig-solutions.com";
                    //mail.Subject = clientName + " wants to become a affiliate";
                    //mail.Body = @"<html>
                    //            <body>
                    //            <br/>
                    //            Dear " + cceName + @",
                    //            <br/>
                    //            <br/>(" +
                    //            clientEmail + @") has signed up as an affiliate. Leads Submitted by the student will be allocated to you."
                    //            + @"<br/><br/>With Regards,<br/>" + cceName + @".<br/><br/>PS: Our reference #" + assignmentid + "</body></html>";
                    //mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);



                    string subject = clientName + " wants to become a affiliate";
                    string html = @"<html>
                                <body>
                                <br/>
                                Dear " + cceName + @",
                                <br/>
                                <br/>(" +
                                clientEmail + @") has signed up as an affiliate. Leads Submitted by the student will be allocated to you."
                                + @"<br/><br/>With Regards,<br/>" + cceName + @".<br/><br/>PS: Our reference #" + assignmentid + "</body></html>";

                    string toEmail = cceEmail;
                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                        if (!String.IsNullOrEmpty(IlomEmail))
                        {
                            mail.CC.Add(new System.Net.Mail.MailAddress(IlomEmail));
                        }

                        mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));

                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = subject;
                        mail.Body = html;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        //client.Send(mail);
                    }




                    return true;
                }
                catch
                {
                    return false;
                }

            }
            catch
            {
                return false;
            }

        }

        public JsonResult RequestTBT()
        {
            var cceEmail = Request.Form["cce-email"];
            var clientEmail = Request.Form["client-email"];
            var clientName = Request.Form["client-name"];
            var tbtTopics = Request.Form["topics-for-tbt"];
            var cceName = Request.Form["cce-name"];
            var assignmentId = Request.Form["assignment-id"];
            if (TriggerTBTEmail(cceEmail, clientEmail, clientName, tbtTopics, cceName, assignmentId))
            {
                return Json(new { Status = "Success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }

        public bool TriggerTBTEmail(string cceEmail, string clientEmail, string clientName, string tbtTopics, string cceName, string assignmentid)
        {
            try
            {
                //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                //catch { return false; }

                try
                {
                    //MailMessage mail = new MailMessage();
                    //mail.To = cceEmail;
                    //mail.Cc = cceEmail;
                    //  mail.Bcc = "mohammad.muqtada@koenig-solutions.com;avishek.singh@koenig-solutions.com;";
                    //mail.From = "info@koenig-solutions.com";
                    //mail.Bcc = "rohit.a@koenig-solutions.com";
                    //mail.Subject = clientName + " wants a TBT";
                    //mail.Body = @"<html>
                    //            <body>
                    //            <br/>
                    //            Dear " + cceName + @",
                    //            <br/>
                    //            <br/>" +
                    //            clientEmail + @" has requested a TBT for " + tbtTopics
                    //            + @"<br/><br/>With Regards,<br/>" + cceName + @".<br/><br/>PS: Our reference #" + assignmentid + "</body></html>";
                    //mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);


                    string subject = clientName + " wants a TBT";
                    string html = @"<html>
                                <body>
                                <br/>
                                Dear " + cceName + @",
                                <br/>
                                <br/>" +
                                clientEmail + @" has requested a TBT for " + tbtTopics
                                + @"<br/><br/>With Regards,<br/>" + cceName + @".<br/><br/>PS: Our reference #" + assignmentid + "</body></html>";

                    string toEmail = cceEmail;
                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("rohit.a@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("mohammad.muqtada@koenig-solutions.com"));

                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = subject;
                        mail.Body = html;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }

                    return true;
                }
                catch
                {
                    return false;
                }

            }
            catch
            {
                return false;
            }

        }

        public JsonResult EnableVirtualMachine(string trainerbatchId)
        {
            try
            {
                SessionHelper sessionHelper = new SessionHelper();
                var studentVmEntry = UnitOfWork.KoenigDB.Lnk_StudentAssignment_VM.Add(new Data.Lnk_StudentAssignment_VM()
                {
                    AssignmentId = Convert.ToInt32(trainerbatchId),
                    ClientId = Convert.ToInt32(sessionHelper.UserId),
                    IsVmOn = false,
                    IsStatus = false,
                    Date = DateTime.Now,
                });
                UnitOfWork.KoenigDB.SaveChanges();
                return Json(new { Status = "Success" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult RecordEmotions(string ilomName, string cName, string cEmail, string iEmail, string assignmentId, string mood, string tEmail)
        {
            if (SendEmotionOnEmail(ilomName, cName, cEmail, iEmail, assignmentId, mood, tEmail))
            {
                return Json(new { Status = "Success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }

        public bool SendEmotionOnEmail(string ilomName, string cName, string cEmail, string iEmail, string scid, string mood, string tEmail)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { return false; }
                try
                {
                    SessionHelper sessionHelper = new SessionHelper();
                    string Name = sessionHelper.Name;
                    //string Email = sessionHelper.Email;
                    MailMessage mail = new MailMessage();
                    mail.From = "info@koenig-solutions.com";
                    mail.To = string.Join(";", new string[] { cEmail, iEmail, tEmail });
                    mail.Bcc = "mohammad.muqtada@koenig-solutions.com;avishek.singh@koenig-solutions.com;";
                    mail.Subject = "Emotion expressed!";
                    var emojiPath = "";
                    var emojiText = "";
                    switch (mood)
                    {
                        case "Excellent":
                            emojiPath = "https://www.koenig-solutions.com/CourseContent/emotions/1.png";
                            emojiText = "Great";
                            break;
                        case "Good":
                            emojiPath = "https://www.koenig-solutions.com/CourseContent/emotions/2.png";
                            emojiText = "Good";
                            break;
                        case "Average":
                            emojiPath = "https://www.koenig-solutions.com/CourseContent/emotions/3.png";
                            emojiText = "Not Great";
                            break;
                        case "Sad":
                            emojiPath = "https://www.koenig-solutions.com/CourseContent/emotions/4.png";
                            emojiText = "Ok";
                            break;
                        case "Angry":
                            emojiPath = "https://www.koenig-solutions.com/CourseContent/emotions/5.png";
                            emojiText = "Bad";
                            break;
                    }
                    mail.Body = string.Format(@"<html>
                                <body>
                                <br/>
                                Dear {0},
                                <br/>
                                <br/>
                                Your student {1} ({2}), clicked on the following emoticon in LET Panel.
                                </br><img style='width:10%;height:10%' src='{3}' alt='Average' /></br>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>{5}</b></br>" +
                                "</br>This is for your information and any action you deem fit."
                                      + @"<br/><br/>With Regards,<br/>{4}</body></html>", cName, Name, scid, emojiPath, ilomName, emojiText);
                    mail.BodyFormat = MailFormat.Html;
                    SmtpMail.Send(mail);
                    return true;
                }
                catch
                {
                    return false;
                }

            }
            catch
            {
                return false;
            }
        }

        public JsonResult RequestSameTrainer(string email, string name, string tName, string trainerbatchId, string CId, string trainerTrainerEmail)
        {
            if (RequestSameTrainerEmail(email, name, tName, trainerbatchId, trainerTrainerEmail))
            {
                //System.Data.SqlClient.SqlParameter[] param = {
                //        new System.Data.SqlClient.SqlParameter("@assignment_id",trainerbatchId),
                //         new System.Data.SqlClient.SqlParameter("@trainer_name",tName),
                //        };
                //var result = Utility.clsExecuteReader<RequestSameTrainer>.ExecuteReader("usp_mark_outstanding", param);

                // update , insert on RMS

                //DataTable dt1 = new DataTable();
                string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                //SqlConnection con1 = new SqlConnection(constring);
                //SqlCommand cmd1 = new SqlCommand();
                //cmd1.Connection = con1;
                //cmd1.CommandType = CommandType.StoredProcedure;
                //cmd1.CommandText = "usp_mark_outstanding";
                //cmd1.Parameters.AddWithValue("@assignment_id", trainerbatchId);
                //cmd1.Parameters.AddWithValue("@trainer_name", tName);
                //cmd1.CommandTimeout = 0;
                //SqlDataAdapter adp1 = new SqlDataAdapter(cmd1);
                //adp1.Fill(dt1);
                //con1.Close();

                // Set Flag IsSameTrainerRequired 

                try
                {
                    DataTable dt = new DataTable();
                    //string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con = new SqlConnection(constring);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "usp_mark_isSameTrainerRequired";
                    cmd.Parameters.AddWithValue("@clientId", CId);
                    cmd.Parameters.AddWithValue("@trainerbatchId", trainerbatchId);
                    cmd.CommandTimeout = 0;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(dt);
                    con.Close();
                }
                catch (Exception ex)
                {
                }

                return Json(new { Status = "Success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }

        public bool RequestSameTrainerEmail(string cceEmail, string cceName, string tName, string assignmentid, string trainerTrainerEmail)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { return false; }
                try
                {
                    SessionHelper sessionHelper = new SessionHelper();

                    string Name = sessionHelper.Name;
                    string Email = sessionHelper.Email;

                    //MailMessage mail = new MailMessage();
                    //mail.To = Email;
                    //mail.Cc = cceEmail;
                    //mail.Bcc = "mohammad.muqtada@koenig-solutions.com;avishek.singh@koenig-solutions.com;";
                    //mail.From = "info@koenig-solutions.com";
                    //mail.Subject = "We have recorded your request!";
                    //mail.Body = @"<html>
                    //            <body>
                    //            <br/>
                    //            Dear " + Name + @",
                    //            <br/>
                    //            <br/>
                    //            We have recorded your request for the same trainer next-time. (" + tName
                    //            + @")<br/><br/>With Regards,<br/>" + cceName + @".<br/><br/>PS: Our reference #" + assignmentid + "</body></html>";
                    //mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);



                    string subject = "We have recorded your request!";
                    string html = @"<html>
                                <body>
                                <br/>
                                Dear " + Name + @",
                                <br/>
                                <br/>
                                We have recorded your request for the same trainer next-time. (" + tName
                                + @")<br/><br/>With Regards,<br/>" + cceName + @".<br/><br/>PS: Our reference #" + assignmentid + "</body></html>";

                    string toEmail = Email;
                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);


                    DataTable dt = new DataTable();
                    string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con = new SqlConnection(constring);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Proc_LET_V1";
                    cmd.Parameters.AddWithValue("@type", 24);
                    cmd.Parameters.AddWithValue("@to1", toEmail);
                    cmd.Parameters.AddWithValue("@from1", cceEmail);
                    cmd.Parameters.AddWithValue("@cc1", cceEmail);
                    cmd.Parameters.AddWithValue("@bcc1", "avishek.singh@koenig-solutions.com");

                    cmd.CommandTimeout = 0;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(dt);
                    con.Close();

                    //using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    //{
                    //    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    //    mail.CC.Add(new System.Net.Mail.MailAddress(cceEmail)); 
                    //    mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                    //    mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                    //    // mail.Bcc.Add(new System.Net.Mail.MailAddress("mohammad.muqtada@koenig-solutions.com"));

                    //    mail.From = new System.Net.Mail.MailAddress(userName);
                    //    mail.Subject = subject;
                    //    mail.Body = html;
                    //    mail.IsBodyHtml = true;
                    //    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    //    client.Host = "smtp.office365.com";
                    //    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    //    client.Port = 587;
                    //    client.EnableSsl = true;
                    //    client.Send(mail);
                    //}


                    return true;
                }
                catch
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

        }

        public bool SendConnectivityTestEmail(int assignmentId, string iloMEmail)
        {
            try
            {
                //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                //catch { return false; }

                try
                {
                    // SessionHelper sessionHelper = new SessionHelper();
                    //string Name = sessionHelper.Name;
                    //string Email = sessionHelper.Email;
                    //MailMessage mail = new MailMessage();
                    //mail.To = "harnek.singh@koenig-solutions.com";
                    // mail.Cc = Email + ";" + iloMEmail;
                    // mail.Bcc = "mohammad.muqtada@koenig-solutions.com;avishek.singh@koenig-solutions.com;";
                    // mail.From = "info@koenig-solutions.com";

                    // mail.Subject = "Connectivity Test Required!";
                    //mail.Body = @"<html>
                    //            <body>
                    //            <br/>
                    //            Dear Harnek,
                    //            <br/>
                    //            <br/>
                    //            Connectivity test is required by our client against assignment id : " + assignmentId.ToString()
                    //            + @"Please perform a connectivity Test .<br/><br/>With Regards,<br/>Piyush.</body></html>";
                    //mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);


                    string subject = "Connectivity Test Required!";
                    string html = @"<html>
                                <body>
                                <br/>
                                Dear Harnek,
                                <br/>
                                <br/>
                                Connectivity test is required by our client against assignment id : " + assignmentId.ToString()
                                + @"Please perform a connectivity Test .<br/><br/>With Regards,<br/>Piyush.</body></html>";

                    string toEmail = "harnek.singh@koenig-solutions.com";
                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                        mail.CC.Add(new System.Net.Mail.MailAddress(iloMEmail));

                        // mail.CC.Add(new System.Net.Mail.MailAddress(Email));  // IMP : GET THIS PARAMETER
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("mohammad.muqtada@koenig-solutions.com"));


                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = subject;
                        mail.Body = html;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }






                    return true;
                }
                catch
                {
                    return false;
                }

            }
            catch
            {
                return false;
            }

        }
        public bool SendPreferenceEmail(int assignmentId, string cceName, string cceEmail)
        {
            try
            {
                //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                //catch { return false; }


                try
                {
                    //SessionHelper sessionHelper = new SessionHelper();


                    // MailMessage mail = new MailMessage();
                    // mail.To = "harnek.singh@koenig-solutions.com";
                    // mail.Cc = cceEmail;
                    //mail.Bcc = "mohammad.muqtada@koenig-solutions.com;avishek.singh@koenig-solutions.com;";
                    //mail.From = "info@koenig-solutions.com";

                    // mail.Subject = "Zoom preferred for online training!";
                    // mail.Body = @"<html>
                    //<body>
                    //<br/>
                    //Dear Harnek,
                    //<br/>
                    //<br/>
                    //Zoom is preferred by our client for online training against the assignment id : " + assignmentId.ToString()
                    //+ @".<br/><br/>With Regards,<br/>" + cceName + @"</body></html>";
                    //mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);



                    string subject = "Zoom preferred for online training!";
                    string html = @"<html>
                                <body>
                                <br/>
                                Dear Harnek,
                                <br/>
                                <br/>
                                Zoom is preferred by our client for online training against the assignment id : " + assignmentId.ToString()
                                + @".<br/><br/>With Regards,<br/>" + cceName + @"</body></html>";

                    string toEmail = "harnek.singh@koenig-solutions.com";
                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                        mail.CC.Add(new System.Net.Mail.MailAddress(cceEmail));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("mohammad.muqtada@koenig-solutions.com"));


                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = subject;
                        mail.Body = html;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }








                    return true;
                }
                catch
                {
                    return false;
                }

            }
            catch
            {
                return false;
            }

        }

        public ActionResult GetBuyExam(int Id, int CourseId = 0)
        {
            StudentBuyExam model = new StudentBuyExam();
            SessionHelper _SessionHelper = new SessionHelper();
            model.ddlVendor = new SelectList(UnitOfWork.CourseMasterDB.MST_VENDOR.Where(x => x.IsActive == true && x.IsAuthorised == 1).Select(x => new { x.VId, x.VName }).ToList(), "VId", "VName");

            var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == Id).Select(x => x.VendorId).FirstOrDefault();

            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName, x.currencyid_for_website }).ToList();
            var Cid = CountryList.Where(x => x.CountryName.ToLower() == _SessionHelper.STCountry.ToLower()).Select(x => x.CountryId).FirstOrDefault();
            model.ddlCountry = new SelectList(CountryList, "CountryId", "CountryName");
            model.CountryId = Cid;
            model.VendorId = VendorId ?? 0;

            var res = (from e1 in UnitOfWork.CourseMasterDB.LNK_COURSE_EXAM
                       join e2 in UnitOfWork.CourseMasterDB.MST_EXAM
                           on e1.examid equals e2.ExamId
                       where e1.examid > 0 && e1.courseid == CourseId
                       orderby e1.CourseExamId descending
                       select e2.ExamId).FirstOrDefault();
            model.ExamId = res;

            var resCode = (from e1 in UnitOfWork.CourseMasterDB.LNK_COURSE_EXAM
                           join e2 in UnitOfWork.CourseMasterDB.MST_EXAM
                               on e1.examid equals e2.ExamId
                           where e1.examid > 0 && e1.courseid == CourseId
                           orderby e1.CourseExamId descending
                           select e2.Code).FirstOrDefault();

            model.ExamName = resCode;   // change ExamName later create Code for resCode 
            var CurencySymbol = CountryList.Where(x => x.CountryName.ToLower() == _SessionHelper.STCountry.ToLower()).Select(x => x.currencyid_for_website).FirstOrDefault();
            var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres");
            var csymbol = currencyList.Where(x => x.CurrencyCode == CurencySymbol).Select(x => x.CURRENCYSYMBOL).FirstOrDefault();
            model.ddlCurrency = new SelectList(UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres").Select(x => new { Name = x.csymbol }).ToList(), "Name", "Name", csymbol);

            return PartialView(@"~\Views\Student\pv_BuyExam.cshtml", model);
        }

        public JsonResult GetExamDetail(int vid, int cid, int examid)
        {
            // added in 01-11-2021
            //System.Data.SqlClient.SqlParameter[] param = {
            //            new System.Data.SqlClient.SqlParameter("@Id",vid),
            //             new System.Data.SqlClient.SqlParameter("@Id2",cid),
            //};

            //var Exam = Utility.clsExecuteReader<proc_GetExam>.ExecuteReaderList("proc_GetExam", param);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName, x.currencyid_for_website }).ToList();

            var CurencySymbol = CountryList.Where(x => x.CountryId == cid).Select(x => x.currencyid_for_website).FirstOrDefault();
            var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres");
            var csymbol = currencyList.Where(x => x.CurrencyCode == CurencySymbol).Select(x => x.CURRENCYSYMBOL).FirstOrDefault();

            string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;

            DataTable dt = new DataTable();
            //string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
            SqlConnection con = new SqlConnection(constring);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "proc_GetVoucher_ExamFee";
            cmd.Parameters.AddWithValue("@ExamId", examid);
            cmd.Parameters.AddWithValue("@VId", vid);
            cmd.Parameters.AddWithValue("@CountryId", cid);
            cmd.Parameters.AddWithValue("@Currency", csymbol);

            cmd.CommandTimeout = 0;
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            adp.Fill(dt);
            con.Close();


            string Voucher_Id = string.Empty;
            string ExamId = string.Empty;
            string Code = string.Empty;
            string EName = string.Empty;
            string CodeName = string.Empty;
            string Cost = string.Empty;
            string MRP = string.Empty;
            string Voucher_No = string.Empty;
            string Country_Id = string.Empty;
            string ExpDt = string.Empty;

            if (dt.Rows.Count > 0)
            {
                Voucher_Id = dt.Rows[0]["Voucher_Id"].ToString();
                ExamId = dt.Rows[0]["ExamId"].ToString();
                Code = dt.Rows[0]["Code"].ToString();
                EName = dt.Rows[0]["EName"].ToString();
                CodeName = dt.Rows[0]["CodeName"].ToString();
                Cost = dt.Rows[0]["Cost"].ToString();
                MRP = dt.Rows[0]["MRP"].ToString();
                Voucher_No = dt.Rows[0]["Voucher_No"].ToString();
                Country_Id = dt.Rows[0]["Country_Id"].ToString();
                ExpDt = dt.Rows[0]["ExpDt"].ToString();
            }
            //System.Data.SqlClient.SqlParameter[] param2 = {
            //            new System.Data.SqlClient.SqlParameter("@ExamId",examid),
            //            new System.Data.SqlClient.SqlParameter("@CountryId",cid),
            //            new System.Data.SqlClient.SqlParameter("@Currency",CurencySymbol)
            //       };
            //var ExamFee = Utility.clsExecuteReader<proc_GetExamfeeModel>.ExecuteReader("proc_GetExamfee", param2);

            //System.Data.SqlClient.SqlParameter[] param1 = {
            //            new System.Data.SqlClient.SqlParameter("@ExamId",examid),
            //            new System.Data.SqlClient.SqlParameter("@VId",vid)
            //};
            //var Voucher = Utility.clsExecuteReader<proc_GetVoucher>.ExecuteReader("proc_GetVoucher", param1);
            //Voucher.ValidateDate = Voucher.ValidDate.GetValueOrDefault().ToString("MM/dd/yyyy");

            return Json(new { Voucher_Id, ExamId, Code, EName, CodeName, Cost, MRP, Voucher_No, Country_Id, ExpDt, CurencySymbol }, JsonRequestBehavior.AllowGet);
            //  return Json(new { ExamFee, Voucher, Exam, csymbol }, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetExamByVendorId(int Id, int Id2)
        {

            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@Id",Id),
                         new System.Data.SqlClient.SqlParameter("@Id2",Id2),
                   };
            var Exam = Utility.clsExecuteReader<proc_GetExam>.ExecuteReaderList("proc_GetExam", param);
            var CountryList = UnitOfWork.KoenigDB.MST_COUNTRY.Select(x => new { x.CountryId, x.CountryName, x.currencyid_for_website }).ToList();


            var CurencySymbol = CountryList.Where(x => x.CountryId == Id2).Select(x => x.currencyid_for_website).FirstOrDefault();
            var currencyList = UnitOfWork.KoenigDB.MST_CURRENCY.Where(c1 => c1.csymbol.ToLower() != "mille livres");
            var csymbol = currencyList.Where(x => x.CurrencyCode == CurencySymbol).Select(x => x.CURRENCYSYMBOL).FirstOrDefault();
            return Json(new { Exam, csymbol }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetExamFee(int ExamId, int CountryId, int VId, string Currency = "")
        {

            System.Data.SqlClient.SqlParameter[] param = {
                        new System.Data.SqlClient.SqlParameter("@ExamId",ExamId),
                        new System.Data.SqlClient.SqlParameter("@CountryId",CountryId),
                        new System.Data.SqlClient.SqlParameter("@Currency",Currency)
                   };
            var ExamFee = Utility.clsExecuteReader<proc_GetExamfeeModel>.ExecuteReader("proc_GetExamfee", param);

            System.Data.SqlClient.SqlParameter[] param1 = {
                        new System.Data.SqlClient.SqlParameter("@ExamId",ExamId),
                        new System.Data.SqlClient.SqlParameter("@VId",VId)
            };
            var Voucher = Utility.clsExecuteReader<proc_GetVoucher>.ExecuteReader("proc_GetVoucher", param1);
            Voucher.ValidateDate = Voucher.ValidDate.GetValueOrDefault().ToString("MM/dd/yyyy");
            return Json(new { ExamFee, Voucher }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult SubmitAlternateEmail()
        {
            bool bFlag = false;
            var sessionHelper = new SessionHelper();
            var status = false;
            var message = string.Empty;
            var email = Request.Form["alternateEmail"];
            var confirmEmail = Request.Form["confirmAlternateEmail"];
            //added on 17-06-2021
            var name = Request.Form["alternateName"];
            var confirmName = Request.Form["confirmAlternateName"];

            // validation 
            if (!string.IsNullOrEmpty(email) || !string.IsNullOrEmpty(confirmEmail))
            {
                if (email.Trim() != confirmEmail.Trim())
                {
                    message = "Oops! Email and confirm email did not match or it seems empty.";
                }
            }

            if (!string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(confirmName))
            {
                if (name.Trim() != confirmName.Trim())
                {
                    message = "Oops! Name and confirm Name did not match or it seems empty.";
                }
            }

            if (String.IsNullOrEmpty(email.Trim()) && String.IsNullOrEmpty(name.Trim()))
            {
                bFlag = true;
            }

            if (bFlag)
            {
                // both value not entered
                message = "Name/Email Required";
                return Json(new { message, status }, JsonRequestBehavior.AllowGet);
            }

            if (!String.IsNullOrEmpty(message))
            {
                return Json(new { message, status }, JsonRequestBehavior.AllowGet);
            }

            int StdId = 0;
            int.TryParse(sessionHelper.UserId, out StdId);

            try
            {
                if (!String.IsNullOrEmpty(email.Trim()))
                {
                    if (new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email) && new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(confirmEmail))
                    {
                        if (email.Trim() == confirmEmail.Trim() && !string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(confirmEmail))
                        {
                            var mST_STUDENTDETAILS = UnitOfWork.KoenigDB.MST_STUDENTDETAILS.First(f => f.StdId == StdId);

                            if (string.IsNullOrEmpty(mST_STUDENTDETAILS.Email))
                            {
                                mST_STUDENTDETAILS.Email = email;
                                UnitOfWork.KoenigDB.SaveChanges();
                                message = "Ahoy! Alternate email recorded to our record.";
                                status = true;
                            }
                            else if (mST_STUDENTDETAILS.Email == email)
                            {
                                message = "This Email Already Exists! Please try again or email your event manager.";
                            }
                            else if (string.IsNullOrEmpty(mST_STUDENTDETAILS.SecondaryEmail))
                            {
                                mST_STUDENTDETAILS.SecondaryEmail = email;
                                UnitOfWork.KoenigDB.SaveChanges();
                                message = "Ahoy! Alternate email recorded to our record.";
                                status = true;
                            }
                            else if (mST_STUDENTDETAILS.SecondaryEmail == email)
                            {
                                message = "This Email already exists! Please try again or email your event manager.";
                            }
                            else if (string.IsNullOrEmpty(mST_STUDENTDETAILS.TertiaryEmailId))
                            {
                                mST_STUDENTDETAILS.TertiaryEmailId = email;
                                UnitOfWork.KoenigDB.SaveChanges();
                                message = "Ahoy! Alternate email recorded to our record.";
                                status = true;
                            }
                            else if (mST_STUDENTDETAILS.TertiaryEmailId == email)
                            {
                                message = "This email already exists! Please try again or email your Event manager.";
                            }
                            else
                            {
                                message = "Alternate email not recorded ! Please try again or email your Event Manager.";
                                // message = "Oops! Something went wrong! Please try again or email your Quality Manager.";
                            }
                        }
                        else
                        {
                            message = "Oops! Email and confirm email did not match or it seems empty.";
                        }
                    }
                    else
                    {
                        message = "Oops! Email format is invalid";
                    }
                }

                // update name
                if (!String.IsNullOrEmpty(name))
                {
                    var mST_STUDENTDETAILS1 = UnitOfWork.KoenigDB.MST_STUDENTDETAILS.First(f => f.StdId == StdId);
                    mST_STUDENTDETAILS1.Name = name;
                    UnitOfWork.KoenigDB.SaveChanges();
                    if (status == true)
                    {
                        message = "Ahoy! Name and Alternate email recorded to our record.";
                    }
                    else
                    {
                        if (String.IsNullOrEmpty(message.Trim()))
                        {
                            message = "Updated Name to our record !!!!";
                        }
                        else
                        {
                            message = " Updated Name to our record ! " + message;
                        }
                    }
                    status = true;
                }


            }
            catch
            {
                message = "Some exception occure! PLease contact your event manager.";
            }


            return Json(new { message, status }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult SubmitReference()
        {
            var sessionHelper = new SessionHelper();
            var status = false;
            var message = string.Empty;
            var name = Request.Form["rname"];
            var email = Request.Form["remail"];
            var phone = Request.Form["rphone"];
            var countryid = Request.Form["rcountry"];
            var interestedCourse = Request.Form["rinterestedCourse"];

            int StdId = 0;
            int.TryParse(sessionHelper.UserId, out StdId);

            try
            {
                if (new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
                {
                    try
                    {
                        var enquiryExists = UnitOfWork.KoenigDB.Enquiries.Where(w => w.emailid == email || w.SecondaryEmail == email || w.TertiaryEmailId == email).ToList();
                        if (enquiryExists.Count == 0)
                        {
                            UnitOfWork.KoenigDB.Enquiries.Add(new Data.Enquiry
                            {
                                name = name,
                                emailid = email,
                                phone = phone,
                                countryid = countryid,
                                remarks = interestedCourse,
                                refer_by_client = Convert.ToInt32(sessionHelper.UserId),
                                CreatedBy = "1925",
                                CreatedDate = DateTime.Now
                            });
                            UnitOfWork.KoenigDB.SaveChanges();

                            UnitOfWork.KoenigDB.MST_STUDENTDETAILS.Add(new Data.MST_STUDENTDETAILS
                            {
                                Name = name,
                                Email = email,
                                Phone = phone,
                                Country = countryid,
                                Remark = interestedCourse,
                                CreatedOn = DateTime.Now,
                                IsActive = true
                            });

                            UnitOfWork.KoenigDB.SaveChanges();
                            status = true;
                            message = "Your reference has been successfully submitted";
                        }
                        else
                        {
                            message = "This Enquiry Already Exists";
                        }
                    }
                    catch (Exception)
                    {
                        message = "Oops! Email format is invalid";
                    }


                }
                else
                {
                    message = "Oops! Email format is invalid";
                }

            }
            catch
            {
                message = "Some exception occure! PLease contact your event manager.";
            }
            return Json(new { message, status }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult PostBuyExam(StudentBuyExam model)
        {
            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            string Paymenturl = "";
            bool status = false;
            PaymentModel paymentModel = new PaymentModel();
            SessionHelper sessionHelper = new SessionHelper();
            var obj = new OtherDetails
            {
                customer = new customers
                {
                    name = sessionHelper.Name,
                    email = sessionHelper.Email,
                },
                type = "link",
                view_less = 1,
                amount = (Convert.ToInt32(model.Cost_Amount) * 100),   // updated MRP to cost Amount
                currency = model.CurrencySymbol,
                //description = sessionHelper.Name + " " + sessionHelper.Email
                description = "Payment link for buy exam"
            };
            try
            {
                if (obj.amount > 0)
                {
                    Session["ExamDetals"] = model;
                    if (obj.currency.ToUpper() == "INR")
                    {
                        // obj.amount = obj.amount + (obj.amount * 18 / 100);
                        //  Paymenturl = paymentModel.PassComplexData("https://api.razorpay.com/v1/invoices/", obj);

                        string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                        _razorpayOrder = paymentModel.PassComplexData(obj.amount, obj.currency, odr);
                        _razorpayOrder.PaymentType = "Rozor";
                    }
                    else
                    {
                        _razorpayOrder.name = sessionHelper.Name;
                        _razorpayOrder.currency = obj.currency;
                        _razorpayOrder.amount = (int)obj.amount;
                        _razorpayOrder.email = sessionHelper.Email;
                        _razorpayOrder.StripHTMLString = renderPartialViewtostring(@"~\Views\Course\Partial\pvBuyExamSL.cshtml", _razorpayOrder);
                        _razorpayOrder.PaymentType = "Strip";
                        _razorpayOrder.IsStatus = true;
                        //Paymenturl = paymentModel.Stript_Api_call(sessionHelper.Name, sessionHelper.Email, Convert.ToInt32(model.MRP_Amount), model.CurrencySymbol.ToUpper());
                        ////_razorpayOrder.Paymenturl = paymentModel.Stript_Api_call("Aditya Sharma", "aditya.sharma@koenig-solutions.com", Convert.ToInt32(model.MRP_Amount), model.CurrencySymbol.ToUpper());
                        //_razorpayOrder.PaymentType = "Strip";
                        //_razorpayOrder.Paymenturl = Paymenturl;
                    }
                    Session["Payment2"] = _razorpayOrder;

                    //send_email__buyExam_toinfo(model);
                }
                status = true;
            }
            catch (Exception ex)
            {
                status = false;
                Paymenturl = ex.Message;
            }

            //return Json(new { Paymenturl, status }, JsonRequestBehavior.AllowGet);
            return Json(new { Payment = _razorpayOrder, status }, JsonRequestBehavior.AllowGet);
        }

        public void send_email_con_toinfo(StudentBuyExam model)
        {
            try
            {
                // try { SmtpMail.SmtpServer = "LOCALHOST"; }
                // catch { }

                try
                {
                    SessionHelper sessionHelper = new SessionHelper();
                    string Name = model.ECustomerName; // sessionHelper.Name;
                    string Email = model.EEmail;
                    // string Name = "Aditya Sharma";
                    // string Email = "aditya.sharma@koenig-solutions.com";

                    // MailMessage mail = new MailMessage();
                    // mail.To = "aditya.sharma@koenig-solutions.com";
                    // mail.To = "info@koenig-solutions.com";

                    // mail.To = Email;
                    // mail.Cc="info@koenig-solutions.com";
                    // mail.Bcc = "aditya.sharma@koenig-solutions.com;mohammad.muqtada@koenig- solutions.com;deepak.goel@koenig-solutions.com;bugs@koenig-solutions.com;avishek.singh@koenig-solutions.com;";
                    // mail.From = "info@koenig-solutions.com";

                    // mail.Subject = "Exam Voucher Payment Confirmation";
                    //mail.Body = @"<html>
                    //            <body>
                    //            <br/>
                    //            You have purchased the following exam voucher: 
                    //            <br/>
                    //            <br/>
                    //            Name :- " + Name + @"
                    //              <br/>Email :- " + Email
                    //            + @"<br/>Voucher Valid In :- " + model.country
                    //            + @"<br/>Exam Name :- " + model.ExamName                  
                    //            + @"<br/>Cost :- " + model.CurrencySymbol + " " + model.MRP_Amount;


                    //if (!string.IsNullOrEmpty(model.VoucherNo))
                    //{
                    //    //mail.Body = mail.Body + @"<br/>Your Exam Display voucher (" + model.VoucherNo + ") to the email address provided at time of making payment :";
                    //    mail.Body = mail.Body + @"<br/>Your Exam  voucher (" + model.VoucherNo + ")";
                    //    mail.Body = mail.Body + @"<br/>Valid Upto : " + model.ValidDate;
                    //}
                    ////mail.Body = mail.Body + @"<br/>
                    ////                    <br/>You will shortly be contacted by a Customer Success Manager for the next step.</body>
                    ////               </html>";
                    //mail.Body = mail.Body + @"<br/>                                       
                    //               </html>";

                    //mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);

                    string subject = "Exam Voucher Payment Confirmation";
                    string html = @"<html>
                                <body>
                                <br/>
                                You have purchased the following exam voucher: 
                                <br/>
                                <br/>
                                Name :- " + Name + @"
                                  <br/>Email :- " + Email
                                + @"<br/>Voucher Valid In :- " + model.country
                                + @"<br/>Exam Name :- " + model.ExamName
                                + @"<br/>Cost :- " + model.CurrencySymbol + " " + model.Cost_Amount;

                    if (!string.IsNullOrEmpty(model.VoucherNo))
                    {
                        html = html + @"<br/>Your Exam  voucher (" + model.VoucherNo + ")";
                        html = html + @"<br/>Valid Upto : " + model.ValidDate;
                    }
                    html = html + @"<br/></html>";



                    string toEmail = Email;

                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                        if(model.IsCCEActive && !string.IsNullOrEmpty(model.CCEEmail))
                        {
                            mail.CC.Add(new System.Net.Mail.MailAddress(model.CCEEmail));
                        }
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("sms@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("maitri.rana@koenig-solutions.com"));

                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = subject;
                        mail.Body = html;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }

                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        public void send_email__buyExam_toinfo(StudentBuyExam model)
        {
            try
            {
                //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                //catch { }

                try
                {
                    //  SessionHelper sessionHelper = new SessionHelper();

                    //string Name = sessionHelper.Name;
                    //string Email = sessionHelper.Email;
                    string Name = "Aditya Sharma";
                    string Email = "aditya.sharma@koenig-solutions.com";

                    //  MailMessage mail = new MailMessage();
                    // mail.To = "aditya.sharma@koenig-solutions.com";
                    //mail.To = "info@koenig-solutions.com";

                    // mail.To = Email;
                    // mail.Cc="info@koenig-solutions.com";
                    //mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com;deepak.goel@koenig-solutions.com";
                    //mail.From = "sms@koenig-solutions.com";
                    //mail.Subject = "Buy Exam";
                    //mail.Body = @"<html>
                    //            <body>
                    //            <br/>
                    //            You will get the confirmation mail after the payment.
                    //            <br/>
                    //            <br/>
                    //            " + Name + "<br/>Email:-" + Email
                    //            + @"<br/>Country:-" + model.country
                    //            + @"<br/>Exam Name:-" + model.ExamName;
                    //mail.Body = mail.Body + @"<br/>

                    //               </html>";



                    // mail.BodyFormat = MailFormat.Html;
                    // SmtpMail.Send(mail);



                    string subject = "Buy Exam";
                    string html = @"<html>
                                <body>
                                <br/>
                                You will get the confirmation mail after the payment.
                                <br/>
                                <br/>
                                " + Name + "<br/>Email:-" + Email
                                + @"<br/>Country:-" + model.country
                                + @"<br/>Exam Name:-" + model.ExamName
                                 + @"<br/></html>";
                    string toEmail = Email;
                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("sms@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));

                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = subject;
                        mail.Body = html;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }






                }
                catch
                {

                }

            }
            catch
            {

            }
        }

        public ActionResult Paymentsuccess()
        {
            StudentBuyExam model = new StudentBuyExam();
            SessionHelper sessionHelper = new SessionHelper();

            if (Session["ExamDetals"] != null)
            {
                model = (StudentBuyExam)Session["ExamDetals"];
                var _RazorpayOrder = (RazorpayOrder)Session["Payment2"];
                var transactionId = "";
                if (_RazorpayOrder.PaymentType == "Strip")
                {
                    if (Session["transactionId"] != null)
                    {
                        transactionId = Session["transactionId"].ToString();
                        Session["transactionId"] = null;
                    }
                    else
                    {
                        transactionId = "StripTesting";
                    }
                }
                else
                {
                    transactionId = _RazorpayOrder.id;
                }

                string odr = "KS" + DateTime.Now.ToString("ddMMyyhhss");
                // System.Data.SqlClient.SqlParameter[] param = {
                //new System.Data.SqlClient.SqlParameter("@Id",model.VoucherId),
                // new System.Data.SqlClient.SqlParameter("@EmailId",sessionHelper.Email.ToString()),
                // //new System.Data.SqlClient.SqlParameter("@EmailId","aditya.sharma@koenig-solutions.com"),
                // new System.Data.SqlClient.SqlParameter("@Price",model.MRP_Amount),
                // new System.Data.SqlClient.SqlParameter("@Currency",model.CurrencySymbol),
                //  new System.Data.SqlClient.SqlParameter("@KsOrderId",odr),
                // new System.Data.SqlClient.SqlParameter("@RazorOrderId",transactionId),
                //  new System.Data.SqlClient.SqlParameter("@PaymentSorce",_RazorpayOrder.PaymentType)
                //};
                // var Voucher = Utility.clsExecuteReader<proc_GetVoucher>.ExecuteReader("proc_UpdateVoucher", param);

                DataTable dt = new DataTable();
                string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "proc_UpdateVoucher";
                cmd.Parameters.AddWithValue("@Id", model.VoucherId);
                cmd.Parameters.AddWithValue("@EmailId", model.EEmail);
                cmd.Parameters.AddWithValue("@Price", model.Cost_Amount);
                cmd.Parameters.AddWithValue("@Currency", model.CurrencySymbol);
                cmd.Parameters.AddWithValue("@KsOrderId", odr);
                cmd.Parameters.AddWithValue("@RazorOrderId", transactionId);
                cmd.Parameters.AddWithValue("@PaymentSorce", _RazorpayOrder.PaymentType);
                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(dt);
                con.Close();

                model.VoucherNo = VoucherEncDec.EncryptDecrypt.Decrypt(model.VoucherNo);

                send_email_con_toinfo(model);

                //Data.tblPaymentTransaction _tblPaymentTransaction = new Data.tblPaymentTransaction();
                //_tblPaymentTransaction.EnqueryId = 1925;
                ////_tblPaymentTransaction.KsOrderId = _razorpayOrder.receipt;
                //_tblPaymentTransaction.RazorOrStripOrderId = transactionId;
                //_tblPaymentTransaction.PaymentSorce = _RazorpayOrder.PaymentType;
                //_tblPaymentTransaction.PaymentStatus = "Done";
                //_tblPaymentTransaction.EmailId = sessionHelper.Name;
                //UnitOfWork.KoenigDB.tblPaymentTransactions.Add(_tblPaymentTransaction);
                //UnitOfWork.KoenigDB.SaveChanges();

                DataTable dt1 = new DataTable();
                SqlConnection con1 = new SqlConnection(constring);
                SqlCommand cmd1 = new SqlCommand();
                cmd1.Connection = con1;
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.CommandText = "proc_Voucher_Log";
                cmd1.Parameters.AddWithValue("@type", 1);
                cmd1.Parameters.AddWithValue("@EnqueryId", 1925);
                cmd1.Parameters.AddWithValue("@RazorOrStripOrderId", transactionId);
                cmd1.Parameters.AddWithValue("@PaymentSorce", _RazorpayOrder.PaymentType);
                cmd1.Parameters.AddWithValue("@PaymentStatus", "Done");
                cmd1.Parameters.AddWithValue("@EmailId", model.EEmail);
                cmd1.Parameters.AddWithValue("@KsOrderId", odr);
                cmd1.CommandTimeout = 0;
                SqlDataAdapter adp1 = new SqlDataAdapter(cmd1);
                adp1.Fill(dt1);
                con1.Close();


                // bank book entry
                DataTable dt2 = new DataTable();
                SqlConnection con2 = new SqlConnection(constring);
                SqlCommand cmd2 = new SqlCommand();
                cmd2.Connection = con2;
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.CommandText = "[dbo].[Stripe_Capured]";
                cmd2.Parameters.AddWithValue("@CustomerName", model.ECustomerName);
                cmd2.Parameters.AddWithValue("@CustomerEmail", model.EEmail);
                cmd2.Parameters.AddWithValue("@AmountPaid", model.Cost_Amount);
                cmd2.Parameters.AddWithValue("@Currency", model.CurrencySymbol);   // check
                cmd2.Parameters.AddWithValue("@Narration", model.VoucherId);
                cmd2.Parameters.AddWithValue("@TransDate", DateTime.Now);
                cmd2.Parameters.AddWithValue("@BankId", 52);
                cmd2.CommandTimeout = 0;
                SqlDataAdapter adp2 = new SqlDataAdapter(cmd2);
                adp2.Fill(dt2);
                con2.Close();


                Session["ExamDetals"] = null;
                Session["Payment2"] = null;

            }
            else
            {
                return Redirect("index");
            }

            TempData["name"] = model.ECustomerName.ToString();
            TempData["email"] = model.EEmail.ToString();
            return View("pvsuccess", model);
        }

        protected string renderPartialViewtostring(string Viewname, object model)
        {
            if (string.IsNullOrEmpty(Viewname))

                Viewname = ControllerContext.RouteData.GetRequiredString("action");
            ViewData.Model = model;
            using (System.IO.StringWriter sw = new System.IO.StringWriter())
            {
                ViewEngineResult viewresult = ViewEngines.Engines.FindPartialView(ControllerContext, Viewname);
                ViewContext viewcontext = new ViewContext(ControllerContext, viewresult.View, ViewData, TempData, sw);
                viewresult.View.Render(viewcontext, sw);
                return sw.GetStringBuilder().ToString();
            }
        }



        [HttpPost]
        public ActionResult ExamVoucherPayment(string stripeToken, string stripeEmail)
        {
            RazorpayOrder _razorpayOrder = new RazorpayOrder();
            if (Session["Payment2"] != null)
            {
                _razorpayOrder = (RazorpayOrder)Session["Payment2"];
            }
            if (_razorpayOrder.currency.ToLower() == "sgd" || _razorpayOrder.currency.ToLower() == "aud" || _razorpayOrder.currency.ToLower() == "gbp" || _razorpayOrder.currency.ToLower() == "eur" || _razorpayOrder.currency.ToLower() == "cad")
            {
                //singapore Key
                Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_SINGAPORE_PLACEHOLDER");
                Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_SINGAPORE_PLACEHOLDER";

                //Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_TEST_PLACEHOLDER");
                //Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_TEST_PLACEHOLDER";
            }
            else
            {
                Stripe.StripeConfiguration.SetApiKey("STRIPE_PK_USA_PLACEHOLDER");
                Stripe.StripeConfiguration.ApiKey = "STRIPE_SK_USA_PLACEHOLDER";
                //Usa
            }

            var myCharge = new Stripe.ChargeCreateOptions();
            // always set these properties
            myCharge.Amount = _razorpayOrder.amount;
            myCharge.Currency = _razorpayOrder.currency;
            myCharge.ReceiptEmail = stripeEmail;
            myCharge.Description = "Koenig Solutions Pvt. Ltd.";
            myCharge.Source = stripeToken;
            myCharge.Capture = true;
            var chargeService = new Stripe.ChargeService();
            Stripe.Charge stripeCharge = chargeService.Create(myCharge);
            if (stripeCharge.Status == "succeeded")
            {
                Session["transactionId"] = stripeCharge.Id;
                return RedirectToAction("Paymentsuccess", "Student", null);
            }
            TempData["Name"] = _razorpayOrder.name;
            return RedirectToAction("Thankyou", "Home", null);
            //return View();
        }

        [HttpPost]
        public ActionResult GetAvailableTrainer(int Id, string timezone)
        {
            List<TrainerModel> _TrainerModel = new List<TrainerModel>();
            _TrainerModel = _GetAvailableTrainer(Id, timezone);
            return Json(_TrainerModel, JsonRequestBehavior.AllowGet);
        }

        public List<TrainerModel> _GetAvailableTrainer(int Id, string timezone)
        {
            List<TrainerAvailability> _TrainerListModel = new List<TrainerAvailability>();
            List<TrainerModel> _TrainerModel = new List<TrainerModel>();
            SqlParameter[] param = {
                        new SqlParameter("@TrainerId",Id),
                        new SqlParameter("@time_zone_id",54),
                        new SqlParameter("@time_zone",timezone),

            };
            _TrainerListModel = Utility.clsExecuteReader<TrainerAvailability>.ExecuteReaderList("usp_trainer_availability", param);
            if (_TrainerListModel != null && _TrainerListModel.Count > 0)
            {
                foreach (var item in _TrainerListModel)
                {
                    if (!string.IsNullOrEmpty(item.ASType))
                    {
                        if (item.ASType.Trim() == "SC")
                        {
                            TrainerModel _trm = new TrainerModel();
                            _trm.start = Convert.ToDateTime(item.DATE).ToString("MM/dd/yyyy");
                            _trm.title = item.TrainerId.ToString();
                            _trm.timeSlot = item.time_slot.ToString();
                            _TrainerModel.Add(_trm);
                        }
                    }
                }
            }
            return _TrainerModel;
        }

        public JsonResult RequestFeedback()
        {
            try
            {
                var cceEmail = Request.Form["fb-cce-email"];
                var trainerEmail = Request.Form["fb-trainer-email"];
                var iloMEmail = Request.Form["fb-ilom-email"];
                var assignmentId = Request.Form["fb-assignment-id"];
                var feedback = Request.Form["fb-student-feedback"];
                var clientName = Request.Form["fb-client-name"];
                var trainerId = Request.Form["fb-trainer-id"];
                var scid = Request.Form["fb-scid-id"];
                var clientId = Request.Form["fb-client-id"];
                var courseName = Request.Form["fb-course-name"];
                var clientEmail = Request.Form["fb-client-email"];

                if (EmailFeedBack(cceEmail, trainerEmail, iloMEmail, feedback, clientName, assignmentId, courseName))
                {
                    // insert feeback from user
                    try
                    {
                        DataTable dt = new DataTable();
                        string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                        SqlConnection con = new SqlConnection(constring);
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = con;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "proc_LET_Feedback";
                        cmd.Parameters.AddWithValue("@feedback", feedback);
                        cmd.Parameters.AddWithValue("@scid", scid);
                        cmd.Parameters.AddWithValue("@clientId", clientId);
                        cmd.Parameters.AddWithValue("@TrainerId", trainerId);
                        cmd.CommandTimeout = 0;
                        SqlDataAdapter adp = new SqlDataAdapter(cmd);
                        adp.Fill(dt);
                        con.Close();
                        // select* from MST_STUDENTDETAILS where is_affliate_required = 1
                    }
                    catch
                    {
                        ErrorEmail("avishek.singh@koenig-solutions.com", "avishek.singh@koenig-solutions.com", "Error in Feedback", "Error while inserting Feedback From Popup");
                    }

                    try
                    {
                        ThankYouEmailFeedBack(cceEmail, trainerEmail, iloMEmail, feedback, clientName, assignmentId, courseName, clientEmail);
                    }
                    catch
                    {

                    }

                    return Json(new { Status = "Success" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Status = "Error" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch
            {
                return Json(new { Status = "Oops! Something went wrong." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult RequestAskQuestion()
        {
            try
            {
                var cceEmail = Request.Form["Aq-cce-email"];
                var trainerEmail = Request.Form["Aq-trainer-email"];
                var iloMEmail = Request.Form["Aq-ilom-email"];
                var assignmentId = Request.Form["Aq-assignment-id"];
                var Question = Request.Form["Aq-student"];
                var clientName = Request.Form["Aq-client-name"];
                //var trainerId = Request.Form["Aq-trainer-id"];
                var scid = Request.Form["Aq-scid-id"];
                var clientId = Request.Form["Aq-client-id"];
                var courseName = Request.Form["Aq-course-name"];
                var clientEmail = Request.Form["Aq-client-email"];

                if (EmailAskQuestion(cceEmail, trainerEmail, iloMEmail, Question, clientName, assignmentId, courseName))
                {

                    try
                    {


                    }
                    catch
                    {
                        ErrorEmail("avishek.singh@koenig-solutions.com", "avishek.singh@koenig-solutions.com", "Error in Feedback", "Error while inserting Feedback From Popup");
                    }

                    return Json(new { Status = "Success" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Status = "Error" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch
            {
                return Json(new { Status = "Oops! Something went wrong." }, JsonRequestBehavior.AllowGet);
            }
        }

        public bool EmailAskQuestion(string cceEmail, string trainerEmail, string iloMEmail, string Question, string clientName, string assignmentid, string courseName)
        {
            try
            {
                //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                //catch { return false; }


                try
                {
                    string emailList = string.Empty;
                    //  MailMessage mail = new MailMessage();

                    if (!String.IsNullOrEmpty(cceEmail))
                    {
                        emailList = cceEmail + ";";
                    }
                    if (!String.IsNullOrEmpty(trainerEmail))
                    {
                        emailList += trainerEmail + ";";
                    }
                    if (!String.IsNullOrEmpty(iloMEmail))
                    {
                        emailList += iloMEmail + ";";
                    }

                    //mail.To = emailList;
                    ////mail.Cc = cceEmail;
                    //mail.Bcc = "avishek.singh@koenig-solutions.com;rohit.a@koenig-solutions.com";
                    //mail.From = "info@koenig-solutions.com";
                    //// mail.Bcc = "rohit.a@koenig-solutions.com";
                    //mail.Subject = "Query from " + clientName + " via LET Assignment Id (" + assignmentid + ") , Course Name (" + courseName + ")";
                    //mail.Body = @"<html>
                    //            <body>
                    //            <br/>&#34;" +
                    //            Question +
                    //            "&#34;</body></html>";
                    //mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);



                    string subject = "Query from " + clientName + " via LET Assignment Id (" + assignmentid + ") , Course Name (" + courseName + ")";
                    string html = @"<html>
                                <body>
                                <br/>&#34;" +
                                Question +
                                "&#34;</body></html>";
                    string toEmail = emailList;
                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));


                        mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = subject;
                        mail.Body = html;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }





                    return true;
                }
                catch
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public JsonResult ModuleListEmail()
        {
            string message = string.Empty;
            string status = string.Empty;

            try
            {
                var trainerEmail = Request.Form["module-trainer-email"];
                var studentEmail = Request.Form["module-student-email"];
                var assignmentId = Request.Form["module-assignment-id"];
                var moduleCourseName = Request.Form["module-course-name"];
                var clientName = Request.Form["module-client-name"];
                string titleCase = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(clientName.ToLower());
                var moduleList = Request.Form["AreChecked"];

                if (String.IsNullOrEmpty(moduleList))
                {
                    message = "Please Select Modules !!!!";
                }
                else
                {
                    if (EmailModules(trainerEmail, studentEmail, assignmentId, moduleCourseName, clientName, moduleList))
                    {
                        status = "Success";
                        message = "Submitted Successfully !!!!";

                    }
                    else
                    {
                        status = "Failure";
                        message = "Some exception occured !";
                    }
                }

                return Json(new { message, status }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                status = "Failure";
                message = "Some exception occured ! PLease contact your event manager.";
                return Json(new { message, status }, JsonRequestBehavior.AllowGet);
            }
        }

        public bool EmailModules(string trainerEmail, string studentEmail, string assignmentid, string courseName, string clientName, string moduleList)
        {
            try
            {
                string htmlBody = string.Empty;
                if (moduleList.Contains(','))
                {
                    string[] str = moduleList.Split(',');
                    for (int i = 0; i < str.Count(); i++)
                    {
                        if (i == 0)
                        {
                            moduleList = str[i].ToString();
                        }
                        else
                        {
                            moduleList = moduleList + ", " + str[i].ToString();
                        }
                    }
                    htmlBody = moduleList;
                }
                else
                {
                    htmlBody = moduleList;
                }


                //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                //catch { return false; }

                try
                {
                    string emailList = string.Empty;
                    // MailMessage mail = new MailMessage();

                    // mail.To = emailList;
                    // mail.Cc = studentEmail;

                    //mail.Bcc = "mohammad.muqtada@koenig-solutions.com;avishek.singh@koenig-solutions.com;rohit.a@koenig-solutions.com";
                    // mail.From = "rms@koenig-solutions.com";
                    //mail.Bcc = "rohit.a@koenig-solutions.com";

                    //  mail.Subject = subject;

                    // mail.Body = html;
                    // mail.BodyFormat = MailFormat.Html;
                    //try
                    //{
                    //    SmtpMail.Send(mail);
                    //}
                    //catch
                    //{
                    //}

                    emailList += trainerEmail + ";";
                    string subject = "Your Assignment (" + assignmentid + ") Student (" + clientName + ") has marked following module for greater emphasis.";
                    //string subject = "Your Course (" + assignmentid + ") Student (" + clientName + ") has marked following module for greater emphasis.";
                    string html = @"<html><body>" + htmlBody + "</body></html>";
                    string toEmail = emailList;
                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                        mail.CC.Add(new System.Net.Mail.MailAddress(studentEmail));

                        mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("maitri.rana@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("rohit.a@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("mohammad.muqtada@koenig-solutions.com"));

                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = subject;
                        mail.Body = html;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }


                    try
                    {
                        EmailMaintainLOG(html, subject, emailList, "rms@koenig-solutions.com", studentEmail, "rohit.a@koenig-solutions.com", "Module selected via LET", "", "2268");
                    }
                    catch
                    {

                    }

                    return true;
                }
                catch
                {
                    return false;
                }

            }
            catch
            {
                return false;
            }

        }

        public DataSet EmailMaintainLOG(string emailBody, string subject, string to, string from, string cc, string bcc, string service_name, string attachment, string developerId)
        {
            try
            {
                string procName = "UpdateEmailStatus";
                DataSet ds = new DataSet();
                string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "UpdateEmailStatus";
                cmd.Parameters.AddWithValue("@Email_Body", emailBody);
                cmd.Parameters.AddWithValue("@Email_subject", subject);
                cmd.Parameters.AddWithValue("@Email_to", to);
                cmd.Parameters.AddWithValue("@Email_from", from);
                cmd.Parameters.AddWithValue("@Email_CC", cc);
                cmd.Parameters.AddWithValue("@Email_BCC", bcc);
                cmd.Parameters.AddWithValue("@Service_Name", service_name);
                cmd.Parameters.AddWithValue("@AttachmentPath", attachment);
                cmd.Parameters.AddWithValue("@Developer_Id", developerId);
                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                con.Close();
                return ds;
            }
            catch
            {
                return null;
            }
        }

        public bool EmailFeedBack(string cceEmail, string trainerEmail, string iloMEmail, string feedback, string clientName, string assignmentid, string courseName)
        {
            try
            {
                //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                //catch { return false; }


                try
                {
                    string emailList = string.Empty;
                    // MailMessage mail = new MailMessage();


                    //if (!String.IsNullOrEmpty(trainerEmail))
                    //{
                    //    emailList += trainerEmail + ";";
                    //}

                    // mail.To = emailList;

                    //mail.Bcc = "mohammad.muqtada@koenig-solutions.com;avishek.singh@koenig-solutions.com";
                    //mail.From = "info@koenig-solutions.com";

                    //mail.Subject = "Feedback from " + clientName + " via LET Assignment Id (" + assignmentid + ") , Course Name (" + courseName + ")";
                    // mail.Body = @"<html>
                    //           <body>
                    //         <br/>&#34;" +
                    //       feedback +
                    //     "&#34;</body></html>";
                    //mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);


                    string html = @"<html>
                                <body>
                                <br/>&#34;" +
                                feedback +
                                "&#34;</body></html>";
                    string toEmail = emailList;
                    string subject = "Feedback from " + clientName + " via LET Assignment Id (" + assignmentid + ") , Course Name (" + courseName + ")";
                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        if (!String.IsNullOrEmpty(trainerEmail))
                        {
                            mail.To.Add(new System.Net.Mail.MailAddress(trainerEmail));
                        }
                        if (!String.IsNullOrEmpty(cceEmail))
                        {
                            mail.CC.Add(new System.Net.Mail.MailAddress(cceEmail));
                        }

                        if (!String.IsNullOrEmpty(iloMEmail))
                        {
                            mail.CC.Add(new System.Net.Mail.MailAddress(iloMEmail));
                        }

                        mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));

                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = subject;
                        mail.Body = html;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool ThankYouEmailFeedBack(string cceEmail, string trainerEmail, string iloMEmail, string feedback, string clientName, string assignmentid, string courseName, string clientEmail)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { return false; }
                try
                {
                    string emailList = string.Empty;
                    MailMessage mail = new MailMessage();

                    if (!String.IsNullOrEmpty(cceEmail))
                    {
                        emailList = cceEmail + ";";
                    }
                    if (!String.IsNullOrEmpty(trainerEmail))
                    {
                        emailList += trainerEmail + ";";
                    }

                    if (!String.IsNullOrEmpty(iloMEmail))
                    {
                        emailList += iloMEmail + ";";
                    }

                    mail.To = clientEmail;
                    mail.Cc = emailList;
                    mail.Bcc = "mohammad.muqtada@koenig-solutions.com;avishek.singh@koenig-solutions.com";

                    if (!String.IsNullOrEmpty(iloMEmail))
                    {
                        mail.From = iloMEmail;
                    }
                    else
                    {
                        mail.From = "avishek.singh@koenig-solutions.com";
                    }

                    mail.Subject = "Thank you for your feedback...";

                    string[] mailContent = new string[2];
                    mailContent[0] = clientName;
                    mailContent[1] = "";//"https://rms.koenig-solutions.com";

                    string MailBody = String.Format(@"<html>
                       <head>
                      <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />
                      <title>Untitled Document</title>
</head>
<body>
<table width='100%' border='0' cellspacing='0' cellpadding='0' >
  <tr>
  <td height='70' valign='top'><img src='https://rms.koenig-solutions.com/images/logo-c.gif' width='136' height='57' alt='' /></td></tr><tr><td>
<table width='100%' border='0' cellspacing='0' cellpadding='0' style=' border:1px solid #EBEBEB;' >
  <tr>
    <td height='8'></td>
  </tr>
  <tr>
    <td height='35'  style='font-family:Gisha, Arial; font-size:15px; color:#0089d0; padding: 0 0 0 15px; font-weight:bold;'>Dear  {0}</td>
  </tr>
<tr>
    <td height='40'  style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; '>Thank you for submitting your feedback for training from Koenig.</td>
  </tr>

<tr>
    <td height='40'  style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; '>In case there is an error, please reply back to this email with your concern.</td>
  </tr>
<tr>
    <td height='40' style='font-family:Gisha, Arial; font-size:15px; color:#333; padding: 0 0 0 15px; font-weight:bold;color:#0089d0;'>Koenig Team</td>
  </tr>
</table>
</td></tr></table>
</body></html>", mailContent);

                    mail.Body = MailBody;
                    mail.BodyFormat = MailFormat.Html;
                    SmtpMail.Send(mail);
                    return true;
                }
                catch
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public void EmailTrainerScheduleClickedByClient(string trainer, string CCE, string assignmentid, string clientName, string cceemailid, string StdEmail, string SCID, string clientid, string courseid)
        {
            try
            {
                bool IsKoeTrainer = false;
                DataTable dt = new DataTable();
                // Do Not give option for freelancer - check trainer ='k' using assignment id
                string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "proc_LET_CheckFreelancerType";
                cmd.Parameters.AddWithValue("@scid", SCID);
                cmd.Parameters.AddWithValue("@clientId", clientid);
                cmd.Parameters.AddWithValue("@assignmentid", assignmentid);
                cmd.Parameters.AddWithValue("@courseid", courseid);
                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(dt);
                con.Close();

                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["TrainerType"].ToString().Trim() == "k")
                    {
                        IsKoeTrainer = true;
                    }
                }

                if (IsKoeTrainer)
                {
                    string htmlBody = string.Empty;

                    if (String.IsNullOrEmpty(clientName))
                    {
                        htmlBody += "Trainer : " + trainer + ", CCE : " + CCE + ", Assignment ID :" + assignmentid + ", Client :" + StdEmail;
                    }
                    else
                    {
                        htmlBody += "Trainer : " + trainer + ", CCE : " + CCE + ", Assignment ID :" + assignmentid + ", Client :" + clientName + " (" + StdEmail + ")";
                    }

                    //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                    //catch { }


                    try
                    {
                        //MailMessage mail = new MailMessage();
                        //mail.From = "info@koenig-solutions.com";
                        //mail.To = cceemailid;
                        //mail.Bcc = "avishek.singh@koenig-solutions.com;rohit.a@koenig-solutions.com;";
                        //string subject = "Trainer schedule clicked by client Via LET";
                        //mail.Subject = subject;

                        //mail.Body = html;
                        //mail.BodyFormat = MailFormat.Html;
                        //try
                        //{
                        //    SmtpMail.Send(mail);
                        //}
                        //catch
                        //{

                        //}

                        string html = @"<html><body>" + htmlBody + "</body></html>";
                        string toEmail = cceemailid;
                        string subject = "Trainer schedule clicked by client Via LET";
                        String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                        String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                        using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                        {
                            mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                            mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                            mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                            mail.Bcc.Add(new System.Net.Mail.MailAddress("rohit.a@koenig-solutions.com"));

                            mail.From = new System.Net.Mail.MailAddress(userName);
                            mail.Subject = subject;
                            mail.Body = html;
                            mail.IsBodyHtml = true;
                            System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                            client.Host = "smtp.office365.com";
                            client.Credentials = new System.Net.NetworkCredential(userName, password);
                            client.Port = 587;
                            client.EnableSsl = true;
                            client.Send(mail);
                        }


                        try
                        {
                            EmailMaintainLOG(html, subject, cceemailid, "info@koenig-solutions.com", "", "rohit.a@koenig-solutions.com", "Trainer schedule clicked by client Via LET", "", "2268");
                        }
                        catch
                        {

                        }
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
            }
        }

        public JsonResult GetFeedback(string Id, string scid)
        {
            try
            {
                DataTable dt = new DataTable();
                string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "proc_LET_GetFeedback";
                cmd.Parameters.AddWithValue("@clientid", Id);
                cmd.Parameters.AddWithValue("@scid", scid);
                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(dt);
                con.Close();

                return Json(new { Status = "Success" }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new { Status = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }

        public bool ErrorEmail(string to, string from, string subject, string error)
        {
            try
            {
                //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                //catch { return false; }

                try
                {
                    string emailList = string.Empty;
                    //MailMessage mail = new MailMessage();
                    //mail.To = to;
                    //mail.Bcc = to;
                    //mail.From = from;
                    //// mail.Bcc = "rohit.a@koenig-solutions.com";
                    //mail.Subject = subject;
                    //mail.Body = @"<html>
                    //            <body>
                    //            Error :<br/> " + error + "</body></html>";
                    //mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);


                    string toEmail = to;

                    string body = error;

                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));

                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = subject;
                        mail.Body = body;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }




                    return true;
                }
                catch
                {
                    return false;
                }

            }
            catch
            {
                return false;
            }

        }

        public JsonResult RequestRevisionClass()
        {
            try
            {
                var remark = Request.Form["revision-remarks"];
                var clientName = Request.Form["revision-client-name"];
                var assignmentId = Request.Form["revision-assignment-id"];
                var cceEmail = Request.Form["revision-cce-email"];
                var cceName = Request.Form["revision-cce-name"];
                var courseName = Request.Form["revision-course-name"];
                var clientid = Request.Form["revision-client-id"];

                if (EmailRevisionClass(cceName, cceEmail, clientName, assignmentId, courseName, remark))
                {
                    // insert revision class detail
                    try
                    {
                        DataTable dt = new DataTable();
                        string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                        SqlConnection con = new SqlConnection(constring);
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = con;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "proc_LET_RevisionClass";
                        cmd.Parameters.AddWithValue("@assignmentId", assignmentId);
                        cmd.Parameters.AddWithValue("@clientId", clientid);
                        cmd.Parameters.AddWithValue("@remark", remark);
                        cmd.CommandTimeout = 0;
                        SqlDataAdapter adp = new SqlDataAdapter(cmd);
                        adp.Fill(dt);
                        con.Close();
                    }
                    catch
                    {
                        ErrorEmail("avishek.singh@koenig-solutions.com", "avishek.singh@koenig-solutions.com", "Error in Revision class Insertion", "Error while inserting Feedback From Popup" + assignmentId + clientid);
                    }
                    return Json(new { Status = "Success" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    ErrorEmail("avishek.singh@koenig-solutions.com", "avishek.singh@koenig-solutions.com", "Error in Revision class Insertion", "Error while inserting Feedback From Popup" + assignmentId + clientid);
                    return Json(new { Status = "Error" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch
            {
                return Json(new { Status = "Oops! Something went wrong." }, JsonRequestBehavior.AllowGet);
            }
        }

        public bool EmailRevisionClass(string cceName, string cceEmail, string clientName, string assignmentid, string courseName, string remark)
        {
            try
            {
                //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                //catch { return false; }
                try
                {
                    string emailList = string.Empty;
                    // MailMessage mail = new MailMessage();

                    //mail.To = emailList;
                    //mail.Cc = cceEmail;
                    // mail.Bcc = "rohit.a@koenig-solutions.com;mohammad.muqtada@koenig-solutions.com;avishek.singh@koenig-solutions.com";
                    // mail.From = "info@koenig-solutions.com";
                    // mail.Bcc = "rohit.a@koenig-solutions.com";                    
                    // mail.Subject = subject;                  
                    //mail.Body = html;
                    //mail.BodyFormat = MailFormat.Html;

                    //try
                    //{
                    //    SmtpMail.Send(mail);
                    //}
                    //catch
                    //{
                    //}

                    string subject = "Revision class required by " + clientName;
                    if (!String.IsNullOrEmpty(cceEmail))
                    {
                        emailList = cceEmail + ";";
                    }

                    string html = @"<html>
                                <body>
                                Dear " + cceName + " ,<br/> Your client (" +
                              clientName +
                              ") of assignment ID (" + assignmentid + "), has requested a revision class for course (" +
                             courseName + ") with following remarks <br><br>" +
                             remark + "<br><br>Kindly arrange the same <br><br>Regard </body></html>";

                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(emailList));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("rohit.a@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("mohammad.muqtada@koenig-solutions.com"));
                        //  mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = subject;
                        mail.Body = html;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }



                    try
                    {
                        EmailMaintainLOG(html, subject, cceEmail, "info@koenig-solutions.com", "", "rohit.a@koenig-solutions.com", "Revision class request by client Via LET", "", "2268");
                    }
                    catch
                    {

                    }

                    return true;
                }
                catch
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }


        public ActionResult CountClick(int questionId)
        {
            string message = "SUCCESS";

            var model = UnitOfWork.KoenigDB.ProcQmsClickCounter(Convert.ToInt32(questionId));

            return Json(new { Message = message, JsonRequestBehavior.AllowGet });
        }

        public ActionResult CheckFileExist(int qustionId, string downloadLink, string courseName, string topicName)
        {
            string message = "SUCCESS";

            var model = UnitOfWork.KoenigDB.ProcQmsClickCounter(Convert.ToInt32(qustionId));

            var url = downloadLink;
            HttpWebResponse response = null;
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "HEAD";
            try
            {
                response = (HttpWebResponse)request.GetResponse();
            }
            catch (WebException ex)
            {
                SendEmailToFileNotExist(downloadLink, ex.ToString(), courseName, topicName);
                /* A WebException will be thrown if the status of the response is not `200 OK` */
            }
            finally
            {
                // Don't forget to close your response.
                if (response != null)
                {
                    response.Close();
                }
            }

            return Json(new { Message = message, JsonRequestBehavior.AllowGet });
        }

        [NonAction]
        public void SendEmailToFileNotExist(string filepath, string execp, string courseName, string topic)
        {
            string body = string.Empty;
            string emailId = string.Empty;
            body = body + " <b>Course:</b> " + courseName + "<br/>";
            body = body + " <b>Topic:</b> " + topic + "<br/>";
            body = body + filepath + " is not exist in QMS directoy.<br/>Please Correct.";
            // body = body + "<br/><br/>" + CurrentUrl()+ "Course/"+;

            //try { SmtpMail.SmtpServer = "LOCALHOST"; }
            //catch { }
            try
            {
                // MailMessage m1 = new MailMessage();

                // m1.To = "tm-atm@koenig-solutions.com";//"ravinder.kumar@koenig-solutions.com";
                // m1.Cc = "test@koenig-solutions.com";
                // m1.From = "info@koenig-solutions.com";
                // m1.Bcc = "Pradeep.deshwal@koenig-solutions.com;test@koenig-solutions.com;avishek.singh@koenig-solutions.com";
                // m1.Subject = "File does not exist - GHT";

                // m1.Body = body;
                // m1.BodyFormat = MailFormat.Html;
                // SmtpMail.Send(m1);


                string toEmail = "tm-atm@koenig-solutions.com";
                string subject = "File does not exist - GHT";
                String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("Pradeep.deshwal @koenig-solutions.com"));

                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            }
            catch
            {
                try
                {
                }
                catch
                {
                }
            }
        }

        [HttpPost]
        [Obsolete]
        public JsonResult AddViewCount(int View, string VideoURL, string vid, int CourseId)
        {
            bool status = true;
            string Message = string.Empty;
            string url = string.Empty;
            try
            {
                //DateTime curentDate = System.DateTime.Now;
                //var VURL = VideoURL.Split(',').ToList();
                //url = VURL.Where(x => x.Contains(vid)).FirstOrDefault();
                //tblYouTubeView _tblYouTubeView = UnitOfWork.RepoYouTubeView.Where(x => x.CourseId == CourseId && x.YoutubeURL == url &&
                //EntityFunctions.TruncateTime(x.CreatedOn) == curentDate.Date
                // ).FirstOrDefault();
                //// var anyCalls = UnitOfWork.RepoYouTubeView.Where(r => DbFunctions.TruncateTime(r.CreatedOn) == time.Date).ToList();
                //if (_tblYouTubeView != null)
                //{
                //    var YouTubeView = UnitOfWork.RepoYouTubeView.FirstOrDefault(x => x.Id == _tblYouTubeView.Id);
                //    YouTubeView.ViewCount = YouTubeView.ViewCount + 1;
                //    UnitOfWork.Commit();

                //}
                //else
                //{
                //    _tblYouTubeView = new tblYouTubeView();
                //    _tblYouTubeView.ViewCount = 1;
                //    _tblYouTubeView.YoutubeURL = url;
                //    _tblYouTubeView.CreatedOn = DateTime.Now;
                //    _tblYouTubeView.CourseId = CourseId;
                //    UnitOfWork.RepoYouTubeView.Add(_tblYouTubeView);
                //    UnitOfWork.Commit();

                //}
                status = true;
            }
            catch (Exception ex)
            {

                status = false;
                Message = ex.Message;
            }

            return Json(new { IsStatus = status, Message, url });
        }



        public void ExceptionMail(string toEmail, string subject, string EmailBody)
        {
            String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
            String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("maitri.rana@koenig-solutions.com"));
                //  mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }


        }

        public List<SelectListItem> get_assistant_list()
        {
            List<SelectListItem> ObjItem = new List<SelectListItem>();
            try
            {
                DataSet ds1 = new DataSet();
                string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "get_all_Assistant_LET";
                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds1);
                con.Close();



                for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                {
                    SelectListItem item = new SelectListItem();
                    item.Text = ds1.Tables[0].Rows[i]["assistant_name"].ToString();
                    item.Value = ds1.Tables[0].Rows[i]["assistant_id"].ToString();
                    item.Selected = true;
                    ObjItem.Add(item);
                }
                return ObjItem;
            }
            catch
            {
                return ObjItem;
            }

        }


        public ActionResult Stream(int id)
        {
            string filePath = Server.MapPath($"~/App_Data/Videos/Video.mp4");

            if (!System.IO.File.Exists(filePath))
                return HttpNotFound();

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            return new FileStreamResult(stream, "video/mp4");
        }
    }
}
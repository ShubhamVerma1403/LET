using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Wordprocessing;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using Koenig.AppService;
using Koenig.Web.Filter;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Koenig.Web.Utility;
using Microsoft.Practices.Unity;
using Newtonsoft.Json;
using NReco.PdfGenerator;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mail;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Xml;
using static iTextSharp.text.pdf.PdfDocument;





namespace Koenig.Web.Controllers
{
    public class AccountController : BaseController
    {
        #region Dependency
        //readonly string MacIp = string.Empty;
        //readonly string IP = string.Empty;
        //readonly string browserDetail = string.Empty;

        public AccountController()
        {
            //MacIp = SelectHelper.GetMacAddress();
            //IP = LET_Helper.GetIPAddress();
            //browserDetail = LET_Helper.GetBrowserDetails();
        }


        [Dependency]
        public ICourseService CourseService { get; set; }

        [Dependency]
        public ISsTable2Service SsTable2Service { get; set; }
        [Dependency]
        public IVendorService VendorService { get; set; }
        [Dependency]
        public ICaegoryListService CaegoryListService { get; set; }

        private static Dictionary<string, Tuple<int, DateTime>> loginAttempts = new Dictionary<string, Tuple<int, DateTime>>();
        private static readonly object lockObject = new object();

        // Adjust these values based on your requirements
        private const int MaxAttempts = 10;
        private static readonly TimeSpan TimeWindow = TimeSpan.FromMinutes(5);


        #endregion Dependency



        [AllowAnonymous]
        public ActionResult Index(string id, string pwd, string t = "0")
        {
            try
            {
                if (t == "1")
                {
                    SessionHelper _SessionHelper = new SessionHelper();
                    if (!string.IsNullOrEmpty(_SessionHelper.Cid))
                    {
                        this.Session.Clear();
                        this.Session.Abandon();
                    }

                    if (!String.IsNullOrEmpty(CustomCookies.UserName))
                    {
                        CustomCookies.IsRemembered = false;
                        CustomCookies.UserName = "";
                        CustomCookies.UserPassword = "";
                        CustomCookies.ClientId = "0";
                        CustomCookies._Id = "";
                        CustomCookies._up = "";
                    }

                    SqlParameter[] param = {
                        new SqlParameter("@client_email",id),
                         new SqlParameter("@password",pwd),
                        };
                    var result = clsExecuteReader<DirectLoginRequest>.ExecuteReader("usp_encrypt_decrypt", param);



                    if (!string.IsNullOrEmpty(result.client_email) && !string.IsNullOrEmpty(result.password))
                    {
                        SqlDataAccessLayer ob = new SqlDataAccessLayer();
                        SqlParameter[] sp = {
                     new SqlParameter("@user_login_id", result.client_email),
                       new SqlParameter("@pwd", result.password)
                        };

                        DataTable dt = ob.ExecuteDataset(CommandType.StoredProcedure, "proc_student_web_login_v6", sp).Tables[0]; //proc_student_web_login_v1

                        if (dt.Rows.Count > 0)
                        {
                            // Comment this later
                            CustomCookies.IsRemembered = true;
                            CustomCookies.UserName = result.client_email;
                            CustomCookies.UserPassword = "";
                            CustomCookies.ClientId = "0";
                            CustomCookies._Id = LET_Helper.EncryptString(dt.Rows[0]["StdId"].ToString().Trim());
                            CustomCookies._up = LET_Helper.EncryptString(result.password.Trim());

                            // LIVE
                            HttpContext.Session["UserId"] = dt.Rows[0]["StdId"].ToString();
                            HttpContext.Session["Name"] = dt.Rows[0]["Name"].ToString();
                            HttpContext.Session["Email"] = dt.Rows[0]["Email"].ToString();
                            HttpContext.Session["STCountry"] = dt.Rows[0]["Country"].ToString();
                            HttpContext.Session["UserLoginType"] = dt.Rows[0]["UserLoginType"].ToString();
                            HttpContext.Session["UserPwd"] = result.password;
                            HttpContext.Session["ProfilePath"] = dt.Rows[0]["ProfilePath"].ToString();
                            HttpContext.Session["STCompany"] = dt.Rows[0]["CompanyName"].ToString(); ;
                            HttpContext.Session["STDesignation"] = dt.Rows[0]["Designation"].ToString();
                            HttpContext.Session["RequestId"] = dt.Rows[0]["requestId"].ToString();
                            HttpContext.Session["_salt"] = LET_Helper.EncryptString(pwd);
                            HttpContext.Session["Cid"] = LET_Helper.EncryptString(dt.Rows[0]["StdId"].ToString());


                            // _SessionHelper.SetInSession<string>("UserId", dt.Rows[0]["StdId"].ToString());
                            //_SessionHelper.SetInSession<string>("Name", dt.Rows[0]["Name"].ToString());
                            //_SessionHelper.SetInSession<string>("Email", dt.Rows[0]["Email"].ToString());
                            //_SessionHelper.SetInSession<string>("STCountry", dt.Rows[0]["Country"].ToString());
                            //_SessionHelper.SetInSession<string>("UserLoginType", dt.Rows[0]["UserLoginType"].ToString());

                            //_SessionHelper.SetInSession<string>("UserId", result.StdId.ToString());
                            //_SessionHelper.SetInSession<string>("Name", result.Name);
                            //_SessionHelper.SetInSession<string>("Email", result.Email);
                            //_SessionHelper.SetInSession<string>("STCountry", result.Country);

                            //// Session["StdId"] = result.StdId;
                            //// Session["Name"] = result.Name;

                            #region make entry in genrate certificate table of student
                            //try
                            //{
                            //    DataSet ds1 = new DataSet();
                            //    string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                            //    SqlConnection con1 = new SqlConnection(constring);
                            //    SqlCommand cmd1 = new SqlCommand();
                            //    cmd1.Connection = con1;
                            //    cmd1.CommandType = CommandType.StoredProcedure;
                            //    cmd1.CommandText = "app_generate_certificate";
                            //    cmd1.Parameters.AddWithValue("@stdid", dt.Rows[0]["StdId"].ToString());
                            //    cmd1.CommandTimeout = 0;
                            //    SqlDataAdapter adp1 = new SqlDataAdapter(cmd1);
                            //    adp1.Fill(ds1);
                            //    con1.Close();
                            //}
                            //catch
                            //{
                            //}
                            #endregion

                            return Redirect("/student/index");
                        }
                        else
                        {
                            ExceptionMail("avishek.singh@koenig-solutions.com", "LET Login Error", "Invalid Login : " + result.client_email + " and " + result.password);
                            return Redirect("/account/login");
                        }
                    }
                    else
                    {
                        return Redirect("/account/login");
                    }
                }
                else
                {
                    try
                    {
                        string EncryptionKey = "MAKV2SPBNI99212";
                        id = id.Replace(" ", "+");
                        byte[] cipherBytes = Convert.FromBase64String(id);
                        using (System.Security.Cryptography.Aes encryptor = System.Security.Cryptography.Aes.Create())
                        {
                            System.Security.Cryptography.Rfc2898DeriveBytes pdb = new System.Security.Cryptography.Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                            encryptor.Key = pdb.GetBytes(32);
                            encryptor.IV = pdb.GetBytes(16);
                            using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
                            {
                                using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, encryptor.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
                                {
                                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                                    cs.Close();
                                }
                                id = System.Text.Encoding.Unicode.GetString(ms.ToArray());
                            }
                        }


                        pwd = pwd.Replace(" ", "+");
                        byte[] cipherBytesp = Convert.FromBase64String(pwd);
                        using (System.Security.Cryptography.Aes encryptor = System.Security.Cryptography.Aes.Create())
                        {
                            System.Security.Cryptography.Rfc2898DeriveBytes pdb = new System.Security.Cryptography.Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                            encryptor.Key = pdb.GetBytes(32);
                            encryptor.IV = pdb.GetBytes(16);
                            using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
                            {
                                using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, encryptor.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
                                {
                                    cs.Write(cipherBytesp, 0, cipherBytesp.Length);
                                    cs.Close();
                                }
                                pwd = System.Text.Encoding.Unicode.GetString(ms.ToArray());
                            }
                        }

                        SessionHelper _SessionHelper = new SessionHelper();
                        if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(pwd))
                        {


                            var result = UnitOfWork.KoenigDB.proc_student_web_login_v1(id, pwd).FirstOrDefault();
                            if (result != null)
                            {
                                _SessionHelper.SetInSession<string>("UserId", result.StdId.ToString());
                                _SessionHelper.SetInSession<string>("Name", result.Name);
                                _SessionHelper.SetInSession<string>("Email", result.Email);
                                _SessionHelper.SetInSession<string>("STCountry", result.Country);
                                return Redirect("/student/index");
                            }
                            else
                            {
                                return Redirect("/account/login");
                            }
                        }
                        else
                        {
                            return Redirect("/account/login");
                        }
                    }
                    catch (Exception ex)
                    {
                        return Redirect("/account/login");
                    }
                }
            }
            catch (Exception ex)
            {
                return Redirect("/account/login");
            }
        }


        // GET: StudentLogin
        [AllowAnonymous]
        public ActionResult Login()
        {
            SessionHelper _SessionHelper = new SessionHelper();
            if (!string.IsNullOrEmpty(_SessionHelper.Cid))
            {
                // check cookies and relogin 
                return Redirect("/student/index");
            }
            else
            {
                if (!string.IsNullOrEmpty(CustomCookies._Id))
                {
                    Relogin();
                }
            }

            // return Redirect("/login");

            LoginViewModel model = new LoginViewModel();
            try
            {
                model.VideoUrl = GetLETVideo();
            }
            catch { }
            model.RememberMe = CustomCookies.IsRemembered;
            model.Email = "";
            model.Password = "";
            model.IsPDFGeneration = false;
            return View(model);
        }
        public ActionResult LoginAE(bool val)
        {
            SessionHelper _SessionHelper = new SessionHelper();
            if (!string.IsNullOrEmpty(_SessionHelper.Cid))
            {
                // check cookies and relogin 
                return Redirect("/student/index");
            }
            else
            {
                if (!string.IsNullOrEmpty(CustomCookies._Id))
                {
                    Relogin();
                }
            }

            // return Redirect("/login");

            LoginViewModel model = new LoginViewModel();
            try
            {
                model.VideoUrl = GetLETVideo();
            }
            catch { }
            model.RememberMe = CustomCookies.IsRemembered;
            model.Email = "";
            model.Password = "";
            model.UserAlreadyExist = val;

            return View("~/Views/Account/Login.cshtml", model);
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult ResetPassword(string encryptedStdid, int form = 0)
        {
            if (string.IsNullOrEmpty(encryptedStdid))
            {
                return Redirect("/login");
            }
            try
            {
                string stdid = LET_Helper.DecryptString(encryptedStdid.Replace("{", "").Replace("}", ""));
                LOG_C(string.Empty, stdid, string.Empty, string.Empty, string.Empty, "Reset Password Link Clicked", "Reset Password Link Clicked ", "Student", "Reset Password Link Clicked " + encryptedStdid);
                if (!string.IsNullOrEmpty(stdid))
                {
                    int Clienttid = int.Parse(stdid);
                    var StudentDetail = UnitOfWork.KoenigDB.MST_STUDENTDETAILS.Where(x => x.StdId == Clienttid).FirstOrDefault();
                    if (StudentDetail != null)
                    {
                        ResetPasswordViewModel model = new ResetPasswordViewModel();
                        model.stdId = stdid;
                        model.LoginCount = form;
                        return View(model);
                    }
                    else
                    {
                        return Redirect("/login");
                    }
                }
                else
                {
                    return Redirect("/login");
                }
            }
            catch (Exception ex)
            {
                return Redirect("/login");
            }
        }

        [HttpPost]
        public ActionResult ResetPassword()
        {
            var message = string.Empty;
            var status = false;
            try
            {
                var sessionHelper = new SessionHelper();
                var newPassword = Request.Form["new-password"];
                var confirmPassword = Request.Form["confirm-password"];
                var clientId = Request.Form["client-id"];
                int StdId = 0;
                try
                {
                    StdId = int.Parse(clientId);
                }
                catch { }

                if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
                {
                    message = "All fields are mandatory";
                }
                else if (newPassword.ToString() != confirmPassword.ToString())
                {
                    message = "Password did not match. Please retype";
                }
                else if (StdId == 0)
                {
                    message = "Invalid Url";
                }
                else
                {
                    DataTable dt = new DataTable();
                    string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con = new SqlConnection(constring);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Proc_LET_V1";
                    cmd.Parameters.AddWithValue("@stdId", StdId);
                    cmd.Parameters.AddWithValue("@newpassword", newPassword.Trim());
                    cmd.Parameters.AddWithValue("@type", 52);
                    cmd.CommandTimeout = 0;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(dt);
                    con.Close();

                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["msg"].ToString() == "Failure")
                        {
                            message = "Oops! Something went wrong.";
                        }
                        else if (dt.Rows[0]["msg"].ToString() == "Success")
                        {
                            message = "Password changed successfully !!!!";
                            status = true;
                            try
                            {
                                if (!string.IsNullOrEmpty(dt.Rows[0]["Email"].ToString()))
                                {
                                    CustomCookies.UserName = dt.Rows[0]["Email"].ToString();
                                }
                            }
                            catch { }
                            LOG_C(string.Empty, StdId.ToString(), string.Empty, string.Empty, string.Empty, "Password Updated", "Reset Password Done", "Student", "Password Updated to " + newPassword.Trim());

                        }
                        else
                        {
                            message = "Oops! Something went wrong.";
                        }
                    }
                    else
                    {
                        message = "Oops! Something went wrong.";
                        status = false;
                    }

                }


                try
                {
                    //LOG_COMMON(clientId, "0", "", "0", "Change Password", "Change Password", "Student", "0", "Change Password");

                }
                catch
                {

                }

            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("A potentially dangerous"))
                {
                    message = "Charater like (<,>,/) Not Allowed.";
                }
                else
                {
                    message = "Oops! Something went wrong.";
                }

            }

            return Json(new { message, status }, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public ActionResult Relogin()
        {
            try
            {
                string IP = LET_Helper.GetIPAddress();
                string browserDetail = LET_Helper.GetBrowserDetails();

                // relogin with cookies
                string checkUsername = LET_Helper.DecryptString(CustomCookies._Id);
                string CHeckUserPassword = LET_Helper.DecryptString(CustomCookies._up);

                SqlDataAccessLayer ob = new SqlDataAccessLayer();

                //SqlParameter[] sp = {
                //     new SqlParameter("@user_login_id", checkUsername),
                //       new SqlParameter("@pwd", CHeckUserPassword)
                //};

                SqlParameter[] sp = {
                     new SqlParameter("@user_login_id", checkUsername),
                       new SqlParameter("@pwd", CHeckUserPassword),
                        new SqlParameter("@ipaddress", IP),
                        new SqlParameter("@browser", browserDetail),
                };


                // 172 ip
                DataTable dt = ob.ExecuteDataset(CommandType.StoredProcedure, "proc_student_web_login_v6", sp).Tables[0]; //proc_student_web_login_v1

                if (dt.Rows.Count > 0)
                {
                    CustomCookies.IsRemembered = true;
                    CustomCookies.UserName = checkUsername;
                    CustomCookies.UserPassword = "";
                    CustomCookies.ClientId = "0";
                    CustomCookies._Id = LET_Helper.EncryptString(dt.Rows[0]["StdId"].ToString().Trim());
                    CustomCookies._up = LET_Helper.EncryptString(CHeckUserPassword);

                    HttpContext.Session["UserId"] = dt.Rows[0]["StdId"].ToString();
                    HttpContext.Session["Name"] = dt.Rows[0]["Name"].ToString();
                    HttpContext.Session["Email"] = dt.Rows[0]["Email"].ToString();
                    HttpContext.Session["STCountry"] = dt.Rows[0]["Country"].ToString();
                    HttpContext.Session["UserLoginType"] = dt.Rows[0]["UserLoginType"].ToString();
                    HttpContext.Session["UserPwd"] = "GTH";
                    HttpContext.Session["RequestId"] = dt.Rows[0]["requestId"].ToString();
                    HttpContext.Session["_salt"] = LET_Helper.EncryptString(CHeckUserPassword);
                    HttpContext.Session["Cid"] = LET_Helper.EncryptString(dt.Rows[0]["StdId"].ToString()); //client id
                    HttpContext.Session["ProfilePath"] = dt.Rows[0]["ProfilePath"].ToString();
                    HttpContext.Session["STCompany"] = dt.Rows[0]["CompanyName"].ToString(); ;
                    HttpContext.Session["STDesignation"] = dt.Rows[0]["Designation"].ToString();
                    return Redirect("/student/index");
                }
                else
                {
                    return Redirect("/login");
                }
            }
            catch
            {
                return Redirect("/login");
            }
        }


        [AllowAnonymous]
        public ActionResult GetLogin()
        {
            LoginViewModel model = new LoginViewModel();
            model.RememberMe = CustomCookies.IsRemembered;
            model.Email = CustomCookies.UserName;
            model.Password = CustomCookies.UserPassword;

            return PartialView(@"~\Views\Shared\_PvLogin.cshtml", model);
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult RevisionRequestPage(string token)
        {
            StudentModel st = new StudentModel();
            st.StudentAssignment = new StudentAssignmentModel();
            try
            {

                //if(token == "456")
                //{

                //    st.error = "Invalid URL";
                //    return View("~/Views/Student/pv_RevisionRequest.cshtml", st);
                //}

                //string paramData = "2925|7817982|186964|Kenya|11232|278860";
                //token = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(paramData));
                LOG_C(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Revision Request via Email URL clicked", "Revision Request via Email URL clicked", "LET STUDENT", token);

                
                
                if (string.IsNullOrEmpty(token))
                {
                    st.error = "Invalid URL";
                    return View("~/Views/Student/pv_RevisionRequest.cshtml", st);
                }

                string decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(token));
                var parts = decoded.Split('|');

                if (parts.Length < 6)
                {
                    st.error = "Invalid URL";
                    return View("~/Views/Student/pv_RevisionRequest.cshtml", st);
                }



                st.StudentAssignment.TrainerEmpId = Convert.ToInt32(parts[0]);
                st.ClientId = Convert.ToInt32(parts[1]);
                st.StudentAssignment.TrainerBatchId = Convert.ToInt32(parts[2]);
                st.StudentAssignment.CourseId = Convert.ToInt32(parts[4]);
                st.StudentAssignment.SCID = Convert.ToInt32(parts[5]);
                st.clientCountry = parts[3];


                string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                DataTable dt = new DataTable();

                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Proc_GetRevisionData";
                cmd.Parameters.AddWithValue("@emp_id", parts[0]);
                cmd.Parameters.AddWithValue("@assignmentid", parts[2]);
                cmd.Parameters.AddWithValue("@stdid", parts[1]);
                cmd.Parameters.AddWithValue("@courseId", parts[4]);
                cmd.Parameters.AddWithValue("@SCId", parts[5]);
                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(dt);
                con.Close();

                if (dt.Rows.Count > 0 || dt != null)
                {
                    if (!Convert.ToBoolean(dt.Rows[0]["Output"]))
                    {
                        st.StudentAssignment.CCEmail = dt.Rows[0]["CSMEmail"].ToString();
                        st.StudentAssignment.TrainerEmail = dt.Rows[0]["TrainerEmail"].ToString();
                        st.StudentAssignment.StdEmail = dt.Rows[0]["Email"].ToString();
                        st.StudentAssignment.CName = dt.Rows[0]["CourseName"].ToString();
                        st.StudentAssignment.StdName = dt.Rows[0]["Name"].ToString();
                    }
                    st.StudentAssignment.IsRevisionRequested = Convert.ToBoolean(dt.Rows[0]["Output"]);
                    if (!string.IsNullOrEmpty(dt.Rows[0]["Message"].ToString()))
                    {
                        st.error = dt.Rows[0]["Message"].ToString();
                        return View("~/Views/Student/pv_RevisionRequest.cshtml", st);
                    }
                }
                st.error = "";
                return View("~/Views/Student/pv_RevisionRequest.cshtml", st);
            }
            catch
            {
                st.error = "Something went wrong. Please try again later !!";
                return View("~/Views/Student/pv_RevisionRequest.cshtml", st);
            }
        }

        [AllowAnonymous]
        public JsonResult RevisionRequestv1(string empId, string stdid, string assignmentId, string country, string courseId)
        {
            try
            {
                string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                DataTable dt = new DataTable();

                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Proc_get_trainer_RC_V2";
                cmd.Parameters.AddWithValue("@emp_id", empId);
                cmd.Parameters.AddWithValue("@assignmentid", assignmentId);
                cmd.Parameters.AddWithValue("@stdid", stdid);
                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(dt);
                con.Close();

                if (dt == null  || (dt != null && dt.Rows.Count == 0))
                {
                    return Json(new { status = "not found" }, JsonRequestBehavior.AllowGet);
                }
                if (dt.Rows.Count > 0 || dt != null)
                {
                    List<DateTime> dateList = new List<DateTime>();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        dateList.Add(Convert.ToDateTime(dt.Rows[i]["Date"].ToString()));
                    }

                    var TimeZoneList = UnitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
                    var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
                    var TList = new SelectList(TimeZoneList.OrderBy(x => x.TimeZoneAbbreviation).ToList(), "Id", "TimeZoneAbbreviation", Zone.ZoneById);
                    return Json(new { status = "success", DateList = dateList, timezonelist = TList }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { status = "not found" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "fail" }, JsonRequestBehavior.AllowGet);
            }

        }


        [HttpPost]
        [ValidateInput(false)]
        public JsonResult BookRevisionClass(string trainerId, string clientId, string assignmentId,
         string requestedDate, string timeZoneId, string email, string csmEmail, string traineEmail, string courseName, string type)
        {
            try
            {

                string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                DataTable dt = new DataTable();

                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Proc_AutoCard_For_Revision_Email";
                cmd.Parameters.AddWithValue("@TrainerEmpId", trainerId);
                cmd.Parameters.AddWithValue("@ClientId", clientId);
                cmd.Parameters.AddWithValue("@AssignmentId1", assignmentId);
                cmd.Parameters.AddWithValue("@email", string.Empty);
                cmd.Parameters.AddWithValue("@RequestedStartDate", requestedDate);
                cmd.Parameters.AddWithValue("@RequestedEndDate", requestedDate);
                cmd.Parameters.AddWithValue("@timeZoneId", timeZoneId);
                cmd.Parameters.AddWithValue("@type", type);

                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(dt);
                con.Close();
                var StTime = "09:00:00";
                var edTime = "13:00:00";
                var sDate = requestedDate;
                var duration = "4";
                var timeZone = "";
                if (dt != null && dt.Rows.Count > 0)
                {
                    StTime = dt.Rows[0]["StartTime"].ToString();
                    edTime = dt.Rows[0]["EndTime"].ToString();
                    sDate = dt.Rows[0]["StartDate"].ToString();
                    duration = dt.Rows[0]["Duration"].ToString();
                    timeZone = dt.Rows[0]["TimeZone"].ToString();

                    var linkObj = CreateMeetingLinkForRevisionClass1(assignmentId, clientId, StTime, edTime, sDate, traineEmail, csmEmail, email, duration);

                    if (linkObj != null)
                    {
                        //var body = "<div style=\"margin: 5px 0;\">\r\n  <div>Dear Team</div>\r\n  <div><br />As per client's request, revision session has been scheduled.</div>\r\n " +
                        //    " <div>&nbsp;</div>\r\n  <div>Please find the details as below:</div>\r\n " +
                        //    " <div>&nbsp;</div>\r\n  <div>&nbsp;</div>\r\n  <div>Date: " + sDate + "</div>\r\n " +
                        //    " <div>Time: " + StTime + " to " + edTime + "</div>\r\n  <div>Meeting Link : " + linkObj.MeetingLink + "</div>\r\n  <div>&nbsp;</div>\r\n " +
                        //    " <div>&nbsp;</div>\r\n  <div>Thanks</div>\r\n  <div>&nbsp;</div>\r\n  <div>Reference #" + assignmentId + "</div>\r\n</div>";

                        //SendEmail(traineEmail, "asd@koenig-solutions.com;" + csmEmail, "maitri.rana@koenig-solutions.com", "Revision Class requested by Client", body);
                        return Json(new { status = "success", MeetingData = linkObj, timeZone = timeZone, date = sDate }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { status = "fail" }, JsonRequestBehavior.AllowGet);
                    }
                }


                return Json(new { status = "success" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "fail" }, JsonRequestBehavior.AllowGet);
            }

        }

        private CreateTeamMeetingResponse CreateMeetingLinkForRevisionClass1(string assignmentId, string clientId, string StTime, string edTime, string sDate, string trainerEmail, string CSMEmail, string clientEMail, string Duration)
        {
            try
            {

                //string meetingDateString = Convert.ToDateTime(_model.MeetingDate).ToString("dd-MMM-yyyy");
                string meetingDateString = Convert.ToDateTime(sDate).ToString("dd-MMM-yyyy");
                string stimeString = StTime;
                string etimeString = edTime;
                CreateTeamMeetingResponse obj = new CreateTeamMeetingResponse();
                string StartDateTime = $"{meetingDateString} {stimeString}";
                string EndDateTime = $"{meetingDateString} {etimeString}";
                APIAttributes model = new APIAttributes();
                //model.ComplusaryAttendee = string.Concat(_model.TrainerEmail, ";", _model.CCEEmail);
                //model.OptionalAttendee = string.Concat("maitri.rana@koenig-solutions.com");
                model.ComplusaryAttendee = trainerEmail;
                model.OptionalAttendee = string.Concat("Tejaji.Rabari@koenig-solutions.com");
                // model.OptionalAttendee = "";
                model.SubjectAttachment = "";
                model.Subject = "Revision Class";
                model.Body = "Revision Class";
                model.StartDateTime = StartDateTime;
                model.EndDateTime = Convert.ToDateTime(model.StartDateTime).AddHours(8).ToString("dd-MMM-yyyy HH:mm:ss");
                //model.EndDateTime = EndDateTime;
                // model.OrgniserEmailId = _model.TrainerEmail;
                model.OrgniserEmailId = "Tejaji.Rabari@koenig-solutions.com";
                model.OrgniserEmailPassowrd = "N/A";
                model.Duration = Duration;

                try
                {
                    using (var client = new HttpClient())
                    {
                        var json = JsonConvert.SerializeObject(model);
                        var data = new StringContent(json, Encoding.UTF8, "application/json");
                        var requestUri = "https://api.koenig-solutions.com/Dhanya/GetTeamMeetingDetails";

                        var result = client.PostAsync(requestUri, data).Result;
                        var responseData = result.Content.ReadAsStringAsync().Result;
                        obj = JsonConvert.DeserializeObject<CreateTeamMeetingResponse>(responseData);
                    }
                }
                catch (Exception ex)
                {
                    return null;
                }
                return obj;
            }
            catch
            {
                return null;
            }

        }


        public JsonResult SendRevisionClassConfirmation(string trainerEmail, string assignmentId, string MeetingLink, string MeetingId, string stdId, string timeZone, string CSMEmail, string RequestedDate, string courseId)
        {
            try
            {
                string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                DataTable dt2 = new DataTable();
                SqlConnection con1 = new SqlConnection(constring);
                SqlCommand cmd1 = new SqlCommand();
                cmd1.Connection = con1;
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.CommandText = "Proc_InsertRevisionClassMeetingLink";
                cmd1.Parameters.AddWithValue("@TrainerEmail", trainerEmail);
                cmd1.Parameters.AddWithValue("@AssignmentId", assignmentId);
                cmd1.Parameters.AddWithValue("@URL", MeetingLink);
                cmd1.Parameters.AddWithValue("@MeetingId", MeetingId);
                cmd1.Parameters.AddWithValue("@ClientId", stdId);
                cmd1.Parameters.AddWithValue("@CourseId", courseId);
                cmd1.Parameters.AddWithValue("@timeZone", timeZone);
                cmd1.Parameters.AddWithValue("@RequestedDate", RequestedDate);
                cmd1.Parameters.AddWithValue("@CSMEmail", CSMEmail);
                cmd1.CommandTimeout = 0;
                SqlDataAdapter adp1 = new SqlDataAdapter(cmd1);
                adp1.Fill(dt2);
                con1.Close();
                var trainermail = string.Empty;
                var body = string.Empty;
                if (dt2 != null && dt2.Rows.Count > 0)
                {
                    trainermail = dt2.Rows[0]["TrainerMail"].ToString();
                    body = dt2.Rows[0]["Body"].ToString();
                }
                return Json(new { status = "success", trainerbody = trainermail, body = body }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new { status = "fail" }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpPost]
        [AllowAnonymous]
        // [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            SessionHelper _SessionHelper = new SessionHelper();

            #region code commented
            //if (!ModelState.IsValid)
            //{
            //    string errorStr = string.Empty;
            //    foreach (ModelState modelState in ViewData.ModelState.Values)
            //    {
            //        foreach (ModelError error in modelState.Errors)
            //        {
            //            errorStr = errorStr + error.ErrorMessage;
            //        }
            //    }
            //    ModelState.AddModelError("", errorStr);
            //    return View(model);
            //}
            #endregion
            string GoogleSignin = model.IsFromGoogleSignIn == "2" ? " using Gmail" : "";

            try
            {

                #region code commented
                // var result = UnitOfWork.KoenigDB.proc_student_web_login_v1(model.Email, model.Password).FirstOrDefault();

                // string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                // SqlConnection con = new SqlConnection(constring);
                // SqlCommand cmd = new SqlCommand();
                // cmd.Connection = con;
                // cmd.CommandType = CommandType.StoredProcedure;
                // cmd.CommandText = "proc_student_web_login_v1";
                //// cmd.Parameters.AddWithValue("@type", 1);
                // cmd.Parameters.AddWithValue("@user_login_id", model.Email.Trim());
                // cmd.Parameters.AddWithValue("@pwd", model.Password.Trim());
                // cmd.CommandTimeout = 0;
                // SqlDataAdapter adp = new SqlDataAdapter(cmd);
                // adp.Fill(dt);
                // con.Close();
                // SqlDataAccessLayer obj = new SqlDataAccessLayer();

                #endregion

                DataTable dt = new DataTable();

                string IP = LET_Helper.GetIPAddress();
                string browserDetail = LET_Helper.GetBrowserDetails();
                if (IsRateLimited(IP))
                {
                    ModelState.AddModelError("", "Too many Login Attempts. Please Try again after sometime.");
                    return View(model);
                }
                ViewBag.ParameterValue = 0;
                if (model.IsFromGoogleSignIn == "2")
                {
                    var StudentDetail = UnitOfWork.KoenigDB.MST_STUDENTDETAILS.Where(x => x.Email == model.Email && (x.IsActive ?? true) && (x.Duplicate == 0)).FirstOrDefault();
                    if (StudentDetail != null)
                    {
                        model.Password = !string.IsNullOrEmpty(StudentDetail.StdPwd) ? StudentDetail.StdId.ToString() : StudentDetail.StdPwd;
                    }
                    else
                    {
                        ViewBag.ParameterValue = 1;
                        GoogleSignin = GoogleSignin + " :Email id does not exist ";
                        LOG_COMMON(model.Email.Trim(), string.Empty, "Invalid Login", GoogleSignin);
                        return View(model);
                        // return Json(new { showAlert = true });
                    }
                }

                SqlDataAccessLayer ob = new SqlDataAccessLayer();
                SqlParameter[] sp = {
                     new SqlParameter("@user_login_id", model.Email.Trim()),
                       new SqlParameter("@pwd", model.Password.Trim()),
                        new SqlParameter("@ipaddress", IP),
                        new SqlParameter("@browser", browserDetail)
                        ,new SqlParameter("@isFromGmail", model.IsFromGoogleSignIn == "2")
                         ,new SqlParameter("@isFromPDFGeneration", model.IsPDFGeneration)
                };
                DataSet ds = new DataSet();
                ds = ob.ExecuteDataset(CommandType.StoredProcedure, "Proc_LET_Login", sp);
                // ds = ob.ExecuteDataset(CommandType.StoredProcedure, "proc_student_web_login_v6", sp);
                dt = ds.Tables[0]; //proc_student_web_login_v1

                #region code commented
                // SqlParameter[] pr{
                //         new SqlParameter("@user_login_id", model.Email.Trim()),
                //         new SqlParameter("@pwd", model.Password.Trim())
                // }; 
                // dt = obj.ExecuteDataset(CommandType.StoredProcedure, "proc_student_web_login_v1", pr);
                // if (result != null)
                #endregion

                DataTable dt2 = new DataTable();
                var clientId = "";
                var message = "Invalid Login Attempt.";
                try
                {
                    dt2 = ds.Tables[1];
                    if (dt2.Rows.Count > 0)
                    {
                        model.IsFirstTimeLogin = true;

                        model.IsFirstTimeLogin = Convert.ToBoolean(dt2.Rows[0]["IsFirstTimeLogin"].ToString());

                        //model.IsFirstTimeLogin = true;
                        message = Convert.ToString(dt2.Rows[0]["IsAssignmentIdPwd"].ToString());
                        //model.IsOldPwd = Convert.ToString(dt2.Rows[0]["IsOldPwd"].ToString());
                        //model.NoOfDaysPwdChange = Convert.ToInt32(dt2.Rows[0]["NoOfDaysPwdChange"].ToString());
                    }
                }
                catch { }



                //if (dt2.Rows.Count > 0 && Convert.ToBoolean(dt2.Rows[0]["IsSecondTimeLogin"].ToString()))
                //{
                //    model.IsSecondTimeLogin = Convert.ToBoolean(dt2.Rows[0]["IsSecondTimeLogin"].ToString());
                //    model.IsFirstTimeLogin = Convert.ToBoolean(dt2.Rows[0]["IsFirstTimeLogin"].ToString());
                //    clientId = dt2.Rows[0]["StdId"].ToString();
                //    var model1 = GetModelData(model.Email.Trim(), "3");
                //    var encryptedStdid = LET_Helper.EncryptString(clientId);
                //    string redirectUrl = $"https://www.mykoenig.com/Account/ResetPassword?encryptedStdid={encryptedStdid}&form=2";
                //    return Redirect(redirectUrl);
                //}
                //else 
                if (dt.Rows.Count > 0)
                {
                    #region login
                    // Comment this later
                    CustomCookies.IsRemembered = true;
                    CustomCookies.UserName = model.Email.Trim();
                    CustomCookies.UserPassword = "";
                    CustomCookies.ClientId = dt.Rows[0]["StdId"].ToString(); ;

                    CustomCookies._Id = LET_Helper.EncryptString(model.Email.Trim());
                    CustomCookies._up = LET_Helper.EncryptString(model.Password.Trim());

                    // LIVE
                    HttpContext.Session["UserId"] = dt.Rows[0]["StdId"].ToString();
                    HttpContext.Session["Name"] = dt.Rows[0]["Name"].ToString();
                    HttpContext.Session["Email"] = dt.Rows[0]["Email"].ToString();
                    HttpContext.Session["STCountry"] = dt.Rows[0]["Country"].ToString();
                    HttpContext.Session["UserLoginType"] = dt.Rows[0]["UserLoginType"].ToString();
                    HttpContext.Session["UserPwd"] = "GTH";
                    HttpContext.Session["RequestId"] = dt.Rows[0]["requestId"].ToString();
                    HttpContext.Session["_salt"] = LET_Helper.EncryptString(model.Password);
                    HttpContext.Session["Cid"] = LET_Helper.EncryptString(dt.Rows[0]["StdId"].ToString()); //client id 
                    HttpContext.Session["ProfilePath"] = dt.Rows[0]["ProfilePath"].ToString();
                    HttpContext.Session["STCompany"] = dt.Rows[0]["CompanyName"].ToString(); ;
                    HttpContext.Session["STDesignation"] = dt.Rows[0]["Designation"].ToString();
                    try
                    {
                        HttpContext.Session["SecondaryEmail"] = dt.Rows[0]["SecondaryEmail"].ToString();
                        if (dt2.Rows.Count > 0)
                        {
                            HttpContext.Session["IsSecondTimeLogin"] = Convert.ToBoolean(dt2.Rows[0]["IsSecondTimeLogin"].ToString());
                            HttpContext.Session["IsFirstTimeLogin"] = Convert.ToBoolean(dt2.Rows[0]["IsFirstTimeLogin"].ToString());
                        }
                    }
                    catch { }


                    #region code commented
                    // _SessionHelper.SetInSession<string>("UserId", dt.Rows[0]["StdId"].ToString());
                    //_SessionHelper.SetInSession<string>("Name", dt.Rows[0]["Name"].ToString());
                    //_SessionHelper.SetInSession<string>("Email", dt.Rows[0]["Email"].ToString());
                    //_SessionHelper.SetInSession<string>("STCountry", dt.Rows[0]["Country"].ToString());
                    //_SessionHelper.SetInSession<string>("UserLoginType", dt.Rows[0]["UserLoginType"].ToString());

                    //_SessionHelper.SetInSession<string>("UserId", result.StdId.ToString());
                    //_SessionHelper.SetInSession<string>("Name", result.Name);
                    //_SessionHelper.SetInSession<string>("Email", result.Email);
                    //_SessionHelper.SetInSession<string>("STCountry", result.Country);

                    //// Session["StdId"] = result.StdId;
                    //// Session["Name"] = result.Name;

                    #region make entry in genrate certificate table of student
                    // already doen in this proc proc_student_web_login_v4
                    //try
                    //{
                    //    DataSet ds1 = new DataSet();
                    //    string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    //    SqlConnection con1 = new SqlConnection(constring);
                    //    SqlCommand cmd1 = new SqlCommand();
                    //    cmd1.Connection = con1;
                    //    cmd1.CommandType = CommandType.StoredProcedure;
                    //    cmd1.CommandText = "app_generate_certificate";
                    //    cmd1.Parameters.AddWithValue("@stdid", dt.Rows[0]["StdId"].ToString());
                    //    cmd1.CommandTimeout = 0;
                    //    SqlDataAdapter adp1 = new SqlDataAdapter(cmd1);
                    //    adp1.Fill(ds1);
                    //    con1.Close();
                    //}
                    //catch
                    //{
                    //}
                    #endregion

                    #endregion
                    try
                    {
                        LOG_COMMON(model.Email.Trim(), model.Password.Trim(), "Login Success", GoogleSignin);

                        ResetLoginAttempts(IP);
                    }
                    catch
                    {
                    }

                    return Redirect("/student/index");

                    #endregion
                }

                else
                {

                    LOG_COMMON(model.Email.Trim(), model.Password.Trim(), message, GoogleSignin);
                    IncrementLoginAttempts(IP);
                    ExceptionMail("avishek.singh@koenig-solutions.com", "LET Login Error", "Invalid Login : " + model.Email.Trim() + " and " + model.Password.Trim());
                    if (model.IsFromGoogleSignIn == "2")
                    {
                        return Content("<script>alert('Alert message');</script>");
                    }
                    else
                    {
                        ModelState.AddModelError("", message);
                        return View(model);
                    }
                }
            }
            catch (Exception Ex)
            {
                ExceptionMail("maitri.rana@koenig-solutions.com", "LET Login Error", "Error :" + Ex.StackTrace);
                ModelState.AddModelError("", "Something went wrong ! Please try again later.");
                return View(model);
            }
        }

        private bool IsRateLimited(string ipAddress)
        {
            lock (lockObject)
            {
                if (loginAttempts.TryGetValue(ipAddress, out var attemptInfo))
                {
                    if (DateTime.Now - attemptInfo.Item2 > TimeWindow)
                    {
                        // Reset the attempts if the time window has elapsed
                        ResetLoginAttempts(ipAddress);
                    }
                    else if (attemptInfo.Item1 >= MaxAttempts)
                    {
                        // IP address is rate-limited
                        return true;
                    }
                }

                return false;
            }
        }


        private void IncrementLoginAttempts(string ipAddress)
        {
            lock (lockObject)
            {
                if (loginAttempts.TryGetValue(ipAddress, out var attemptInfo))
                {
                    loginAttempts[ipAddress] = new Tuple<int, DateTime>(attemptInfo.Item1 + 1, attemptInfo.Item2);
                }
                else
                {
                    // First attempt for this IP address
                    loginAttempts[ipAddress] = new Tuple<int, DateTime>(1, DateTime.Now);
                }
            }
        }


        private void ResetLoginAttempts(string ipAddress)
        {
            lock (lockObject)
            {
                loginAttempts.Remove(ipAddress);
            }
        }

        public string GetIPAddress()
        {
            try
            {
                System.Web.HttpContext context = System.Web.HttpContext.Current;
                string ipAddress = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

                if (!string.IsNullOrEmpty(ipAddress))
                {
                    string[] addresses = ipAddress.Split(',');
                    if (addresses.Length != 0)
                    {
                        return addresses[0];
                    }
                }

                return context.Request.ServerVariables["REMOTE_ADDR"];
            }
            catch
            {
                return "-1";
            }
        }


        // depriciated
        private async void insertLog(string email, string password, string exceptionMsg)
        {
            try
            {
                string ipaddress = GetIPAddress();

                DataSet ds1 = new DataSet();
                string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con1 = new SqlConnection(constring);
                SqlCommand cmd1 = new SqlCommand();
                cmd1.Connection = con1;
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.CommandText = "Proc_LET_V1";
                cmd1.Parameters.AddWithValue("@type", 37);
                cmd1.Parameters.AddWithValue("@clientEmail", email);
                cmd1.Parameters.AddWithValue("@password1", password);
                cmd1.Parameters.AddWithValue("@remark", exceptionMsg);
                cmd1.Parameters.AddWithValue("@ipaddress", ipaddress);
                cmd1.CommandTimeout = 0;
                SqlDataAdapter adp1 = new SqlDataAdapter(cmd1);
                adp1.Fill(ds1);
                con1.Close();
            }
            catch (Exception ex)
            {
                ExceptionMail("avishek.singh@koenig-solutions.com", "LET Login Error :level 2", "Invalid Login : " + email + " and " + password);
                ModelState.AddModelError("", "Invalid login attempt.");
            }

        }

        private void LOG_COMMON(string email, string password, string exceptionMsg, string GoogleLogin)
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
                    cmd.Parameters.AddWithValue("@clientid", 0);
                    cmd.Parameters.AddWithValue("@assignmentId", 0);
                    cmd.Parameters.AddWithValue("@courseId", 0);
                    cmd.Parameters.AddWithValue("@scid", 0);
                    cmd.Parameters.AddWithValue("@TrackerType", "LOGIN");
                    cmd.Parameters.AddWithValue("@Activity", "LOGIN" + GoogleLogin);
                    cmd.Parameters.AddWithValue("@LoginType", "STUDENT");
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

        public void LOG_C(string assignmentId, string clientId, string courseId, string scid, string mode, string TrackerType, string Activity, string LoginType, string remark)
        {
            try
            {
                // insert feeback from user
                try
                {
                    if (mode.ToLower().Trim() == "undefined" || String.IsNullOrEmpty(mode.Trim()))
                    {
                        mode = "-1";
                    }

                    // if(TrackerType== "LET-TC")
                    // {
                    if (clientId.ToLower().Trim() == "undefined" || String.IsNullOrEmpty(clientId.Trim()))
                    {
                        clientId = "0";
                    }
                    if (assignmentId.ToLower().Trim() == "undefined" || String.IsNullOrEmpty(assignmentId.Trim()))
                    {
                        assignmentId = "0";
                    }
                    if (scid.ToLower().Trim() == "undefined" || String.IsNullOrEmpty(scid.Trim()))
                    {
                        scid = "0";
                    }
                    if (courseId.ToLower().Trim() == "undefined" || String.IsNullOrEmpty(courseId.Trim()))
                    {
                        courseId = "0";
                    }
                    //   }


                    LOG_COMMON1(clientId, assignmentId, courseId, scid, TrackerType, Activity, LoginType, mode, remark);
                }
                catch (Exception ex)
                {
                }
            }
            catch
            {

            }
        }

        private void LOG_COMMON1(string clientId, string assignmentId, string courseId, string scid, string TrackerType, string Activity, string LoginType, string mode, string remark)
        {
            try
            {
                // insert feeback from user
                try
                {
                    if (remark == "LET ENQUIRY")
                    {
                        LoginType = "ENQUIRY";
                    }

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
                    cmd.Parameters.AddWithValue("@TrackerType", TrackerType);
                    cmd.Parameters.AddWithValue("@Activity", Activity);
                    cmd.Parameters.AddWithValue("@LoginType", LoginType);
                    cmd.Parameters.AddWithValue("@mode", mode);
                    cmd.Parameters.AddWithValue("@remark", remark);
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
                }
            }
            catch
            {
            }

        }


        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("index", "student");
        }
        public ActionResult LogOut()
        {
            try
            {

                // Disable VM if active
                string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                DataTable dt = new DataTable();
                //string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Proc_LET_V1";
                cmd.Parameters.AddWithValue("@type", 42);
                cmd.Parameters.AddWithValue("@stdId", CustomCookies.ClientId); //  can be 1,2,3 reference table :MST_LET_STUDENT_OBJECTIVE
                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(dt);
                con.Close();
            }
            catch
            {
            }

            CustomCookies.IsRemembered = false;
            CustomCookies.UserName = "";
            CustomCookies.UserPassword = "";
            CustomCookies.ClientId = "";

            CustomCookies._Id = "";
            CustomCookies._up = "";


            //this.Session.Clear();
            //this.Session.Abandon();
            HttpContext.Session["UserId"] = String.Empty;
            HttpContext.Session["Name"] = String.Empty;
            HttpContext.Session["Email"] = String.Empty;
            HttpContext.Session["STCountry"] = String.Empty;
            HttpContext.Session["UserLoginType"] = String.Empty;
            HttpContext.Session["UserPwd"] = String.Empty;

            Session.Clear();
            Session.RemoveAll();
            Session.Abandon();

            SessionHelper _SessionHelper = new SessionHelper();
            if (!string.IsNullOrEmpty(_SessionHelper.Cid))
            {
                Session.Clear();
                Session.RemoveAll();
                Session.Abandon();
            }

            if (!String.IsNullOrEmpty(CustomCookies._Id))
            {
                CustomCookies.IsRemembered = false;
                CustomCookies.UserName = "";
                CustomCookies.UserPassword = "";
                CustomCookies.ClientId = "";
                CustomCookies._Id = "";
                CustomCookies._up = "";
            }

            if (!string.IsNullOrEmpty(_SessionHelper.Cid))
            {
                this.Session.Clear();
                Session.RemoveAll();
                this.Session.Abandon();
            }

            //try
            //{
            //    SessionHelper _SessionHelper = new SessionHelper();
            //    if (!string.IsNullOrEmpty(_SessionHelper.UserId))
            //    {
            //        this.Session.Clear();
            //        this.Session.Abandon();
            //    }

            //    if (!String.IsNullOrEmpty(CustomCookies.UserName))
            //    {
            //        CustomCookies.IsRemembered = false;
            //        CustomCookies.UserName = "";
            //        CustomCookies.UserPassword = "";
            //        CustomCookies.ClientId = "0";
            //    }
            //}
            //catch
            //{
            //}
            HttpContext.Session["UserId"] = null;


            return RedirectToAction("login", "account");
        }

        // GET: /Account/ForgotPassword

        public ActionResult ForgotPassword()
        {
            ForgotViewModel model = new ForgotViewModel();
            return PartialView("pv_ForgotPassword", model);
        }

        public ActionResult GetPassword(string emailid, string sourceid)
        {
            var model = GetModelData(emailid, sourceid);
            return PartialView("pv_GetPassword", model);
        }

        private ForgotViewModel GetModelData(string emailid, string sourceid)
        {
            ForgotViewModel model = new ForgotViewModel();
            model.ForgotEmail = emailid;
            string TrackerType = sourceid == "1" ? "Website" : (sourceid == "2" ? "Enquiry processed" : "LET");
            LOG_COMMON1("0", "0,", "0", "0", TrackerType, "Get password link clicked from " + TrackerType, TrackerType, "0", "Get password link clicked from " + TrackerType + " for " + emailid);
            return model;
        }

        public ActionResult ExportCertificate(string stdid, string assignmentid)
        {
            try
            {
                if (!string.IsNullOrEmpty(stdid) && !string.IsNullOrEmpty(assignmentid))
                {
                    StudentModel st = new StudentModel();
                    StudentAssignmentModel studentAssignment = new StudentAssignmentModel();
                    st.StudentAssignment = studentAssignment;
                    DataSet ds3 = new DataSet();
                    string constring3 = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con3 = new SqlConnection(constring3);
                    SqlCommand cmd3 = new SqlCommand();
                    cmd3.Connection = con3;
                    cmd3.CommandType = CommandType.StoredProcedure;
                    cmd3.CommandText = "genCertificate";
                    cmd3.Parameters.AddWithValue("@type", 7);
                    cmd3.Parameters.AddWithValue("@Stdid", stdid);
                    cmd3.Parameters.AddWithValue("@asid", assignmentid);
                    cmd3.CommandTimeout = 0;
                    SqlDataAdapter adp3 = new SqlDataAdapter(cmd3);
                    adp3.Fill(ds3);
                    con3.Close();
                    if (ds3.Tables.Count > 0)
                    {
                        if (ds3.Tables[0].Rows.Count > 0)
                        {
                            st.no_of_days = Convert.ToInt32(ds3.Tables[0].Rows[0]["TrainingDays"].ToString());
                            st.StudentAssignment.ClientId = Convert.ToInt32(ds3.Tables[0].Rows[0]["StdId"].ToString());
                            st.StudentAssignment.CName = ds3.Tables[0].Rows[0]["course"].ToString();
                            st.StudentAssignment.StdName = ds3.Tables[0].Rows[0]["name"].ToString();
                            st.StudentAssignment.TrainerBatchId = Convert.ToInt32(assignmentid);
                            st.QTemplateId = ds3.Tables[0].Rows[0]["cerid"].ToString();
                            var endDate = Convert.ToDateTime(ds3.Tables[0].Rows[0]["enddate"].ToString());// as DateTime?;

                            if (endDate != null)
                            {
                                string formattedDate = endDate.ToString("MMMM dd, yyyy");
                                st.TrainingCompletion = formattedDate;
                            }
                            else
                            {
                                return PartialView("pv_VMWareCertificate", null);
                            }
                        }
                    }


                    return PartialView("pv_VMWareCertificate", st);
                }
                else
                {
                    return PartialView("pv_VMWareCertificate", null);
                }
            }
            catch
            {
                return PartialView("pv_VMWareCertificate", null);
            }
        }


        [HttpPost]
        [Obsolete]
        public ActionResult DownloadVmWareCertificate(string html, string name)
        {
            try
            {
                html = HttpUtility.UrlDecode(html);

                string base64ImageData = ImageToBase64(Server.MapPath("~/assets/img/1.png"));
                html = html.Replace("/assets/img/1.png", $"data:image/png;base64,{base64ImageData}");

                base64ImageData = ImageToBase64(Server.MapPath("~/assets/img/2.png"));
                html = html.Replace("/assets/img/2.png", $"data:image/png;base64,{base64ImageData}");

                base64ImageData = ImageToBase64(Server.MapPath("~/assets/img/5.png"));
                html = html.Replace("/assets/img/5.png", $"data:image/png;base64,{base64ImageData}");

                base64ImageData = ImageToBase64(Server.MapPath("~/assets/img/sign.jpg"));
                html = html.Replace("/assets/img/sign.jpg", $"data:image/png;base64,{base64ImageData}");

                html = html.Replace("left: 347px;", "left: 383px;");
                html = html.Replace("left: 528px;", "left: 579px;");

                var htmlToPdf = new HtmlToPdfConverter();
                htmlToPdf.Orientation = PageOrientation.Landscape;
                htmlToPdf.Size = NReco.PdfGenerator.PageSize.A4;
                htmlToPdf.Margins.Bottom = 5;
                htmlToPdf.Margins.Top = 5;
                var pdfBytes = htmlToPdf.GeneratePdf(html);
                name = string.IsNullOrEmpty(name) ? "Certificate" : name;
                return File(pdfBytes, "application/pdf", name + ".pdf");
            }
            catch
            {
                return File(new byte[0], "application/pdf", name + ".pdf");
            }
        }

        public string ImageToBase64(string imagePath)
        {
            byte[] imageBytes = System.IO.File.ReadAllBytes(imagePath);
            return Convert.ToBase64String(imageBytes);
        }



        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [Obsolete]
        public ActionResult ForgotPassword(ForgotViewModel model)
        {
            string msg = "";
            bool status = false;
            try
            {
                var StudentDetail = UnitOfWork.KoenigDB.MST_STUDENTDETAILS.Where(x => x.Email == model.ForgotEmail).FirstOrDefault();
                if (StudentDetail != null)
                {
                    string s1 = string.Empty;
                    if (string.IsNullOrEmpty(StudentDetail.StdPwd))
                    {
                        string id = StudentDetail.Email;
                        Random rand = new Random();
                        DateTime now = DateTime.Now;
                        s1 = Convert.ToString(now).Substring(0, 2) + rand.Next(10, 100) + "ko";
                        long stdid = StudentDetail.StdId;
                        //int d = GetData12(id, s1, stdid);
                    }
                    else
                    {
                        s1 = StudentDetail.StdPwd;
                    }
                    //LOG_C(string.Empty, StudentDetail.StdId.ToString(), string.Empty,string.Empty, string.Empty, "Email me my Password", "Email me my Password clicked", "Student", "Email me my Password");

                    StudentDetail.StdLoginId = string.IsNullOrEmpty(StudentDetail.StdLoginId) ? StudentDetail.Email : StudentDetail.StdLoginId;

                     var CCEEmail = getCCEEmail(StudentDetail.StdId, StudentDetail.Email);
                    //var CCEEmail = string.Empty;
                    //if (String.IsNullOrEmpty(CCEEmail))
                    //{
                        send_email_toinfo(StudentDetail.Name, StudentDetail.StdLoginId, s1, StudentDetail.Email, StudentDetail.StdId.ToString(),CCEEmail);
                   // }
                    //else
                    //{
                    //    try
                    //    {
                    //        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
                    //        {
                    //            con.Open();

                    //            using (SqlCommand cmd = new SqlCommand())
                    //            {
                    //                var encryptedStdid = LET_Helper.EncryptString(StudentDetail.StdId.ToString());
                    //                var EmailBody = @"<div style='margin: 5px 0;'>
                    //                      <p>Dear " + StudentDetail.Name + @",</p>
                    //                      <p>We received a request to reset your LET account password.&nbsp;</p>
                    //                      <p>If you did not make this request, please ignore this email.</p>
                    //                      <p>To reset your password, visit the following address:
                    //                        <a href='https://www.mykoenig.com/Account/ResetPassword?encryptedStdid={" + HttpUtility.UrlEncode(encryptedStdid) + @"}'>Reset Your Password</a></p>
                    //                        <div id='Signature'>
                    //                        <div>Best Regards</div>
                    //                      </div>
                    //                    </div>";
                    //                cmd.Connection = con;
                    //                cmd.CommandText = "proc_Webinar";
                    //                cmd.CommandType = CommandType.StoredProcedure;
                    //                cmd.Parameters.AddWithValue("@emailTo", StudentDetail.StdLoginId); // StudentDetail.StdLoginId Divyam.Juyal@Koenig-Solutions.com
                    //                cmd.Parameters.AddWithValue("@emailFrom", CCEEmail);// CCEEmail Divyam.Juyal@Koenig-Solutions.com
                    //                cmd.Parameters.AddWithValue("@emailBody", EmailBody);
                    //                cmd.Parameters.AddWithValue("@emailSubject", "Reset Your Password");
                    //                cmd.Parameters.AddWithValue("@emailCc", CCEEmail); // CCEEmail Divyam.Juyal@Koenig-Solutions.com
                    //                cmd.Parameters.AddWithValue("@emailBcc", "Divyam.Juyal@Koenig-Solutions.com");
                    //                cmd.Parameters.AddWithValue("@isSent", 0);
                    //                cmd.Parameters.AddWithValue("@forEmai", 1);
                    //                cmd.Parameters.AddWithValue("@type", 8);
                    //                var res = cmd.ExecuteNonQuery();
                    //                if (res == 0)
                    //                    throw new Exception("record couldnn't be inserted");

                    //            }
                    //        }
                    //    }
                    //    catch
                    //    {

                    //    }
                    //}
                    status = true;
                }
                else
                {
                    msg = "Please enter your registered email.";
                    status = false;
                }
            }
            catch (Exception ex)
            {
                msg = "Something went wrong ! Please try again later.";
                status = false;
            }
            return Json(new { status, msg }, JsonRequestBehavior.AllowGet);
        }
        public void SendAPIEmail(System.Net.Mail.MailMessage msgContent)
        {
            using (var client = new HttpClient())
            {
                var url = "https://api.koenig-solutions.com/SendMailAPI";

                var jsonData = new
                {
                    from = msgContent.From.Address,
                    to = string.Join(",", msgContent.To.Cast<MailAddress>().Select(x => x.Address)),
                    cc = string.Join(",", msgContent.CC.Cast<MailAddress>().Select(x => x.Address)),
                    bcc = string.Join(",", msgContent.Bcc.Cast<MailAddress>().Select(x => x.Address)),
                    body = msgContent.Body,
                    subject = msgContent.Subject,
                    isHtml = msgContent.IsBodyHtml
                };

                var json = Newtonsoft.Json.JsonConvert.SerializeObject(jsonData);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = client.PostAsync(url, content).Result;

                var responseString = response.Content.ReadAsStringAsync().Result;
                Console.WriteLine("API Response: " + responseString);
            }
        }

        [NonAction]
        [Obsolete]
        public void send_email_toinfo(string Name, string loginId, string Pass, string Email, string StdId, string cceEmail)
        {
            try
            {
                //try { SmtpMail.SmtpServer = "LOCALHOST"; }
                //catch { }
                try
                {
                    // var EmailBody = SelectHelper.returForgotMail();
                    var encryptedStdid = LET_Helper.EncryptString(StdId);
                    try
                    {
                        Name = MailUtility.ToProperCase(Name);
                    }
                    catch { }
                    var EmailBody = @"<div style='margin: 5px 0;'>
                      <p>Dear " + Name + @",</p>
                      <p>We received a request to reset your LET account password.&nbsp;</p>
                      <p>If you did not make this request, please ignore this email.</p>
                      <p>To reset your password, 
                        <a href='https://www.mykoenig.com/Account/ResetPassword?encryptedStdid={" + HttpUtility.UrlEncode(encryptedStdid) + @"}'>Click here</a>.</p>
                        <div id='Signature'>
                        <div>Best Regards</div>
                      </div>
                    </div>";
                    //EmailBody = EmailBody.Replace("{Name}", Name);
                    //EmailBody = EmailBody.Replace("{loginId}", loginId);
                    //EmailBody = EmailBody.Replace("{pass}", Pass);


                    //String userName = "enquiry@koenig-solutions.com";
                    //String password = "K0enig@123";
                    LOG_C(string.Empty, StdId, string.Empty, string.Empty, string.Empty, "Reset Password Link Sent", "Reset Password Link Sent ", "Student", "Reset Password Link Sent " + encryptedStdid +" " + cceEmail);

                    String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
                    String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(Email));
                        // mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("maitri.rana@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("shubham.verma@koenig-solutions.com"));
                        if (!string.IsNullOrEmpty(cceEmail))
                        {
                            mail.CC.Add(new System.Net.Mail.MailAddress(cceEmail));
                        }
                        // mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma1@koenig-solutions.com"));
                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = "Reset Your Password";
                        mail.Body = EmailBody;
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        //client.Send(mail);
                        SendAPIEmail(mail);
                    }

                    //MailMessage mail = new MailMessage();
                    //mail.To = Email;
                    //mail.Bcc = "rajpal.yadav@koenig-solutions.com";
                    //mail.From = "sms@koenig-solutions.com";
                    //mail.Subject = "Password Change successful";
                    //var TrainingMode = "";
                    //mail.BodyFormat = MailFormat.Html;
                    //mail.Body = EmailBody;
                    //SmtpMail.Send(mail);
                }
                catch
                {

                }

            }
            catch
            {

            }

        }
        public int GetData12(string id, string pass, long stdid)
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
        public string getCCEEmail(long stdid, string loginId)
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

                        cmd.CommandText = "Proc_LET_GetCSMDetails";
                        //cmd.Parameters.AddWithValue("@type", 1);
                        cmd.Parameters.AddWithValue("@Email", loginId);
                        cmd.Parameters.AddWithValue("@stdid", stdid);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 0;
                        con.Open();
                        cmd.CommandTimeout = 0;
                        SqlDataAdapter adp = new SqlDataAdapter(cmd);
                        adp.Fill(ds);
                        con.Close();
                        var cceEmail = "";
                        try
                        {
                            cceEmail = ds.Rows[0]["CSMEmail"].ToString();
                        }
                        catch
                        {
                            cceEmail = "";
                        }
                        return cceEmail;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public ActionResult FileDetails()
        {
            List<CourseFileModel> model = new List<CourseFileModel>();
            //var Cours = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseStatus == "standard").ToList();
            //  UploadFilePath = (vm.UploadFilePath == null ? "" : vm.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/")),
            //var Cours = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != null && x.CourseURL != "").ToList();
            //if (Cours.Count > 0)
            //{
            //    foreach (var item in Cours)
            //    {
            //        var file = (item.UploadFilePath == null ? "" : item.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/"));
            //        var path = Server.MapPath("~" + file);
            //        if (!System.IO.File.Exists(path))
            //        {
            //            string webUrl = string.Concat("https://www.koenig-solutions.com", file);
            //            CourseFileModel _model = new CourseFileModel();
            //            _model.CourseId = item.CId;
            //            _model.CourseName = item.CName;
            //            _model.CourseUrl = webUrl;
            //            _model.DatabaseCourseUrl = item.UploadFilePath;
            //            model.Add(_model);
            //        }
            //    }
            //}
            try
            {
                model = UnitOfWork.KoenigDB.MST_Course.Select(x => new CourseFileModel { CourseName = x.CName }).ToList();
            }
            catch (Exception ex)
            {
                TempData["EX"] = ex.Message;
                TempData["EX1"] = ex.InnerException;
                TempData["EX2"] = ex.StackTrace;

                TempData["EX3"] = ex;
            }


            return View(model);
        }

        public ActionResult add()
        {
            bool staus = false;
            string msg = "";

            try
            {
                HttpClient client = new HttpClient();
                //client.BaseAddress = new Uri("http://localhost:50406");
                client.BaseAddress = new Uri("https://www.koenig-solutions.com");
                HttpResponseMessage response = client.PostAsync("/api/SiteMap/UpdateSiteMap", null).Result;

                var ss = response.IsSuccessStatusCode;

                //if (response.IsSuccessStatusCode)
                //    return true;
                //else
                //    return false;
                //GenerateXMLPage();
                staus = ss;
            }
            catch (Exception ex)
            {
                staus = false;
                msg = ex.Message;


            }


            return Json(new { staus, msg }, JsonRequestBehavior.AllowGet);
        }

        private void GenerateXMLPage()
        {


            var SitemapList = UnitOfWork.KoenigDB.Proc_Get_SiteMap_Web().OrderBy(x => x.Id).ToList();


            Response.Clear();
            Response.ContentType = "text/xml";
            string fullpath = "~/SiteMap.xml";
            using (XmlTextWriter writer = new XmlTextWriter(Server.MapPath(fullpath), Encoding.UTF8))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("urlset");
                writer.WriteAttributeString("xmlns", "https://www.sitemaps.org/schemas/sitemap/0.9");
                writer.WriteAttributeString("xmlns:xsi", "https://www.w3.org/2001/XMLSchema-instance");
                writer.WriteAttributeString("xsi:schemaLocation", "https://www.sitemaps.org/schemas/sitemap/0.9 https://www.sitemaps.org/schemas/sitemap/0.9/sitemap.xsd");

                writer.WriteStartElement("url");
                writer.WriteElementString("loc", "https://www.koenig-solutions.com/");
                writer.WriteElementString("lastmod", String.Format("{0:yyyy-MM-dd}", DateTime.Now));
                writer.WriteElementString("changefreq", "weekly");
                writer.WriteElementString("priority", "1.0");
                writer.WriteEndElement();

                var SiteMapList1 = SitemapList.Where(x => x.Id == 1).Select(x => x.Url).ToList();
                foreach (var item in SiteMapList1)
                {

                    string url = string.Concat("https://www.koenig-solutions.com/", item.Replace("certification/", "").Replace("/certification/", "").Replace("/specialization/", "").Replace("specialization/", "").Trim());
                    writer.WriteStartElement("url");
                    writer.WriteElementString("loc", url);
                    writer.WriteElementString("lastmod", String.Format("{0:yyyy-MM-dd}", DateTime.Now));
                    writer.WriteElementString("changefreq", "weekly");
                    writer.WriteElementString("priority", "0.9");
                    //End URL
                    writer.WriteEndElement();
                }

                var SiteMapList2 = SitemapList.Where(x => x.Id == 2).Select(x => x.Url).ToList();
                foreach (var item in SiteMapList2)
                {

                    string url = string.Concat("https://www.koenig-solutions.com/", item.Replace("certification/", "").Replace("/certification/", "").Replace("/specialization/", "").Replace("specialization/", "").Trim());
                    writer.WriteStartElement("url");
                    writer.WriteElementString("loc", url);
                    writer.WriteElementString("lastmod", String.Format("{0:yyyy-MM-dd}", DateTime.Now));
                    writer.WriteElementString("changefreq", "weekly");
                    writer.WriteElementString("priority", "0.9");
                    //End URL
                    writer.WriteEndElement();
                }

                var SiteMapList3 = SitemapList.Where(x => x.Id == 3).Select(x => x.Url).ToList();
                foreach (var item in SiteMapList3)
                {

                    string url = string.Concat("https://www.koenig-solutions.com/", item.Replace("certification/", "").Replace("/certification/", "").Replace("/specialization/", "").Replace("specialization/", "").Trim());
                    writer.WriteStartElement("url");
                    writer.WriteElementString("loc", url);
                    writer.WriteElementString("lastmod", String.Format("{0:yyyy-MM-dd}", DateTime.Now));
                    writer.WriteElementString("changefreq", "weekly");
                    writer.WriteElementString("priority", "0.9");
                    //End URL
                    writer.WriteEndElement();
                }

                var SiteMapList4 = SitemapList.Where(x => x.Id == 4).Select(x => x.Url).ToList();
                foreach (var item in SiteMapList4)
                {

                    string url = string.Concat("https://www.koenig-solutions.com/", item.Replace("certification/", "").Replace("/certification/", "").Replace("/specialization/", "").Replace("specialization/", "").Trim());
                    writer.WriteStartElement("url");
                    writer.WriteElementString("loc", url);
                    writer.WriteElementString("lastmod", String.Format("{0:yyyy-MM-dd}", DateTime.Now));
                    writer.WriteElementString("changefreq", "weekly");
                    writer.WriteElementString("priority", "0.9");
                    //End URL
                    writer.WriteEndElement();
                }
                var SiteMapList5 = SitemapList.Where(x => x.Id == 5).Select(x => x.Url).ToList();
                foreach (var item in SiteMapList5)
                {

                    string url = item.Trim();
                    writer.WriteStartElement("url");
                    writer.WriteElementString("loc", url);
                    writer.WriteElementString("lastmod", String.Format("{0:yyyy-MM-dd}", DateTime.Now));
                    writer.WriteElementString("changefreq", "weekly");
                    writer.WriteElementString("priority", "0.8");
                    //End URL
                    writer.WriteEndElement();
                }

                var SiteMapList6 = SitemapList.Where(x => x.Id == 6).Select(x => x.Url).ToList();
                foreach (var item in SiteMapList6)
                {

                    string url = string.Concat("https://www.koenig-solutions.com/blog/", item.Replace("certification/", "").Replace("/certification/", "").Replace("/specialization/", "").Replace("specialization/", "").Trim());
                    writer.WriteStartElement("url");
                    writer.WriteElementString("loc", url);
                    writer.WriteElementString("lastmod", String.Format("{0:yyyy-MM-dd}", DateTime.Now));
                    writer.WriteElementString("changefreq", "weekly");
                    writer.WriteElementString("priority", "0.9");
                    //End URL
                    writer.WriteEndElement();
                    //}

                }
            }

        }


        public ActionResult addC()
        {
            bool staus = false;
            string msg = "";

            try
            {
                GenerateXMLCourseUrlPage();
                staus = true;
            }
            catch (Exception ex)
            {
                staus = false;
                msg = ex.Message;


            }


            return Json(new { staus, msg }, JsonRequestBehavior.AllowGet);
        }

        private void GenerateXMLCourseUrlPage()
        {
            const string _xmlPath = "~/App_Data/UrlsToRedirect.xml";
            var CourseUrl = UnitOfWork.CourseMasterDB.tblCourseUrl301.Where(x => x.IsActive == null).ToList();
            Response.Clear();
            Response.ContentType = "text/xml";
            string fullpath = _xmlPath;
            using (XmlTextWriter writer = new XmlTextWriter(Server.MapPath(fullpath), Encoding.UTF8))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("urls");
                foreach (var item in CourseUrl)
                {
                    writer.WriteStartElement("urlset");
                    writer.WriteElementString("oldurl", item.CurrentURL);
                    //writer.WriteElementString("newurl", item.NewURL);
                    writer.WriteElementString("newurl", item.NewURL);
                    writer.WriteEndElement();
                    //var url = item.NewURL.Split('/').LastOrDefault();
                    //var _tblCourseUrl301 = UnitOfWork.CourseMasterDB.tblCourseUrl301.Where(x => x.Cid == item.Cid).FirstOrDefault();
                    //_tblCourseUrl301.UpdatedNewURL = url;
                    //UnitOfWork.CourseMasterDB.SaveChanges();

                }
                //End URL
                writer.WriteEndElement();
                //}
            }

        }

        //[AllowAnonymous]
        //public ActionResult Index(string id, string pwd)
        //{
        //    try
        //    {
        //        string EncryptionKey = "MAKV2SPBNI99212";
        //        id = id.Replace(" ", "+");
        //        byte[] cipherBytes = Convert.FromBase64String(id);
        //        using (System.Security.Cryptography.Aes encryptor = System.Security.Cryptography.Aes.Create())
        //        {
        //            System.Security.Cryptography.Rfc2898DeriveBytes pdb = new System.Security.Cryptography.Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //            encryptor.Key = pdb.GetBytes(32);
        //            encryptor.IV = pdb.GetBytes(16);
        //            using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
        //            {
        //                using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, encryptor.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
        //                {
        //                    cs.Write(cipherBytes, 0, cipherBytes.Length);
        //                    cs.Close();
        //                }
        //                id = System.Text.Encoding.Unicode.GetString(ms.ToArray());
        //            }
        //        }


        //        pwd = pwd.Replace(" ", "+");
        //        byte[] cipherBytesp = Convert.FromBase64String(pwd);
        //        using (System.Security.Cryptography.Aes encryptor = System.Security.Cryptography.Aes.Create())
        //        {
        //            System.Security.Cryptography.Rfc2898DeriveBytes pdb = new System.Security.Cryptography.Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //            encryptor.Key = pdb.GetBytes(32);
        //            encryptor.IV = pdb.GetBytes(16);
        //            using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
        //            {
        //                using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, encryptor.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
        //                {
        //                    cs.Write(cipherBytesp, 0, cipherBytesp.Length);
        //                    cs.Close();
        //                }
        //                pwd = System.Text.Encoding.Unicode.GetString(ms.ToArray());
        //            }
        //        }
        //        SessionHelper _SessionHelper = new SessionHelper();
        //        if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(pwd))
        //        {
        //            var result = UnitOfWork.KoenigDB.proc_student_web_login_v1(id, pwd).FirstOrDefault();
        //            if (result != null)
        //            {
        //                _SessionHelper.SetInSession<string>("UserId", result.StdId.ToString());
        //                _SessionHelper.SetInSession<string>("Name", result.Name);
        //                _SessionHelper.SetInSession<string>("Email", result.Email);
        //                _SessionHelper.SetInSession<string>("STCountry", result.Country);
        //                return Redirect("/student/index");
        //            }
        //            else
        //            {
        //                return Redirect("/account/login");
        //            }
        //        }
        //        else
        //        {
        //            return Redirect("/account/login");
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        return Redirect("/account/login");
        //    }
        //}

        public async Task<ActionResult> GetDataAsync()
        {
            string APIUrl = SessionHelper.AppSettingUrl("apirootUrl");
            bool staus = false;
            string msg = "";

            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(APIUrl);
                //var response = await client.GetAsync();

                var url = "/api/CourseApi/GetCourseDetail?courseUrl=microsoft-azure-administrator-training&country=india&region=delhi";


                HttpResponseMessage responseMessage = await client.GetAsync(url);
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    var Employee = Newtonsoft.Json.JsonConvert.DeserializeObject<CourseDetailViewModel>(responseData);

                }
            }
            catch (Exception ex)
            {
                staus = false;
                msg = ex.Message;


            }


            return Json(new { staus, msg }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult test(string ApiUrl)
        {
            var responseString = GetApi("http://172.22.50.17");
            var rootobject = new JavaScriptSerializer().Deserialize<CourseDetailViewModel>(responseString);
            return Json(rootobject, JsonRequestBehavior.AllowGet);
        }
        public string GetApi(string ApiUrl)
        {
            ApiUrl = ApiUrl + "/api/CourseApi/GetCourseDetail?courseUrl=microsoft-azure-administrator-training&country=india&region=delhi";
            var responseString = "";
            var request = (HttpWebRequest)WebRequest.Create(ApiUrl);
            request.Method = "GET";
            request.ContentType = "application/json";

            using (var response1 = request.GetResponse())
            {
                using (var reader = new StreamReader(response1.GetResponseStream()))
                {
                    responseString = reader.ReadToEnd();
                }
            }
            return responseString;

        }


        public void ExceptionMail(string toEmail, string subject, string EmailBody)
        {
            String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
            String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                mail.To.Add(new System.Net.Mail.MailAddress("maitri.rana@koenig-solutions.com"));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("maitri.rana@koenig-solutions.com"));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("shubham.verma@koenig-solutions.com"));
                //mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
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

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult LETEnquiry(LETEnquiryFormModel model)
        {
            // return Json(new { IsStatus = false, IsVerified = false });
            string MacIp = SelectHelper.GetMacAddress();
            string IP = SelectHelper.GetIP();
            bool IsVerified = true;
            int id = 0;
            string email = String.Empty;
            int flag;

            string CS = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
            SqlConnection con = new SqlConnection(CS);
            con.Open();
            SqlCommand cmd = new SqlCommand("proc_GetEmailExists", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@emailid", model.Email.Trim());
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    email = reader.GetString(0);

                }
            }
            con.Close();
            if (!String.IsNullOrEmpty(email))
            {
                //return new HttpNotFoundResult("This doesn't exist");
                return Json(new { IsStatus = false, IsVerified = false });

            }
            else
            {
                flag = 1;
            }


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
                        // LIVE
                        var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, City, model.Remark, 0, 0, 0, model.CountryId, CityId, model.IsCallBack, IP, MacIp, model.FormId, 2, flag);
                        IsVerified = a.IsVerified;
                        id = a.SId;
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
                            //SendEnqurymail(req);
                            // SendEmail("avishek.singh@koenig-solutions.com", "", "", "https://www.koenig-solutions.com/Widget/BottomEnquiry", req);           
                        }
                        else
                        {
                            // LIVE
                            SelectHelper.SendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, "", model.IsCallBack, id);
                            // SelectHelper.SendEnqurymail("From LET", model.Name, model.Email, model.Phone, model.Country, City, model.Remark, "", model.IsCallBack, id);
                        }
                    }
                    catch
                    {

                    }
                }
                System.Threading.Thread.Sleep(2300);

                DataTable dt = new DataTable();
                SqlDataAccessLayer ob = new SqlDataAccessLayer();
                SqlParameter[] sp = {
                     new SqlParameter("@user_login_id", model.Email.Trim()),
                       new SqlParameter("@pwd",id.ToString().Trim())
                };

                dt = ob.ExecuteDataset(CommandType.StoredProcedure, "proc_student_web_login_v5", sp).Tables[0];
                #endregion
                TempData["Name"] = model.Name;
                HttpContext.Session["UserId"] = dt.Rows[0]["StdId"].ToString();
                HttpContext.Session["Name"] = dt.Rows[0]["Name"].ToString();
                HttpContext.Session["Email"] = dt.Rows[0]["Email"].ToString();
                HttpContext.Session["STCountry"] = dt.Rows[0]["Country"].ToString();
                HttpContext.Session["UserLoginType"] = dt.Rows[0]["UserLoginType"].ToString();
                HttpContext.Session["UserPwd"] = id.ToString();

                return Json(new { IsStatus = true, IsVerified });
            }
            else
            {
                ViewBag.ErrMessage = "Error: captcha is not valid.";
                return PartialView(model);
            }
        }

        private string GetLETVideo()
        {
            var videoUrl = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Proc_LET_Mode_Videos";
                cmd.Parameters.AddWithValue("@type", 3);
                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(dt);
                con.Close();
                if (dt.Rows.Count > 0)
                {
                    videoUrl = dt.Rows[0]["YoutubeUrl"].ToString();
                }
            }
            catch { }
            return videoUrl;
        }

        private bool GetAssignmentDOwnloadFLagValue(int clientid, int assignmentid)
        {
            SqlDataAccessLayer ob = new SqlDataAccessLayer();
            string query = "Select Count(*) from LET_Activity where Activity= 'Science OF learning Download' and (TrackerType = 'LET' or TrackerType= 'LET-TC') and clientid= " + clientid + " and assignmentid = " + assignmentid;
            var result = ob.ExecuteScalar(CommandType.Text, query);
            if (result != null)
            {
                return Convert.ToInt16(result) > 0;
            }
            return false;
        }
        [Route("MyBadges/Badge_{clientId}_{webinarId}")]
        public ActionResult ShareBadge(string clientId, string webinarId)
        {
            ViewBag.ImageUrl = Url.Content($"~/TempBadges/Badge_{clientId}_{webinarId}.png");
            return PartialView(@"~\Views\Student\pv_ShareBadge.cshtml");
        }

    }
}
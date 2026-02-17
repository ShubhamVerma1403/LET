using Koenig.Data;
using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using RestSharp;

using System.Security.Cryptography;
using System.IO;
using System.Text;

using System.Net;
using System.Net.Http;
using Newtonsoft.Json;

using Koenig.Web.Controllers;

namespace Koenig.Web.Helpers
{
    public class IssueBadge
    {
        public string recipient_email { get; set; } = "";
        public string badge_template_id { get; set; } = "";
        public string issued_at { get; set; } = "";
        public string issued_to_first_name { get; set; } = "";
        public string issued_to_last_name { get; set; } = "";
        public bool suppress_badge_notification_email { get; set; } = false;
    }

    public class JsonData
    {
        public string jsonBatch { get; set; } = "";
        public string jsonError { get; set; } = "";
    }
    public class LET_Helper
    {
        static string key = "34IBBtYVFRdJMbf0";
        public static string createJsonStr1(string emailid,string TemplateID, string FirstName,string LastName)
        {
            try
            {
                string dte = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day + "T" + (DateTime.Now.Hour.ToString().Count() == 1 ? "0" + DateTime.Now.Hour.ToString() : DateTime.Now.Hour.ToString()) + ":" + (DateTime.Now.Minute.ToString().Count() == 1 ? "0" + DateTime.Now.Minute.ToString() : DateTime.Now.Hour.ToString()) + ":00.000Z";

                if (emailid.Contains(">"))
                {
                    emailid = emailid.Replace(">", "");
                }

                if (emailid.Contains("<"))
                {
                    emailid = emailid.Replace("<", "");
                }
                IssueBadge lst = new IssueBadge();
                lst.recipient_email = emailid;
                lst.badge_template_id = TemplateID;
                lst.issued_at = dte;
                lst.issued_to_first_name = FirstName;
                lst.issued_to_last_name = LastName;
                lst.suppress_badge_notification_email = false;

                //IssueBadge lst = new IssueBadge()
                //{
                //    recipient_email = emailid,
                //    badge_template_id = TemplateID,
                //    issued_at = dte,
                //    issued_to_first_name = FirstName,
                //    issued_to_last_name = String.IsNullOrEmpty(LastName.Trim()) ? "." : LastName.ToString(),
                //    suppress_badge_notification_email = false
                //};

                //err = "";
                return Newtonsoft.Json.JsonConvert.SerializeObject(lst);

                //   return "";
            }
            catch (Exception ex)
            {
                try
                {
                    //  err = (String.IsNullOrEmpty(ex.Message) ? "" : ex.Message.ToString()) + "|" + (String.IsNullOrEmpty(ex.StackTrace) ? "" : ex.StackTrace.ToString());
                }
                catch
                {
                    //  err = "Error Occured while creating request (Check First Name and Last Name)";
                }
                return "";
            }           
        }

        public static string IssueYourAcclaimBadge(string emailid, string TemplateID, string FirstName, string LastName)
        {
           
            string Authorization_Token = "Qqp-NKmpXU5ACBfRH47H0mTgu-fJp9VSCuWO";  // apikey:blankpassword
            string err = string.Empty;

            #region API call
            try
            {
                string req = createJsonStr1(emailid,TemplateID,FirstName,LastName);

                if (!String.IsNullOrEmpty(req.Trim()))
                {
                    string base64Encoded = System.Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(Authorization_Token));

                    //JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();
                    //var client = new RestClient("https://api.youracclaim.com/v1/organizations/0d48b85d-43d9-473e-aedf-e07c2449c8aa/badges");
                    ////client.Timeout = -1;
                    //var request = new RestRequest(Method.Post.ToString());
                    //request.AddHeader("Authorization", "Basic " + base64Encoded + "");
                    //request.AddHeader("Content-Type", "application/json");
                    //request.AddParameter("application/json", jsonSerializer.Serialize(req), ParameterType.RequestBody);

                    //   var response = client.Execute(request);

                    JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();
                    var client = new RestClient("https://api.youracclaim.com/v1/organizations/0d48b85d-43d9-473e-aedf-e07c2449c8aa/badges");
                    client.Timeout = -1;
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Authorization", "Basic " + base64Encoded + "");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddParameter("application/json",req, ParameterType.RequestBody);
                    IRestResponse response = client.Execute(request);



                    //DataRow dr2 = dtResponse.NewRow();
                    //dr2["sno"] = dr["sno"].ToString().Trim();
                    //dr2["Response2"] = response.Content.ToString().Replace("'", "`").Replace(",", "`");
                    //dr2["TemplateId"] = yourAccTempleID;
                    //dtResponse.Rows.Add(dr2);
                    return response.Content.ToString().Replace("'", "`").Replace(",", "`");
                }
                else
                {
                    return "";
                }
                
            }
            catch (Exception ee)
            {
                return err;
            }

            #endregion            
        }

        public static string GetIPAddress()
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
        public static string GetBrowserDetails()
        {
            string browserDetails = string.Empty;
            System.Web.HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
            browserDetails =
            "Name = " + browser.Browser + "," +
            "Type = " + browser.Type + ","
            + "Version = " + browser.Version + ","
            + "Major Version = " + browser.MajorVersion + ","
            + "Minor Version = " + browser.MinorVersion + ","
            + "Platform = " + browser.Platform + ","
            + "Is Beta = " + browser.Beta + ","
            + "Is Crawler = " + browser.Crawler + ","
            + "Is AOL = " + browser.AOL + ","
            + "Is Win16 = " + browser.Win16 + ","
            + "Is Win32 = " + browser.Win32 + ","
            + "Supports Frames = " + browser.Frames + ","
            + "Supports Tables = " + browser.Tables + ","
            + "Supports Cookies = " + browser.Cookies + ","
            + "Supports VBScript = " + browser.VBScript + ","
            + "Supports JavaScript = " + "," +
            browser.EcmaScriptVersion.ToString() + ","
            + "Supports Java Applets = " + browser.JavaApplets + ","
            + "Supports ActiveX Controls = " + browser.ActiveXControls
            + ","
            + "Supports JavaScript Version = " +
            browser["JavaScriptVersion"];
            return browserDetails;
        }

        public static string EncryptString(string plainText)
        {
            byte[] iv = new byte[16];
            byte[] array;

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                        {
                            streamWriter.Write(plainText);
                        }

                        array = memoryStream.ToArray();
                    }
                }
            }

            return Convert.ToBase64String(array);
        }

        public static string DecryptString(string cipherText)
        {
            try
            {
                byte[] iv = new byte[16];
                byte[] buffer = Convert.FromBase64String(cipherText);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(key);
                    aes.IV = iv;
                    ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                    using (MemoryStream memoryStream = new MemoryStream(buffer))
                    {
                        using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                            {
                                return streamReader.ReadToEnd();
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                return "";
            }
            
        }


        public static void SendTrainerScheduleMail(string toEmail, string cc, string bcc, string subject, string EmailBody)
        {
            String userName = Convert.ToString(ConfigurationManager.AppSettings["UserEmail"]);
            String password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                if (!String.IsNullOrEmpty(toEmail))
                {
                    if (toEmail.Contains(";"))
                    {
                        string[] strrr = toEmail.Split(';');

                        for (int i = 0; i < strrr.Count(); i++)
                        {
                            mail.To.Add(new System.Net.Mail.MailAddress(strrr[i].ToString()));
                        }

                    }
                    else
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    }
                }
                //mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                //mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));

                //  mail.Bcc.Add(new System.Net.Mail.MailAddress(bcc));

                if (!String.IsNullOrEmpty(cc))
                {
                    if (cc.Contains(";"))
                    {
                        string[] strrr = cc.Split(';');

                        for (int i = 0; i < strrr.Count(); i++)
                        {
                            mail.CC.Add(new System.Net.Mail.MailAddress(strrr[i].ToString()));
                        }

                    }
                    else
                    {
                        mail.CC.Add(new System.Net.Mail.MailAddress(cc));
                    }
                }

                if (!String.IsNullOrEmpty(bcc))
                {
                    if (bcc.Contains(";"))
                    {
                        string[] strrr = bcc.Split(';');

                        for (int i = 0; i < strrr.Count(); i++)
                        {
                            mail.Bcc.Add(new System.Net.Mail.MailAddress(strrr[i].ToString()));
                        }

                    }
                    else
                    {
                        mail.Bcc.Add(new System.Net.Mail.MailAddress(bcc));
                    }
                }

                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }


        }

        public static void Insert_LET_Exception(string message, string remark, long scId = 0, int assignmentId = 0, int clientId = 0)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "sp_Insert_LET_Exception";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ExceptionMessage", message);
                        cmd.Parameters.AddWithValue("@Scid", scId);
                        cmd.Parameters.AddWithValue("@ClientId", clientId);
                        cmd.Parameters.AddWithValue("@AssignemtnId", assignmentId);
                        cmd.Parameters.AddWithValue("@Remark", remark);
                        var i = cmd.ExecuteNonQuery();
                        con.Close();
                    }

                }
            }
            catch (Exception ex)
            {

            }
        }


        public static string chatGPT_Req(String bot_command)
        {
            DataTable dt = new DataTable();
            String res = "";
            try
            {
                string apiKey = "OPENAI_API_KEY_PLACEHOLDER";

                // The prompt to send to the API
                string prompt = bot_command;

                // Create a new HttpClient instance
                using (var client = new HttpClient())
                {
                    // Set the API key in the authorization header
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);

                    // Create the request body as a JSON object
                    var requestBody = new
                    {
                        model = "gpt-3.5-turbo",
                        messages = new[] { new { role = "user", content = prompt } },
                        max_tokens = 2000,
                        n = 1,
                        stop = "",
                        temperature = 0

                    };

                    // Serialize the request body to a JSON string
                    var json = JsonConvert.SerializeObject(requestBody);

                    // Send the request to the API endpoint
                    var response = client.PostAsync("https://api.openai.com/v1/chat/completions",
                                                     new StringContent(json, Encoding.UTF8, "application/json")).Result;

                    // Read the response content as a string
                    var responseContent = response.Content.ReadAsStringAsync().Result;

                    //dynamic errorObj = JObject.Parse(responseContent);
                    //string errorMessage = errorObj.error.message;

                    // Deserialize the response content to a JSON object
                    var responseJson = JsonConvert.DeserializeObject<dynamic>(responseContent);

                    // Extract the generated text from the response
                    //string generatedText = responseJson.choices[0].text;
                    // assuming responseJson contains the parsed JSON response
                    string generatedText = responseJson.choices[0].message.content;

                    res = generatedText.Replace("\n", " ");
                }

                // Print the generated text to the console


            }
            catch
            {
                //foreach (var errInner in err.InnerExceptions)
                //{
                //    res = res + errInner; //this will call ToString() on the inner execption and get you message, stacktrace and you could perhaps drill down further into the inner exception of it if necessary 
                //}
                res = "";
            }
            return res;
        }



        public static string Get_DMbyEmailId(string empId)
        {
            string columnValue = String.Empty;
            try
            {
                try
                {
                    DataSet ds = new DataSet();
                    string constring = System.Configuration.ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con = new SqlConnection(constring);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Proc_LET_V1";
                    cmd.Parameters.AddWithValue("@EmpId", int.Parse(empId));
                    cmd.Parameters.AddWithValue("@type", 49);
                    cmd.CommandTimeout = 0;
                    SqlDataAdapter adp3 = new SqlDataAdapter(cmd);
                    adp3.Fill(ds);
                    con.Close();

                    if (ds.Tables.Count > 0)
                    {
                        columnValue = !String.IsNullOrEmpty(ds.Tables[0].Rows[0]["ManagerEmailId"].ToString()) ? ds.Tables[0].Rows[0]["ManagerEmailId"].ToString() : String.Empty;
                    }
                }
                catch (Exception ex)
                {

                }
                return columnValue;
            }
            catch
            {
                return columnValue;
            }
        }


        public static void LOG_Personalize_Training(string clientId, string assignmentId, string courseId, string TrackerType, string Activity, string LoginType, string remark, string request, string response)
        {
            StudentDetailController detailController = new StudentDetailController();
            try
            {
                // insert feeback from user
                try
                {

                    string IP = GetIPAddress();
                    string browserDetail = GetBrowserDetails();

                    DataTable dt = new DataTable();
                    string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con = new SqlConnection(constring);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "proc_LOG_Management";
                    cmd.Parameters.AddWithValue("@type", 8);
                    cmd.Parameters.AddWithValue("@clientid", clientId);
                    cmd.Parameters.AddWithValue("@assignmentId", assignmentId);
                    cmd.Parameters.AddWithValue("@courseId", courseId);
                    cmd.Parameters.AddWithValue("@TrackerType", TrackerType);
                    cmd.Parameters.AddWithValue("@Activity", Activity);
                    cmd.Parameters.AddWithValue("@LoginType", LoginType);
                    cmd.Parameters.AddWithValue("@remark", remark);
                    cmd.Parameters.AddWithValue("@IP", IP);
                    cmd.Parameters.AddWithValue("@browserDetail", browserDetail);
                    cmd.Parameters.AddWithValue("@website", "LET");
                    cmd.Parameters.AddWithValue("@personalize_response", response);
                    cmd.Parameters.AddWithValue("@personalize_request", request);
                    cmd.CommandTimeout = 0;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(dt);
                    con.Close();

                }
                catch (Exception ex)
                {
                    detailController.ErrorEmail("avishek.singh@koenig-solutions.com", "avishek.singh@koenig-solutions.com", "Error in LOG Capture", "Error while inserting LOG " + ex.ToString());
                }
            }
            catch
            {
            }

        }






    }
}
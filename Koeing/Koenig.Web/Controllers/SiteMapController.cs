using Koenig.Data;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Mail;
using System.Xml;

namespace Koenig.Web.Controllers
{
    [RoutePrefix("api/SiteMap")]
    public class SiteMapController : ApiController
    {

        private const string _xmlPath = "~/App_Data/SiteMap.xml";
        private const string xmlPath = "~/App_Data/SiteMap.xml";
        private const string xmlPath1 = "~/SiteMap.xml";

        [HttpPost]
        [Route("UpdateSiteMap")]
        public HttpResponseMessage UpdateSiteMap()
        {
            HttpResponseMessage result = null;
            try
            {
                GenerateXMLPage();
                result = Request.CreateResponse(HttpStatusCode.OK, "File Update");
            }
            catch (Exception ex)
            {

                result = Request.CreateResponse(ex.Message);
            }

            return result;
        }

        [HttpGet]
        [Route("UpdateSiteMap1")]
        public HttpResponseMessage UpdateSiteMap1()
        {
            HttpResponseMessage result = null;
            try
            {
                GenerateXMLPage();
                result = Request.CreateResponse(HttpStatusCode.OK, "File Update");
            }
            catch (Exception ex)
            {

                result = Request.CreateResponse(ex.Message);
            }

            return result;
        }
        void GenerateXMLPage()
        {
            UnitOfWork _unitOfWork = new UnitOfWork();
            var SitemapList = _unitOfWork.KoenigDB.Proc_Get_SiteMap_Web().OrderBy(x => x.Id).ToList();

            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ContentType = "text/xml";
            string fullpath = "~/SiteMap.xml";
            using (XmlTextWriter writer = new XmlTextWriter(HttpContext.Current.Server.MapPath(fullpath), Encoding.UTF8))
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

                    string url = string.Concat("https://www.koenig-solutions.com/", item.Replace("certification/", "").Replace("/certification/", "").Replace("/specialization/", "").Replace("specialization/", "").Trim().ToLower());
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

                    string url = string.Concat("https://www.koenig-solutions.com/", item.Replace("certification/", "").Replace("/certification/", "").Replace("/specialization/", "").Replace("specialization/", "").Trim().ToLower());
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

                    string url = string.Concat("https://www.koenig-solutions.com/", item.Replace("certification/", "").Replace("/certification/", "").Replace("/specialization/", "").Replace("specialization/", "").Trim().ToLower());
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

                    string url = string.Concat("https://www.koenig-solutions.com/", item.Replace("certification/", "").Replace("/certification/", "").Replace("/specialization/", "").Replace("specialization/", "").Trim().ToLower());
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

                    string url = item.Trim().ToLower();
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

                    string url = string.Concat("https://www.koenig-solutions.com/blog/", item.Replace("certification/", "").Replace("/certification/", "").Replace("/specialization/", "").Replace("specialization/", "").Trim().ToLower());
                    writer.WriteStartElement("url");
                    writer.WriteElementString("loc", url);
                    writer.WriteElementString("lastmod", String.Format("{0:yyyy-MM-dd}", DateTime.Now));
                    writer.WriteElementString("changefreq", "weekly");
                    writer.WriteElementString("priority", "0.9");
                    //End URL
                    writer.WriteEndElement();
                    //}

                }
                //           var qbits = _unitOfWork.CourseMasterDB.MST_Course.Where(x => x.CourseStatus == "standard" &&
                //x.CourseURL != "" && x.CourseURL != null && x.IsDuplicate != true && x.IsDiscontinued != true && x.IsActive == true && x.QubitsPaperSet > 0).Select(x => x.CourseURL).ToList();
                var qbits = SitemapList.Where(x => x.Id == 7).Select(x => x.Url).ToList();
                foreach (var item in qbits)
                {

                    //string url = string.Concat("https://www.koenig-solutions.com/qubits/", item.ToLower());
                    string url = string.Concat("https://www.koenig-solutions.com/", item.ToLower());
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

            //var fullPath = HttpContext.Current.Server.MapPath(xmlPath1);
            //var _fullPath = HttpContext.Current.Server.MapPath(xmlPath);
            //if (File.Exists(fullPath))
            //{
            //    File.Delete(fullPath);
            //    File.Copy(_fullPath, HttpContext.Current.Server.MapPath(xmlPath1));
            //}
        }

        [HttpGet]
        [Route("SendMail")]
        public HttpResponseMessage SendMail()
        {
            HttpResponseMessage result = null;
            try
            {
                var msg = MailSend();
                result = Request.CreateResponse(HttpStatusCode.OK, msg);
            }
            catch (Exception ex)
            {

                result = Request.CreateResponse(ex.Message);
            }

            return result;
        }

        public string MailSend()
        {
            string msg = "";
            UnitOfWork _unitOfWork = new UnitOfWork();
            string path = HttpContext.Current.Server.MapPath("~/EmailTemplate/SearckKeyAlertTemplate.html");
            string EmailTemplate = System.IO.File.ReadAllText(path);
            var seachKey = Utility.clsExecuteReader<SerachWeb>.ExecuteReaderList("GetSerachWebKey", null);
            string stremailBody = "";
            var NoResultFound = seachKey.Where(x => x.SearchResult != null && x.SearchResult.ToLower() == "No Result Found".ToLower()).ToList();
            var ResultFound = seachKey.Where(x => x.SearchResult == null).ToList();

            foreach (var item in NoResultFound)
            {
                if (string.IsNullOrEmpty(item.RedirectPage) && !string.IsNullOrEmpty(item.SearchKey) && !string.IsNullOrEmpty(item.SearchResult))
                {
                    stremailBody = stremailBody + "<tr><td>" + item.CreatedOn.ToString("MM/dd/yyyy hh:mm tt") + "</td><td><a href='https://www.koenig-solutions.com/search?tag=" + item.SearchKey + "'>" + item.SearchKey + "</a></td><td>" + item.SearchResult + "</td></tr>";
                }
            }
            foreach (var item in ResultFound)
            {
                if (!string.IsNullOrEmpty(item.RedirectPage) && !string.IsNullOrEmpty(item.SearchKey) && string.IsNullOrEmpty(item.SearchResult))
                {
                    stremailBody = stremailBody + "<tr><td>" + item.CreatedOn.ToString("MM/dd/yyyy hh:mm tt") + "</td><td><a href='https://www.koenig-solutions.com/search?tag=" + item.SearchKey + "'>" + item.SearchKey + "</a></td><td>" + "https://www.koenig-solutions.com/" + item.RedirectPage + "</td></tr>";
                }
            }

            //foreach (var item in seachKey)
            //{
            //    if (!string.IsNullOrEmpty(item.RedirectPage) && !string.IsNullOrEmpty(item.SearchKey) && string.IsNullOrEmpty(item.SearchResult))
            //    {
            //        stremailBody = stremailBody + "<tr><td>" + item.CreatedOn.ToString("MM/dd/yyyy hh:mm tt") + "</td><td><a href='https://www.koenig-solutions.com/search?tag=" + item.SearchKey + "'>" + item.SearchKey + "</a></td><td>" + "https://www.koenig-solutions.com/" + item.RedirectPage + "</td></tr>";
            //    }
            //    if (string.IsNullOrEmpty(item.RedirectPage) && !string.IsNullOrEmpty(item.SearchKey) && !string.IsNullOrEmpty(item.SearchResult))
            //    {
            //        stremailBody = stremailBody + "<tr><td>" + item.CreatedOn.ToString("MM/dd/yyyy hh:mm tt") + "</td><td><a href='https://www.koenig-solutions.com/search?tag=" + item.SearchKey + "'>" + item.SearchKey + "</a></td><td>" + item.SearchResult + "</td></tr>";
            //    }
            //}

            if (seachKey.Count > 0)
            {

                try
                {
                    try { SmtpMail.SmtpServer = "LOCALHOST"; }
                    catch { }
                    try
                    {

                        EmailTemplate = EmailTemplate.Replace("{tr}", stremailBody);

                        var procUpdateEmail = _unitOfWork.KoenigDB.procUpdateEmail(1, EmailTemplate);

                        //  MailMessage mail = new MailMessage();
                        //  mail.To = "rohit.a@koenig-solutions.com";
                        ////  mail.To = "rajpal.yadav@koenig-solutions.com;aditya.sharma@koenig-solutions.com";
                        //  mail.Cc = "aditya.sharma@koenig-solutions.com;sakshi.dhawan@koenig-solutions.com;sam@koenig-solutions.com;Chandan.kumar@koenig-solutions.com";
                        //  mail.Bcc = "rajpal.yadav@koenig-solutions.com";
                        // // mail.From = "rajpal.yadav@koenig-solutions.com";
                        //  mail.From = "info@koenig-solutions.com";
                        //  mail.Subject = "Alert for Search Keywords Being used On Website ";
                        //  mail.BodyFormat = MailFormat.Html;
                        //  mail.Body = EmailTemplate;
                        //  SmtpMail.Send(mail);
                        msg = "Mail Send";

                    }
                    catch (Exception ex1)
                    {
                        msg = ex1.Message;
                    }

                }
                catch (Exception ex)
                {
                    msg = ex.Message;
                }
            }
            return msg;
        }

        [HttpGet]
        [Route("CourseContent")]
        public HttpResponseMessage CourseContent()
        {
            HttpResponseMessage result = null;
            try
            {
                int Count = 0;
                //   EXEC Proc_UpdateContent
                UnitOfWork _unitOfWork = new UnitOfWork();
                List<CourseFileModel> model = new List<CourseFileModel>();
                var Cours = _unitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != null && x.CourseURL != "" && x.CourseStatus == "Standard").ToList();
                if (Cours.Count > 0)
                {
                    foreach (var item in Cours)
                    {
                        if (!string.IsNullOrWhiteSpace(item.UploadFilePath) && !string.IsNullOrEmpty(item.UploadFilePath))
                        {
                            string file = item.UploadFilePath.Split('/').LastOrDefault();
                            //var file = (item.UploadFilePath == null ? "" : item.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/"));
                            var path = HttpContext.Current.Server.MapPath("~/CourseContent/custom/" + file);
                            if (!System.IO.File.Exists(path))
                            {
                                using (SqlConnection con = GetConnection())
                                {
                                    using (SqlCommand cmd = new SqlCommand())
                                    {


                                        con.Open();
                                        cmd.Connection = con;
                                        cmd.CommandTimeout = 0;
                                        cmd.CommandText = "Proc_UpdateContent";
                                        cmd.CommandType = CommandType.StoredProcedure;
                                        cmd.Parameters.AddWithValue("@CourseId", item.CId);
                                        cmd.ExecuteNonQuery();


                                        con.Close();
                                    }

                                }

                            }
                        }
                    }
                }


                result = Request.CreateResponse(HttpStatusCode.OK, Count);
            }
            catch (Exception ex)
            {

                result = Request.CreateResponse(ex.Message);
            }

            return result;
        }

        [HttpGet]
        [Route("Coursetoc")]
        public HttpResponseMessage Coursetoc()
        {
            HttpResponseMessage result = null;
            try
            {
                string msg = "";
                UnitOfWork _unitOfWork = new UnitOfWork();
                List<CourseFileModel> model = new List<CourseFileModel>();
                var Cours = _unitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != null && x.CourseURL != "" && x.CourseStatus == "Standard").ToList();
                if (Cours.Count > 0)
                {
                    foreach (var item in Cours)
                    {
                        if (string.IsNullOrWhiteSpace(item.UploadFilePath) || string.IsNullOrEmpty(item.UploadFilePath))
                        {
                            CourseFileModel _courseFileModel = new CourseFileModel();
                            _courseFileModel.CourseName = item.CName;
                            _courseFileModel.CourseUrl = item.CourseURL;
                            model.Add(_courseFileModel);
                        }
                    }
                    if (model.Count > 0)
                    {
                        string path = HttpContext.Current.Server.MapPath("~/EmailTemplate/TOCMailTemplate.html");
                        string EmailTemplate = System.IO.File.ReadAllText(path);
                        string stremailBody = "";
                        foreach (var item in model)
                        {
                            stremailBody = stremailBody + "<tr><td><a href='https://www.koenig-solutions.com/search?tag=" + item.CourseUrl + "'>" + item.CourseName + "</a></td></tr>";
                        }

                        EmailTemplate = EmailTemplate.Replace("{tr}", stremailBody);

                        var procUpdateEmail = _unitOfWork.KoenigDB.procUpdateEmail(2, EmailTemplate);

                        //msg = TOCMailSend(EmailTemplate);
                    }
                    else
                    {
                        var procUpdateEmail = _unitOfWork.KoenigDB.procUpdateEmail(2, null);
                    }

                }


                result = Request.CreateResponse(HttpStatusCode.OK, msg);
            }
            catch (Exception ex)
            {

                result = Request.CreateResponse(ex.Message);
            }

            return result;
        }
        //[HttpGet]
        //[Route("CourseContentUpload")]
        //public HttpResponseMessage CourseContentUpload()
        //{
        //    HttpResponseMessage result = null;
        //    try
        //    {
        //        uploadFile();

        //        result = Request.CreateResponse(HttpStatusCode.OK, "uploaded");
        //    }
        //    catch (Exception ex)
        //    {

        //        result = Request.CreateResponse(ex.Message);
        //    }

        //    return result;
        //}


        [HttpGet]
        [Route("CourseContentUpload")]
        public async Task<HttpResponseMessage> CourseContentUpload()
        {
            HttpResponseMessage result = null;
            try
            {
                CheckuploadFile();
                uploadFile();

                result = Request.CreateResponse(HttpStatusCode.OK, "uploaded");
            }
            catch (Exception ex)
            {

                result = Request.CreateResponse(ex.Message);
            }

            return result;
        }

        public string TOCMailSend(string EmailTemplate)
        {
            string msg = "";


            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {


                    MailMessage mail = new MailMessage();
                    //mail.To = "piyush.bhadouria@koenig-solutions.com";
                    //mail.Cc = "aditya.sharma@koenig-solutions.com;rohit.a@koenig-solutions.com";
                    //mail.Bcc = "rajpal.yadav@koenig-solutions.com";                        
                    //mail.From = "info@koenig-solutions.com";
                    //mail.Subject = "Courses in Website Without TOC";
                    //mail.BodyFormat = MailFormat.Html;
                    //mail.Body = EmailTemplate;
                    //SmtpMail.Send(mail);
                    msg = "Mail Send";

                }
                catch (Exception ex1)
                {
                    msg = ex1.Message;
                }

            }
            catch (Exception ex)
            {
                msg = ex.Message;
            }

            return msg;
        }

        public void CheckuploadFile()
        {

            try
            {
                int Count = 0;
                //   EXEC Proc_UpdateContent
                UnitOfWork _unitOfWork = new UnitOfWork();
                List<CourseFileModel> model = new List<CourseFileModel>();
                var Cours = _unitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != null && x.CourseURL != "" && x.CourseStatus == "Standard").ToList();
                if (Cours.Count > 0)
                {
                    foreach (var item in Cours)
                    {
                        if (!string.IsNullOrWhiteSpace(item.UploadFilePath) && !string.IsNullOrEmpty(item.UploadFilePath))
                        {
                            string file = item.UploadFilePath.Split('/').LastOrDefault();
                            //var file = (item.UploadFilePath == null ? "" : item.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/"));
                            var path = HttpContext.Current.Server.MapPath("~/CourseContent/custom/" + file);
                            if (!System.IO.File.Exists(path))
                            {
                                using (SqlConnection con = GetConnection())
                                {
                                    using (SqlCommand cmd = new SqlCommand())
                                    {


                                        con.Open();
                                        cmd.Connection = con;
                                        cmd.CommandTimeout = 0;
                                        cmd.CommandText = "Proc_UpdateContent";
                                        cmd.CommandType = CommandType.StoredProcedure;
                                        cmd.Parameters.AddWithValue("@CourseId", item.CId);
                                        cmd.ExecuteNonQuery();


                                        con.Close();
                                    }

                                }

                            }
                        }
                    }
                }


               
            }
            catch (Exception ex)
            {

                
            }

        }
        public void uploadFile()
        {

            DataTable dt = GetMissingTOCCoursList();
         
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    string FilePath = Convert.ToString(dt.Rows[i]["CourseContent"]);
                    int CourseId = Convert.ToInt32(dt.Rows[i]["CourseId"]);

                    if (!string.IsNullOrEmpty(FilePath))
                    {
                        string FileName = FilePath.Split('/').LastOrDefault();
                        if (!string.IsNullOrEmpty(FileName))
                        {
                            FilePath = FilePath.Replace("~", "").Trim();
                            string remoteUri = string.Concat("https://rms.koenig-solutions.com/", FilePath);
                            string DistinationPath = HttpContext.Current.Server.MapPath("~/CourseContent/custom/" + FileName);
                            try
                            {
                                using (WebClient webClient = new WebClient())
                                {
                                    webClient.DownloadFile(remoteUri, DistinationPath);
                                }
                                GetMissingupdateTOC(CourseId);
                            }
                            catch (Exception ex)
                            {
                                MailUtility.ExceptionMail(ex);
                            }
                        }
                    }


                }
            } 

        }

        [HttpGet]
        [Route("CourseContentUpload1")]
        public async Task<HttpResponseMessage> CourseContentUpload1()
        {
            HttpResponseMessage result = null;
            try
            {
                uploadFile1();

                result = Request.CreateResponse(HttpStatusCode.OK, "uploaded");
            }
            catch (Exception ex)
            {

                result = Request.CreateResponse(ex.Message);
            }

            return result;
        }
        public void uploadFile1()
        {
            int j = 0;
            try
            {

                DataTable dt = GetCoursList();
                string result = string.Empty;
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        j = i;
                        if (j == 2928)
                        {
                            var ss = "rews";
                        }

                        string FilePath = Convert.ToString(dt.Rows[i]["UploadFilePath"]);

                        if (!string.IsNullOrEmpty(FilePath))
                        {
                            string FileName = FilePath.Split('/').LastOrDefault();
                            if (!string.IsNullOrEmpty(FileName))
                            {
                                FilePath = FilePath.Replace("~", "").Trim();
                                if (!FilePath.Contains("Sync_data"))
                                {
                                    FilePath = string.Concat("Sync_data/", FilePath);
                                }
                                // string remoteUri = string.Concat("https://rms.koenig-solutions.com/", FilePath);
                                string remoteUri = string.Concat("http://40.90.192.72/CourseContent/custom/", FileName);
                                string DistinationPath = HttpContext.Current.Server.MapPath("~/coursecontent/custom/" + FileName);
                                if (!File.Exists(DistinationPath))
                                {
                                    try
                                    {
                                        using (WebClient webClient = new WebClient())
                                        {
                                            webClient.DownloadFile(remoteUri, DistinationPath);
                                        }
                                    }
                                    catch (Exception ex)
                                    {

                                    }
                                }
                            }
                        }


                    }
                }
            }
            catch (Exception ex)
            {
                // strResult = "Oops Something Went Wrong !";
            }

        }

        public DataTable GetCoursList()
        {
            using (SqlConnection con = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = "GetCourseContentList";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        using (DataTable dt = new DataTable())
                        {
                            sda.Fill(dt);
                            cmd.Connection.Close();
                            return dt;
                        }
                    }
                }
            }
        }
        public DataTable GetMissingTOCCoursList()
        {
            using (SqlConnection con = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = "Proc_GetMissingTOC";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        using (DataTable dt = new DataTable())
                        {
                            sda.Fill(dt);
                            cmd.Connection.Close();
                            return dt;
                        }
                    }
                }
            }
        }
        public void GetMissingupdateTOC(int id)
        {
            using (SqlConnection con = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand())
                {


                    con.Open();
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = "Proc_GetMissingupdateTOC";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();


                    con.Close();
                }

            }
        }
        public SqlConnection GetConnection()
        {
            //string constring = "Server=172.22.50.1;Database=SMSKOENIGDBV2;uid=sa;pwd=K0enig@$Pa$$w.rd@#$;";
            string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
            SqlConnection con = new SqlConnection(constring);
            return con;
        }
        //public SqlConnection GetConnection2()
        //{
        //    //string constring = "Server=172.22.50.1;Database=SMSKOENIGDBV2;uid=sa;pwd=K0enig@$Pa$$w.rd@#$;";
        //    string constring = ConfigurationManager.ConnectionStrings["AdminConStr2"].ConnectionString;
        //    SqlConnection con = new SqlConnection(constring);
        //    return con;
        //}

    }

    public class SerachWeb
    {
        public long Id { get; set; }
        public string SearchKey { get; set; }
        public string RedirectPage { get; set; }
        public string SearchResult { get; set; }
        public string IPAddress { get; set; }
        public DateTime CreatedOn { get; set; }

    }
}

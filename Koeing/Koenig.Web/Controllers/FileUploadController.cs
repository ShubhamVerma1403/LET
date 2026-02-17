using Koenig.Web.ControllerFactory;
using Koenig.Web.Filter;
using Koenig.Web.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace Koenig.Web.Controllers
{
   
    [RoutePrefix("api/Fileupload")]
    public class FileuploadController : ApiController
    {
        [HttpPost]
        [Route("ContentUpload")]
        public HttpResponseMessage ContentUpload()
        {
            HttpResponseMessage result = null;
            var httpRequest = HttpContext.Current.Request;
            try
            {
                if (httpRequest.Files.Count > 0)
                {
                    foreach (string file in httpRequest.Files)
                    {
                        var postedFile = httpRequest.Files[file];
                        var filePath = HttpContext.Current.Server.MapPath("~/CourseContent/custom/" + postedFile.FileName);
                        if (System.IO.File.Exists(filePath))
                        {
                            File.Delete(filePath);
                            postedFile.SaveAs(filePath);
                        }
                        else
                        {
                            postedFile.SaveAs(filePath);
                        }

                    }
                    result = Request.CreateResponse(HttpStatusCode.OK, "File Uploaded");
                }
                else
                {
                    result = Request.CreateResponse(HttpStatusCode.BadRequest);
                    if (httpRequest.Files != null && httpRequest.Files.Count > 0)
                    {
                        foreach (string file in httpRequest.Files)
                        {
                            var postedFile = httpRequest.Files[file];
                            uploadFile(postedFile.FileName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                result = Request.CreateResponse(HttpStatusCode.BadRequest);
                if (httpRequest.Files != null && httpRequest.Files.Count > 0)
                {
                    foreach (string file in httpRequest.Files)
                    {
                        var postedFile = httpRequest.Files[file];
                        uploadFile(postedFile.FileName);
                    }
                }
            }

            return result;
        }
        public void uploadFile(string FileName)
        {


            if (!string.IsNullOrEmpty(FileName))
            {

                string remoteUri = string.Concat("https://rms.koenig-solutions.com/Sync_data/Forms/CRM/Files/Freelancer/", FileName);
                string DistinationPath = HttpContext.Current.Server.MapPath("~/coursecontent/custom/" + FileName);
                try
                {
                    using (WebClient webClient = new WebClient())
                    {
                        webClient.DownloadFile(remoteUri, DistinationPath);
                    }
                }
                catch (Exception ex)
                {
                    MailUtility.ExceptionMail(ex);
                    string remoteUri1 = string.Concat("https://rms.koenig-solutions.com/Sync_data/Forms/CRM/Files/", FileName);
                    string DistinationPath1 = HttpContext.Current.Server.MapPath("~/coursecontent/custom/" + FileName);
                    try
                    {
                        using (WebClient webClient = new WebClient())
                        {
                            webClient.DownloadFile(remoteUri1, DistinationPath1);
                        }
                    }
                    catch (Exception ex1)
                    {
                        MailUtility.ExceptionMail(ex1);
                    }
                }
            }

        }
    }


}

using Koenig.Data;
using Koenig.Web.Helpers;
using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Mail;
using System.Xml;

namespace Koenig.Web.Controllers
{
    [RoutePrefix("api/TestApi")]
    public class TestApiController : ApiController
    {
        // GET: TestApi
        [HttpGet, Route("TestApi/Index")]
        public String Index()
        {

            return "Old Function:-" + SelectHelper.GetCountrytest().ToString() + "<br/> GetIp:-" + GetIp() + "<br/> GetIPAddress:-" + GetIPAddress();
        }
        public string GetIp()
        {
            string ip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ip))
            {
                ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            }
            return GetIpAddress(ip);
        }

        private static string GetIpAddress(string endPoint)
        {
            if (!endPoint.Contains(","))
            {

                var splitList = endPoint.Split(':');
                if (splitList.Length > 2)
                {
                    endPoint = IPAddress.Parse(endPoint).ToString();
                }
                else if (splitList.Length == 2)
                {
                    endPoint = splitList[0];
                }
                else
                {
                    return endPoint;
                }
            }
            else if (endPoint.Contains(","))
            {

                endPoint = endPoint.Split(',').FirstOrDefault();
                var splitList = endPoint.Split(':');
                if (splitList.Length > 2)
                {
                    endPoint = IPAddress.Parse(endPoint).ToString();
                }
                else if (splitList.Length == 2)
                {
                    endPoint = splitList[0];
                }
                else
                {
                    return endPoint;
                }
            }

            return endPoint.Replace("\"", "").Trim();
        }

        public string GetIPAddress()
        {
            String IPAddress = "";
            IPHostEntry Host = default(IPHostEntry);
            string Hostname = null;
            Hostname = System.Environment.MachineName;
            Host = Dns.GetHostEntry(Hostname);
            foreach (IPAddress IP in Host.AddressList)
            {
                if (IP.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    IPAddress = Convert.ToString(IP);
                }
            }
            return IPAddress;
        }

        [HttpGet]
        [Route("UpdateCouse")]
        public HttpResponseMessage SendMail()
        {
            HttpResponseMessage result = null;
            try
            {
                UnitOfWork _unitOfWork = new UnitOfWork();

                var Cours = _unitOfWork.CourseMasterDB.MST_Course.Where(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != null && x.CourseURL != "" && x.CourseStatus == "Standard").ToList();
                if (Cours.Count > 0)
                {
                    foreach (var item in Cours)
                    {

                        using (var db = new KoeingEntities())
                        {

                            string cinfo = HtmlExtensions.NewRemoveHtmlTag(item.CourseIntro);
                            if (string.IsNullOrEmpty(cinfo) && cinfo.Length > 350)
                            { cinfo = cinfo.Substring(0, 350); }

                            _unitOfWork.KoenigDB.aaaaaTemp(item.CId, item.CName, item.CCode, item.CourseURL, cinfo);
                        }

                    }
                    result = Request.CreateResponse(HttpStatusCode.OK, "OK");
                }
            }
            catch (Exception ex)
            {

                result = Request.CreateResponse(ex.Message);
            }

            return result;
        }


    }
}
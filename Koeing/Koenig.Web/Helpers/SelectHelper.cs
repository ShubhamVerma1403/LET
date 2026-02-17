using Koenig.AppService;
using Koenig.Data;
using Koenig.Web.Mapping;
using Koenig.Web.Models;
using Microsoft.Practices.Unity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mail;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using TimeZoneNames;

namespace Koenig.Web.Helpers
{
    public class SelectHelper
    {

        #region Fields
        /// <summary>_unit of work</summary>
        private static readonly UnitOfWork _unitOfWork = new UnitOfWork();


        #endregion Fields
        [OutputCache(Duration = 9000, VaryByParam = "PartialTopTechnology")]
        public static List<SelectListItem> ListCountry()
        {
            try
            {
                var list = (from MST_COUNTRY D in _unitOfWork.CountryRepository.Gets()
                            select new SelectItem { Id = D.CountryId, Name = D.CountryName }).ToArray();//x => x.Status == "Active"
                return list.Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString(),
                }).ToList();
            }
            catch(Exception ex)
            {
                var list = (from MST_COUNTRY D in _unitOfWork.CountryRepository.Gets()
                            select new SelectItem { Id = D.CountryId, Name = D.CountryName }).ToArray();//x => x.Status == "Active"
                return list.Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString(),
                }).ToList();
            }

        }

        [OutputCache(Duration = 9000, VaryByParam = "PartialTopTechnology")]
        public static List<SelectListItem> CountryListItem()
        {
            try
            {
                var list = (from MST_COUNTRY D in _unitOfWork.CountryRepository.Gets()
                            select new SelectItem { Id = D.CountryId, Name = D.CountryName }).ToArray();//x => x.Status == "Active"
                return list.Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Name
                }).ToList();
            }
            catch
            {
                var list = (from MST_COUNTRY D in _unitOfWork.CountryRepository.Gets()
                            select new SelectItem { Id = D.CountryId, Name = D.CountryName }).ToArray();//x => x.Status == "Active"
                return list.Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Name
                }).ToList();
            }

        }

        [OutputCache(Duration = 9000, VaryByParam = "PartialTopTechnology")]
        public static List<SelectListItem> ListCity()
        {
            try
            {
                var list = (from tblCityList C in _unitOfWork.CityRepository.Gets(x => x.CityStatus == true && x.CityId != 0 && x.CountryId == 93).OrderBy(y => y.CityName)
                            select new SelectItem { Id = C.CityId, Name = C.CityName }).ToArray();
                return list.Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                    //x.Id.ToString()
                }).ToList();
            }
            catch
            {
                var list = (from tblCityList C in _unitOfWork.CityRepository.Gets(x => x.CityStatus == true && x.CityId != 0 && x.CountryId == 93).OrderBy(y => y.CityName)
                            select new SelectItem { Id = C.CityId, Name = C.CityName }).ToArray();
                return list.Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                    //x.Id.ToString()
                }).ToList();
            }
        }

        public static string GetCountryName()
        {

            try
            {
                if (HttpContext.Current.Session["CountryName"] != null)
                {
                    return HttpContext.Current.Session["CountryName"].ToString();
                }
                string ipAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (string.IsNullOrEmpty(ipAddress)) ipAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];

                // ipAddress = "142.31.216.0";
                ipAddress = GetIpAddress(ipAddress);
                string url = "http://ipinfo.io/" + ipAddress + "?token=78aa275bd571bd";

                // https://ipinfo.io/10.48.56.141?token=c81393e00287c0
                // string url = "http://ipinfo.io/203.115.110.205 ?token=78aa275bd571bd";
                using (WebClient client = new WebClient())
                {
                    try
                    {
                        string json = client.DownloadString(url);
                        IPInfo ipinfo = new JavaScriptSerializer().Deserialize<IPInfo>(json);

                        var Countrydetails = _unitOfWork.KoenigDB.GetCountryName(ipinfo.country).FirstOrDefault();

                        if (Countrydetails == null)
                        {
                            HttpContext.Current.Session["CountryName"] = "india"; //United States
                            HttpContext.Current.Session["RegionName"] = "Delhi"; //United States
                            HttpContext.Current.Session["CountryContinent"] = "Asia";
                            HttpContext.Current.Session["StartDay"] = "Sunday";
                            return "united states".ToLower();
                        }
                        else
                        {
                            HttpContext.Current.Session["CountryName"] = Countrydetails.CountryName.ToLower();
                            HttpContext.Current.Session["RegionName"] = ipinfo.region;
                            HttpContext.Current.Session["CountryContinent"] = Countrydetails.ContinentName.ToLower();
                            HttpContext.Current.Session["StartDay"] = Countrydetails.StartDay;
                            return Countrydetails.CountryName.ToLower();
                        }


                    }
                    catch
                    {
                        HttpContext.Current.Session["CountryName"] = "india";
                        HttpContext.Current.Session["CountryContinent"] = "Asia";
                        HttpContext.Current.Session["StartDay"] = "Sunday";
                        return "united states".ToLower();
                    }
                }

            }
            catch (Exception)
            {

                HttpContext.Current.Session["CountryName"] = "india";
                HttpContext.Current.Session["CountryContinent"] = "Asia";
                HttpContext.Current.Session["StartDay"] = "Sunday";
                return "united states".ToLower();
            }

        }
        public static async Task<decimal> GetRateToINR(string fromCurrency)
        {
            using (var client = new HttpClient())
            {
                string url = $"https://open.er-api.com/v6/latest/{fromCurrency}";
                var response = await client.GetStringAsync(url);

                var data = JObject.Parse(response);
                decimal rate = (decimal)data["rates"]["INR"];
                return rate;
            }
        }

        public static async Task<string> GetCountryNameAsync()
        {
            if (HttpContext.Current.Session["CountryName"] != null)
            {
                return HttpContext.Current.Session["CountryName"].ToString();
            }

            string ipAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ipAddress)) ipAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            //string url = "http://ipinfo.io/" + ipAddress + "?token=78aa275bd571bd";
            // string url = "http://ipinfo.io/203.115.110.205 ?token=78aa275bd571bd";  
            // ipAddress = "20.57.184.147";
            //   ipAddress = "142.31.216.0";
            //ipAddress = "2403:4800:2437:ef80:14a4:eca6:eb86:41d3";
           // ipAddress = "103.89.56.130";
            ipAddress = GetIpAddress(ipAddress);
            try
            {

                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://ipinfo.io");
                string url = string.Concat(ipAddress, "?token=78aa275bd571bd");
                // string url = string.Concat(ipAddress, "?token=0d7cd20b071752");
                HttpResponseMessage responseMessage = client.GetAsync(url).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    IPInfo ipinfo = new JavaScriptSerializer().Deserialize<IPInfo>(responseData);
                    GetCountryName_Result Countrydetails;

                    //using (var db = new KoeingEntities())
                    //{
                    //    Countrydetails = db.GetCountryName(ipinfo.country).FirstOrDefault();
                    //}
                    Countrydetails = _unitOfWork.KoenigDB.GetCountryName(ipinfo.country).FirstOrDefault();

                    if (Countrydetails == null)
                    {
                        HttpContext.Current.Session["CountryName"] = "united states"; //United States
                        HttpContext.Current.Session["Region_Name"] = "New York"; //United States
                        HttpContext.Current.Session["CountryContinent"] = "North America";
                        HttpContext.Current.Session["Display_Fee_From_SS3"] = true;
                        HttpContext.Current.Session["StartDay"] = "Sunday";
                        HttpContext.Current.Session["FourEyes"] = true;
                        return "united states".ToLower();
                    }
                    else
                    {


                        HttpContext.Current.Session["CountryName"] = Countrydetails.CountryName.ToLower();
                        HttpContext.Current.Session["Region_Name"] = ipinfo.region;
                        HttpContext.Current.Session["CountryContinent"] = Countrydetails.ContinentName.ToLower();
                        HttpContext.Current.Session["Display_Fee_From_SS3"] = Countrydetails.Display_Fee_From_SS3;
                        HttpContext.Current.Session["StartDay"] = Countrydetails.StartDay;
                        HttpContext.Current.Session["FourEyes"] = Countrydetails.FourEyes;
                        return Countrydetails.CountryName.ToLower();

                    }


                }
                else
                {

                    HttpContext.Current.Session["CountryName"] = "united states"; //United States
                    HttpContext.Current.Session["Region_Name"] = "New York"; //United States
                    HttpContext.Current.Session["CountryContinent"] = "North America";
                    HttpContext.Current.Session["Display_Fee_From_SS3"] = true;
                    HttpContext.Current.Session["StartDay"] = "Sunday";
                    HttpContext.Current.Session["FourEyes"] = true;
                    return "united states".ToLower();
                }

            }
            catch (Exception ex)
            {
                MailUtility.ExptionMail(ex, "");
                HttpContext.Current.Session["CountryName"] = "united states"; //United States
                HttpContext.Current.Session["Region_Name"] = "New York"; //United States
                HttpContext.Current.Session["CountryContinent"] = "North America";
                HttpContext.Current.Session["Display_Fee_From_SS3"] = true;
                HttpContext.Current.Session["StartDay"] = "Sunday";
                HttpContext.Current.Session["FourEyes"] = true;
                return "united states".ToLower();
            }




        }


        public static string GetTimeZoneFromIpAddress(string ip)
        {
            try
            {



            }
            catch
            {


            }

            return "";
        }

        public static string GetTimeZoneFromCountry(string countryName)
        {
            var timeZone = "";
            var timeZoneIds = new List<string>();

            // Find time zones with matching country name
            foreach (var timeZoneInfo in TimeZoneInfo.GetSystemTimeZones())
            {
                var timeZoneInfoName = timeZoneInfo.DisplayName.Split(' ')[0];
                if (timeZoneInfoName.Equals(countryName, StringComparison.OrdinalIgnoreCase))
                {
                    timeZoneIds.Add(timeZoneInfo.Id);
                }
            }

            // Get the standard name of the first time zone
            if (timeZoneIds.Count > 0)
            {
                timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneIds[0]).StandardName;
            }

            return timeZone;
        }
        //This code uses the TimeZoneInfo class to get a list of all available time zones.It then loops through


        //public static async Task<string> GetCountryNameAsync()
        //{
        //    if (HttpContext.Current.Session["CountryName"] != null)
        //    {
        //        return HttpContext.Current.Session["CountryName"].ToString();
        //    }

        //    string ipAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        //    if (string.IsNullOrEmpty(ipAddress)) ipAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
        //    //string url = "http://ipinfo.io/" + ipAddress + "?token=78aa275bd571bd";
        //    // string url = "http://ipinfo.io/203.115.110.205 ?token=78aa275bd571bd";  
        //    // ipAddress = "20.57.184.147";
        //    //   ipAddress = "142.31.216.0";
        //    //ipAddress = "2403:4800:2437:ef80:14a4:eca6:eb86:41d3";
        //    //ipAddress = "103.89.56.130";
        //    ipAddress = GetIpAddress(ipAddress);
        //    try
        //    {

        //        HttpClient client = new HttpClient();
        //        client.BaseAddress = new Uri("http://ipinfo.io");
        //        //string url = string.Concat(ipAddress, "?token=78aa275bd571bd");
        //        string url = string.Concat(ipAddress, "?token=0d7cd20b071752");
        //        HttpResponseMessage responseMessage = client.GetAsync(url).Result;
        //        if (responseMessage.IsSuccessStatusCode)
        //        {
        //            var responseData = responseMessage.Content.ReadAsStringAsync().Result;
        //            IPInfo ipinfo = new JavaScriptSerializer().Deserialize<IPInfo>(responseData);
        //            GetCountryName_Result Countrydetails;

        //            using (var db = new KoeingEntities())
        //            {
        //                Countrydetails = db.GetCountryName(ipinfo.country).FirstOrDefault();
        //            }

        //            if (Countrydetails == null)
        //            {
        //                HttpContext.Current.Session["CountryName"] = "united states"; //United States
        //                HttpContext.Current.Session["Region_Name"] = "New York"; //United States
        //                HttpContext.Current.Session["CountryContinent"] = "North America";
        //                HttpContext.Current.Session["Display_Fee_From_SS3"] = true;
        //                HttpContext.Current.Session["StartDay"] = "Sunday";
        //                HttpContext.Current.Session["FourEyes"] = true;
        //                return "united states".ToLower();
        //            }
        //            else
        //            {


        //                    HttpContext.Current.Session["CountryName"] = Countrydetails.CountryName.ToLower();
        //                    HttpContext.Current.Session["Region_Name"] = ipinfo.region;
        //                    HttpContext.Current.Session["CountryContinent"] = Countrydetails.ContinentName.ToLower();
        //                    HttpContext.Current.Session["Display_Fee_From_SS3"] = Countrydetails.Display_Fee_From_SS3;
        //                    HttpContext.Current.Session["StartDay"] = Countrydetails.StartDay;
        //                    HttpContext.Current.Session["FourEyes"] = Countrydetails.FourEyes;
        //                    return Countrydetails.CountryName.ToLower();

        //            }


        //        }
        //        else
        //        {

        //            HttpClient _client = new HttpClient();
        //            _client.BaseAddress = new Uri("http://ipinfo.io");
        //            string _url = string.Concat(ipAddress, "?token=78aa275bd571bd");                    
        //            HttpResponseMessage _responseMessage = _client.GetAsync(_url).Result;
        //            if (_responseMessage.IsSuccessStatusCode)
        //            {
        //                var responseData = responseMessage.Content.ReadAsStringAsync().Result;
        //                IPInfo ipinfo = new JavaScriptSerializer().Deserialize<IPInfo>(responseData);
        //                GetCountryName_Result Countrydetails;

        //                using (var db = new KoeingEntities())
        //                {
        //                    Countrydetails = db.GetCountryName(ipinfo.country).FirstOrDefault();
        //                }
        //                if (Countrydetails == null)
        //                {
        //                    HttpContext.Current.Session["CountryName"] = "united states"; //United States
        //                    HttpContext.Current.Session["Region_Name"] = "New York"; //United States
        //                    HttpContext.Current.Session["CountryContinent"] = "North America";
        //                    HttpContext.Current.Session["Display_Fee_From_SS3"] = true;
        //                    HttpContext.Current.Session["StartDay"] = "Sunday";
        //                    HttpContext.Current.Session["FourEyes"] = true;
        //                    return "united states".ToLower();
        //                }
        //                else
        //                {



        //                    HttpContext.Current.Session["CountryName"] = Countrydetails.CountryName.ToLower();
        //                    HttpContext.Current.Session["Region_Name"] = ipinfo.region;
        //                    HttpContext.Current.Session["CountryContinent"] = Countrydetails.ContinentName.ToLower();
        //                    HttpContext.Current.Session["Display_Fee_From_SS3"] = Countrydetails.Display_Fee_From_SS3;
        //                    HttpContext.Current.Session["StartDay"] = Countrydetails.StartDay;
        //                    HttpContext.Current.Session["FourEyes"] = Countrydetails.FourEyes;
        //                    return Countrydetails.CountryName.ToLower();

        //                }
        //            }
        //            else
        //            {


        //                HttpContext.Current.Session["CountryName"] = "united states"; //United States
        //                HttpContext.Current.Session["Region_Name"] = "New York"; //United States
        //                HttpContext.Current.Session["CountryContinent"] = "North America";
        //                HttpContext.Current.Session["Display_Fee_From_SS3"] = true;
        //                HttpContext.Current.Session["StartDay"] = "Sunday";
        //                HttpContext.Current.Session["FourEyes"] = true;
        //                return "united states".ToLower();
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MailUtility.ExptionMail(ex, ""); 
        //        HttpContext.Current.Session["CountryName"] = "united states"; //United States
        //        HttpContext.Current.Session["Region_Name"] = "New York"; //United States
        //        HttpContext.Current.Session["CountryContinent"] = "North America";
        //        HttpContext.Current.Session["Display_Fee_From_SS3"] = true;
        //        HttpContext.Current.Session["StartDay"] = "Sunday";
        //        HttpContext.Current.Session["FourEyes"] = true;
        //        return "united states".ToLower();
        //    }




        //}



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

        public static string GetCurrencyName(string country)
        {

            try
            {


                if (HttpContext.Current.Session["Currency_Name"] != null)
                {
                    return HttpContext.Current.Session["Currency_Name"].ToString();
                }

                var Countrydetails = _unitOfWork.KoenigDB.fnGetCurrenyForCountry(country).FirstOrDefault();

                if (Countrydetails == null)
                {
                    HttpContext.Current.Session["Currency_Name"] = "INR";
                    return "INR";
                }
                else
                {
                    HttpContext.Current.Session["Currency_Name"] = Countrydetails.csymbol.ToString();
                    return Countrydetails.csymbol.ToString();
                }

            }
            catch (Exception)
            {


                return "INR";
            }

        }
        public static bool GeturCountryNameAsync(string country)
        {

            try
            {


                var Countrydetails = _unitOfWork.KoenigDB.GetCountryName(country).FirstOrDefault();
                if (Countrydetails == null)
                {
                    return false;
                }
                else
                {


                    return Countrydetails.Display_Fee_From_SS3 ?? false;
                }



            }
            catch (Exception)
            {


                return false;
            }




        }

        public static string GetRegionName()
        {

            if (HttpContext.Current.Session["Region_Name"] != null)
            {
                return HttpContext.Current.Session["Region_Name"].ToString();
            }
            else
            {
                return "Delhi";
            }

        }

        public static bool GetFourEyes(string country = null)
        {

            if (HttpContext.Current.Session["FourEyes"] != null)
            {
                return Convert.ToBoolean(HttpContext.Current.Session["FourEyes"].ToString());
            }
            else
            {
                if (!string.IsNullOrEmpty(country))
                {
                    return _unitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.country_name == country).Select(x => x.FourEyes).FirstOrDefault() ?? false;
                }
                else
                {
                    return false;
                }
            }

        }
        public static bool GetDisplay_Fee_From_SS3()
        {

            if (HttpContext.Current.Session["Display_Fee_From_SS3"] != null)
            {
                return Convert.ToBoolean(HttpContext.Current.Session["Display_Fee_From_SS3"].ToString());
            }
            else
            {
                return false;
            }

        }

        public static string GetCityName()
        {


            if (HttpContext.Current.Session["GCityName"] != null)
            {
                return HttpContext.Current.Session["GCityName"].ToString();
            }

            string ipAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ipAddress))
            { ipAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]; }
            string url = "http://ipinfo.io/" + ipAddress + "?token=78aa275bd571bd";
            //string url = "http://ipinfo.io/2409:4063:2208:1945:71e6:fdc4:fb2e:2d44?token=78aa275bd571bd";
            using (WebClient client = new WebClient())
            {
                try
                {

                    string json = client.DownloadString(url);
                    IPInfo ipinfo = new JavaScriptSerializer().Deserialize<IPInfo>(json);

                    //DataTable dt1 = utility.GetRecordsByTableNameColumnName("masterStudentCountry", "CountryName", "CountryCodeIP = '" + ipinfo.country + "'", "CountryName");
                    HttpContext.Current.Session["GCityName"] = string.IsNullOrEmpty(ipinfo.city) ? "Delhi" : ipinfo.city; ;
                    HttpContext.Current.Session["RegionName"] = ipinfo.region;
                    return string.IsNullOrEmpty(ipinfo.city) ? "Delhi" : ipinfo.city;


                }
                catch
                {
                    HttpContext.Current.Session["RegionName"] = "Delhi";
                    HttpContext.Current.Session["GCityName"] = "Delhi";
                    return "Delhi".ToLower();
                }
            }



        }

        public static string GetCountryNameDemo()
        {
            if (HttpContext.Current.Session["CountryName"] != null)
            {
                return HttpContext.Current.Session["CountryName"].ToString();
            }

            string ipAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ipAddress)) ipAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];

            ipAddress = ipAddress == "::1" ? "203.115.110.205" : ipAddress;
            string url = "http://api.ipstack.com/" + ipAddress + "?access_key=19603117f9b1067ec9df6fce366632ee&format=1";
            //api.ipstack.com/203.115.110.205?access_key=19603117f9b1067ec9df6fce366632ee&format=1
            using (WebClient client = new WebClient())
            {
                try
                {

                    string json = client.DownloadString(url);
                    IPStack ipinfo = new JavaScriptSerializer().Deserialize<IPStack>(json);


                    //DataTable dt1 = utility.GetRecordsByTableNameColumnName("masterStudentCountry", "CountryName", "CountryCodeIP = '" + ipinfo.country + "'", "CountryName");
                    var Countrydetails = _unitOfWork.KoenigDB.GetCountryName(ipinfo.country_code.ToLower()).FirstOrDefault();
                    if (Countrydetails == null)
                    {
                        HttpContext.Current.Session["CountryName"] = "india"; //United States
                        return "india".ToLower();
                    }
                    else
                    {
                        HttpContext.Current.Session["CountryName"] = Countrydetails.CountryName.ToLower();
                        return Countrydetails.CountryName.ToLower();
                    }


                }
                catch (Exception ex)
                {
                    HttpContext.Current.Session["CountryName"] = "india";
                    return "india".ToLower();
                }
            }

        }
        public static string GetIP()
        {
            string ipAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ipAddress))
                ipAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            return ipAddress;

        }

        public static string GetCountrytest()
        {
            string json = "";
            string ipAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ipAddress)) ipAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            string url = "http://ipinfo.io/" + ipAddress + "?token=78aa275bd571bd";
            using (WebClient client = new WebClient())
            {
                try
                {

                    json = client.DownloadString(url);
                    IPInfo ipinfo = new JavaScriptSerializer().Deserialize<IPInfo>(json);


                    //DataTable dt1 = utility.GetRecordsByTableNameColumnName("masterStudentCountry", "CountryName", "CountryCodeIP = '" + ipinfo.country + "'", "CountryName");
                    var Countrydetails = _unitOfWork.KoenigDB.GetCountryName(ipinfo.country).FirstOrDefault();
                    if (Countrydetails == null)
                    {
                        HttpContext.Current.Session["CountryName"] = "United States".ToLower(); ;
                        return "Ip Address=" + ipAddress + " Response" + json + " If";
                    }
                    else
                    {
                        return "Ip Address=" + ipAddress + " Response" + json + " else";
                    }


                }
                catch
                {
                    // HttpContext.Current.Session["CountryName"] = "United States";
                    return "Ip Address=" + ipAddress + " Response" + json + " Catch";
                }
            }

        }

        public static EnqueryViewModel GetEnqueryDetail()
        {
            string ip = GetIpAddress(GetIP());
            SqlParameter[] param = {
                        new SqlParameter("@IP",ip)
            };
            var _Enquery = Utility.clsExecuteReader<EnqueryViewModel>.ExecuteReader_new("proc_GetEnqyiryDetail", param);
            return _Enquery;
        }
        public class Asn
        {
            public string asn { get; set; }
            public string name { get; set; }
            public string domain { get; set; }
            public string route { get; set; }
            public string type { get; set; }
        }

        public class IPInfo
        {
            public string ip { get; set; }
            public string hostname { get; set; }
            public string city { get; set; }
            public string region { get; set; }
            public string country { get; set; }
            public string loc { get; set; }
            public string org { get; set; }
            public string postal { get; set; }
            public Asn asn { get; set; }
        }

        public static string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return char.ToUpper(input[0]) + input.Substring(1);
        }

        public static void SendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, string TimeZone = "", bool IsCallBack = false, int? Pass = 0, string ParticipantName = "", string ParticipantEmail = "")
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";





            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";

            if (countryname.ToLower().Equals("india"))
            {
                body = body + "<tr><td width='35%'><font class=td1>City</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + City + "</div></font></td></tr>";
            }

            if (!string.IsNullOrEmpty(TimeZone))
            {
                body = body + "<tr><td width='35%'><font class=td1>Time Zone</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + TimeZone + "</div></font></td></tr>";
            }

            if (!string.IsNullOrEmpty(ParticipantName) && !string.IsNullOrEmpty(ParticipantEmail))
            {
                body = body + "<tr><td width='35%'><font class=td1>Participant Name</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + ParticipantName + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Participant Email</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + ParticipantEmail + "</div></font></td></tr>";
            }
            if (IsCallBack)
            {
                body = body + "<tr><td width='35%'><font class=td1>Is Call Back Request?</font></td>";
                body = body + "<td><font class=td2><div align=justify>Yes</div></font></td></tr>";
            }

            //body = body + "<tr><td width='35%'><font class=td1>Vendor</font></td>";
            //body = body + "<td><font class=td2><div align=justify>" + Vendor + "</div></font></td></tr>";
            //body = body + "<tr><td width='35%'><font class=td1>Technology(If Any)</font></td>";
            //body = body + "<td><font class=td2><div align=justify>" + Tech + "</div></font></td></tr>";
            if (!string.IsNullOrEmpty(remarks))
            {
                body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
                try
                {
                    if (remarks != null)
                    {
                        body = body + "<td><font class=td2><div align=justify>" + remarks.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
                    }
                    else
                    {
                        body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                    }
                }
                catch
                {
                    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                }
            }
            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            String xyz = "Your Enquiry has been recorded!";

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();

                if (PageUrl.ToLower() == "https://koenig-solutions.com/az-900-London".ToLower())
                {
                    m1.To = "piyush.bhadouria@koenig-solutions.com";
                    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                }
                else if (PageUrl.ToLower() == "https://www.koenig-solutions.com/microsoft-webinar".ToLower())
                {
                    m1.To = "piyush.bhadouria@koenig-solutions.com";
                    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                }
                //else if (PageUrl.ToLower() == "https://www.koenig-solutions.com/training-unemployed".ToLower())
                //{
                //    m1.To = "help4unemployed@koenig-solutions.com";
                //    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                //}
                else
                {

                    m1.To = "info@koenig-solutions.com";
                    m1.Bcc = "maitri.rana@koenig-solutions.com";
                    if (countryname.Equals("India"))
                    {
                        //m1.Cc = "info@koenig-india.com";
                        m1.Cc = "info@koenig-solutions.com";
                    }
                }
                m1.From = "enquiry@koenig-solutions.com";
                //m1.To = Email;
                m1.Subject = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;


                MailUtility.EnquiryFormMail_v1(m1.To, m1.Subject, m1.Body);

                try
                {
                    string cityRow = !countryname.ToLower().Equals("india") ? "" : @"<tr><td width='200' align='center' valign='top' style='background-color: #0694d1; color: #fff;'><p>City</p></td><td width='400' align='center' valign='top'><p>" + CapitalizeFirstLetter(City) + @"</p></td></tr>";
                    string timeZoneRow = string.IsNullOrEmpty(TimeZone) ? "" : @"<tr><td width='200' align='center' valign='top' style='background-color: #0694d1; color: #fff;'><p>Time Zone</p></td><td width='400' align='center' valign='top'>" + TimeZone + @"</p></td></tr>";
                    string emailTemplate = @"
            <!DOCTYPE html><html lang='en'><head><meta charset='UTF-8'><meta name='viewport' content='width=device-width, initial-scale=1.0'><style>p { margin: 10px 0px;}</style></head>
            <body>
                <table width='600' align='left' cellpadding='0' cellspacing='0' style='font-family: Arial, Helvetica, sans-serif;'>
                    <tr><td valign='top'><p><b>Hi " + CapitalizeFirstLetter(ClientName) + @",</b></p><p style='line-height: 25px;'>We're pleased to inform you that we've received your enquiry.</p><p>Here's the details of your enquiry as per our records:</p></td></tr>
                    <tr><td valign='top'>
                        <table align='center' cellpadding='0' cellspacing='0' width='100%' style='width: 100%; border: 1px solid #0694d1;margin-top:10px;' border='1'>
                            <tr><td width='200' align='center' valign='top' style='background-color: #0694d1; color: #fff;'><p>Page Name</p></td><td width='400' align='center' valign='top' style='color: #0694d1;font-weight: 600;'><p>" + PageUrl + @"</p></td></tr>
                            <tr><td width='200' align='center' valign='top' style='background-color: #0694d1; color: #fff;'><p>Name</p></td><td width='400' align='center' valign='top'><p>" + CapitalizeFirstLetter(ClientName) + @"</p></td></tr>
                            <tr><td width='200' align='center' valign='top' style='background-color: #0694d1; color: #fff;'><p>Email</p></td><td width='400' align='center' valign='top'><p>" + Email + @"</p></td></tr>
                            <tr><td width='200' align='center' valign='top' style='background-color: #0694d1; color: #fff;'><p>Phone</p></td><td width='400' align='center' valign='top'><p>" + Phone + @"</p></td></tr>
                            <tr><td width='200' align='center' valign='top' style='background-color: #0694d1; color: #fff;'><p>Country</p></td><td width='400' align='center' valign='top'><p>" + CapitalizeFirstLetter(countryname) + @"</p></td></tr>"
                                    + cityRow +
                                    timeZoneRow + @"
                            
                        </table>
                    </td></tr>
                    <tr><td><p style=""margin-top:20px;"">To receive further updates on your enquiry, we recommend logging into our <b>Learning Enhancement Tool (LET):</b></p></td></tr>
                    <tr><td>
                        <table align='left' cellpadding='0' cellspacing='0' width='100%' border='1' style='border: 1px solid #0694d1;margin-top:15px;'>
                            <tr><td width='200' align='center' valign='top' style='background-color: #0694d1; color: #fff;'><p>URL</p></td><td width='300' align='center' valign='top'><p>https://www.mykoenig.com/</p></td></tr>
                            <tr><td width='200' align='center' valign='top' style='background-color: #0694d1; color: #fff;'><p>Username</p></td><td width='300' align='center' valign='top'><p>" + Email + @"</p></td></tr>
            <tr><td width='200' align='center' valign='top' style='background-color: #0694d1; color: #fff;'><p>Password</p></td><td width='300' align='center' valign='top'><p><a href='https://www.mykoenig.com/Account/ResetPassword?encryptedStdid=" + HttpUtility.UrlEncode(LET_Helper.EncryptString(Pass.ToString())) + @"' style='color: #0694d1;'>Click to request for password</a></p></td></tr>
                        </table>
                    </td></tr>
                    <tr><td valign='top'><p style=""line-height: 25px;"">We look forward to helping you achieve your learning goals!</p></td></tr>
                    <tr><td valign='top'><p><b>Best Regards,</b></p><p style='color: #0694d1;font-weight: 600;'>Koenig Solutions Team</p></td></tr>
                </table>
            </body></html>";

                    MailUtility.EnquiryFormMail_v1(Email, xyz, emailTemplate);
                    // MailUtility.EnquiryFormMail_v1("maitri.rana@koenig-solutions.com; rohit.tiwary@koenig-solutions.com", xyz, emailTemplate);
                }
                catch { }



            }
            catch (Exception ex)
            {

            }


        }

        public static void NewChangesSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, string TimeZone = "", bool IsCallBack = false, int? Pass = 0, string ParticipantName = "", string ParticipantEmail = "", bool isText = false, bool isWhatsapp = false, bool isEmail = false)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }
            string PreferredMessenger = "";
            string msg = "";
            if (isText)
            {
                PreferredMessenger = "Preferred Messenger";
                msg = "Text";
            }
            if (isWhatsapp)
            {
                PreferredMessenger = "Preferred Messenger";
                if (!string.IsNullOrEmpty(msg))
                {

                    msg = ", Whatsapp";
                }
                else
                {
                    msg = "Whatsapp";
                }


            }
            if (isEmail)
            {
                PreferredMessenger = "Preferred Messenger";
                if (!string.IsNullOrEmpty(msg))
                {

                    msg = ", Email";
                }
                else
                {
                    msg = "Email";
                };
            }
            if (IsCallBack)
            {
                PreferredMessenger = "Preferred Messenger";
                if (!string.IsNullOrEmpty(msg))
                {

                    msg = ", Call";
                }
                else
                {
                    msg = "Call";
                };
            }

            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";

            if (countryname.ToLower().Equals("india"))
            {
                body = body + "<tr><td width='35%'><font class=td1>City</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + City + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Time Zone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + TimeZone + "</div></font></td></tr>";

            if (!string.IsNullOrEmpty(ParticipantName) && !string.IsNullOrEmpty(ParticipantEmail))
            {
                body = body + "<tr><td width='35%'><font class=td1>Participant Name</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + ParticipantName + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Participant Email</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + ParticipantEmail + "</div></font></td></tr>";
            }
            if (!string.IsNullOrEmpty(PreferredMessenger))
            {
                body = body + "<tr><td width='35%'><font class=td1>" + PreferredMessenger + "</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + msg + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            try
            {
                if (remarks != null)
                {
                    body = body + "<td><font class=td2><div align=justify>" + remarks.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
                }
                else
                {
                    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                }
            }
            catch
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }
            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            String xyz = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();

                if (PageUrl.ToLower() == "https://koenig-solutions.com/az-900-London".ToLower())
                {
                    m1.To = "piyush.bhadouria@koenig-solutions.com";
                    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                }
                else if (PageUrl.ToLower() == "https://www.koenig-solutions.com/microsoft-webinar".ToLower())
                {
                    m1.To = "piyush.bhadouria@koenig-solutions.com";
                    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                }
                //else if (PageUrl.ToLower() == "https://www.koenig-solutions.com/training-unemployed".ToLower())
                //{
                //    m1.To = "help4unemployed@koenig-solutions.com";
                //    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                //}
                else
                {

                    m1.To = "info@koenig-solutions.com";
                    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com;avishek.singh@koenig-solutions.com";
                    if (countryname.Equals("India"))
                    {
                        //m1.Cc = "info@koenig-india.com";
                        m1.Cc = "info@koenig-solutions.com";
                    }
                }
                m1.From = "enquiry@koenig-solutions.com";
                m1.To = Email;
                m1.Subject = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                //  SmtpMail.Send(m1);
                // MailUtility.EnquiryFormMail_v1(m1.To, m1.Subject, m1.Body);
                MailUtility.EnquiryFormMail_v1(Email, m1.Subject, body);

            }
            catch (Exception ex)
            {

            }


        }
        public static void TBTSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, bool IsCallBack = false, int? Pass = 0, string TBTModule = "")
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";

            if (countryname.ToLower().Equals("india"))
            {
                body = body + "<tr><td width='35%'><font class=td1>City</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + City + "</div></font></td></tr>";
            }
            body = body + "<tr><td width='35%'><font class=td1>Topic</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + TBTModule + "</div></font></td></tr>";
            if (IsCallBack)
            {
                body = body + "<tr><td width='35%'><font class=td1>Is Call Back Request?</font></td>";
                body = body + "<td><font class=td2><div align=justify>Yes</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            try
            {
                if (remarks != null)
                {
                    body = body + "<td><font class=td2><div align=justify>" + remarks.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
                }
                else
                {
                    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                }
            }
            catch
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }
            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            String xyz = "Enquiry for Topic : " + TBTModule + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();

                if (PageUrl.ToLower() == "https://koenig-solutions.com/az-900-London".ToLower())
                {
                    m1.To = "piyush.bhadouria@koenig-solutions.com";
                    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                }
                else if (PageUrl.ToLower() == "https://www.koenig-solutions.com/microsoft-webinar".ToLower())
                {
                    m1.To = "piyush.bhadouria@koenig-solutions.com";
                    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                }
                //else if (PageUrl.ToLower() == "https://www.koenig-solutions.com/training-unemployed".ToLower())
                //{
                //    m1.To = "help4unemployed@koenig-solutions.com";
                //    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                //}
                else
                {

                    m1.To = "info@koenig-solutions.com";
                    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com;avishek.singh@koenig-solutions.com";
                    if (countryname.Equals("India"))
                    {
                        //m1.Cc = "info@koenig-india.com";
                        m1.Cc = "info@koenig-solutions.com";
                    }
                }
                m1.From = "enquiry@koenig-solutions.com";
                m1.To = Email;
                m1.Subject = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                //  SmtpMail.Send(m1);
                // MailUtility.EnquiryFormMail_v1(m1.To, m1.Subject, m1.Body);
                MailUtility.EnquiryFormMail_v1(Email, m1.Subject, body);

            }
            catch (Exception ex)
            {

            }


        }
        public static void UltraFastSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, string coursename, String remarks, int? Pass = 0, string Amount = "", string requestType = "")
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }

            string strName = "";
            if (requestType.Contains("Comfort Track"))
            {
                strName = "for Comfort Track";
            }
            else
            {
                strName = "for Ultra-Fast Track";
            }
            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry " + strName + "</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>" + requestType + " course For</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + coursename + "</div></font></td></tr>";
            if (!string.IsNullOrEmpty(Amount))
            {
                body = body + "<tr><td width='35%'><font class=td1>" + requestType + " Fee Only</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Amount + "</div></font></td></tr>";

            }
            else
            {
                body = body + "<tr><td width='35%'><font class=td1>" + requestType + " Fee </font></td>";
                body = body + "<td><font class=td2><div align=justify>On Request </div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            if (remarks != null)
            {
                body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            }
            else
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";

            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = requestType + " for: " + coursename;
                MailUtility.EnquiryFormMail_v1(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }

        public static void FeeOnRequestSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, string coursename, String remarks, int? Pass = 0, string vendorname = "")
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Vendor for Course</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + vendorname + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + coursename + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            if (remarks != null)
            {
                body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            }
            else
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>URL</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";

            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: https://www.mykoenig.com/login </font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Fee Request for " + coursename;
                MailUtility.EnquiryFormMail_v1(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }

        public static void ILTFeeRequestSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, string coursename, String remarks, int? Pass = 0, string city = "", bool? IsTravel = false, string vendorname = "")
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            //if (countryname.ToLower().Equals("india"))
            //{
            body = body + "<tr><td width='35%'><font class=td1>City</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + city + "</div></font></td></tr>";
            //}
            if (IsTravel == true)
            {
                body = body + "<tr><td colspan='2'><font class=td1>I am willing to travel to an alternate city for the training.</font></td></tr>";
            }
            else
            {
                body = body + "<tr><td colspan='2'><font class=td1>Customer not willing to travel to an alternate city.</font></td></tr>";

            }
            body = body + "<tr><td width='35%'><font class=td1>Vendor for Course</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + vendorname + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + coursename + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            if (remarks != null)
            {
                body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            }
            else
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>URL</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";

            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: https://www.mykoenig.com/login </font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Class Room Fee Request for " + coursename;
                MailUtility.EnquiryFormMail_v1(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }
        public static void DateOnRequestSendEnqurymail(String PageUrl, string Date, String ClientName, String Email, String Phone, String countryname, string coursename, String remarks, int? Pass = 0, string Vendorname = "")
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Vendor for Course</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Vendorname + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Request Date For</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + coursename + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Requested Date </font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Date + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            if (remarks != null)
            {
                body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            }
            else
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";

            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Request Date  for: " + coursename;
                MailUtility.EnquiryFormMail_v1(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }
        public static void MSBusinessSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, string CompanyName, string TrackName, String remarks, int? Pass = 0)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            //body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            //body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Company Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + CompanyName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Track Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + TrackName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            if (remarks != null)
            {
                body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            }
            else
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";

            //if (Pass > 0)
            //{

            //    body = body + "<tr><td colspan='2'><font class=td1>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:</font></td></tr>";
            //    body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
            //    body = body + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
            //    body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
            //    body = body + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
            //    body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            //}

            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Enquery for: " + TrackName;
                MailUtility.MasBusinessSendEmail(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }

        public static void EOFYSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, string Offer, String remarks)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Offer</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Offer + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            if (remarks != null)
            {
                body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            }
            else
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";


            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Enquery for: " + Offer;
                MailUtility.EOFYSendEmail(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }
        public static void EOFYSendmail(String PageUrl, String ClientName, String Email, String Phone, String countryname, String remarks)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";

            if (remarks != null)
            {
                body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            }
            //else
            //{
            //    body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            //    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            //}

            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";


            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Enquery";
                MailUtility.EOFYNewSendEmail(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }

        public static void awswinterpricefreezeEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, string Offer, String remarks)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Offer</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Offer + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            if (remarks != null)
            {
                body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            }
            else
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";


            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Enquery for: " + Offer;
                MailUtility.awswinterpricefreezeSendEmail(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }
        public static void microsoftmcppEnqurymail(string PageUrl, string ClientName, string Email, string Phone, string remarks, string Competency, string Participants, string countryname)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Partner Designations</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Competency + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Slab</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Participants.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            //body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            //if (remarks != null)
            //{
            //    body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            //}
            //else
            //{
            //    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            //}

            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";


            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Microsoft (MCPP) Program";
                MailUtility.microsoftmcppSendEmail(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }
        public static void microsoftmcppEnqurymailuk(string PageUrl, string ClientName, string Email, string Phone, string remarks, string Competency, string Participants, string countryname)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Partner Designations</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Competency + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Slab</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Participants.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            //body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            //if (remarks != null)
            //{
            //    body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            //}
            //else
            //{
            //    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            //}

            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";


            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Microsoft (MCPP) Program";
                MailUtility.microsoftmcppSendEmailuk(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }
        public static void microsoftmcppEnqurymailafrica(string PageUrl, string ClientName, string Email, string Phone, string remarks, string Competency, string Participants, string countryname)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Partner Designations</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Competency + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Slab</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Participants.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            //body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            //if (remarks != null)
            //{
            //    body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            //}
            //else
            //{
            //    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            //}

            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";


            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Microsoft (MCPP) Program";
                MailUtility.microsoftmcppSendEmailafrica(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }
        public static void microsoftmcppEnqurymailme(string PageUrl, string ClientName, string Email, string Phone, string remarks, string Competency, string Participants, string countryname)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Partner Designations</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Competency + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Slab</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Participants.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            //body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            //if (remarks != null)
            //{
            //    body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            //}
            //else
            //{
            //    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            //}

            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";


            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Microsoft (MCPP) Program";
                MailUtility.microsoftmcppSendEmailme(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }
        public static void VelocityDay(string PageUrl, string ClientName, string Email, string Phone, string remarks, string countryname)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";

            body = body + "<tr><td width='100%'  colspan='2'><font class=td2><div align=justify>Thank you for sharing your details. We have captured your interest to attend the Velocity Day - OCI Live class webinar and will get back to you with the joining instructions shortly.</div></font></td></tr>";            
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";

            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            if (remarks != null)
            {
                body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
            }
            //else
            //{
            //    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            //}

            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";


            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                string Subject = "Velocity Day";
                MailUtility.VelocityDaySendEmail(Email, Subject, body);
            }
            catch (Exception ex)
            {

            }


        }
        public static void ValuedClientsSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, string Date = "", string subject = "", int? Pass = 0)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=900 height=500><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=75% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Your Customer Success Manager</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Your Booking For</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Date + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            try
            {
                if (remarks != null)
                {
                    body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
                }
                else
                {
                    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                }
            }
            catch
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }
            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>Please login in Learning Enhancement Tool(LET) to access your Flexi:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            try
            {
                MailMessage m1 = new MailMessage();
                m1.From = "enquiry@koenig-solutions.com";
                m1.Subject = subject;
                m1.To = Email;
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                MailUtility.EnquiryFormMail_v1(m1.To, m1.Subject, m1.Body);

            }
            catch (Exception ex)
            {

            }


        }
        public static void MSWSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, string TimeZone = "", bool IsCallBack = false, string linkdnlink = "", int? Pass = 0)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }

            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>LinkedIn Profile Link</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + linkdnlink + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";

            if (countryname.ToLower().Equals("india"))
            {
                body = body + "<tr><td width='35%'><font class=td1>City</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + City + "</div></font></td></tr>";
            }
            //body = body + "<tr><td width='35%'><font class=td1>Time Zone</font></td>";
            //body = body + "<td><font class=td2><div align=justify>" + TimeZone + "</div></font></td></tr>";
            if (IsCallBack)
            {
                body = body + "<tr><td width='35%'><font class=td1>Is Call Back Request?</font></td>";
                body = body + "<td><font class=td2><div align=justify>Yes</div></font></td></tr>";
            }
            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            try
            {
                if (remarks != null)
                {
                    body = body + "<td><font class=td2><div align=justify>" + remarks.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
                }
                else
                {
                    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                }
            }
            catch
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }

            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";



            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();


                m1.To = "info@koenig-solutions.com";
                m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                m1.From = "enquiry@koenig-solutions.com";
                m1.Cc = "piyush.bhadouria@koenig-solutions.com";
                m1.Subject = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                //    SmtpMail.Send(m1);


                //string s = returnClientMail();
                // var _body = returnnewmicrosoftcampaignClientMail();
                MailMessage m = new MailMessage();
                //m.To = Email;
                //m.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                //m.From = "info@koenig-solutions.com";
                ////m.Bcc = "hemlata.gangwar@koenig-solutions.com";
                m.Subject = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                //m.Body = _body;
                //m.BodyFormat = MailFormat.Html;
                ////SmtpMail.Send(m);

                MailUtility.EnquiryFormMail_v2(Email, m.Subject, body);
            }
            catch { }


        }

        public static void TechSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, string TimeZone = "", string Techname = "", bool IsCallBack = false, int? Pass = 0)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }

            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }

            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Technology Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Techname + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";

            if (countryname.ToLower().Equals("india"))
            {
                body = body + "<tr><td width='35%'><font class=td1>City</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + City + "</div></font></td></tr>";
            }
            body = body + "<tr><td width='35%'><font class=td1>Time Zone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + TimeZone + "</div></font></td></tr>";
            if (IsCallBack)
            {
                body = body + "<tr><td width='35%'><font class=td1>Is Call Back Request?</font></td>";
                body = body + "<td><font class=td2><div align=justify>Yes</div></font></td></tr>";
            }
            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry::</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='35%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            try
            {
                if (remarks != null)
                {
                    body = body + "<td><font class=td2><div align=justify>" + remarks.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
                }
                else
                {
                    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                }
            }
            catch
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }
            //body = body + "<tr><td width='35%'><font class=td1>Source of Enquiry</font></td>";
            //body = body + "<td><font class=td2><div align=justify>" + "" + "</div></font></td></tr>";
            //body = body + "<tr><td colspan=2>&nbsp;</td></tr>";
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            String xyz = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();

                if (PageUrl.ToLower() == "https://koenig-solutions.com/az-900-London".ToLower())
                {
                    m1.To = "piyush.bhadouria@koenig-solutions.com";
                    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                }
                else if (PageUrl.ToLower() == "https://www.koenig-solutions.com/microsoft-webinar".ToLower())
                {
                    m1.To = "piyush.bhadouria@koenig-solutions.com";
                    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                }
                else
                {

                    m1.To = "info@koenig-solutions.com";
                    m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    if (countryname.Equals("India"))
                    {
                        // m1.Cc = "info@koenig-india.com";
                        m1.Cc = "info@koenig-solutions.com";
                    }
                }
                m1.From = "enquiry@koenig-solutions.com";

                m1.Subject = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                // SmtpMail.Send(m1);


                //string s = returnClientMail();
                //var _body = returnnewClientMail();
                //MailMessage m = new MailMessage();
                //m.To = Email;
                //m.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                //m.From = "info@koenig-solutions.com";
                ////m.Bcc = "hemlata.gangwar@koenig-solutions.com";
                //m.Subject = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                //m.Body = _body;
                //m.BodyFormat = MailFormat.Html;
                //  SmtpMail.Send(m);
                MailUtility.EnquiryFormMail_v1(Email, m1.Subject, body);
            }
            catch { }


        }

        public static void ILORecordingSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, string CourseName, string Fee, int Pass, string SelectedTextVal, int AssignmentId, string SelectedMailTextVal, int SCID, string SCIDVaules, int cid, string CoursewareMsg, string LabDetailsMsg, int AnulaFlexi)

        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";

            if (AnulaFlexi > 0)
            {
                body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table cellspacing=0 cellpadding=0 width=1000 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table  cellspacing=0 cellpadding=5 align=center width=60% ><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Your Purchase of Annual Flexi Plan (" + Fee + ")</B></font></td></tr><tr>";
            }
            else
            {
                body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table cellspacing=0 cellpadding=0 width=1000 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table  cellspacing=0 cellpadding=5 align=center width=60% ><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Your Purchase of Flexi " + SelectedTextVal + " (" + Fee + ")</B></font></td></tr><tr>";
            }
            //body = body + "<tr><td width='35%'><font class=td1>Page</font></td>";
            //body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";

            body = body + "<tr><td width='15%'><font class=td1>Course</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + CourseName + "</div></font></td></tr>";

            string msg = GetIsFlexiAvailUpcomming(cid);
            try
            {
                if (!string.IsNullOrEmpty(remarks))
                {
                    body = body + "<tr><td width='15%'><font class=td1>Remarks</font></td>";
                    body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
                }
                //else
                //{
                //    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                //}
            }
            catch
            {
                body = body + "<tr><td width='15%'><font class=td1>Remarks</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }
            if (AssignmentId == 0 && string.IsNullOrEmpty(msg) && string.IsNullOrEmpty(CoursewareMsg) && string.IsNullOrEmpty(LabDetailsMsg))
            {

                body = body + "<tr><td colspan='2'><font class=td1>You will receive " + SelectedMailTextVal + " within 5 business days</font></td></tr>";
            }
            if (!string.IsNullOrEmpty(CoursewareMsg))
            {

                body = body + "<tr><td colspan='2'><font class=td1>" + CoursewareMsg + "</font></td></tr>";
            }
            if (!string.IsNullOrEmpty(LabDetailsMsg))
            {

                body = body + "<tr><td colspan='2'><font class=td1>" + LabDetailsMsg + "</font></td></tr>";
            }
            //if (AnulaFlexi > 0)
            //{

            //    body = body + "<tr><td colspan='2'><font class=td1>Purchased Annual Flexi Plan</font></td></tr>";
            //}
            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>Kindly Log into LET (Learning Enhancement Tool) using the below details to access your course:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }
            body = body + "<tr><td colspan='2'><font class=td1>" + msg + "</font></td>";
            if (SCID > 0)
            {
                // body = body + "<tr><td colspan='2'><font class=td1>Offer Reference # SCID " + SCID.ToString() + "</font></td>";
                body = body + "<tr><td colspan='2'><font class=td1>Our Reference # SCID " + SCIDVaules + "</font></td>";
            }
            body = body + "<tr><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();

                m1.To = Email;
                m1.Cc = "info@koenig-solutions.com";
                m1.From = "enquiry@koenig-solutions.com";
                if (AnulaFlexi > 0)
                {
                    m1.Subject = "Congratulations on your Flexi Annual Subscription Purchase!";
                }
                else
                {
                    if (AssignmentId == 0)
                    {
                        // m1.Subject = "Request  for ILO Recording (Flexi)";
                        m1.Subject = "Congratulations on your Flexi Purchase!";
                    }
                    else
                    {
                        //m1.Subject = "INSTANT FLEXI DELIVERY";
                        m1.Subject = "Congratulations on your Flexi Purchase!";
                    }
                }
                //if (AssignmentId == 0)
                //{
                //    //m1.Subject = "Request  for ILO Recording (Flexi)";
                //    //m1.Subject = "Purchase for Flexi";
                //    m1.Subject = "Congratulations on your Flexi Purchase!";
                //}
                //else
                //{
                //    // m1.Subject = "INSTANT FLEXI DELIVERY";
                //    //m1.Subject = "Flexi Purchase";
                //    m1.Subject = "Congratulations on your Flexi Purchase!";
                //}
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                MailUtility.FlexiSendEmail(m1.To, m1.Subject, m1.Body);

            }
            catch (Exception ex)
            {

            }


        }
        public static void ILORecordingSendEnqurymailIndia(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, string CourseName, string Fee, int Pass, string SelectedTextVal, int AssignmentId, string SelectedMailTextVal, int SCID, string SCIDVaules, int cid, string CoursewareMsg, string LabDetailsMsg, int AnulaFlexi)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            if (AnulaFlexi > 0)
            {
                body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table cellspacing=0 cellpadding=0 width=1000 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table  cellspacing=0 cellpadding=5 align=center width=60%><tr><td align=center width='100%'><table  cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Your Purchase of Annual Flexi Plan (" + Fee + ") (incl. GST)</B></font></td></tr><tr>";
            }
            else
            {
                body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table cellspacing=0 cellpadding=0 width=1000 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table  cellspacing=0 cellpadding=5 align=center width=60%><tr><td align=center width='100%'><table  cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Your Purchase of Flexi " + SelectedTextVal + " (" + Fee + ") (incl. GST)</B></font></td></tr><tr>";
            }
            //body = body + "<tr><td width='35%'><font class=td1>Page</font></td>";
            //body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";

            body = body + "<tr><td width='15%'><font class=td1>Course</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + CourseName + "</div></font></td></tr>";

            string msg = GetIsFlexiAvailUpcomming(cid);
            try
            {
                if (!string.IsNullOrEmpty(remarks))
                {
                    body = body + "<tr><td width='15%'><font class=td1>Remarks</font></td>";
                    body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
                }
            }
            catch
            {
                body = body + "<tr><td width='15%'><font class=td1>Remarks</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }
            if (AssignmentId == 0 && string.IsNullOrEmpty(msg) && string.IsNullOrEmpty(CoursewareMsg) && string.IsNullOrEmpty(LabDetailsMsg))
            {

                body = body + "<tr><td colspan='2'><font class=td1>You will receive " + SelectedMailTextVal + " within 5 business days</font></td></tr>";
            }
            if (!string.IsNullOrEmpty(CoursewareMsg))
            {
                body = body + "<tr><td colspan='2'><font class=td1>" + CoursewareMsg + "</font></td></tr>";
            }
            if (!string.IsNullOrEmpty(LabDetailsMsg))
            {
                body = body + "<tr><td colspan='2'><font class=td1>" + LabDetailsMsg + "</font></td></tr>";
            }
            //if (AnulaFlexi > 0)
            //{

            //    body = body + "<tr><td colspan='2'><font class=td1>Purchased Annual Flexi Plan</font></td></tr>";
            //}

            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>Kindly Log into LET (Learning Enhancement Tool) using the below details to access your course:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }
            body = body + "<tr><td colspan='2'><font class=td1>" + msg + "</font></td>";
            if (SCID > 0)
            {
                //body = body + "<tr><td colspan='2'><font class=td1>Offer Reference # SCID " + SCID.ToString() + "</font></td>";
                body = body + "<tr><td colspan='2'><font class=td1>Our Reference # SCID " + SCIDVaules + "</font></td>";
            }

            body = body + "<tr><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();

                m1.To = Email;
                m1.Cc = "info@koenig-solutions.com";
                m1.From = "enquiry@koenig-solutions.com";
                if (AnulaFlexi > 0)
                {
                    m1.Subject = "Congratulations on your Flexi Annual Subscription Purchase!";
                }
                else
                {
                    if (AssignmentId == 0)
                    {
                        // m1.Subject = "Request  for ILO Recording (Flexi)";
                        m1.Subject = "Congratulations on your Flexi Purchase!";
                    }
                    else
                    {
                        //m1.Subject = "INSTANT FLEXI DELIVERY";
                        m1.Subject = "Congratulations on your Flexi Purchase!";
                    }
                }
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                MailUtility.FlexiSendEmail(m1.To, m1.Subject, m1.Body);

            }
            catch (Exception ex)
            {

            }


        }
        public static void FlexiRecordingSendEnqurymailIndia(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, string CourseName, string Fee, int Pass, string SelectedTextVal)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table cellspacing=0 cellpadding=0 width=1000 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table  cellspacing=0 cellpadding=5 align=center width=60%><tr><td align=center width='100%'><table  cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry for Flexi " + SelectedTextVal + " (" + Fee + ") (incl. GST)</B></font></td></tr><tr>";
            body = body + "<tr><td width='15%'><font class=td1>Page</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";

            body = body + "<tr><td width='15%'><font class=td1>Course</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + CourseName + "</div></font></td></tr>";

            body = body + "<tr><td width='15%'><font class=td1>Remarks</font></td>";
            try
            {
                if (remarks != null)
                {
                    body = body + "<td><font class=td2><div align=justify>" + remarks + "</div></font></td></tr>";
                }
                else
                {
                    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                }
            }
            catch
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }

            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>Kindly Log into LET (Learning Enhancement Tool) using the below details to access your course:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }


            body = body + "<tr><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();

                m1.To = Email;
                m1.Cc = "info@koenig-solutions.com";
                m1.From = "enquiry@koenig-solutions.com";
                //if (AssignmentId == 0)
                //{
                //    // m1.Subject = "Request  for ILO Recording (Flexi)";

                //}
                //else
                //{
                //    //m1.Subject = "INSTANT FLEXI DELIVERY";
                //    m1.Subject = "Flexi Purchase";
                //}
                m1.Subject = "Enquiry  for Flexi";
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                MailUtility.FlexiSendEmail(m1.To, m1.Subject, m1.Body);

            }
            catch (Exception ex)
            {

            }


        }
        public static void FlexiRecordingSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, string CourseName, string Fee, int Pass, string SelectedTextVal)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table cellspacing=0 cellpadding=0 width=1000 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table  cellspacing=0 cellpadding=5 align=center width=60% ><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry for Flexi " + SelectedTextVal + " (" + Fee + ")</B></font></td></tr><tr>";
            body = body + "<tr><td width='15%'><font class=td1>Page</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";

            body = body + "<tr><td width='15%'><font class=td1>Course</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + CourseName + "</div></font></td></tr>";

            body = body + "<tr><td width='15%'><font class=td1>Remarks</font></td>";
            try
            {
                if (remarks != null)
                {
                    body = body + "<td><font class=td2><div align=justify>" + remarks.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
                }
                else
                {
                    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                }
            }
            catch
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }


            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>Kindly Log into LET (Learning Enhancement Tool) using the below details to access your course:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<tr><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();

                m1.To = Email;
                m1.Cc = "info@koenig-solutions.com";
                m1.From = "enquiry@koenig-solutions.com";
                //if (AssignmentId == 0)
                //{
                //    //m1.Subject = "Request  for ILO Recording (Flexi)";
                //    m1.Subject = "Request  for Flexi";
                //}
                //else
                //{
                //    // m1.Subject = "INSTANT FLEXI DELIVERY";
                //    m1.Subject = "Flexi Purchase";
                //}
                m1.Subject = "Enquiry  for Flexi";
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                MailUtility.FlexiSendEmail(m1.To, m1.Subject, m1.Body);

            }
            catch (Exception ex)
            {

            }


        }
        public static string returnClientMail()
        {
            return @"
		  
		  
		 <html>
       <head></head>
     <body>
<table width='600' border='0' cellspacing='0' cellpadding='0' style='background:#f3f3f3; border:1px solid #e2e2e2;'>
  <tr>
    <td style='padding:0 20px;'>
       <table width='560' border='0' cellspacing='0' cellpadding='0' style='font-family:Arial, Helvetica, sans-serif;'>
          <tr>
            <td colspan='2' align='center' style='color:#196ece; padding:12px 0; font-size:15px; font-weight:bold; text-transform:uppercase; border-bottom:1px solid #e2e2e2'>Thank you for your enquiry</td>
          </tr>
              <tr><td>&nbsp;</td></tr>
          <tr>
            <td colspan='2' style='color:#414141; font-size:14px;'><p> You will receive a reply within 24 hours, except on Saturdays, Sundays and holidays. 
<br/><br/>Live chat with koenig agent<a href= 'https://www.koenig-solutions.com'>click now</a><br/> 
Meanwhile, please view the following videos:</p>
              </td>
          </tr>
          <tr>
            <td colspan='2' bgcolor='#ffffff' style='color:#414141; font-size:14px;'>&nbsp;</td>
          </tr>
                <tr><td>&nbsp;</td></tr>
           <tr>
            <td>
              <img src='http://www.koenig-solutions.com/images/video.gif' width='24' height='30' border='0' alt='Play Video' />            </td>
            <td style='color:#414141; font-size:14px;'>Koenig Solutions - Corporate Profile: <br />
                <strong><a style='text-decoration:none; color:#196ece' target='_blank' href='https://www.youtube.com/watch?v=Ms954r4OD3g'>https://www.youtube.com/watch?v=Ms954r4OD3g</a>                </strong>            </td>
          </tr>
 <tr><td>&nbsp;</td></tr>

          <tr>
            <td>
              <img src='http://www.koenig-solutions.com/images/video.gif' width='24' height='30' border='0' alt='Play Video' />            </td>
            <td style='color:#414141; font-size:14px;'>Student Experience of Koenig Training (Delhi): <br />
                <strong><a style='text-decoration:none; color:#196ece' target='_blank' href='https://www.youtube.com/watch?v=MF7Ga7LgepQ'>https://www.youtube.com/watch?v=MF7Ga7LgepQ</a>                </strong>            </td>
          </tr>
          <tr><td>&nbsp;</td></tr>
          <tr>
            <td>
              <img src='http://www.koenig-solutions.com/images/video.gif' width='24' height='30' border='0' alt='Play Video' />            </td>
            <td style='color:#414141; font-size:14px;'>Koenig Campus (Delhi): <br />
                <strong><a style='text-decoration:none; color:#196ece' target='_blank' href='http://www.youtube.com/watch?v=tpmZQxn1YUc'>http://www.youtube.com/watch?v=tpmZQxn1YUc</a>                </strong>            </td>
          </tr>
          <tr><td>&nbsp;</td></tr>
             <tr>
            <td>
              <img src='http://www.koenig-solutions.com/images/video.gif' width='24' height='30' border='0' alt='Play Video' />            </td>
            <td style='color:#414141; font-size:14px;'>Koenig Campus (Bangalore): <br />
                <strong><a style='text-decoration:none; color:#196ece' target='_blank' href='https://www.youtube.com/watch?v=E_NPqjoTtlQ'>https://www.youtube.com/watch?v=E_NPqjoTtlQ</a>                </strong>            </td>
          </tr>
          <tr><td>&nbsp;</td></tr>
          <tr>
            <td>
              <img src='http://www.koenig-solutions.com/images/video.gif' width='24' height='30' border='0' alt='Play Video' />            </td>
            <td style='color:#414141; font-size:14px;'>Koenig Campus (Dubai): <br />
                <strong><a style='text-decoration:none; color:#196ece' target='_blank' href='https://www.youtube.com/watch?v=FEmKlnbdjSA'>https://www.youtube.com/watch?v=FEmKlnbdjSA</a>                </strong>            </td>
          </tr>
          <tr><td>&nbsp;</td></tr>
        
		<tr>
            <td>
              <img src='http://www.koenig-solutions.com/images/video.gif' width='24' height='30' border='0' alt='Play Video' />            </td>
            <td style='color:#414141; font-size:14px;'>Microsoft Award Winner - Koenig Solutions CSR: <br />
                <strong><a style='text-decoration:none; color:#196ece' target='_blank' href='https://www.youtube.com/watch?v=KD--fapVm3g'>https://www.youtube.com/watch?v=KD--fapVm3g</a>                </strong>            </td>
          </tr>
          <tr><td>&nbsp;</td></tr>
          <tr>
                     <td colspan='2'>&nbsp;</td>
                  </tr>
          
          
          <tr>
              <td colspan='2' style='color:#196ece; font-size:14px; font-weight:bold; padding-bottom:10px;'>Koenig Campus</td>
          </tr>
<tr>
            <td colspan='2'>
              <table width='560' border='0' cellspacing='0' cellpadding='0'>
                  <tr>
                     <td colspan='2'>
                    <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                          <tr>
                            <td><img src='http://www.koenig-solutions.com/images/koenig-delhi/koenig-campus/kc2-s.jpg' /></td>
                            <td><img src='http://www.koenig-solutions.com/images/koenig-delhi/koenig-campus/kc11-s.jpg' /></td>
                            <td><img src='http://www.koenig-solutions.com/images/koenig-delhi/koenig-campus/kc4-s.jpg' /></td>
                            <td><img src='http://www.koenig-solutions.com/images/koenig-delhi/koenig-campus/kc5-s.jpg' /></td>
                          </tr>
                        </table>                    </td>
                  </tr>
                   <tr>
                     <td colspan='2'>&nbsp;</td>
                  </tr>
            </table>            </td>
          </tr>
           <tr>
                     <td colspan='2'>&nbsp;</td>
                  </tr>
            <tr>
            <td colspan='2' style='border-top:1px solid #e2e2e2;'>
              <table width='560' border='0' cellspacing='0' cellpadding='0'>
                  
                  <tr>
                    <td style='color:#414141; font-size:14px;' align='left'>
                    <strong style='text-transform:uppercase; font-size:12px; line-height:22px; font-family:Arial, Helvetica, sans-serif;'>Follow us at</strong><br />
                        <a href='http://www.facebook.com/KoenigSolutions' target='_blank'><img src='http://www.koenig-solutions.com/images/fb.gif' width='32' height='31' border='0' alt='Facebook' /></a>
                        <a href='http://twitter.com/Koenigsolutions' target='_blank'><img src='http://www.koenig-solutions.com/images/twitter.gif' width='32' height='31' border='0' alt='Twitter' /></a>
                        <a href='http://www.linkedin.com/company/419519?trk=pro_other_cmpy' target='_blank'><img src='http://www.koenig-solutions.com/images/linkedin.gif' width='32' height='31' border='0' alt='Linkedin' /></a>
                        <a href='http://www.youtube.com/KoenigSol' target='_blank'><img src='http://www.koenig-solutions.com/images/youtube.gif' width='32' height='31' border='0' alt='Youtube' /></a>
                        <a href='http://blog.koenig-solutions.com/' target='_blank'><img src='http://www.koenig-solutions.com/images/rss1.gif' width='32' height='31' border='0' alt='RSS' /></a>                    </td>
                    <td align='right'><a href='http://www.koenig-solutions.com/' target='_blank'><img src='http://www.koenig-solutions.com/images/koenig-solutions.gif'  border='0' alt='Koenig Solutions' /></a></td>
                  </tr>
                  <tr>
                     <td colspan='2'>&nbsp;</td>
                  </tr>
  </table>            </td></tr></table></td></tr></table></body></html>";

        }

        public static void QubitsSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, string sType, string Fee, int Pass, int SCID, string CourseName, int Mode)

        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table cellspacing=0 cellpadding=0 width=1000 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table  cellspacing=0 cellpadding=5 align=center width=60% ><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Your Purchase of Qubits (" + Fee + ")</B></font></td></tr><tr>";
            //body = body + "<tr><td width='35%'><font class=td1>Page</font></td>";
            //body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower() + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            if (Mode != 25)
            {
                body = body + "<tr><td width='15%'><font class=td1>Course Name</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + CourseName + "</div></font></td></tr>";
            }
         
            body = body + "<tr><td width='15%'><font class=td1>Subscriptions Type</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + sType + "</div></font></td></tr>";
            

            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>Kindly Log into LET (Learning Enhancement Tool) using the below details to access your course:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            if (SCID > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>Offer Reference # SCID " + SCID.ToString() + "</font></td></tr>";
            }
            body = body + "<tr><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try
            {
                MailMessage m1 = new MailMessage();

                m1.To = Email;
                m1.Cc = "info@koenig-solutions.com";
                m1.From = "enquiry@koenig-solutions.com";
                //m1.Subject = "Purchase for Qubits";
                m1.Subject = "Congratulations on your purchase of Qubits";
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                MailUtility.QubitsSendEmail(m1.To, m1.Subject, m1.Body);

            }
            catch (Exception ex)
            {

            }



        }
        public static void WebPaymentEmail(String ClientName, String Email, String Phone, String countryname, String City)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table cellspacing=0 cellpadding=0 width=1000 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table  cellspacing=0 cellpadding=5 align=center width=60%><tr><td align=center width='100%'><table  cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Web Payment</B></font></td></tr><tr>";
            body = body + "<tr><td width='15%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            body = body + "<tr><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            try
            {

                string Subject = "Web Payment Confirmation";
                MailUtility.WebPaymentSendEmail(Email, Subject, body);

            }
            catch (Exception ex)
            {

            }


        }

        public static void CourseFlexiRecordingSendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, string CourseName, string Fee, int Pass, string SelectedTextVal)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table cellspacing=0 cellpadding=0 width=1000 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table  cellspacing=0 cellpadding=5 align=center width=60% ><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry for Flexi </B></font></td></tr><tr>";
            body = body + "<tr><td width='15%'><font class=td1>Page</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Course</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + CourseName + "</div></font></td></tr>";
            body = body + "<tr><td width='15%'><font class=td1>Remarks</font></td>";
            try
            {
                if (remarks != null)
                {
                    body = body + "<td><font class=td2><div align=justify>" + remarks.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
                }
                else
                {
                    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                }
            }
            catch
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }


            if (Pass > 0)
            {

                body = body + "<tr><td colspan='2'><font class=td1>Kindly Log into LET (Learning Enhancement Tool) using the below details to access your course:</font></td></tr>";
                body = body + "<tr><td colspan='2'><font class=td1>Url: </font>https://www.mykoenig.com/login </td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>UserName:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Email + "</div></font></td></tr>";
                body = body + "<tr><td width='15%'><font class=td1>Password:-</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + Pass.ToString() + "</div></font></td></tr>";
            }

            body = body + "<tr><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";
            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();

                m1.To = Email;
                m1.Cc = "info@koenig-solutions.com";
                m1.From = "enquiry@koenig-solutions.com";
                m1.Subject = "Enquiry  for Flexi";
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                MailUtility.EnquiryFormMail_v2(m1.To, m1.Subject, m1.Body);

            }
            catch (Exception ex)
            {

            }


        }
        #region New Email Template

        public static string returnnewClientMail()
        {
            string path = HttpContext.Current.Server.MapPath("~/EmailTemplate/ThankEnquiry.html");
            string EmailTemplate = System.IO.File.ReadAllText(path);
            return EmailTemplate;

        }
        public static string returnnewmicrosoftcampaignClientMail()
        {
            string path = HttpContext.Current.Server.MapPath("~/EmailTemplate/MicrosoftCampaignEmail.html");
            string EmailTemplate = System.IO.File.ReadAllText(path);
            return EmailTemplate;

        }
        public static string returContactMail(int CountryId)
        {

            if (CountryId == 93)
            {

                string path = HttpContext.Current.Server.MapPath("~/EmailTemplate/ContacIndiatEnquiry.html");
                string EmailTemplate = System.IO.File.ReadAllText(path);
                return EmailTemplate;

            }
            else
            {
                string path = HttpContext.Current.Server.MapPath("~/EmailTemplate/ContactEnquiry.html");
                string EmailTemplate = System.IO.File.ReadAllText(path);
                return EmailTemplate;
            }
        }

        public static string returForgotMail()
        {
            string path = HttpContext.Current.Server.MapPath("~/EmailTemplate/ForgotPasswordTemplate.html");
            string EmailTemplate = System.IO.File.ReadAllText(path);
            return EmailTemplate;
        }

        public static string return410()
        {
            string path = HttpContext.Current.Server.MapPath("~/EmailTemplate/Error410.html");
            string EmailTemplate = System.IO.File.ReadAllText(path);
            return EmailTemplate;

        }
        public static string return404()
        {
            string path = HttpContext.Current.Server.MapPath("~/EmailTemplate/Error404.html");
            string EmailTemplate = System.IO.File.ReadAllText(path);
            return EmailTemplate;

        }
        #endregion

        #region DateTimeConvertbyTimeZone
        public static DateTime DateTimeConvertbyTimeZone(DateTime _dateTime, string TimeZoneId)
        {

            var inTimeZone = TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);
            DateTime inTime = TimeZoneInfo.ConvertTime(_dateTime, TimeZoneInfo.Local, inTimeZone);
            return inTime;
        }
        public static (string ZoneById, string StandardName) GetZoneByIdbyCountryName(string CountryName = "")
        {
            string _ZoneById = string.Empty;
            string _StandardName = string.Empty;
            if (string.IsNullOrEmpty(CountryName))
            {
                CountryName = GetCountryName();
            }
            var COUNTRY = _unitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryName == CountryName).FirstOrDefault();
            if (COUNTRY != null)
            {
                _ZoneById = COUNTRY.TimeZoneName;
                _StandardName = GetStandardName(_ZoneById);
                if (string.IsNullOrEmpty(_StandardName))
                {
                    //try
                    //{
                    //    _StandardName = TZNames.GetAbbreviationsForTimeZone(COUNTRY.TimeZoneName.Trim(), COUNTRY.CultureInfoCode.Trim()).Standard;

                    //}
                    //catch (Exception ex)
                    //{

                    //    _StandardName = "EST";
                    //}


                    _StandardName = "EST";
                }
                //else
                //{
                //    _StandardName = "EST";

                //}
            }
            return (_ZoneById, _StandardName);

        }
        public static string GetStandardName(string TimeZoneName)
        {


            var _TimeZoneName1 = TimeZoneName;
            string _StandardName = string.Empty;

            // string _model = string.Empty;
            SqlParameter[] param = {
                new SqlParameter("@type", 27)
                ,new SqlParameter("@str", TimeZoneName)

            };
            var _model = Utility.clsExecuteReader<ZoneAbb>.ExecuteReader("Proc_LET_V1", param);

            _StandardName = _model.zoneAbbreviation;

            // var response = _unitOfWork.KoenigDB.sp_extendLab<Table1Results>(query, parameters).ToList();
            //var TimeZoneAbbreviationsExactMatch = _unitOfWork.KoenigDB.tblTimeZoneAbbreviations.Where(x =>  x.TimeZoneName.Equals(TimeZoneName)).FirstOrDefault();
            // if (TimeZoneAbbreviationsExactMatch != null)
            // {
            //    _StandardName = TimeZoneAbbreviationsExactMatch.TimeZoneAbbreviation;
            // }
            // else
            // {
            //    var TimeZoneAbbreviations = _unitOfWork.KoenigDB.tblTimeZoneAbbreviations.Where(x =>  x.TimeZoneName.Contains(TimeZoneName)).FirstOrDefault();
            //    if (TimeZoneAbbreviations != null)
            //    {
            //        _StandardName = TimeZoneAbbreviations.TimeZoneAbbreviation;
            //    }
            //    else
            //    {
            //        var _TimeZoneName = TimeZoneName.Split(' ');
            //        if (_TimeZoneName.Length > 0)
            //        {
            //            for (int i = _TimeZoneName.Length - 1; i > 0; i--)
            //            {
            //                TimeZoneName = TimeZoneName.Replace(_TimeZoneName[i], "").Trim();
            //                var TimeZoneAbbreviations1 = _unitOfWork.KoenigDB.tblTimeZoneAbbreviations.Where(x => x.TimeZoneName.StartsWith(TimeZoneName)).FirstOrDefault();
            //                if (TimeZoneAbbreviations1 != null)
            //                {
            //                    _StandardName = TimeZoneAbbreviations1.TimeZoneAbbreviation;
            //                    break;
            //                }
            //            }
            //        }
            //    }
            //}

            //if (string.IsNullOrEmpty(_StandardName))
            //{
            //    var _TimeZoneName = _TimeZoneName1.Split(' ');
            //    if (_TimeZoneName.Length > 0)
            //    {
            //        for (int i = 0; i < _TimeZoneName.Length - 1; i++)
            //        {
            //            _TimeZoneName1 = _TimeZoneName1.Replace(_TimeZoneName[i], "").Trim();
            //            var TimeZoneAbbreviations1 = _unitOfWork.KoenigDB.tblTimeZoneAbbreviations.Where(x => x.TimeZoneName.StartsWith(_TimeZoneName1)).FirstOrDefault();
            //            if (TimeZoneAbbreviations1 != null)
            //            {
            //                _StandardName = TimeZoneAbbreviations1.TimeZoneAbbreviation;
            //                break;
            //            }
            //        }
            //    }
            //}


            return _StandardName;
        }

        public static string GetIsFlexiAvailUpcomming(int id)
        {
            string msg = "";
            try
            {
                var course = _unitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == id).FirstOrDefault();
                if (course != null && course.is_flexi_Avail_upcomming == true)
                {
                    msg = "Recording will be available from " + course.Future_assignment_LastDate.GetValueOrDefault().AddDays(5).ToString("dd-MMM-yyyy");
                }
            }
            catch (Exception)
            {


            }

            return msg;
        }

        //public static string GetStandardName(string TimeZoneName)
        //{
        //    var _TimeZoneName1 = TimeZoneName;
        //    string _StandardName = string.Empty;
        //    var TimeZoneAbbreviations = _unitOfWork.KoenigDB.tblTimeZoneAbbreviations.Where(x => x.TimeZoneName.Contains(TimeZoneName)).FirstOrDefault();
        //    if (TimeZoneAbbreviations != null)
        //    {
        //        _StandardName = TimeZoneAbbreviations.TimeZoneAbbreviation;
        //    }
        //    else
        //    {
        //        var _TimeZoneName = TimeZoneName.Split(' ');
        //        if (_TimeZoneName.Length > 0)
        //        {
        //            for (int i = _TimeZoneName.Length - 1; i > 0; i--)
        //            {
        //                TimeZoneName = TimeZoneName.Replace(_TimeZoneName[i], "").Trim();
        //                var TimeZoneAbbreviations1 = _unitOfWork.KoenigDB.tblTimeZoneAbbreviations.Where(x => x.TimeZoneName.StartsWith(TimeZoneName)).FirstOrDefault();
        //                if (TimeZoneAbbreviations1 != null)
        //                {
        //                    _StandardName = TimeZoneAbbreviations1.TimeZoneAbbreviation;
        //                    break;
        //                }
        //            }
        //        }

        //    }

        //    if (string.IsNullOrEmpty(_StandardName))
        //    {
        //        var _TimeZoneName = _TimeZoneName1.Split(' ');
        //        if (_TimeZoneName.Length > 0)
        //        {
        //            for (int i = 0; i < _TimeZoneName.Length - 1; i++)
        //            {
        //                _TimeZoneName1 = _TimeZoneName1.Replace(_TimeZoneName[i], "").Trim();
        //                var TimeZoneAbbreviations1 = _unitOfWork.KoenigDB.tblTimeZoneAbbreviations.Where(x => x.TimeZoneName.StartsWith(_TimeZoneName1)).FirstOrDefault();
        //                if (TimeZoneAbbreviations1 != null)
        //                {
        //                    _StandardName = TimeZoneAbbreviations1.TimeZoneAbbreviation;
        //                    break;
        //                }
        //            }
        //        }
        //    }


        //    return _StandardName;
        //}
        public static string GetMacAddress()
        {
            string macAddresses = string.Empty;

            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus == OperationalStatus.Up)
                {
                    macAddresses += nic.GetPhysicalAddress().ToString();
                    break;
                }
            }
            return macAddresses;
        }
        //public string GetMACAddress()
        //{
        //    NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
        //    String sMacAddress = string.Empty;
        //    foreach (NetworkInterface adapter in nics)
        //    {
        //        if (sMacAddress == String.Empty)// only return MAC Address from first card <br>
        //        {
        //            IPInterfaceProperties properties = adapter.GetIPProperties();
        //            sMacAddress = adapter.GetPhysicalAddress().ToString();
        //        }
        //    }
        //    return sMacAddress;
        //}


        //private static string getMacAddress(string distIP)
        //{

        //    IPAddress dIP = IPAddress.Parse(distIP); // the destination IP address

        //    byte[] macAddr = new byte[6];
        //    uint macAddrLen = (uint)macAddr.Length;

        //    if (SendARP(BitConverter.ToInt32(dIP.GetAddressBytes(), 0), 0, macAddr, ref macAddrLen) != 0)
        //        throw new InvalidOperationException("SendARP failed.");

        //    string[] str = new string[(int)macAddrLen];
        //    for (int i = 0; i < macAddrLen; i++)
        //        str[i] = macAddr[i].ToString("x2");

        //    return string.Join("-", str);
        //}
        #endregion

        [Obsolete]
        public static void ContactSendEnqurymail(string PageUrl, string ClientName, string Email, string Subject, string remarks, int CountryId, string CountryName, string CityName, bool IsCallBack, string TimeZone, string Phone, int pass, string PreferenceLanguage)
        {

            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;

            try
            {


                try
                {
                    PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
                }
                catch (Exception)
                {


                }


                MailMessage mail = new MailMessage();

                mail.To = Email;
                mail.Cc = "info@koenig-solutions.com";
                mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                mail.From = "info@koenig-solutions.com";
                mail.Subject = Subject.Replace("?", "");
                string lointo = "";
                string prefrLag = "";
                if (!string.IsNullOrEmpty(PreferenceLanguage)) 
                {
                    prefrLag = @"<br/>Preferred Language:-" + PreferenceLanguage;
                }
                if (pass > 0)
                {
                    lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:"
                                            + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                              + @"<br/>Login Id:- " + Email
                                                + @"<br/>Password:- " + pass.ToString();
                }
                if (CountryName != null && CountryName.ToLower().Equals("india"))
                {
                    mail.Body = @"<html>
                                <body>
                                <br/>We have recorded your enquiry as following:"
                            + @"<br/><br/>Name:-" + textInfo1.ToTitleCase(ClientName)
                             + @"<br/>Email:-" + Email
                                  + @"<br/>Country:-" + textInfo1.ToTitleCase(CountryName)
                                  + @"<br/>City:-" + textInfo1.ToTitleCase(CityName)
                                 + @"<br/>Time Zone:-" + TimeZone
                                  + @"<br/>Contact Number:-" + Phone
                    + @"<br/>Remarks:-" + remarks+ prefrLag;

                    if (IsCallBack)
                    {
                        mail.Body = mail.Body + @"<br/>Is Call Back Request?:- Yes ";
                    }
                    mail.Body = mail.Body + @"<br/>Page Name:-" + PageUrl + lointo;
                    mail.Body = mail.Body + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager for the next step."

                                  + @"</body>
                                   </html>";
                }
                else
                {


                    mail.Body = @"<html>
                                <body>
                                <br/>We have recorded your enquiry as following:"
                                + @"<br/><br/> Name:-" + textInfo1.ToTitleCase(ClientName)
                                + @"<br/>Email:-" + Email
                                + @"<br/>Country:-" + textInfo1.ToTitleCase(CountryName ?? "")
                                + @"<br/>Time Zone:-" + TimeZone
                                + @"<br/>Contact Number:-" + Phone
                                + @"<br/>Remarks:-" + remarks+ prefrLag;
                    if (IsCallBack)
                    {
                        mail.Body = mail.Body + @"<br/>Is Call Back Request?:- Yes ";
                    }
                    mail.Body = mail.Body + @"<br/>Page Name:-" + PageUrl + lointo;
                    mail.Body = mail.Body + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager for the next step."
                                + @"</body>
                                   </html>";

                }
                mail.BodyFormat = MailFormat.Html;
                MailUtility.EnquiryFormMail_v1(mail.To, mail.Subject, mail.Body);


            }
            catch (Exception ex)
            {
                MailUtility.ExceptionMail(ex);
            }


            #region oldForma



            //try { SmtpMail.SmtpServer = "LOCALHOST"; }
            //catch { }
            //try
            //{
            //    string _IsCallBack = "";
            //    if (IsCallBack)
            //    {
            //        _IsCallBack = "<tr><td width='35%'><font class=td1>Is Call Back Request?</font></td><td><font class=td2><div align='justify'>Yes</div></font></td></tr>";
            //    }
            //    else
            //    {
            //        _IsCallBack = string.Empty;
            //    }

            //    var _body = returContactMail(CountryId);
            //    _body = _body.Replace("{Name}", ClientName);
            //    _body = _body.Replace("{Email}", Email);
            //    _body = _body.Replace("{Subject}", Subject);
            //    _body = _body.Replace("{Remarks}", remarks);
            //    _body = _body.Replace("{SourceofEnquiry}", PageUrl);
            //    _body = _body.Replace("{IsCallBackRequest}", _IsCallBack);
            //    if (CountryId == 93)
            //    {
            //        _body = _body.Replace("{Country}", CountryName);
            //        _body = _body.Replace("{City}", CityName);
            //    }
            //    else
            //    {
            //        _body = _body.Replace("{Country}", CountryName);
            //    }

            //    MailMessage mal = new MailMessage();
            //    mal.To = "info@koenig-solutions.com";
            //    mal.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
            //    mal.From = "info@koenig-solutions.com";
            //    mal.Subject = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
            //    mal.Body = _body;
            //    mal.BodyFormat = MailFormat.Html;
            //    SmtpMail.Send(mal);
            //}
            //catch { }
            #endregion
        }

        public static string GetContinentName(string country)
        {
            string continent = "";
            try
            {

                if (HttpContext.Current.Session["CountryContinent"] != null)
                {
                    return HttpContext.Current.Session["CountryContinent"].ToString();
                }
                continent = _unitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.country_name.ToLower() == country.ToLower()).Select(x => x.Continent).FirstOrDefault() ?? "";
                HttpContext.Current.Session["CountryContinent"] = continent;
            }
            catch (Exception ex)
            {
                MailUtility.ExptionMail(ex, "1");

                continent = "Asia";
                HttpContext.Current.Session["CountryContinent"] = continent;
            }

            return continent;
        }
        public static string GetContinentNamebyquery(string country)
        {
            string continent = "";
            try
            {


                continent = _unitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.country_name.ToLower() == country.ToLower()).Select(x => x.Continent).FirstOrDefault() ?? "";

            }
            catch (Exception)
            {

                continent = "Asia";

            }

            return continent;
        }
        public static void GetLinkedInToken(string authCode)
        {
            try
            {
                HttpClient client = new HttpClient();

                var httpRequestMessage = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri("https://www.linkedin.com/oauth/v2/accessToken"),
                    Content = new FormUrlEncodedContent(new[] {
                    new KeyValuePair<string, string>("grant_type", "authorization_code"),
                    new KeyValuePair<string, string>("code", authCode),
                    new KeyValuePair<string, string>("redirect_uri", "https://www.koenig-solutions.com/"),
                    new KeyValuePair<string, string>("client_id", "785j0mpw3pzy3p"),
                    new KeyValuePair<string, string>("client_secret", "mNsHeMi0BvK1wSq5"),
                })
                };
                var tokenResponse = client.SendAsync(httpRequestMessage).Result;
                //tokenResponse.EnsureSuccessStatusCode();
                var tokenDetails = tokenResponse.Content.ReadAsStringAsync();
                var tokenAccess = JsonConvert.DeserializeObject<AccessTokenModel>(tokenDetails.Result);
                HttpContext.Current.Session["NewAccessToken"] = tokenAccess.AccessToken;
            }
            catch (Exception ex)
            {
                var a = ex.Message;
            }
        }

        public static EnquireModel GetPersonDetails()
        {
            try
            {
                HttpClient client1 = new HttpClient();
                client1.DefaultRequestHeaders.Clear();
                var token = HttpContext.Current.Session["NewAccessToken"].ToString();
                client1.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", HttpContext.Current.Session["NewAccessToken"].ToString());
                var a1 = client1.GetAsync("https://api.linkedin.com/v2/me?projection=(firstName,lastName)").Result;
                var a2 = client1.GetAsync("https://api.linkedin.com/v2/emailAddress?q=members&projection=(elements*(handle~))").Result;
                var b1 = a1.Content.ReadAsStringAsync();
                var b2 = a2.Content.ReadAsStringAsync();
                var liinfo1 = JsonConvert.DeserializeObject<LinkedInProfileModel>(b1.Result);
                var liinfo2 = JsonConvert.DeserializeObject<LiEmailModel>(b2.Result);
                var eM = new EnquireModel()
                {
                    Name = liinfo1.firstName.localized.en_US.ToString() + " " + liinfo1.lastName.localized.en_US.ToString(),
                    Email = liinfo2.elements[0].handle1.emailAddress.ToString()
                };
                return eM;
            }
            catch (Exception ex)
            {
                var a = ex.Message;
                return new EnquireModel();
            }
        }

        public List<ChieldTopMenu> fnMParentChildMenu(int Id)
        {
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@VendorId",Id)
            };
            var model = Utility.clsExecuteReader<ChieldTopMenu>.ExecuteReaderList("Proc_GetTopMenuTechnology", param);


            return model;
        }
        public List<ChieldTopMenu> fnMChildMenu(int Id)
        {
            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@TechId",Id)
            };
            var model = Utility.clsExecuteReader<ChieldTopMenu>.ExecuteReaderList("Proc_GetChildMenu", param);


            return model;
        }

        public static string GetCurency(string contry)
        {
            string CURRENCY = string.Empty;
            using (var db = new KoeingEntities())
            {
                var result = (
                    from c1 in db.MST_COUNTRY
                    join c2 in db.MST_CURRENCY on c1.currencyid_for_website equals c2.CurrencyCode
                    where c1.country_name == contry
                    select c2.csymbol
                    ).FirstOrDefault();

                if (result == "")
                {
                    CURRENCY = "INR";
                }
                else
                {
                    CURRENCY = result;
                }
            }


            return CURRENCY;
        }

    }

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Web.Security;
using System.Web.Configuration;
using System.Web.Mvc;
using System.IO;
using Microsoft.VisualBasic;
using System.Text;
using System.Globalization;
using Koenig.Data;
using Koenig.Web.Models;

namespace Koenig.Web.Helpers
{
    public class SessionHelper
    {
        private static readonly UnitOfWork _unitOfWork = new UnitOfWork();

        public string Name
        {
            get
            {

                return GetFromSession<string>("Name");
            }
        }
        public string STCountry
        {
            get
            {

                return GetFromSession<string>("STCountry");
            }
        }
        public string Email
        {
            get
            {

                return GetFromSession<string>("Email");
            }
        }
        public string UserId
        {
            get
            {

                return GetFromSession<string>("UserId");
            }
        }
        public string UserLoginType
        {
            get
            {

                return GetFromSession<string>("UserLoginType");
            }
        }

        public string UserPwd
        {
            get
            {

                return GetFromSession<string>("UserPwd");
            }
        }

        public string _salt
        {
            get
            {

                return GetFromSession<string>("_salt");
            }
        }

        public string RequestId
        {
            get
            {

                return GetFromSession<string>("RequestId");
            }
        }
        public string Cid
        {
            get
            {

                return GetFromSession<string>("Cid");
            }
        }

        public string ProfilePath
        {
            get
            {

                return GetFromSession<string>("ProfilePath");
            }
        }
        public string CompanyName
        {
            get
            {

                return GetFromSession<string>("STCompany");
            }
        }
        public string Designation
        {
            get
            {

                return GetFromSession<string>("STDesignation");
            }
        }
        public bool IsFirstTimeLogin
        {
            get
            {

                return GetFromSession<bool>("IsFirstTimeLogin");
            }
        }
        public bool IsSecondTimeLogin
        {
            get
            {

                return GetFromSession<bool>("IsSecondTimeLogin");
            }
        }
         public string SecondaryEmail
        {
            get
            {

                return GetFromSession<string>("SecondaryEmail");
            }
        }

        private T GetFromSession<T>(string key)
        {
            if (HttpContext.Current.Session == null)
            {
                return default(T);
            }
            object obj = HttpContext.Current.Session[key];
            if (obj == null)
            {
                return default(T);
            }
            return (T)obj;
        }
        public void SetInSession<T>(string key, T value)
        {
            if (value == null)
            {
                HttpContext.Current.Session.Remove(key);
            }
            else
            {
                HttpContext.Current.Session[key] = value;
            }
        }
        public void Abandon()
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null)
                HttpContext.Current.Session.Abandon();
        }

        public string CountryName
        {
            get
            {

                return GetFromSession<string>("Country_Name");
            }
        }
        public string getRootUrl()
        {
            return WebConfigurationManager.AppSettings["rootUrl"].ToString();
        }
        public CultureInfo cultureInfo(string key)
        {
            key = string.IsNullOrEmpty(key) ? "en-US" : key;
            CultureInfo _cultureInfo = new CultureInfo(key);
            return _cultureInfo;
        }

        public string AppSetting(string Key)
        {
            return Convert.ToString(WebConfigurationManager.AppSettings[Key]);
        }
        public static string AppSettingUrl(string Key)
        {
            return Convert.ToString(WebConfigurationManager.AppSettings[Key]);
        }
        public static (int ZoneById, string StandardName) GetZoneByIdbyCountryName(string CountryName = "")
        {

            int _ZoneById = 0;
            string _StandardName = string.Empty;
            try
            {

                var countryList = _unitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.TimeZoneName != null && x.TimeZoneName != "").Select(x => new { x.CountryId, x.CountryName, x.TimeZoneName }).ToList();
                var TimeZoneList = _unitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.CountryId, x.Id, x.TimeZoneName, x.TimeZoneAbbreviation }).ToList();
                var Cid = countryList.Where(x => x.CountryName.ToLower() == CountryName.ToLower()).Select(x => x.CountryId).FirstOrDefault();
                var ZoneId = TimeZoneList.Where(x => x.CountryId == Cid).FirstOrDefault();
                if (ZoneId != null)
                {
                    _ZoneById = ZoneId.Id;
                    _StandardName = ZoneId.TimeZoneAbbreviation;
                }
                else
                {
                    var lst = _unitOfWork.KoenigDB.tblTimeZoneAbbreviations.ToList();
                    char[] _TimeZoneName = CountryName.ToCharArray();
                    if (_TimeZoneName.Length > 0)
                    {
                        string searchKey = string.Empty;

                        for (int i = 0; i < _TimeZoneName.Length - 1; i++)
                        {
                            searchKey = searchKey + Convert.ToString(_TimeZoneName[i]);
                            var TimeZoneAbbreviations1 = TimeZoneList.Where(x => Convert.ToString(x.TimeZoneAbbreviation).StartsWith(searchKey)).FirstOrDefault();
                            if (TimeZoneAbbreviations1 != null)
                            {

                                _ZoneById = TimeZoneAbbreviations1.Id;
                                _StandardName = TimeZoneAbbreviations1.TimeZoneAbbreviation;

                            }
                        }
                        if (string.IsNullOrEmpty(_StandardName))
                        {
                            var _TimeZone = lst.Select(x => new TimeZoneAbbreviationModel { TimeZoneAbbreviation = x.TimeZoneAbbreviation, Id = x.Id }).OrderBy(qu => Guid.NewGuid()).FirstOrDefault();

                            _ZoneById = _TimeZone.Id;
                            _StandardName = _TimeZone.TimeZoneAbbreviation;
                        }
                    }
                }

            }
            catch (Exception ex)
            {

                var e = ex.Message;
            }
            return (_ZoneById, _StandardName);

        }
    }
}

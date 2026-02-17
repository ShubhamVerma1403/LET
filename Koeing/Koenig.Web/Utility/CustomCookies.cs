using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Utility
{
    public class CustomCookies
    {
        private const string ApplicationName = "koenig-solutions";
        private const string RecentView = "RecentView";
        private const string UserVisit = "UserVisit";

        private enum CookieItem
        {
            CheckDesktop,
            UserId,
            ClientRegistrationID,
            UserName,
            UserPassword,
            IsRemembered,
            PageName,
            Url,
            IsAccepted,
            ClientId,
            _Id,
            _up

        }
        /**************
        All cookie values are accessible by public static methods.
        No typos/duplicates are possible from calling code!
        **************/

        private static string GetCookieValUser(CookieItem item)
        {
            HttpCookie cookie = GetAppCookie(false); //get the existing cookie
            return (cookie != null && (cookie.Values[item.ToString()] != null)) //value or empty if doesn't exist
                ? cookie.Values[item.ToString()]
                : string.Empty;
        }


        public static string UserId
        {
            get
            {
                string userId;
                try
                {
                    userId = string.IsNullOrWhiteSpace(GetCookieVal(CookieItem.UserId)) ? "" : GetCookieValUser(CookieItem.UserId);
                }
                catch
                {
                    userId = string.Empty;
                }
                return userId;
            }
            set { UpdateCookieVal(CookieItem.UserId, value.ToString(), 1000); }
        }

        public static string _Id
        {
            get
            {
                string userId;
                try
                {
                    userId = string.IsNullOrWhiteSpace(GetCookieVal(CookieItem._Id)) ? "" : GetCookieValUser(CookieItem.UserId);
                }
                catch
                {
                    userId = string.Empty;
                }
                return userId;
            }
            set { UpdateCookieVal(CookieItem._Id, value.ToString(), 1000); }
        }


        public static string _up
        {
            get
            {
                string userId;
                try
                {
                    userId = string.IsNullOrWhiteSpace(GetCookieVal(CookieItem._up)) ? "" : GetCookieValUser(CookieItem.UserId);
                }
                catch
                {
                    userId = string.Empty;
                }
                return userId;
            }
            set { UpdateCookieVal(CookieItem._up, value.ToString(), 1000); }
        }



        public static string UserName
        {
            get
            {
                string UserName;
                try
                {
                    UserName = string.IsNullOrWhiteSpace(GetCookieVal(CookieItem.UserName)) ? "" : GetCookieValUser(CookieItem.UserName);
                }
                catch
                {
                    UserName = string.Empty;
                }
                return UserName;
            }
            set { UpdateCookieVal(CookieItem.UserName, value.ToString(), 1000); }
        }

        public static string UserPassword
        {
            get
            {
                string UserPassword;
                try
                {
                    UserPassword = string.IsNullOrWhiteSpace(GetCookieVal(CookieItem.UserPassword)) ? "" : GetCookieValUser(CookieItem.UserPassword);
                }
                catch
                {
                    UserPassword = string.Empty;
                }
                return UserPassword;
            }
            set { UpdateCookieVal(CookieItem.UserPassword, value.ToString(), 1000); }
        }


        public static bool IsRemembered
        {
            get
            {
                bool IsRemembered;
                try
                {
                    IsRemembered = Convert.ToBoolean(string.IsNullOrWhiteSpace(GetCookieVal(CookieItem.IsRemembered))) ? false : Convert.ToBoolean(GetCookieValUser(CookieItem.IsRemembered));
                }
                catch
                {
                    IsRemembered = false;
                }
                return IsRemembered;
            }
            set { UpdateCookieVal(CookieItem.IsRemembered, value.ToString(), 1000); }
        }

        public static int ClientRegistrationID
        {
            get { return Convert.ToInt32(string.IsNullOrWhiteSpace(GetCookieVal(CookieItem.ClientRegistrationID)) ? "" : GetCookieValUser(CookieItem.ClientRegistrationID)); }
            set { UpdateCookieVal(CookieItem.ClientRegistrationID, value.ToString(), 1000); }
        }

        public static string PageName
        {
            get
            {
                string PageName;
                try
                {
                    PageName = string.IsNullOrWhiteSpace(GetCookieVal(CookieItem.PageName)) ? "" : GetCookieValUser(CookieItem.PageName);
                }
                catch
                {
                    PageName = string.Empty;
                }
                return PageName;
            }
            set { UpdateCookieVal(CookieItem.PageName, Convert.ToString(value ?? ""), 1000); }
        }

        public static string Url
        {
            get
            {
                string Url;
                try
                {
                    Url = string.IsNullOrWhiteSpace(GetCookieVal(CookieItem.Url)) ? "" : GetCookieValUser(CookieItem.Url);
                }
                catch
                {
                    Url = string.Empty;
                }
                return Url;
            }
            set { UpdateCookieVal(CookieItem.Url, Convert.ToString(value ?? ""), 1000); }
        }

        public static bool IsCookieAccepted
        {
            get
            {
                bool IsCookieAccepted;
                try
                {
                    IsCookieAccepted = Convert.ToBoolean(string.IsNullOrWhiteSpace(GetCookieVal(CookieItem.IsAccepted))) ? false : Convert.ToBoolean(GetCookieValUser(CookieItem.IsAccepted));
                }
                catch(Exception ex)
                {
                    IsCookieAccepted = false;
                }
                return IsCookieAccepted;
            }
            set { UpdateCookieVal(CookieItem.IsAccepted, value.ToString(), 1000); }
        }
       
        public static string CheckDesktop
        {
            get { return GetCookieVal(CookieItem.CheckDesktop) ?? string.Empty; }
            set { UpdateCookieVal(CookieItem.CheckDesktop, value.ToString(), 1000); }
        }

        public static string ClientId
        {
            get
            {
                string ClientId;
                try
                {
                    ClientId = string.IsNullOrWhiteSpace(GetCookieVal(CookieItem.ClientId)) ? "" : GetCookieValUser(CookieItem.ClientId);
                }
                catch
                {
                    ClientId = string.Empty;
                }
                return ClientId;
            }
            set { UpdateCookieVal(CookieItem.ClientId, value.ToString(), 1000); }
        }


        private static string GetCookieVal(CookieItem item)
        {
            HttpCookie cookie = GetAppCookie(false); //get the existing cookie           
            return (cookie != null && (cookie.Values[item.ToString()] != null)) //value or empty if doesn't exist
                ? cookie.Values[item.ToString()]
                : "True";
        }

        private static void UpdateCookieVal(CookieItem item, string val, int expireDays)
        {
            //get the existing cookie (or new if not exists)
            HttpCookie cookie = GetAppCookie(true);

            //modify its contents & meta.
            cookie.Expires = DateTime.Now.AddDays(expireDays);
            cookie.Values[item.ToString()] = val;

            //add back to the http response to send back to the browser
            HttpContext.Current.Response.Cookies.Add(cookie);
        }

        private static HttpCookie GetAppCookie(bool createIfDoesntExist)
        {
            if (HttpContext.Current == null)
                return null;
            //get the cookie or a new one if indicated
            return HttpContext.Current.Request.Cookies[ApplicationName] ?? ((createIfDoesntExist) ? new HttpCookie(ApplicationName) : null);
        }
        public static void AddCookie(string Name, string Url)
        {
 

            if (IsCookieAccepted)
            {

                HttpCookie cookie = new HttpCookie(RecentView);
                List<RecentViewModel> _basketList = GetCookie().Distinct().ToList();

                List<RecentViewModel> basketList = _basketList.Where(x => x.Url.ToLower().Trim() != Url.ToLower().Trim()).ToList();

                string _objCartListString = "";
                foreach (var item in basketList)
                {
                    _objCartListString += string.Join(",", item.Name, item.Url, item.Date) + "|";
                }
                _objCartListString += string.Join(",", Name, Url, DateTime.Now) + "|";
                cookie[UserVisit] = _objCartListString;
                //cookie.Value = HttpContext.Current.Response.Cookies[RecentView].Value;
                cookie.Expires = DateTime.Now.AddYears(10);
                HttpContext.Current.Response.Cookies.Add(cookie);
            }
        }
        public static List<RecentViewModel> GetCookie()
        {
            
            HttpCookie cookie = HttpContext.Current.Request.Cookies[RecentView];
            List<RecentViewModel> basketList = new List<RecentViewModel>();
            if (cookie != null && IsCookieAccepted)
            {
                string objCartListString1 = cookie[UserVisit].ToString();
                string objCartListString = Convert.ToString(cookie.Value).Replace("UserVisit=", "");
                string[] objCartListStringSplit = objCartListString.Split('|');
                foreach (string s in objCartListStringSplit)
                {
                    string[] ss = s.Split(',');
                    //if (ss[0] != "")
                    //{

                    //    RecentViewModel model = new RecentViewModel()
                    //    {
                    //        Name = Convert.ToString(ss[0]),
                    //        Url = Convert.ToString(ss[1]),
                    //        Date = Convert.ToDateTime(ss[2])
                    //    };
                    //    basketList.Add(model);
                    //}
                    if (ss.Length == 3)
                    {

                        RecentViewModel model = new RecentViewModel()
                        {
                            Name = Convert.ToString(ss[0]),
                            Url = Convert.ToString(ss[1]),
                            Date = Convert.ToDateTime(ss[2])
                        };
                        basketList.Add(model);
                    }

                }
            }
            return basketList.OrderByDescending(x => x.Date).ToList();
        }

    }
}
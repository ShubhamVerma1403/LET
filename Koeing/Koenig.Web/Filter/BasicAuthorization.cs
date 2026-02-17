using Koenig.Web.ControllerFactory;
using Koenig.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Koenig.Web.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class BasicAuthorization : AuthorizationFilterAttribute
    {
        private const string _authorizedToken = "Authorization";
        private const string _userAgent = "User-Agent";
        private UserAuthorizations objAuth = null;
        public override void OnAuthorization(HttpActionContext filterContext)
        {
            string authorizedToken = string.Empty;

            try
            {
                var headerToken = filterContext.Request.Headers.SingleOrDefault(x => x.Key == _authorizedToken);
                if (headerToken.Key != null)
                {
                    authorizedToken = Convert.ToString(headerToken.Value.SingleOrDefault());
                    if(authorizedToken.Contains("Bearer"))
                    {
                        authorizedToken = authorizedToken.Replace("Bearer", "").Trim();

                    }
                    if (!IsAuthorize(authorizedToken))
                    {
                        filterContext.Response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
                        return;
                    }
                }
                else
                {
                    filterContext.Response = new HttpResponseMessage(HttpStatusCode.Forbidden);
                    return;
                }
            }
            catch (Exception)
            {
                filterContext.Response = new HttpResponseMessage(HttpStatusCode.Forbidden);
                return;
            }

            base.OnAuthorization(filterContext);
        }
        private bool IsAuthorize(string authorizedToken)
        {
            objAuth = new UserAuthorizations();
            bool result = false;
            try
            {
                result = objAuth.ValidateToken(authorizedToken);
            }
            catch (Exception)
            {
                result = false;
            }
            return result;
        }

    }
    public class UserAuthorizations
    {
        SessionHelper sessionHelper = new SessionHelper();
        public bool ValidateToken(string authorizedToken)
        {
            bool result = false;
            try
            {

                string key = CryptorEngine.Decrypt(authorizedToken, true);
                result = ValidateAuthorization(key);
            }
            catch (Exception e)
            {
                e.ToString();
            }
            return result;
        }
        public bool ValidateAuthorization(string Key)
        {
            bool IsValid = false;
            IsValid = sessionHelper.AppSetting("Token") == Key ? true : false;
            return IsValid;
        }

    }


}
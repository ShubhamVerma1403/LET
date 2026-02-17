using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Utility
{
    public class ETagUtils : IHttpModule
    {
        public void Init(HttpApplication application)
        {
            application.PostReleaseRequestState += application_PostReleaseRequestState;

        }

        public void Dispose()
        {
        }

        void application_PostReleaseRequestState(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Headers.Remove("ETag");
        }
    }
}
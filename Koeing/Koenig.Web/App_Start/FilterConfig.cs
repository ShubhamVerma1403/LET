using Koenig.Web.App_Start;
using Koenig.Web.Utility;
using Microsoft.Practices.Unity;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters, IUnityContainer unity)
        {
            // filters.Add(new XframeOptions());
            filters.Add(new HandleErrorAttribute());
          //  filters.Add(new UrlReferrerModel());
            //filters.Add(new CustomRequireHttpsFilter());

            //filters.Add(new CustomHandleErrorAttribute());
            //filters.Add(new PerformanceMeterAttribute());
            //  filters.Add(unity.Resolve<BuildCurrentUserContextAttribute>());
        }
    }
}
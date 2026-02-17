//using Koenig.Edds.Attributes;
using Microsoft.Practices.Unity;
using System.Web;
using System.Web.Mvc;


namespace Koenig.Github4trainers
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters, IUnityContainer unity)
        {
            // filters.Add(new XframeOptions());
            // filters.Add(new HandleErrorAttribute());

            // filters.Add(new CustomHandleErrorAttribute());
            //filters.Add(new PerformanceMeterAttribute());
            //  filters.Add(unity.Resolve<BuildCurrentUserContextAttribute>());
        }
    }
}
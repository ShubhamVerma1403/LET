using Koenig.AppService;
using Koenig.Microsoft;
using Koenig.Microsoft.App_Start;
using Koenig.Microsoft.ControllerFactory;
using Koenig.Microsoft.Mapping;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Koenig.Microsoft
{
    public class MvcApplication : System.Web.HttpApplication
    {

        public static IUnityContainer Unity { get; private set; }
        protected void Application_Start()
        {
            Unity = UnityConfig.GetConfiguredContainer();

          //  ControllerBuilder.Current.SetControllerFactory(typeof(CustomControllerFactory));

            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters, Unity);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // so we only load the razor viewengine for speed.
            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new RazorViewEngine());

            MapperConfig.RegisterMappingIfNotRegistered();

            // IUserTrackingService userTracker = Unity.Resolve<IUserTrackingService>();
            // userTracker.Initialise();
        }

        protected void Application_PostAuthorizeRequest()
        {
            if (HttpContext.Current == null || HttpContext.Current.Request.AppRelativeCurrentExecutionFilePath == null)
            {
                return;
            }
        }
    }
}

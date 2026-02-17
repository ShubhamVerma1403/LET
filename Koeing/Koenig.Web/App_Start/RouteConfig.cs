
using AttributeRouting.Framework;
using AttributeRouting.Web.Mvc;
using AttributeRouting.Web.Constraints;
using Koenig.Web.ControllerFactory;
using System.Reflection;



namespace Koenig.Web
{
    using System.Web.Mvc;
    using System.Web.Mvc.Routing;
    using System.Web.Routing;
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {


            var constraintsResolver = new DefaultInlineConstraintResolver();

            constraintsResolver.ConstraintMap.Add("values", typeof(ValuesConstraint));

            routes.MapAttributeRoutes(config =>
            {
                config.AddRoutesFromAssembly(Assembly.GetExecutingAssembly());
                config.AutoGenerateRouteNames = true;
                config.RouteNameBuilder = RouteNameBuilders.FirstInWins;
            });

            
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapMvcAttributeRoutes();


            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
             //defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
                 defaults: new { controller = "Account", action = "Login", id = UrlParameter.Optional }
            );

            routes.MapRoute(
            name: "GetPassword",
            url: "Account/GetPassword",
            defaults: new { controller = "Account", action = "GetPassword" }
        );

            routes.MapRoute(
           name: "GetVmWareCertificate",
           url: "ExportCertificate",
           defaults: new { controller = "Account", action = "ExportCertificate" }
       );

            routes.MapRoute(
            name: "ResetPassword",
            url: "Account/ResetPassword",
            defaults: new { controller = "Account", action = "ResetPassword" }
        );
            //routes.MapRoute(
            //   name: "MyRoute",
            //   url: "{controller}/{action}/{S}/{U}/{A}",
            //   defaults: new
            //   {
            //       controller = "StudentDetail",
            //       action = "Index1",
            //       S = UrlParameter.Optional,
            //       U = UrlParameter.Optional,
            //       A = UrlParameter.Optional
            //   });

            //routes.MapRoute(
            //   name: "MyRoute",
            //   url: "{controller}/{action}/{S}/{U}/{A}/{T}",
            //   defaults: new
            //   {
            //       controller = "StudentDetail",
            //       action = "Index1",
            //       S = UrlParameter.Optional,
            //       U = UrlParameter.Optional,
            //       A = UrlParameter.Optional,
            //       T = UrlParameter.Optional
            //   });

            routes.MapRoute(
              name: "MyRoute2",
              url: "{controller}/{action}/{dEnc}",
              defaults: new
              {
                  controller = "StudentDetail",
                  action = "Index1",
                  dEnc = UrlParameter.Optional                
              });


           routes.MapRoute(
           name: "MyFilterRoute",
           url: "{controller}/{action}/{C}/{U}/{S}/{E}/{P}",
           defaults: new
           {
               controller = "StudentDetail",
               action = "IndexFilter",
               C = UrlParameter.Optional,   // Client
                 U = UrlParameter.Optional,   // UserLoginType                
                 S = UrlParameter.Optional,   // start date
                 E = UrlParameter.Optional,   // end date
                 P = UrlParameter.Optional    // partner
             });

            //routes.MapRoute(
            // name: "CourseMaster",
            // url: "Course/{courseUrl}",
            // defaults: new { controller = "Course", action = "Details", courseUrl = UrlParameter.Optional}
            // );

        }
    }
}
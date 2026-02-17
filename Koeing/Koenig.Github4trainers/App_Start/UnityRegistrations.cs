using Koenig.AppService;
using Koenig.AppService.Dto;
using Koenig.Common.Caching;
using Koenig.Common.Caching.Implementation;
using Koenig.Common.IoC;
using Koenig.Data;
using Microsoft.Practices.Unity;
using System.Linq;
using System.Reflection;

namespace Koenig.Github4trainers.App_Start
{
    public class UnityRegistrations
    {
        public static void RegisterTypes(IUnityContainer container)
        {
            RegisterAllStandardTypes(container);
            RegisterCustomTypes(container);
        }

        private static void RegisterAllStandardTypes(IUnityContainer container)
        {
            //register all types in the system that have a single interface with a matching name.
            // class Foo : IFoo will be registered in this case

            //all registrations are transient by default
            container.RegisterTypes(
                AllClasses.FromLoadedAssemblies()
                    .Where(
                        t => t.Namespace != null && (t.Namespace.StartsWith("Koenig") || t.Namespace.StartsWith("Koenig"))),
                WithMappings.FromMatchingInterface,
                WithName.Default,
                WithLifetime.Transient);

            //but anything marked as singleton-safe will be a singleton instead
            container.RegisterTypes(
                AllClasses.FromLoadedAssemblies()
                    .Where(
                        t => t.Namespace != null && (t.Namespace.StartsWith("Koenig") || t.Namespace.StartsWith("Koenig"))
                            && t.GetCustomAttributes<SingletonAttribute>(true).Any()),
                WithMappings.FromMatchingInterface,
                WithName.Default,
                WithLifetime.ContainerControlled,
                null,
                true); //overwrite existing mappings
        }

        private static void RegisterCustomTypes(IUnityContainer container)
        {
            //add any registrations here for classes that don't match their interface names, or where there are multiple
            //classes that implement the interface, or if you just need custom logic

            //container.RegisterType<ISessionWrapper, HttpContextSessionWrapper>();

            container.RegisterType<IUnitOfWorkCreator, UnitOfWorkCreator>(new InjectionConstructor());
            //container.RegisterType<ISessionDataFactory, GrcSessionWrapper_temp>();

            //Knecongrc.EventBus.WireupEventBus.Wireup(container);

            //container.RegisterType<SessionData>(new InjectionFactory((unity) =>
            //{
            //    return unity.Resolve<ISessionDataFactory>().GetSessionData();
            //}));

            // //Knecongrc.AppService.WireupIoC.Wireup(container);

            ////TaskProcessor.Wireup.WireupContainer(container);

            container.RegisterType<ICacheProvider, MemoryCacheProvider>(new ContainerControlledLifetimeManager());

            //EventBusSubscriber.SubscribeToEventBus(container.Resolve<IAcuiteDiResolver>());

            //this class has state so we need a new one every time
            ////  container.RegisterType<ICreateAndEmailReportTask, CreateAndEmailReportTask>(new TransientLifetimeManager());
        }
    }
}
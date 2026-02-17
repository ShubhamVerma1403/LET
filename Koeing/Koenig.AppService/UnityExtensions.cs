using Koenig.AppService.Utils;
using Microsoft.Practices.Unity;


namespace Koenig.AppService
{
    public static class UnityExtensions
    {
        public static Koenig.Data.IUnitOfWorkCreator ResolveUnityCreator(this IUnityContainer container)
        {
            return container.Resolve<Koenig.Data.IUnitOfWorkCreator>();
        }

        public static Koenig.Data.IUnitOfWork ResolveUnityCreatorAndCreateUnit(this IUnityContainer container)
        {
            return container.Resolve<Koenig.Data.IUnitOfWorkCreator>().CreateUnitOfWork();
        }

        //public static IPasswordManager ResolvePasswordManager(this IUnityContainer container)
        //{
        //    return container.Resolve<IPasswordManager>();
        //}
    }
}

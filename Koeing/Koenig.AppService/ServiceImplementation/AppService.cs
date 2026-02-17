using Microsoft.Practices.Unity;

namespace Koenig.AppService.ServiceImplementation
{
    public class AppService : KoeingServiceBaseContainerHolder, IAppService
    {
        public AppService(IUnityContainer container) : base(container)
        {
        }

        public Koenig.Data.IUnitOfWork GetUnitOfWork()
        {
            return Container.ResolveUnityCreatorAndCreateUnit();
        }
        //public IEmailService GetEmailService()
        //{
        //    return Container.Resolve<IEmailService>();
        //}
    }
}

using Koenig.Data;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.ServiceImplementation
{
    public abstract class KoeingServiceBaseContainerHolder
    {
        protected IUnityContainer Container { get; private set; }

        protected string ServiceName { get { return this.GetType().Name; } }

        protected Koenig.Data.IUnitOfWorkCreator DbFactory { get; private set; }

        protected KoeingServiceBaseContainerHolder(IUnityContainer container)
        {
            this.Container = container;
            this.DbFactory = container.Resolve<Koenig.Data.IUnitOfWorkCreator>();
        }

        protected IUnitOfWork CreateUnitOfWork()
        {
            return Container.ResolveUnityCreatorAndCreateUnit();
        }
    }
}

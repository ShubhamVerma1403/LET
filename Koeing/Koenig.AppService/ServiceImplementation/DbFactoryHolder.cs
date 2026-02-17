using Koenig.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.ServiceImplementation
{
    public class DbFactoryHolder
    {
        protected IUnitOfWorkCreator DbFactory { get; private set; }

        protected DbFactoryHolder(IUnitOfWorkCreator dbFactory)
        {
            this.DbFactory = dbFactory;
        }
    }
}

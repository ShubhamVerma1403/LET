using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.Data
{
    public class UnitOfWorkCreator : IUnitOfWorkCreator
    {
        UnitOfWorkSettings unitOfWorkSettings;

        public UnitOfWorkCreator()
        {
        }

        public UnitOfWorkCreator(string connectionString)
        {
            this.unitOfWorkSettings = new UnitOfWorkSettings
            {
                ConnectionString = connectionString,
            };
        }


        public UnitOfWorkCreator(UnitOfWorkSettings unitOfWorkSettings)
        {
            this.unitOfWorkSettings = unitOfWorkSettings;
        }

        public IUnitOfWork CreateUnitOfWork()
        {
            if (unitOfWorkSettings == null || string.IsNullOrEmpty(unitOfWorkSettings.ConnectionString))
            {
                return new Koenig.Data.UnitOfWork();
            }
            else
            {
                return new Koenig.Data.UnitOfWork();
                // return new AviationCustomerPortal.Data.UnitOfWork.UnitOfWork(unitOfWorkSettings);
            }
        }
    }
}

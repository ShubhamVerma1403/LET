using Koenig.AppService.Mappers;
using Koenig.AppService.Mappers.Implementation;
using Koenig.Data;
using Microsoft.Practices.Unity;
using System.Collections.Generic;

namespace Koenig.AppService.ServiceImplementation
{
    public class VendorService : DbFactoryHolder, IVendorService
    {
        [Dependency]
        public IVendorMapper VendorMapper { get; set; }

        public VendorService(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }

        public List<Dto.MST_VENDOR> GetVendors()
        {
            var items =
             DbFactory.Execute(uow => uow.VendorRepository.Gets()).MapToDto();
            return items;
        }

        public Dto.MST_VENDOR GetVendorByVendorId(int? vendorId)
        {
            var items =
           DbFactory.Execute(uow => uow.VendorRepository.Get(x=>x.VId==vendorId)).MapToDto();
            return items;
        }
    }
}
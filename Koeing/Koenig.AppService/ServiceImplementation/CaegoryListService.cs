using Koenig.AppService.Mappers;
using Koenig.AppService.Mappers.Implementation;
using Koenig.Data;
using Microsoft.Practices.Unity;
using System.Collections.Generic;
using System.Linq;

namespace Koenig.AppService.ServiceImplementation
{
    public class CaegoryListService : DbFactoryHolder, ICaegoryListService
    {
        [Dependency]
        public IVendorMapper VendorMapper { get; set; }

        public CaegoryListService(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }

        public Dto.MST_CATEGOTY_LIST GetCategoryByVendorId(int vendorId)
        {
            var items = DbFactory.Execute(uow => uow.CaegoryListRepository.Gets(x => x.VendorId == vendorId && x.TechId == 0).SingleOrDefault()).MapToDto();
            return items;
        }

        public Dto.MST_CATEGOTY_LIST GetCategoryByTechId(int techId)
        {
            var items = DbFactory.Execute(uow => uow.CaegoryListRepository.Gets(x => x.TechId == techId).SingleOrDefault()).MapToDto();
            return items;
        }

        public List<Dto.MST_CATEGOTY_LIST> GetCategoryVendorList()
        {
            var items = DbFactory.Execute(uow => uow.CaegoryListRepository.Gets(x => x.TechId == 0 && x.IsActive==true && x.CUrl !=null).ToList()).MapToDto();
            return items;
        }

        public Dto.MST_CATEGOTY_LIST GetVendorDetailByUrl(string strUrl)
        {
            var items = DbFactory.Execute(uow => uow.CaegoryListRepository.Gets(x => x.CUrl == strUrl && x.IsActive==true).FirstOrDefault()).MapToDto();
            return items;
        }
    }
}
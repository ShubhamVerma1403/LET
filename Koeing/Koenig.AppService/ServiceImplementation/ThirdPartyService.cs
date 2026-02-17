using Koenig.AppService.Mappers;
using Koenig.AppService.Mappers.Implementation;
using Koenig.Data;
using Microsoft.Practices.Unity;
using System.Collections.Generic;

namespace Koenig.AppService.ServiceImplementation
{
    public class ThirdPartyService : DbFactoryHolder, IThirdPartyService
    {
        [Dependency]
        public IThirdPartyMapper ThirdPartyMapper { get; set; }

        public ThirdPartyService(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }

       public List<Dto.tbl_ThirdParty> GetDatesByCourseId(int courseId)
        {
            var items =
            DbFactory.Execute(uow => uow.ThirdPartyRepository.Gets(x=>x.COURSEID==courseId)).MapToDto();
            return items;
        }
    }
}

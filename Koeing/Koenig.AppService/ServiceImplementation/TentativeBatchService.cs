using Koenig.AppService.Dto;
using Koenig.AppService.Mappers;
using Koenig.AppService.Mappers.Implementation;
using Koenig.Data;
using Microsoft.Practices.Unity;
using System.Collections.Generic;
using System.Linq;

namespace Koenig.AppService.ServiceImplementation
{
    public class TentativeBatchService : DbFactoryHolder, ITentativeBatchService
    {
        [Dependency]
        public ITentativeBatchMapper TentativeBatchMapper { get; set; }

        public TentativeBatchService(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }


        public List<Dto.TentativeBatch> GetTentativesByCourseId(int courseId)
        {
            var items =
            DbFactory.Execute(uow => uow.TentativeBatchRepository.Gets(x => x.CourseId == courseId && x.StartDate > System.DateTime.Now)).MapToDto();
            return items;
        }
    }
}

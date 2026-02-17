using Koenig.AppService.Mappers;
using Koenig.AppService.Mappers.Implementation;
using Koenig.Data;
using Microsoft.Practices.Unity;
using System.Collections.Generic;
using System.Linq;

namespace Koenig.AppService.ServiceImplementation
{
    public class SsTable1Service : DbFactoryHolder, ISsTable1Service
    {
        [Dependency]
        public ISsTable1Mapper SsTable1Mapper { get; set; }

        public SsTable1Service(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }

        public List<Dto.SS_table_1> GetDatesByCourseId(int courseId)
        {
            var items =
             DbFactory.Execute(uow => uow.Sstable1Repository.Gets(x=>x.Course_id==courseId && x.Start_date>System.DateTime.Now)).MapToDto();
            return items;
        }

    }
}
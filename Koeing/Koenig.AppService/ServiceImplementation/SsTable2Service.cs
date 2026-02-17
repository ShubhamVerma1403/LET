using Koenig.AppService.Mappers;
using Koenig.AppService.Mappers.Implementation;
using System;
using System.Collections.Generic;
using Koenig.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Koenig.AppService.Dto;
using Microsoft.Practices.Unity;

namespace Koenig.AppService.ServiceImplementation
{
    public class SsTable2Service : DbFactoryHolder, ISsTable2Service
    {
        [Dependency]
        public ISsTable2Mapper SsTable2Mapper { get; set; }

        public SsTable2Service(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }

        public Dto.SS_table_2 GetPriceByCourseId(int courseId)
        {
            var items =
            DbFactory.Execute(uow => uow.Sstable2Repository.Get(x=>x.Course_id == courseId)).MapToDto();
            return items;
        }

    }
}

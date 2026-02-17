using Koenig.AppService.Dto;
using Koenig.AppService.Mappers;
using Koenig.AppService.Mappers.Implementation;
using Koenig.Data;
using Microsoft.Practices.Unity;
using System.Collections.Generic;
using System.Linq;


namespace Koenig.AppService.ServiceImplementation
{
    public class WeekendBatchService : DbFactoryHolder, IWeekendBatchService
    {
        [Dependency]
        public IWeekendBatchMapper WeekendBatchMapper { get; set; }

        public WeekendBatchService(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }

        public List<Dto.Weekend_batch> GetWeekendBachByCourseId(int courseId)
        {
            var items =
        DbFactory.Execute(uow => uow.WeekendBatchRepository.Gets(x => x.course_id == courseId && x.start_date>System.DateTime.Now)).MapToDto();
            return items;
        }
    }
}

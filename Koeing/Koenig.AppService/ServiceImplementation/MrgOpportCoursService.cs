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
    public class MrgOpportCoursService : DbFactoryHolder, IMrgOpportCoursService
    {
        [Dependency]
        public IMrgOpportCoursMappler MrgOpportCoursMappler { get; set; }

        public MrgOpportCoursService(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }

       public List<Dto.tblMrgOpportCours> GetDatesCourseId(int courseId)
        {
            var items =
             DbFactory.Execute(uow => uow.MrgOpportCoursRepository.Gets(x => x.CourseId == courseId && x.CourseSDate > System.DateTime.Now)).MapToDto();
            return items;
        }


    }
}

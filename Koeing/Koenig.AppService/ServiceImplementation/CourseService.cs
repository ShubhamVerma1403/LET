using Koenig.AppService.Mappers;
using Koenig.AppService.Mappers.Implementation;
using Koenig.Data;
using Microsoft.Practices.Unity;
using System.Collections.Generic;
using System.Linq;

namespace Koenig.AppService.ServiceImplementation
{
    public class CourseService : DbFactoryHolder, ICourseService
    {
        [Dependency]
        public ICourseMapper CourseMapper { get; set; }

        public CourseService(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }

        public List<Dto.MST_Course> GetCourseListByVenderId(int? vendorId)
        {
            var items =                                       
            DbFactory.Execute(uow => uow.CourseRepository.Gets(x => x.VendorId == vendorId && x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL !=null && x.CourseURL !="")).MapToDto();
            return items;
        }

        public Dto.MST_Course GetCourseByCourseId(int courseId)
        {
            var items =
            DbFactory.Execute(uow => uow.CourseRepository.Gets(x => x.CId == courseId).SingleOrDefault()).MapToDto();
            return items;
        }

        public Dto.MST_Course GetCourseByUrl(string courseUrl)
        {
            var items =
           DbFactory.Execute(uow => uow.CourseRepository.Gets(x => x.CourseURL == courseUrl && x.IsActive==true && x.IsDiscontinued==false && x.IsDuplicate==false).SingleOrDefault()).MapToDto();
            return items;
        }

        public List<Dto.MST_Course> GetTopCourse()
        {
            var items =
                      DbFactory.Execute(uow => uow.CourseRepository.Gets(x => x.IsActive == true && x.IsDiscontinued == false && x.IsDuplicate == false && x.CourseURL != null && x.CourseURL != "").OrderByDescending(o=>o.Frequency).Take(20)).MapToDto();
            return items;
        }
    }
}
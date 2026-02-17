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
    public class LnkCourseCerificaionService : DbFactoryHolder, ILnkCourseCerificaionService
    {
        [Dependency]
        public ILnkCourseCerificaionMapper LnkCourseCerificaionMapper { get; set; }
        public LnkCourseCerificaionService(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }

        public List<Dto.LNK_COURSE_CERTIFICATION> GetCourseCeificaionByCouseId(int courseId)
        {
            var items =
             DbFactory.Execute(uow => uow.LinkCourseCertificationRepository.Gets(x=>x.CourseId==courseId)).MapToDto();
            return items;
        }
        public List<Dto.LNK_COURSE_CERTIFICATION> GetCourseCeificaionBycertificationId(int certificationId)
        {
            var items =
            DbFactory.Execute(uow => uow.LinkCourseCertificationRepository.Gets(x => x.CertificationId == certificationId)).MapToDto();
            return items;
        }
    }
}

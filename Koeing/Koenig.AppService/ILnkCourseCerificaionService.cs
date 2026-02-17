using Koenig.AppService.Dto;
using System.Collections.Generic;

namespace Koenig.AppService
{
    public interface ILnkCourseCerificaionService
    {
        List<LNK_COURSE_CERTIFICATION> GetCourseCeificaionByCouseId(int courseId);

        List<LNK_COURSE_CERTIFICATION> GetCourseCeificaionBycertificationId(int certificationId);
    }
}

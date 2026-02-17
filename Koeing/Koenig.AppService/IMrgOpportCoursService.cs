using Koenig.AppService.Dto;
using System.Collections.Generic;

namespace Koenig.AppService
{
    public interface IMrgOpportCoursService
    {
        List<tblMrgOpportCours> GetDatesCourseId(int courseId);
    }
}

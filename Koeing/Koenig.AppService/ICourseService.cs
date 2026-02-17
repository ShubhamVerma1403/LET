using Koenig.AppService.Dto;
using System.Collections.Generic;

namespace Koenig.AppService
{
    public interface ICourseService
    {
        List<MST_Course> GetCourseListByVenderId(int? vendorId);
        List<MST_Course> GetTopCourse();
        MST_Course GetCourseByCourseId(int courseId);
        MST_Course GetCourseByUrl(string courseUrl);

    }
}

using Koenig.AppService.Dto;
using System.Collections.Generic;

namespace Koenig.AppService
{
    public interface ISsTable1Service
    {
        List<SS_table_1> GetDatesByCourseId(int courseId);
    }
}

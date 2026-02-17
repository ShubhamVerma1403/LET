using Koenig.AppService.Dto;
using System.Collections.Generic;

namespace Koenig.AppService
{
    public interface ISsTable2Service
    {
       SS_table_2 GetPriceByCourseId(int courseId);
    }
}

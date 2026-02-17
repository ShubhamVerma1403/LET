using Koenig.AppService.Dto;
using System.Collections.Generic;


namespace Koenig.AppService
{
    public interface IWeekendBatchService
    {
        List<Weekend_batch> GetWeekendBachByCourseId(int courseId);
    }
}

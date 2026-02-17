using Koenig.AppService.Dto;
using System.Collections.Generic;

namespace Koenig.AppService
{
    public interface ITentativeBatchService
    {
        List<TentativeBatch> GetTentativesByCourseId(int courseId);
    }
}

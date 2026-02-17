using Koenig.AppService.Dto;
using System.Collections.Generic;

namespace Koenig.AppService
{
    public interface IThirdPartyService
    {
        List<tbl_ThirdParty> GetDatesByCourseId(int courseId);
    }
}

using Koenig.AppService.Dto;

namespace Koenig.AppService.Mappers
{
    public interface ILnkCourseCerificaionMapper
    {
        void MapToExistingItem(LNK_COURSE_CERTIFICATION dto, Data.LNK_COURSE_CERTIFICATION dal);
    }
}

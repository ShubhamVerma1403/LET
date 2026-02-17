using Koenig.AppService.Dto;


namespace Koenig.AppService.Mappers
{
    public interface ICourseMapper
    {
        void MapToExistingItem(MST_Course dto, Data.MST_Course dal);
    }
}

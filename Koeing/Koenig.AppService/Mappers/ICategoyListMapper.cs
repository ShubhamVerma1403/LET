using Koenig.AppService.Dto;


namespace Koenig.AppService.Mappers
{
    public interface ICategoyListMapper
    {
        void MapToExistingItem(MST_CATEGOTY_LIST dto, Data.MST_CATEGOTY_LIST dal);
    }
}

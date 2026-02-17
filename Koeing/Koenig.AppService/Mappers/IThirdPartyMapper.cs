using Koenig.AppService.Dto;

namespace Koenig.AppService.Mappers
{
    public interface IThirdPartyMapper
    {
        void MapToExistingItem(tbl_ThirdParty dto, Data.tbl_ThirdParty dal);
    }
}

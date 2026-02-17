using Koenig.AppService.Dto;

namespace Koenig.AppService.Mappers
{
    public interface IVendorMapper
    {
        void MapToExistingItem(MST_VENDOR dto, Data.MST_VENDOR dal);
    }
}

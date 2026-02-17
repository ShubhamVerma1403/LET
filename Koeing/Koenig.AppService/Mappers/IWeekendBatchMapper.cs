using Koenig.AppService.Dto;

namespace Koenig.AppService.Mappers
{
    public interface IWeekendBatchMapper
    {
        void MapToExistingItem(Weekend_batch dto, Data.Weekend_batch dal);
    }
}

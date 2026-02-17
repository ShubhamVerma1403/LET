using Koenig.AppService.Dto;

namespace Koenig.AppService.Mappers
{
    interface ITran_QueMapper
    {
        void MapToExistingItem(Tran_CCEQue dto, Data.Tran_CCEQue dal);
    }
}

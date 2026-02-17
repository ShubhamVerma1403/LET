using Koenig.AppService.Dto;


namespace Koenig.AppService.Mappers
{
    public interface ITentativeBatchMapper
    {
        void MapToExistingItem(TentativeBatch dto, Data.TentativeBatch dal);
    }
}

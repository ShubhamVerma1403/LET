using Koenig.AppService.Dto;


namespace Koenig.AppService.Mappers
{
    public interface IMrgOpportCoursMappler
    {
        void MapToExistingItem(tblMrgOpportCours dto, Data.tblMrgOpportCours dal);
    }
}

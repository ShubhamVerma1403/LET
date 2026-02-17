using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;


namespace Koenig.AppService.Mappers.Implementation
{
    public class MrgOpportCoursMappler : Profile, IMrgOpportCoursMappler
    {
        protected override void Configure()
        {
            CreateMap<ef.tblMrgOpportCours, dto.tblMrgOpportCours>();
            CreateMap<dto.tblMrgOpportCours, ef.tblMrgOpportCours>();
        }

        public void MapToExistingItem(dto.tblMrgOpportCours dto, ef.tblMrgOpportCours dal)
        {
            Mapper.Map(dto, dal);
        }
    }

    public static class MrgOpportCoursMappingExtensions
    {
        static MrgOpportCoursMappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.tblMrgOpportCours MapToDto(this ef.tblMrgOpportCours data)
        {
            return Mapper.Map<dto.tblMrgOpportCours>(data);
        }

        public static List<dto.tblMrgOpportCours> MapToDto(this IEnumerable<ef.tblMrgOpportCours> data)
        {
            return Mapper.Map<List<dto.tblMrgOpportCours>>(data);
        }


        public static ef.tblMrgOpportCours MapToDal(this dto.tblMrgOpportCours data)
        {
            return Mapper.Map<ef.tblMrgOpportCours>(data);
        }

        public static IEnumerable<ef.tblMrgOpportCours> MapToDal(this IEnumerable<dto.tblMrgOpportCours> entities)
        {
            return Mapper.Map<IEnumerable<ef.tblMrgOpportCours>>(entities);
        }
    }

}

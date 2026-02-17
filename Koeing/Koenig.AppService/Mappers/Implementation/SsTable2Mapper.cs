using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;

namespace Koenig.AppService.Mappers.Implementation
{
    public class SsTable2Mapper : Profile, ISsTable2Mapper
    {
        protected override void Configure()
        {
            CreateMap<ef.SS_table_2, dto.SS_table_2>();
            CreateMap<dto.SS_table_2, ef.SS_table_2>();
        }

        public void MapToExistingItem(SS_table_2 dto, ef.SS_table_2 dal)
        {
            Mapper.Map(dto, dal);
        }
    }

    public static class SsTable2MappingExtensions
    {
        static SsTable2MappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.SS_table_2 MapToDto(this ef.SS_table_2 data)
        {
            return Mapper.Map<dto.SS_table_2>(data);
        }

        public static List<dto.SS_table_2> MapToDto(this IEnumerable<ef.SS_table_2> data)
        {
            return Mapper.Map<List<dto.SS_table_2>>(data);
        }


        public static ef.SS_table_2 MapToDal(this dto.SS_table_2 data)
        {
            return Mapper.Map<ef.SS_table_2>(data);
        }

        public static IEnumerable<ef.SS_table_2> MapToDal(this IEnumerable<dto.SS_table_2> entities)
        {
            return Mapper.Map<IEnumerable<ef.SS_table_2>>(entities);
        }
    }

}

using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;

namespace Koenig.AppService.Mappers.Implementation
{
    public class SsTable1Mapper : Profile, ISsTable1Mapper
    {
        protected override void Configure()
        {
            CreateMap<ef.SS_table_1, dto.SS_table_1>();
            CreateMap<dto.SS_table_1, ef.SS_table_1>();
        }

        public void MapToExistingItem(dto.SS_table_1 dto, ef.SS_table_1 dal)
        {
            Mapper.Map(dto, dal);
        }
    }

    public static class SsTable1MappingExtensions
    {
        static SsTable1MappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.SS_table_1 MapToDto(this ef.SS_table_1 data)
        {
            return Mapper.Map<dto.SS_table_1>(data);
        }

        public static List<dto.SS_table_1> MapToDto(this IEnumerable<ef.SS_table_1> data)
        {
            return Mapper.Map<List<dto.SS_table_1>>(data);
        }


        public static ef.SS_table_1 MapToDal(this dto.SS_table_1 data)
        {
            return Mapper.Map<ef.SS_table_1>(data);
        }

        public static IEnumerable<ef.SS_table_1> MapToDal(this IEnumerable<dto.SS_table_1> entities)
        {
            return Mapper.Map<IEnumerable<ef.SS_table_1>>(entities);
        }
    }
}

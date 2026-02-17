using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;


namespace Koenig.AppService.Mappers.Implementation
{
    public class TentativeBatchMapper : Profile, ITentativeBatchMapper
    {
        protected override void Configure()
        {
            CreateMap<ef.TentativeBatch, dto.TentativeBatch>();
            CreateMap<dto.TentativeBatch, ef.TentativeBatch>();
        }

        public void MapToExistingItem(dto.TentativeBatch dto, ef.TentativeBatch dal)
        {
            Mapper.Map(dto, dal);
        }
    }

    public static class TentativeBatchMappingExtensions
    {
        static TentativeBatchMappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.TentativeBatch MapToDto(this ef.TentativeBatch data)
        {
            return Mapper.Map<dto.TentativeBatch>(data);
        }

        public static List<dto.TentativeBatch> MapToDto(this IEnumerable<ef.TentativeBatch> data)
        {
            return Mapper.Map<List<dto.TentativeBatch>>(data);
        }


        public static ef.TentativeBatch MapToDal(this dto.TentativeBatch data)
        {
            return Mapper.Map<ef.TentativeBatch>(data);
        }

        public static IEnumerable<ef.TentativeBatch> MapToDal(this IEnumerable<dto.TentativeBatch> entities)
        {
            return Mapper.Map<IEnumerable<ef.TentativeBatch>>(entities);
        }
    }

}

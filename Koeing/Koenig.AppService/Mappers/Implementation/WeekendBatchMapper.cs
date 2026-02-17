using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;


namespace Koenig.AppService.Mappers.Implementation
{
    public class WeekendBatchMapper : Profile, IWeekendBatchMapper
    {
        protected override void Configure()
        {
            CreateMap<ef.Weekend_batch, dto.Weekend_batch>();
            CreateMap<dto.Weekend_batch, ef.Weekend_batch>();
        }

        public void MapToExistingItem(dto.Weekend_batch dto, ef.Weekend_batch dal)
        {
            Mapper.Map(dto, dal);
        }

    }

    public static class WeekendBatchMappingExtensions
    {
        static WeekendBatchMappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.Weekend_batch MapToDto(this ef.Weekend_batch data)
        {
            return Mapper.Map<dto.Weekend_batch>(data);
        }

        public static List<dto.Weekend_batch> MapToDto(this IEnumerable<ef.Weekend_batch> data)
        {
            return Mapper.Map<List<dto.Weekend_batch>>(data);
        }


        public static ef.Weekend_batch MapToDal(this dto.Weekend_batch data)
        {
            return Mapper.Map<ef.Weekend_batch>(data);
        }

        public static IEnumerable<ef.Weekend_batch> MapToDal(this IEnumerable<dto.Weekend_batch> entities)
        {
            return Mapper.Map<IEnumerable<ef.Weekend_batch>>(entities);
        }
    }

}

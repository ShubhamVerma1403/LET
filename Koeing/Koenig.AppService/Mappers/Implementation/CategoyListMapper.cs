using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;

namespace Koenig.AppService.Mappers.Implementation
{
    public class CategoyListMapper : Profile, ICategoyListMapper
    {
        protected override void Configure()
        {
            CreateMap<ef.MST_CATEGOTY_LIST, dto.MST_CATEGOTY_LIST>();
            CreateMap<dto.MST_CATEGOTY_LIST, ef.MST_CATEGOTY_LIST>();
        }

        public void MapToExistingItem(dto.MST_CATEGOTY_LIST dto, ef.MST_CATEGOTY_LIST dal)
        {
            Mapper.Map(dto, dal);
        }
    }

    public static class CategoyListMappingExtensions
    {
        static CategoyListMappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.MST_CATEGOTY_LIST MapToDto(this ef.MST_CATEGOTY_LIST data)
        {
            return Mapper.Map<dto.MST_CATEGOTY_LIST>(data);
        }

        public static List<dto.MST_CATEGOTY_LIST> MapToDto(this IEnumerable<ef.MST_CATEGOTY_LIST> data)
        {
            return Mapper.Map<List<dto.MST_CATEGOTY_LIST>>(data);
        }


        public static ef.MST_CATEGOTY_LIST MapToDal(this dto.MST_CATEGOTY_LIST data)
        {
            return Mapper.Map<ef.MST_CATEGOTY_LIST>(data);
        }

        public static IEnumerable<ef.MST_CATEGOTY_LIST> MapToDal(this IEnumerable<dto.MST_CATEGOTY_LIST> entities)
        {
            return Mapper.Map<IEnumerable<ef.MST_CATEGOTY_LIST>>(entities);
        }
    }

}

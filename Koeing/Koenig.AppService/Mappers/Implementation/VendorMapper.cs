using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;

namespace Koenig.AppService.Mappers.Implementation
{
    public class VendorMapper : Profile, IVendorMapper
    {
        protected override void Configure()
        {
            CreateMap<ef.MST_VENDOR, dto.MST_VENDOR>();
            CreateMap<dto.MST_VENDOR, ef.MST_VENDOR>();
        }

        public void MapToExistingItem(dto.MST_VENDOR dto, ef.MST_VENDOR dal)
        {
            Mapper.Map(dto, dal);
        }
    }

    public static class VendorMappingExtensions
    {
        static VendorMappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.MST_VENDOR MapToDto(this ef.MST_VENDOR data)
        {
            return Mapper.Map<dto.MST_VENDOR>(data);
        }

        public static List<dto.MST_VENDOR> MapToDto(this IEnumerable<ef.MST_VENDOR> data)
        {
            return Mapper.Map<List<dto.MST_VENDOR>>(data);
        }


        public static ef.MST_VENDOR MapToDal(this dto.MST_VENDOR data)
        {
            return Mapper.Map<ef.MST_VENDOR>(data);
        }

        public static IEnumerable<ef.MST_VENDOR> MapToDal(this IEnumerable<dto.MST_VENDOR> entities)
        {
            return Mapper.Map<IEnumerable<ef.MST_VENDOR>>(entities);
        }
    }
}

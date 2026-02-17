using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;


namespace Koenig.AppService.Mappers.Implementation
{
    public class ThirdPartyMapper : Profile, IThirdPartyMapper
    {
        protected override void Configure()
        {
            CreateMap<ef.tbl_ThirdParty, dto.tbl_ThirdParty>();
            CreateMap<dto.tbl_ThirdParty, ef.tbl_ThirdParty>();
        }

        public void MapToExistingItem(dto.tbl_ThirdParty dto, ef.tbl_ThirdParty dal)
        {
            Mapper.Map(dto, dal);
        }
    }

    public static class ThirdPartyMappingExtensions
    {
        static ThirdPartyMappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.tbl_ThirdParty MapToDto(this ef.tbl_ThirdParty data)
        {
            return Mapper.Map<dto.tbl_ThirdParty>(data);
        }

        public static List<dto.tbl_ThirdParty> MapToDto(this IEnumerable<ef.tbl_ThirdParty> data)
        {
            return Mapper.Map<List<dto.tbl_ThirdParty>>(data);
        }


        public static ef.tbl_ThirdParty MapToDal(this dto.tbl_ThirdParty data)
        {
            return Mapper.Map<ef.tbl_ThirdParty>(data);
        }

        public static IEnumerable<ef.tbl_ThirdParty> MapToDal(this IEnumerable<dto.tbl_ThirdParty> entities)
        {
            return Mapper.Map<IEnumerable<ef.tbl_ThirdParty>>(entities);
        }
    }
}

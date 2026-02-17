using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;

namespace Koenig.AppService.Mappers.Implementation
{
    public class TranAnsMapper : Profile, ITranAnsMapper
    {
        protected override void Configure()
        {
            CreateMap<ef.Tran_CCEAns, dto.Tran_CCEAns>();
            CreateMap<dto.Tran_CCEAns, ef.Tran_CCEAns>();
        }

        public void MapToExistingItem(dto.Tran_CCEAns dto, ef.Tran_CCEAns dal)
        {
            Mapper.Map(dto, dal);
        }
    }

    public static class TranAnsMappingExtensions
    {
        static TranAnsMappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.Tran_CCEAns MapToDto(this ef.Tran_CCEAns data)
        {
            return Mapper.Map<dto.Tran_CCEAns>(data);
        }

        public static List<dto.Tran_CCEAns> MapToDto(this IEnumerable<ef.Tran_CCEAns> data)
        {
            return Mapper.Map<List<dto.Tran_CCEAns>>(data);
        }


        public static ef.Tran_CCEAns MapToDal(this dto.Tran_CCEAns data)
        {
            return Mapper.Map<ef.Tran_CCEAns>(data);
        }

        public static IEnumerable<ef.Tran_CCEAns> MapToDal(this IEnumerable<dto.Tran_CCEAns> entities)
        {
            return Mapper.Map<IEnumerable<ef.Tran_CCEAns>>(entities);
        }
    }
}

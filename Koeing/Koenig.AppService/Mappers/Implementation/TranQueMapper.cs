using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;

namespace Koenig.AppService.Mappers.Implementation
{
    public class TranQueMapper : Profile, ITranQueMapper
    {
        protected override void Configure()
        {
            CreateMap<ef.Tran_CCEQue, dto.Tran_CCEQue>();
            CreateMap<dto.Tran_CCEQue, ef.Tran_CCEQue>();
        }

        public void MapToExistingItem(dto.Tran_CCEQue dto, ef.Tran_CCEQue dal)
        {
            Mapper.Map(dto, dal);
        }

        
    }

    public static class TranQueMappingExtensions
    {
        static TranQueMappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.Tran_CCEQue MapToDto(this ef.Tran_CCEQue data)
        {
            return Mapper.Map<dto.Tran_CCEQue>(data);
        }

        public static List<dto.Tran_CCEQue> MapToDto(this IEnumerable<ef.Tran_CCEQue> data)
        {
            return Mapper.Map<List<dto.Tran_CCEQue>>(data);
        }


        public static ef.Tran_CCEQue MapToDal(this dto.Tran_CCEQue data)
        {
            return Mapper.Map<ef.Tran_CCEQue>(data);
        }

        public static IEnumerable<ef.Tran_CCEQue> MapToDal(this IEnumerable<dto.Tran_CCEQue> entities)
        {
            return Mapper.Map<IEnumerable<ef.Tran_CCEQue>>(entities);
        }
    }

}

using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;

namespace Koenig.AppService.Mappers.Implementation
{
    public class LnkCourseCerificaionMapper : Profile, ILnkCourseCerificaionMapper
    {
        protected override void Configure()
        {
            CreateMap<ef.LNK_COURSE_CERTIFICATION, dto.LNK_COURSE_CERTIFICATION>();
            CreateMap<dto.LNK_COURSE_CERTIFICATION, ef.LNK_COURSE_CERTIFICATION>();
        }

        public void MapToExistingItem(dto.LNK_COURSE_CERTIFICATION dto, ef.LNK_COURSE_CERTIFICATION dal)
        {
            Mapper.Map(dto, dal);
        }
    }

    public static class LnkCourseCerificaionMappingExtensions
    {
        static LnkCourseCerificaionMappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.LNK_COURSE_CERTIFICATION MapToDto(this ef.LNK_COURSE_CERTIFICATION data)
        {
            return Mapper.Map<dto.LNK_COURSE_CERTIFICATION>(data);
        }

        public static List<dto.LNK_COURSE_CERTIFICATION> MapToDto(this IEnumerable<ef.LNK_COURSE_CERTIFICATION> data)
        {
            return Mapper.Map<List<dto.LNK_COURSE_CERTIFICATION>>(data);
        }


        public static ef.LNK_COURSE_CERTIFICATION MapToDal(this dto.LNK_COURSE_CERTIFICATION data)
        {
            return Mapper.Map<ef.LNK_COURSE_CERTIFICATION>(data);
        }

        public static IEnumerable<ef.LNK_COURSE_CERTIFICATION> MapToDal(this IEnumerable<dto.LNK_COURSE_CERTIFICATION> entities)
        {
            return Mapper.Map<IEnumerable<ef.LNK_COURSE_CERTIFICATION>>(entities);
        }
    }
}

using AutoMapper;
using System.Collections.Generic;
using dto = Koenig.AppService.Dto;
using ef = Koenig.Data;


namespace Koenig.AppService.Mappers.Implementation
{
    public class CourseMapper : Profile, ICourseMapper
    {
        protected override void Configure()
        {
            CreateMap<ef.MST_Course, dto.MST_Course>();
            CreateMap<dto.MST_Course, ef.MST_Course>();
        }

        public void MapToExistingItem(dto.MST_Course dto, ef.MST_Course dal)
        {
            Mapper.Map(dto, dal);
        }
    }

    public static class CourseMappingExtensions
    {
        static CourseMappingExtensions()
        {
            dto.Mappers.MapperConfig.RegisterMappingIfNotRegistered();
        }

        public static dto.MST_Course MapToDto(this ef.MST_Course data)
        {
            return Mapper.Map<dto.MST_Course>(data);
        }

        public static List<dto.MST_Course> MapToDto(this IEnumerable<ef.MST_Course> data)
        {
            return Mapper.Map<List<dto.MST_Course>>(data);
        }


        public static ef.MST_Course MapToDal(this dto.MST_Course data)
        {
            return Mapper.Map<ef.MST_Course>(data);
        }

        public static IEnumerable<ef.MST_Course> MapToDal(this IEnumerable<dto.MST_Course> entities)
        {
            return Mapper.Map<IEnumerable<ef.MST_Course>>(entities);
        }
    }

}

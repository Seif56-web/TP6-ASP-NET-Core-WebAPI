using AutoMapper;
using SchoolAPI.DTOs;
using SchoolAPI.Models;

namespace SchoolAPI.Profiles
{
    public class SchoolsAutoMapperProfile : Profile
    {
        public SchoolsAutoMapperProfile()
        {
            // School → SchoolDto (for reading/GET operations)
            // City doesn't exist in School, so we map it from Sections as an example
            CreateMap<School, SchoolDto>()
                .ForMember(dest => dest.City,
                           opt => opt.MapFrom(src => src.Sections));

            // SchoolDto → School (for writing/POST operations)
            // Director doesn't exist in SchoolDto, so we default it to empty string
            // (avoids NULL constraint violation in DB)
            CreateMap<SchoolDto, School>()
                .ForMember(dest => dest.Director,
                           opt => opt.MapFrom(src => string.Empty));
        }
    }
}
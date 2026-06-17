using AutoMapper;
using LMS.Application.DTOs;
using LMS.Application.DTOs.Auth;
using LMS.Domain.Entities;

namespace LMS.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>().ReverseMap();
        CreateMap<User, AuthUserDto>()
            .ForCtorParam("role", opt => opt.MapFrom(src => src.Role.ToString()))
            .ForCtorParam("isEmailVerified", opt => opt.MapFrom(src => src.IsEmailVerified));
        CreateMap<User, UserListDto>()
            .ForCtorParam("role", opt => opt.MapFrom(src => src.Role.ToString()));
        CreateMap<Course, CourseDto>().ReverseMap();
        CreateMap<Lesson, LessonDto>().ReverseMap();
        CreateMap<Enrollment, EnrollmentDto>().ReverseMap();
    }
}

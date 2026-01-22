using AutoMapper;
using BlazorCourseRegistration.Models.DTOs;
using BlazorCourseRegistration.Models.Entities;

namespace BlazorCourseRegistration.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Course, CourseDto>().ReverseMap();
        CreateMap<Student, StudentDto>().ReverseMap();
        CreateMap<CreateStudentDto, Student>();
    }
}
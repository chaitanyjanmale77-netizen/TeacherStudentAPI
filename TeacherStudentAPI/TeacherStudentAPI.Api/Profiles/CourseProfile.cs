// Profiles/CourseProfile.cs
using AutoMapper;
using TeacherStudentAPI.Api.DTOs.Course;
using TeacherStudentAPI.Api.Entities;


namespace TeacherStudentAPI.Api.Profiles;

public class CourseProfile : Profile
{
    public CourseProfile()
    {
        // Entity -> Dto: flatten Teacher's name into TeacherName
        CreateMap<Course, CourseDto>()
            .ForMember(dest => dest.TeacherName,
                       opt => opt.MapFrom(src => src.Teacher.FirstName + " " + src.Teacher.LastName));

        CreateMap<CreateCourseDto, Course>();
        CreateMap<UpdateCourseDto, Course>();
    }
}
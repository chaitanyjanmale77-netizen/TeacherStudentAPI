// Profiles/EnrollmentProfile.cs
using AutoMapper;
using TeacherStudentAPI.Api.DTOs.Enrollment;
using TeacherStudentAPI.Api.Entities;


namespace TeacherStudentAPI.Api.Profiles;

public class EnrollmentProfile : Profile
{
    public EnrollmentProfile()
    {
        CreateMap<Enrollment, EnrollmentDto>()
            .ForMember(dest => dest.StudentName,
                       opt => opt.MapFrom(src => src.Student.FirstName + " " + src.Student.LastName))
            .ForMember(dest => dest.CourseTitle,
                       opt => opt.MapFrom(src => src.Course.Title));

        CreateMap<CreateEnrollmentDto, Enrollment>();
    }
}
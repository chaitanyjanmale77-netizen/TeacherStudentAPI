// Profiles/StudentProfile.cs
using AutoMapper;
using TeacherStudentAPI.Api.DTOs.Student;
using TeacherStudentAPI.Api.Entities;


namespace TeacherStudentAPI.Api.Profiles;

public class StudentProfile : Profile
{
    public StudentProfile()
    {
        // Entity -> Dto (used when returning data to client)
        CreateMap<Student, StudentDto>();

        // Dto -> Entity (used when creating/updating)
        CreateMap<CreateStudentDto, Student>();
        CreateMap<UpdateStudentDto, Student>();
    }
}
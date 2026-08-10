// Profiles/TeacherProfile.cs
using AutoMapper;
using TeacherStudentAPI.Api.DTOs.Teacher;
using TeacherStudentAPI.Api.Entities;


namespace TeacherStudentAPI.Api.Profiles;

public class TeacherProfile : Profile
{
    public TeacherProfile()
    {
        CreateMap<Teacher, TeacherDto>();
        CreateMap<CreateTeacherDto, Teacher>();
        CreateMap<UpdateTeacherDto, Teacher>();
    }
}
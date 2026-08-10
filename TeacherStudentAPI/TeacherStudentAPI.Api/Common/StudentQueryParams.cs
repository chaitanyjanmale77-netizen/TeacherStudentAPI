namespace TeacherStudentAPI.Api.Common;

public class StudentQueryParams : QueryParams
{
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }
}

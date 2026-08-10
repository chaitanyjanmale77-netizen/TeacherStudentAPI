public class Enrollment:BaseEntity
{
    public int CourseId{get;set;}
    public Course Course {get;set;}=null!;
    public int StudentId {get;set;}
    public Student Student{get;set;}=null!;
    public DateTime EnrollmentAt{get;set;}=DateTime.UtcNow;
}
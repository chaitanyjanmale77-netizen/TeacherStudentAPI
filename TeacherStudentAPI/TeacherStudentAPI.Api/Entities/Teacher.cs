public class Teacher:BaseEntity
{
    public string FirstName {get;set;} = string.Empty;

    public string LastName {get;set;} = string.Empty;

    public string Email {get;set;} = string.Empty;

    public string Subjects {get;set;} = string.Empty;
    public ICollection<Course> Cources= new List<Course>();
}
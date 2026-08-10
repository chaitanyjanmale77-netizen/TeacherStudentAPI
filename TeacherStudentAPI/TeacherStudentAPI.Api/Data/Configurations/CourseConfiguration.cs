using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeacherStudentAPI.Api.Entities;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.Property(x=>x.Title).IsRequired().HasMaxLength(100);
        builder.HasOne(x=>x.Teacher).WithMany(x=>x.Courses).HasForeignKey(x=>x.TeacherId).OnDelete(DeleteBehavior.Restrict);
    }
}
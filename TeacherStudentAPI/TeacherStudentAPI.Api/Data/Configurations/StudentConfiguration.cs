using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeacherStudentAPI.Api.Entities;

public class StudentConfigaration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.Property(t=>t.LastName).IsRequired().HasMaxLength(100);
        builder.Property(t=>t.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(t=>t.Email).IsRequired().HasMaxLength(200);
        builder.HasIndex(s => s.Email).IsUnique();
    }
}
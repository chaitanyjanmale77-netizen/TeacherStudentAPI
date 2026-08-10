using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeacherStudentAPI.Api.Entities;
public class TeacherConfigurations: IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.Property(t=>t.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(t=>t.LastName).IsRequired().HasMaxLength(100);
        builder.Property(t=>t.Subject).IsRequired().HasMaxLength(200);
        builder.Property(t=>t.Email).IsRequired().HasMaxLength(100);
        builder.HasIndex(t=>t.Email).IsUnique();
    }
}
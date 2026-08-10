using Microsoft.EntityFrameworkCore;

public class AppDbConext : DbContext
{
    public AppDbConext(DbContextOptions<AppDbConext> options) : base(options)
    {
        
    }
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Student> Students=>Set<Student>();
    public DbSet<Enrollment> Enrollments=>Set<Enrollment>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppContext).Assembly);
        modelBuilder.Entity<Teacher>().HasQueryFilter(x=>!x.IsDeleted);
        modelBuilder.Entity<Student>().HasQueryFilter(x=>!x.IsDeleted);
        modelBuilder.Entity<Course>().HasQueryFilter(x=>!x.IsDeleted);
        modelBuilder.Entity<Enrollment>().HasQueryFilter(x=>!x.IsDeleted);
    }
}
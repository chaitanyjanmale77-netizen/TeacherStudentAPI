

using Microsoft.EntityFrameworkCore;
using TeacherStudentAPI.Api.Data;
using TeacherStudentAPI.Api.Entities;

namespace TeacherStudentAPI.Api.Repositories;

public class CourseRepository : GenricRepository<Course>, ICourseRepository
{
    private readonly AppDbContext _context;

    public CourseRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Course?> GetWithTeacherAndEnrollmentsAsync(int id)
    {
        return await _context.Courses.Include(c => c.Teacher).Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}

using Microsoft.EntityFrameworkCore;
using TeacherStudentAPI.Api.Data;
using TeacherStudentAPI.Api.Entities;

namespace TeacherStudentAPI.Api.Repositories;

public class TeacherRepository : GenricRepository<Teacher>, ITeacherRepository
{
    private readonly AppDbContext _context;

    public TeacherRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Teacher?> GetByEmailAsync(string email)
    {
        return await _context.Teachers.FirstOrDefaultAsync(t => t.Email == email);
    }

    public async Task<Teacher?> GetWithCoursesAsync(int id)
    {
        return await _context.Teachers
            .Include(t => t.Courses)
            .FirstOrDefaultAsync(t => t.Id == id);
    }
}
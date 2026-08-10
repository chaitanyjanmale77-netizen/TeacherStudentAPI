using Microsoft.EntityFrameworkCore;
using TeacherStudentAPI.Api.Data;
using TeacherStudentAPI.Api.Entities;

public class StudentRepository : GenricRepository<Student>, IStudentRepository
{
    private readonly AppDbContext _context;
    public StudentRepository(AppDbContext context):base(context)
    {
        _context=context;    
    }

    public async Task<Student?> GetByEmailAsync(string Email)
    {
        return await _context.Students.FirstOrDefaultAsync(x=>x.Email==Email);
    }
     public async Task<Student?> GetWithEnrollmentsAsync(int id)
    {
        return await _context.Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
            .FirstOrDefaultAsync(s => s.Id == id);
    }
}
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TeacherStudentAPI.Api.Data;
using TeacherStudentAPI.Api.Specifications;
public class GenricRepository<T>:IGenricRepository<T> where T: class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbset;

    public GenricRepository(AppDbContext context)
    {
        _context=context;
        _dbset=_context.Set<T>();
    }
    public async Task<T?> GetIdByAsync(int id)
    {
        return await _dbset.FindAsync(id);
    }
    public async Task<IReadOnlyList<T>> GetAllByAsync()
    {
        return await _dbset.ToListAsync();
    }   
    public IQueryable<T> GetQueryable()
    {
        return _dbset.AsQueryable();
    }
    public async Task<T> AddAsync(T entity)
    {
        await _dbset.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }
    public async Task UpdateAsync(T entity)
    {
         _dbset.Update(entity);
         await _context.SaveChangesAsync();

    }

    public async Task DeleteAsync(T entity)
    {
        _dbset.Remove(entity);
        await _context.SaveChangesAsync();
    }

     public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbset.AnyAsync(predicate);
    }


public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> spec)
{
    return await SpecificationEvaluator<T>.GetQuery(_dbset.AsQueryable(), spec).ToListAsync();
}

public async Task<int> CountAsync(ISpecifications<T> spec)
{
    var query = _dbset.AsQueryable();
    if (spec.Criteria is not null)
        query = query.Where(spec.Criteria);

    return await query.CountAsync();
}
}
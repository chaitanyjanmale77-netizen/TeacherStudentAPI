using System.Linq.Expressions;

public interface IGenricRepository<T> where T: class
{
    Task<T?> GetIdByAsync(int id);

    Task<IReadOnlyList<T>> GetAllByAsync();

    IQueryable<T> GetQueryable();

    Task<T> AddAsync(T entity);

    Task UpdateAsync(T entity);

    Task DeleteAsync(T entity);

    Task<bool> ExistsAsync(Expression<Func<T,bool>> predicate); 

    Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> spec);
    Task<int> CountAsync(ISpecifications<T> spec);

}
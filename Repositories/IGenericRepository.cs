using System.Linq.Expressions;

namespace AspCoreFirstApp.Repositories;

// Generic data-access contract. It does not say which database stores T:
// a service asking for IGenericRepository<Movie> does not need to know
// that movies live in the catalogue database.
public interface IGenericRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(object id);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}

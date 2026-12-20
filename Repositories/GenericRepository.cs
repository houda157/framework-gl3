using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Repositories;

// Q1 fix: the repository receives the CONCRETE context (TContext) instead of
// the base type DbContext, which is not registered and would be ambiguous
// with two contexts (CatalogDbContext, RentalDbContext).
public class GenericRepository<T, TContext> : IGenericRepository<T>
    where T : class
    where TContext : DbContext
{
    protected readonly TContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(TContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public Task<List<T>> GetAllAsync() => _dbSet.ToListAsync();

    public async Task<T?> GetByIdAsync(object id) => await _dbSet.FindAsync(id);

    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => _dbSet.Where(predicate).ToListAsync();

    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

    public void Update(T entity) => _dbSet.Update(entity);

    public void Remove(T entity) => _dbSet.Remove(entity);

    public IQueryable<T> Query() => _dbSet;
}

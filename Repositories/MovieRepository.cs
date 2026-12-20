using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Repositories;

// Inherits the generic CRUD (GetAllAsync, AddAsync, ...) from GenericRepository.
public class MovieRepository : GenericRepository<Movie, CatalogDbContext>, IMovieRepository
{
    public MovieRepository(CatalogDbContext context) : base(context) { }

    public Task<List<Movie>> GetByGenreAsync(Guid genreId)
        => _dbSet.Where(m => m.GenreId == genreId).ToListAsync();

    // Eager loading: the Genre is loaded in the same SQL query (JOIN).
    public Task<List<Movie>> GetAvailableAsync()
        => _dbSet.Include(m => m.Genre)
                 .Where(m => m.IsAvailable)
                 .ToListAsync();
}

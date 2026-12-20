using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Repositories;

// Specific repository: the generic CRUD + queries that only make sense for movies.
public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<List<Movie>> GetByGenreAsync(Guid genreId);
    Task<List<Movie>> GetAvailableAsync();
}

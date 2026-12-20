using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

// Business layer: Controller -> Service -> Repository -> DbContext.
// The service never sees a DbContext, only the repository.
public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;

    public MovieService(IMovieRepository movies) => _movies = movies;

    // 1. Filter on the genre's name (navigation property -> SQL JOIN).
    public Task<List<Movie>> GetByGenreNameAsync(string genreName)
        => _movies.Query()
                  .Include(m => m.Genre)
                  .Where(m => m.Genre!.Name == genreName)
                  .OrderBy(m => m.Name)
                  .ToListAsync();

    // 2. OrderBy for the first criterion, ThenBy for the second.
    public Task<List<Movie>> GetAllSortedAsync()
        => _movies.Query()
                  .Include(m => m.Genre)
                  .OrderBy(m => m.Name)
                  .ThenBy(m => m.Genre!.Name)
                  .ToListAsync();

    // 3. Reuses the specific repository method (I.3).
    public Task<List<Movie>> GetByGenreIdAsync(Guid genreId)
        => _movies.GetByGenreAsync(genreId);

    // 4. Filter + sort + paging, all built on the IQueryable:
    //    one single SQL query, executed by ToListAsync().
    public Task<List<Movie>> GetAvailableByGenreAsync(Guid genreId, string? sortOrder, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 5;

        var query = _movies.Query()
                           .Include(m => m.Genre)
                           .Where(m => m.IsAvailable && m.GenreId == genreId);

        query = sortOrder == "name_desc"
            ? query.OrderByDescending(m => m.Name)
            : query.OrderBy(m => m.Name);

        return query.Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
    }
}

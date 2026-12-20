using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Genre> _genres;

    public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres)
    {
        _movies = movies;
        _genres = genres;
    }

    public Task<List<Movie>> GetByGenreNameAsync(string genreName)
        => _movies.Query()
                  .Include(m => m.Genre)
                  .Where(m => m.Genre!.Name == genreName)
                  .OrderBy(m => m.Name)
                  .ToListAsync();

    public Task<List<Movie>> GetAllSortedAsync()
        => _movies.Query()
                  .Include(m => m.Genre)
                  .OrderBy(m => m.Name)
                  .ThenBy(m => m.Genre!.Name)
                  .ToListAsync();

    public Task<List<Movie>> GetByGenreIdAsync(Guid genreId)
        => _movies.GetByGenreAsync(genreId);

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

        var paged = query.Skip((page - 1) * pageSize).Take(pageSize);
        Console.WriteLine("--- Requete 4 (pagination en SQL) ---\n" + paged.ToQueryString());
        return paged.ToListAsync();
    }

    public async Task<List<Movie>> GetAvailableByGenreTooEarlyAsync(Guid genreId, string? sortOrder, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 5;

        var query = _movies.Query()
                           .Include(m => m.Genre)
                           .Where(m => m.IsAvailable && m.GenreId == genreId);

        Console.WriteLine("--- Requete 4 avec ToList() trop tot ---\n" + query.ToQueryString());
        var all = await query.ToListAsync();

        var sorted = sortOrder == "name_desc"
            ? all.OrderByDescending(m => m.Name)
            : all.OrderBy(m => m.Name);

        return sorted.Skip((page - 1) * pageSize).Take(pageSize).ToList();
    }

    public Task<List<MovieListItemVm>> GetMovieListAsync()
        => _movies.Query()
                  .OrderBy(m => m.Name)
                  .Select(m => new MovieListItemVm
                  {
                      Name = m.Name,
                      GenreName = m.Genre!.Name,
                      IsAvailable = m.IsAvailable
                  })
                  .ToListAsync();

    public async Task<List<GenreMovieCountVm>> GetMovieCountByGenreAsync()
    {
        var counts = await _movies.Query()
                                  .GroupBy(m => m.GenreId)
                                  .Select(g => new { GenreId = g.Key, Count = g.Count() })
                                  .ToDictionaryAsync(x => x.GenreId, x => x.Count);

        var genres = await _genres.Query().ToListAsync();

        return genres.Select(g => new GenreMovieCountVm
                     {
                         GenreName = g.Name,
                         MovieCount = counts.GetValueOrDefault(g.Id)
                     })
                     .OrderByDescending(x => x.MovieCount)
                     .ThenBy(x => x.GenreName)
                     .ToList();
    }

    public Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
    {
        var query = _movies.Query().Include(m => m.Genre).AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(k));
        }
        if (genreId.HasValue)
            query = query.Where(m => m.GenreId == genreId.Value);
        if (onlyAvailable)
            query = query.Where(m => m.IsAvailable);

        return query.OrderBy(m => m.Name).ToListAsync();
    }

    public async Task<bool> CanDeleteGenreAsync(Guid genreId)
    {
        if (!await _genres.Query().AnyAsync(g => g.Id == genreId))
            return false;

        return await _movies.Query().AllAsync(m => m.GenreId != genreId);
    }
}

using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Services;

public interface IMovieService
{
    // 1. Movies of a genre chosen by the user (by its name).
    Task<List<Movie>> GetByGenreNameAsync(string genreName);

    // 2. All movies sorted by name, then by genre.
    Task<List<Movie>> GetAllSortedAsync();

    // 3. Movies by GenreId.
    Task<List<Movie>> GetByGenreIdAsync(Guid genreId);

    // 4. Available movies of a genre, sorted and paginated.
    Task<List<Movie>> GetAvailableByGenreAsync(Guid genreId, string? sortOrder, int page, int pageSize);
}

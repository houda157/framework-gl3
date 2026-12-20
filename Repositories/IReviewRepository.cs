using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Repositories;

// Q3: reviews are stored in MongoDB, not with EF Core.
// This interface does NOT inherit IGenericRepository<Review>.
public interface IReviewRepository
{
    Task<List<Review>> GetByMovieAsync(int movieId);
    Task AddAsync(Review review);
    Task<(double Average, int Count)> GetAverageAsync(int movieId);
}

using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AspCoreFirstApp.Repositories;

// MongoDB access (moved from Data/ReviewService.cs). Each method writes
// directly to MongoDB: no DbContext, no change tracking, no SaveChanges.
public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewRepository(IMongoClient client, IOptions<MongoSettings> options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        _reviews = db.GetCollection<Review>("reviews");
    }

    // All reviews of one movie, newest first.
    public Task<List<Review>> GetByMovieAsync(int movieId)
        => _reviews.Find(r => r.MovieId == movieId)
                   .SortByDescending(r => r.CreatedAt)
                   .ToListAsync();

    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);

    // Average rating computed by MongoDB (aggregation), not in memory.
    public async Task<(double Average, int Count)> GetAverageAsync(int movieId)
    {
        var result = await _reviews.Aggregate()
            .Match(r => r.MovieId == movieId)
            .Group(r => r.MovieId, g => new { Avg = g.Average(x => x.Rating), Count = g.Count() })
            .FirstOrDefaultAsync();
        return result == null ? (0, 0) : (result.Avg, result.Count);
    }
}

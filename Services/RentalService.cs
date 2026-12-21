using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public record RentResult(bool Success, string? Error = null);

public class RentalService : IRentalService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Rental> _rentals;
    private readonly IGenericRepository<Customer> _customers;
    private readonly IUnitOfWork _unitOfWork;

    public RentalService(IMovieRepository movies, IGenericRepository<Rental> rentals,
        IGenericRepository<Customer> customers, IUnitOfWork unitOfWork)
    {
        _movies = movies;
        _rentals = rentals;
        _customers = customers;
        _unitOfWork = unitOfWork;
    }

    public async Task<RentResult> RentAsync(int movieId, int customerId)
    {
        var movie = await _movies.GetByIdAsync(movieId);
        if (movie == null)
            return new RentResult(false, "Ce film n'existe pas.");
        if (!movie.IsAvailable)
            return new RentResult(false, "Ce film n'est plus disponible.");

        await _rentals.AddAsync(new Rental
        {
            MovieId = movieId,
            CustomerId = customerId,
            RentedAt = DateTime.UtcNow
        });
        movie.IsAvailable = false;

        try
        {
            await _unitOfWork.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new RentResult(false, "Ce film vient d'être loué par un autre client.");
        }
        return new RentResult(true);
    }

    public Task<List<Rental>> GetLastRentalsAsync(int customerId, int n)
        => _rentals.Query()
                   .Where(r => r.CustomerId == customerId)
                   .OrderByDescending(r => r.RentedAt)
                   .Take(n)
                   .ToListAsync();

    public async Task<List<MovieRentalCountVm>> GetMostRentedMoviesAsync(int top)
    {
        var counts = await _rentals.Query()
                                   .GroupBy(r => r.MovieId)
                                   .Select(g => new { MovieId = g.Key, Count = g.Count() })
                                   .OrderByDescending(x => x.Count)
                                   .Take(top)
                                   .ToListAsync();

        var ids = counts.Select(c => c.MovieId).ToList();
        var titles = await _movies.Query()
                                  .Where(m => ids.Contains(m.Id))
                                  .ToDictionaryAsync(m => m.Id, m => m.Name);

        return counts.Select(c => new MovieRentalCountVm
                     {
                         Title = titles.GetValueOrDefault(c.MovieId, "(film supprimé)"),
                         RentalCount = c.Count
                     })
                     .ToList();
    }

    public async Task<List<Movie>> GetNeverRentedMoviesAsync()
    {
        var rentedIds = await _rentals.Query()
                                      .Select(r => r.MovieId)
                                      .Distinct()
                                      .ToListAsync();

        return await _movies.Query()
                            .Include(m => m.Genre)
                            .Where(m => !rentedIds.Contains(m.Id))
                            .OrderBy(m => m.Name)
                            .ToListAsync();
    }

    public async Task<double> GetAverageRentalsPerCustomerAsync()
    {
        if (!await _customers.Query().AnyAsync())
            return 0;

        return await _customers.Query().AverageAsync(c => (double)c.Rentals.Count());
    }

    public async Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId)
    {
        var rentals = await _rentals.Query()
                                    .Where(r => r.CustomerId == customerId)
                                    .OrderByDescending(r => r.RentedAt)
                                    .ToListAsync();

        var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();

        var titles = await _movies.Query()
                                  .Where(m => movieIds.Contains(m.Id))
                                  .ToDictionaryAsync(m => m.Id, m => m.Name);

        return rentals.Select(r => new RentalHistoryItemVm
                      {
                          Id = r.Id,
                          Title = titles.GetValueOrDefault(r.MovieId, "(film supprimé)"),
                          RentedAt = r.RentedAt
                      })
                      .ToList();
    }

    public async Task<RentalDetailsVm?> GetRentalDetailsAsync(int rentalId, int customerId)
    {
        var rental = await _rentals.Query()
                                   .Include(r => r.Customer)
                                   .FirstOrDefaultAsync(r => r.Id == rentalId && r.CustomerId == customerId);
        if (rental == null)
            return null;

        var title = await _movies.Query()
                                 .Where(m => m.Id == rental.MovieId)
                                 .Select(m => m.Name)
                                 .FirstOrDefaultAsync();

        return new RentalDetailsVm
        {
            Id = rental.Id,
            Title = title ?? "(film supprimé)",
            RentedAt = rental.RentedAt,
            CustomerName = rental.Customer?.Name ?? "",
            CustomerEmail = rental.Customer?.Email
        };
    }
}

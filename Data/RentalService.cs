using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Data;

public record RentResult(bool Success, string? Error = null);

// Touches two databases: no distributed transaction, so the order of the
// steps and a compensation make the operation safe.
public class RentalService
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rental;

    public RentalService(ApplicationDbContext catalog, RentalDbContext rental)
    {
        _catalog = catalog;
        _rental = rental;
    }

    public async Task<RentResult> RentAsync(int movieId, int customerId)
    {
        var claimed = await _catalog.Movies
            .Where(m => m.Id == movieId && m.IsAvailable)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsAvailable, false));
        if (claimed == 0)
            return new RentResult(false, "Ce film n'est plus disponible.");

        _rental.Rentals.Add(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            });
            await _rental.SaveChangesAsync();
            return new RentResult(true);
        
    }
}

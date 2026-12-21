using AspCoreFirstApp.Models;
using AspCoreFirstApp.ViewModels;

namespace AspCoreFirstApp.Services;

public interface IRentalService
{
    Task<RentResult> RentAsync(int movieId, int customerId);

    Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);
    Task<List<MovieRentalCountVm>> GetMostRentedMoviesAsync(int top);
    Task<List<Movie>> GetNeverRentedMoviesAsync();
    Task<double> GetAverageRentalsPerCustomerAsync();

    Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId);
    Task<RentalDetailsVm?> GetRentalDetailsAsync(int rentalId, int customerId);
}

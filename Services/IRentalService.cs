using AspCoreFirstApp.Models;
using AspCoreFirstApp.Models.ViewModels;

namespace AspCoreFirstApp.Services;

public interface IRentalService
{
    Task<(bool Success, string? Error)> RentMovieAsync(int movieId, int customerId);
    Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId);
    Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);
    Task<double> GetAverageRentalsPerCustomerAsync();
}

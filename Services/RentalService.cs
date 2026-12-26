using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Models.ViewModels;
using AspCoreFirstApp.Repositories;

namespace AspCoreFirstApp.Services
{
    public class RentalService : IRentalService
    {
        private readonly IGenericRepository<Movie> _movies;
        private readonly IGenericRepository<Customer> _customers;
        private readonly IGenericRepository<Rental> _rentals;

        public RentalService(IGenericRepository<Movie> movies,
            IGenericRepository<Customer> customers, IGenericRepository<Rental> rentals)
        {
            _movies = movies;
            _customers = customers;
            _rentals = rentals;
        }

        public async Task<(bool Success, string? Error)> RentMovieAsync(int movieId, int customerId)
        {
            var movie = await _movies.GetByIdAsync(movieId);
            if (movie == null) return (false, "Film introuvable.");
            if (!movie.IsAvailable) return (false, "Ce film est déjà loué.");

            var customer = await _customers.GetByIdAsync(customerId);
            if (customer == null) return (false, "Client introuvable.");

            // Étape 1 : Base Catalogue
            movie.IsAvailable = false;
            await _movies.SaveChangesAsync();

            try
            {
                // Étape 2 : Base Location
                await _rentals.AddAsync(new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.UtcNow
                });
                await _rentals.SaveChangesAsync();
                return (true, null);
            }
            catch (Exception ex)
            {
                // Compensation en cas d'échec sur la 2e base
                movie.IsAvailable = true;
                await _movies.SaveChangesAsync();
                return (false, $"Échec de la location (compensation effectuée) : {ex.Message}");
            }
        }

        // I.6 : 2 requêtes en tout, pas de N+1
        public async Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId)
        {
            var rentals = await _rentals.Query().AsNoTracking()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .ToListAsync();

            var ids = rentals.Select(r => r.MovieId).Distinct().ToList();
            var titles = await _movies.Query()
                .Where(m => ids.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, m => m.Name);

            return rentals
                .Select(r => new RentalHistoryItemVm(titles.GetValueOrDefault(r.MovieId, "Film supprimé"), r.RentedAt))
                .ToList();
        }

        // 9
        public Task<List<Rental>> GetLastRentalsAsync(int customerId, int n)
            => _rentals.Query().AsNoTracking()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .Take(n)
                .ToListAsync();

        // 12 : les clients sans location comptent pour 0
        public async Task<double> GetAverageRentalsPerCustomerAsync()
            => await _customers.Query()
                .Select(c => (double?)c.Rentals.Count())
                .AverageAsync() ?? 0;
    }
}
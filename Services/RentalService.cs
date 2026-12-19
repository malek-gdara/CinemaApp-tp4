using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Services
{
    public class RentalService
    {
        private readonly ApplicationDbContext _catalogDb;
        private readonly RentalDbContext _rentalDb;

        public RentalService(ApplicationDbContext catalogDb, RentalDbContext rentalDb)
        {
            _catalogDb = catalogDb;
            _rentalDb = rentalDb;
        }

        public async Task<(bool Success, string? Error)> RentMovieAsync(int movieId, int customerId)
        {
            var movie = await _catalogDb.Movies.FindAsync(movieId);
            if (movie == null) return (false, "Film introuvable.");
            if (!movie.IsAvailable) return (false, "Ce film est déjà loué.");

            var customer = await _rentalDb.Customers.FindAsync(customerId);
            if (customer == null) return (false, "Client introuvable.");

            // Étape 1 : Base Catalogue
            movie.IsAvailable = false;
            await _catalogDb.SaveChangesAsync();

            try
            {
                // Étape 2 : Base Location
                _rentalDb.Rentals.Add(new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.UtcNow
                });
                await _rentalDb.SaveChangesAsync();
                return (true, null);
            }
            catch (Exception ex)
            {
                // Compensation en cas d'échec sur la 2e base
                movie.IsAvailable = true;
                await _catalogDb.SaveChangesAsync();
                return (false, $"Échec de la location (compensation effectuée) : {ex.Message}");
            }
        }
    }
}
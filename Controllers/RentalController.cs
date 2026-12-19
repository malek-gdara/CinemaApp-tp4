using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers
{
    public class RentalController : Controller
    {
        private readonly ApplicationDbContext _catalogDb;
        private readonly RentalDbContext _rentalDb;

        public RentalController(ApplicationDbContext catalogDb, RentalDbContext rentalDb)
        {
            _catalogDb = catalogDb;
            _rentalDb = rentalDb;
        }

        [HttpPost]
        public async Task<IActionResult> RentMovie(int movieId, int customerId)
        {
            var movie = await _catalogDb.Movies.FindAsync(movieId);
            if (movie == null || !movie.IsAvailable) return BadRequest("Film indisponible.");

            // 1. Mise à jour dans CinemaDb
            movie.IsAvailable = false;
            await _catalogDb.SaveChangesAsync();

            // 2. Création de la location dans RentalDb
            _rentalDb.Rentals.Add(new Rental { MovieId = movieId, CustomerId = customerId });
            await _rentalDb.SaveChangesAsync();

            return Ok("Location enregistrée !");
        }
    }
}
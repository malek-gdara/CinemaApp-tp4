using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;

namespace AspCoreFirstApp.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly IRentalService _rentalService;
        private readonly IUserCustomerService _userCustomerService;
        private readonly UserManager<ApplicationUser> _userManager;

        public RentalController(
            IRentalService rentalService,
            IUserCustomerService userCustomerService,
            UserManager<ApplicationUser> userManager)
        {
            _rentalService = rentalService;
            _userCustomerService = userCustomerService;
            _userManager = userManager;
        }

        // Le client vient TOUJOURS de l'utilisateur connecté, jamais de la requête
        private async Task<int?> GetCurrentCustomerIdAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return null;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            // Création paresseuse du Customer si elle a échoué à l'inscription
            return await _userCustomerService.EnsureCustomerAsync(user);
        }

        [HttpPost("/Rental/Louer/{movieId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Louer(int movieId)
        {
            var customerId = await GetCurrentCustomerIdAsync();
            if (customerId == null) return Challenge();

            var (success, error) = await _rentalService.RentMovieAsync(movieId, customerId.Value);
            if (!success)
            {
                TempData["Error"] = error;
                return RedirectToAction("Details", "Movie", new { id = movieId });
            }

            return RedirectToAction(nameof(MesLocations));
        }

        public async Task<IActionResult> MesLocations()
        {
            var customerId = await GetCurrentCustomerIdAsync();
            if (customerId == null) return Challenge();

            return View(await _rentalService.GetCustomerRentalsAsync(customerId.Value));
        }

        public async Task<IActionResult> Details(int id)
        {
            var customerId = await GetCurrentCustomerIdAsync();
            if (customerId == null) return Challenge();

            var rental = await _rentalService.GetRentalDetailsAsync(id, customerId.Value);
            // 404 et non 403 : on ne révèle pas que la location existe
            if (rental == null) return NotFound();

            return View(rental);
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Models.ViewModels;
using AspCoreFirstApp.Services;


namespace AspCoreFirstApp.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IGenreService _genreService;
        private readonly ICustomerService _customerService;
        private readonly IRentalService _rentalService;
        private readonly ReviewService _reviewService;

        public MovieController(
            IMovieService movieService,
            IGenreService genreService,
            ICustomerService customerService,
            IRentalService rentalService,
            ReviewService reviewService)
        {
            _movieService = movieService;
            _genreService = genreService;
            _customerService = customerService;
            _rentalService = rentalService;
            _reviewService = reviewService;
        }

        // 1. INDEX : Liste + Tri dynamique + Pagination
        [AllowAnonymous]
        public async Task<IActionResult> Index(string sortOrder = "name_asc", int page = 1, int pageSize = 5)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParam = sortOrder == "name_asc" ? "name_desc" : "name_asc";
            ViewBag.GenreSortParam = sortOrder == "genre_asc" ? "genre_desc" : "genre_asc";

            var result = await _movieService.GetPagedAsync(sortOrder, page, pageSize);

            ViewBag.CurrentPage = result.Page;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.PageSize = pageSize;

            return View(result.Movies);
        }

        // Films disponibles d'un genre (requête n°4, SQL affiché dans la console)
        [AllowAnonymous]
        public async Task<IActionResult> Disponibles(Guid genreId, int page = 1, int pageSize = 5)
        {
            var movies = await _movieService.GetAvailableByGenreAsync(genreId, page, pageSize);
            ViewBag.CurrentPage = 1;
            ViewBag.TotalPages = 1;
            ViewBag.PageSize = pageSize;
            return View(nameof(Index), movies);
        }

        // 2. DETAILS : Film + Clients + Avis & Moyenne (MongoDB)
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _movieService.GetDetailsAsync(id.Value);
            if (movie == null) return NotFound();

            var customers = await _customerService.GetAllAsync();
            var vm = new MovieDetailsViewModel
            {
                Movie = movie,
                Reviews = await _reviewService.GetReviewsByMovieIdAsync(movie.Id),
                AverageRating = await _reviewService.GetAverageRatingAsync(movie.Id),
                Customers = customers
                    .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
                    .ToList()
            };

            return View(vm);
        }

        // POST: /Movie/Rent (Location sur 2 bases via RentalService)
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int movieId, int customerId)
        {
            var (success, error) = await _rentalService.RentMovieAsync(movieId, customerId);
            if (!success)
            {
                TempData["Error"] = error;
            }
            return RedirectToAction(nameof(Details), new { id = movieId });
        }

        // POST: /Movie/AddReview (Ajout d'un avis dans MongoDB)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int movieId, string author, int rating, string? comment, string? tags, bool isSpoiler, string? language)
        {
            var review = new Review
            {
                MovieId = movieId,
                Author = string.IsNullOrWhiteSpace(author) ? "Anonyme" : author,
                Rating = Math.Clamp(rating, 1, 5),
                Comment = comment,
                Tags = string.IsNullOrWhiteSpace(tags)
                    ? new List<string>()
                    : tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
                IsSpoiler = isSpoiler,
                Language = string.IsNullOrWhiteSpace(language) ? null : language
            };

            await _reviewService.AddReviewAsync(review);
            return RedirectToAction(nameof(Details), new { id = movieId });
        }

        private async Task LoadGenresAsync(Guid? selected = null)
            => ViewBag.Genres = new SelectList(await _genreService.GetAllAsync(), "Id", "Name", selected);

        // 3. CREATE (GET)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await LoadGenresAsync();
            return View();
        }

        // 4. CREATE (POST)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (!ModelState.IsValid)
            {
                await LoadGenresAsync(movie.GenreId);
                return View(movie);
            }

            await _movieService.CreateAsync(movie);
            return RedirectToAction(nameof(Index));
        }

        // 5. EDIT (GET)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _movieService.GetDetailsAsync(id.Value);
            if (movie == null) return NotFound();

            await LoadGenresAsync(movie.GenreId);
            return View(movie);
        }

        // 6. EDIT (POST)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
        {
            if (id != movie.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadGenresAsync(movie.GenreId);
                return View(movie);
            }

            await _movieService.UpdateAsync(movie);
            return RedirectToAction(nameof(Index));
        }

        // 7. DELETE (GET) : Page de confirmation
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _movieService.GetDetailsAsync(id.Value);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // 8. DELETE (POST) : Suppression effective
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _movieService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

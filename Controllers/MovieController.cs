using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Models.ViewModels;
using AspCoreFirstApp.Services;


namespace AspCoreFirstApp.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly RentalDbContext _rentalDb;
        private readonly RentalService _rentalService;
        private readonly ReviewService _reviewService;
        

        // Injection des 2 DbContext et des 2 Services
        public MovieController(
            ApplicationDbContext db,
            RentalDbContext rentalDb,
            RentalService rentalService,
            ReviewService reviewService)
        {
            _db = db;
            _rentalDb = rentalDb;
            _rentalService = rentalService;
            _reviewService = reviewService;
          
        }

        // 1. INDEX : Liste + Include + Tri dynamique + Pagination
        [AllowAnonymous]
        public async Task<IActionResult> Index(string sortOrder = "name_asc", int page = 1, int pageSize = 5)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParam = sortOrder == "name_asc" ? "name_desc" : "name_asc";
            ViewBag.GenreSortParam = sortOrder == "genre_asc" ? "genre_desc" : "genre_asc";

            var query = _db.Movies
                .Include(m => m.Genre)
                .AsNoTracking()
                .AsQueryable();

            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(m => m.Name),
                "genre_asc" => query.OrderBy(m => m.Genre!.Name),
                "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
                _ => query.OrderBy(m => m.Name)
            };

            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            page = Math.Max(1, Math.Min(page, Math.Max(1, totalPages)));

            var movies = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;

            return View(movies);
        }

        // 2. DETAILS : Film (SQL) + Clients (RentalDb) + Avis & Moyenne (MongoDB)
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _db.Movies
                .Include(m => m.Genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            var vm = new MovieDetailsViewModel
            {
                Movie = movie,
                Reviews = await _reviewService.GetReviewsByMovieIdAsync(movie.Id),
                AverageRating = await _reviewService.GetAverageRatingAsync(movie.Id),
                Customers = await _rentalDb.Customers
                    .AsNoTracking()
                    .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
                    .ToListAsync()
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

        // 3. CREATE (GET)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Genres = new SelectList(_db.Genres.AsNoTracking(), "Id", "Name");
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
                ViewBag.Genres = new SelectList(_db.Genres.AsNoTracking(), "Id", "Name", movie.GenreId);
                return View(movie);
            }

            movie.IsAvailable = true; // Positionné à true à la création
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // 5. EDIT (GET)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _db.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            ViewBag.Genres = new SelectList(_db.Genres.AsNoTracking(), "Id", "Name", movie.GenreId);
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
                ViewBag.Genres = new SelectList(_db.Genres.AsNoTracking(), "Id", "Name", movie.GenreId);
                return View(movie);
            }

            _db.Update(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // 7. DELETE (GET) : Page de confirmation
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _db.Movies
                .Include(m => m.Genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();
            return View(movie);
        }

        // 8. DELETE (POST) : Suppression effective
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie != null)
            {
                _db.Movies.Remove(movie);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
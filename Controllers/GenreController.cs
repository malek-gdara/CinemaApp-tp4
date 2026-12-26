using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;

namespace AspCoreFirstApp.Controllers
{
    public class GenreController : Controller
    {
        private readonly IGenreService _genreService;

        public GenreController(IGenreService genreService) => _genreService = genreService;

        [AllowAnonymous]
        public async Task<IActionResult> Index()
            => View(await _genreService.GetAllAsync());

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid) return View(genre);

            await _genreService.CreateAsync(genre);
            return RedirectToAction(nameof(Index));
        }
    }
}

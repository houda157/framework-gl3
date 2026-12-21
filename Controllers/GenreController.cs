using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp.Controllers
{
    public class GenreController : Controller
    {
        private readonly IGenericRepository<Genre> _genres;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMovieService _movieService;

        // No DbContext here anymore: reading through the repository (Q1),
        // saving through the Unit of Work (Q2).
        public GenreController(IGenericRepository<Genre> genres, IUnitOfWork unitOfWork, IMovieService movieService)
        {
            _genres = genres;
            _unitOfWork = unitOfWork;
            _movieService = movieService;
        }

        public async Task<IActionResult> Index()
            => View(await _genres.GetAllAsync());   // read through the generic repository

        public async Task<IActionResult> AvailableMovies(Guid id, string? sortOrder, int page = 1, int pageSize = 5, bool tooEarly = false)
        {
            var movies = tooEarly
                ? await _movieService.GetAvailableByGenreTooEarlyAsync(id, sortOrder, page, pageSize)
                : await _movieService.GetAvailableByGenreAsync(id, sortOrder, page, pageSize);

            ViewData["GenreId"] = id;
            ViewData["SortOrder"] = sortOrder;
            ViewData["Page"] = page < 1 ? 1 : page;
            ViewData["PageSize"] = pageSize;
            ViewData["TooEarly"] = tooEarly;
            return View(movies);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid) return View(genre);
            await _genres.AddAsync(genre);        // in memory only
            await _unitOfWork.SaveChangesAsync(); // written to the database here
            return RedirectToAction(nameof(Index));
        }
    }
}

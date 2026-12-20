using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Controllers
{
    public class ReviewController : Controller
    {
        private readonly CatalogDbContext _db;
        private readonly IReviewRepository _reviews;

        public ReviewController(CatalogDbContext db, IReviewRepository reviews)
        {
            _db = db;
            _reviews = reviews;
        }

        // GET: Review?movieId=3
        public async Task<IActionResult> Index(int movieId)
        {
            var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == movieId);
            if (movie == null) return NotFound();
            ViewBag.Movie = movie;
            return View(await _reviews.GetByMovieAsync(movieId));
        }

        public async Task<IActionResult> Create(int movieId)
        {
            var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == movieId);
            if (movie == null) return NotFound();
            ViewBag.Movie = movie;
            return View(new Review { MovieId = movieId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MovieId,Rating,Comment")] Review review, string? tags)
        {
            var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == review.MovieId);
            if (movie == null) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewBag.Movie = movie;
                ViewBag.Tags = tags;
                return View(review);
            }
            review.Tags = (tags ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
            await _reviews.AddAsync(review);
            return RedirectToAction(nameof(Index), new { movieId = review.MovieId });
        }
    }
}

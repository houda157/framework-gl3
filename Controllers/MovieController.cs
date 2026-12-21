using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.Services;
using AspCoreFirstApp.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace AspCoreFirstApp.Controllers
{
    public class MovieController : Controller
    {
        private readonly CatalogDbContext _db;
        private readonly RentalDbContext _rentalDb;
        private readonly IRentalService _rentals;
        private readonly IReviewRepository _reviews;

        public MovieController(CatalogDbContext db, RentalDbContext rentalDb,
            IRentalService rentals, IReviewRepository reviews)
        {
            _db = db;
            _rentalDb = rentalDb;
            _rentals = rentals;
            _reviews = reviews;
        }

        // GET: Movie?sortOrder=name_desc&page=2&pageSize=5
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
        {
            if (pageSize < 1) pageSize = 5;
            if (page < 1) page = 1;

            var query = _db.Movies.AsNoTracking().Include(m => m.Genre).AsQueryable();
            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(m => m.Name),
                "genre" => query.OrderBy(m => m.Genre!.Name),
                "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
                _ => query.OrderBy(m => m.Name)
            };

            var total = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
            if (page > totalPages) page = totalPages;

            var movies = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewData["SortOrder"] = sortOrder;
            ViewData["NameSort"] = sortOrder == null || sortOrder == "name" ? "name_desc" : "name";
            ViewData["GenreSort"] = sortOrder == "genre" ? "genre_desc" : "genre";
            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;
            return View(movies);
        }

        [AllowAnonymous]
        [Route("Movie/released/{year:int:range(1900,2100)}/{month:int:range(1,12)}")]
        public IActionResult ByRelease(int month, int year)
        {
            return Content($"Movies released in {month:00}/{year}");
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _db.Movies.AsNoTracking().Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            var viewModel = new MovieDetailsViewModel()
            {
                Movie = movie,
                Customers = await _rentalDb.Customers.AsNoTracking().OrderBy(c => c.Name).ToListAsync()
            };

            // Reviews live in MongoDB: a MongoDB failure must not break the page.
           
                viewModel.Reviews = await _reviews.GetByMovieAsync(id);
                var (average, count) = await _reviews.GetAverageAsync(id);
                viewModel.AverageRating = average;
                viewModel.ReviewCount = count;
            
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int id,
             Review review, string? tags)
        {
            if (!await _db.Movies.AnyAsync(m => m.Id == id)) return NotFound();
            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = string.Join(" ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction(nameof(Details), new { id });
            }

            review.MovieId = id;
            review.Language = string.IsNullOrWhiteSpace(review.Language) ? null : review.Language.Trim();
            review.Spoiler = review.Spoiler == true ? true : null; // only stored when ticked
            review.Tags = (tags ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
            try
            {
                await _reviews.AddAsync(review);
                TempData["ReviewSuccess"] = "Merci pour votre avis.";
            }
            catch (Exception)
            {
                TempData["ReviewError"] = "Impossible d'enregistrer l'avis pour le moment.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int id, int customerId)
        {
            var result = await _rentals.RentAsync(id, customerId);
            if (result.Success)
                TempData["RentSuccess"] = "Film loué avec succès.";
            else
                TempData["RentError"] = result.Error;
            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task LoadGenresAsync(Guid? selected = null)
            => ViewBag.GenreId = new SelectList(
                await _db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync(),
                "Id", "Name", selected);

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await LoadGenresAsync();
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (!ModelState.IsValid)
            {
                return View(movie);
            }
            movie.IsAvailable = true;
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            await LoadGenresAsync(movie.GenreId);
            return View(movie);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,  Movie movie)
        {
            if (id != movie.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                
                return View(movie);
            }
            var existing = await _db.Movies.FindAsync(id);
            if (existing == null) return NotFound();
            existing.Name = movie.Name;
            existing.GenreId = movie.GenreId;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _db.Movies.AsNoTracking().Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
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

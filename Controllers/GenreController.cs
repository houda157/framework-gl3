using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Controllers
{
    public class GenreController : Controller
    {
        private readonly CatalogDbContext _db;
        private readonly IGenericRepository<Genre> _genres;

        // Q1: IGenericRepository<Genre> now resolves to GenericRepository<Genre, CatalogDbContext>.
        public GenreController(CatalogDbContext db, IGenericRepository<Genre> genres)
        {
            _db = db;
            _genres = genres;
        }

        public async Task<IActionResult> Index()
            => View(await _genres.GetAllAsync());   // read through the generic repository

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid) return View(genre);
            _db.Genres.Add(genre);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

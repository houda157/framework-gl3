using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp.Controllers
{
    public class GenreController : Controller
    {
        private readonly IGenericRepository<Genre> _genres;
        private readonly IUnitOfWork _unitOfWork;

        // No DbContext here anymore: reading through the repository (Q1),
        // saving through the Unit of Work (Q2).
        public GenreController(IGenericRepository<Genre> genres, IUnitOfWork unitOfWork)
        {
            _genres = genres;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
            => View(await _genres.GetAllAsync());   // read through the generic repository

        public IActionResult Create() => View();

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

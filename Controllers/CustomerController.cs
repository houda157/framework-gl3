using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Models.ViewModel;
using AspCoreFirstApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Controllers
{
    public class CustomerController : Controller
    {
        private readonly RentalDbContext _db;
        private readonly IRentalService _rentalService;

        public CustomerController(RentalDbContext db, IRentalService rentalService)
        {
            _db = db;
            _rentalService = rentalService;
        }

        // GET: Customer              -> Select to a ViewModel (useful columns only)
        // GET: Customer?mode=include -> Include (loads whole entities)
        public async Task<IActionResult> Index(string? mode)
        {
            List<CustomerListItem> items;

            if (mode == "include")
            {
                var query = _db.Customers
                    .AsNoTracking()
                    .Include(c => c.MembershipType)
                    .OrderBy(c => c.Name);
                Console.WriteLine("--- Include ---\n" + query.ToQueryString());

                items = (await query.ToListAsync())
                    .Select(c => new CustomerListItem
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Email = c.Email,
                        MembershipName = c.MembershipType?.Name,
                        DiscountPercent = c.MembershipType?.DiscountPercent ?? 0
                    }).ToList();
            }
            else
            {
                var query = _db.Customers
                    .AsNoTracking()
                    .OrderBy(c => c.Name)
                    .Select(c => new CustomerListItem
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Email = c.Email,
                        MembershipName = c.MembershipType!.Name,
                        DiscountPercent = c.MembershipType.DiscountPercent
                    });
                Console.WriteLine("--- Select ---\n" + query.ToQueryString());

                items = await query.ToListAsync();
            }

            ViewData["Mode"] = mode == "include" ? "include" : "select";
            return View(items);
        }

        public async Task<IActionResult> History(int id)
        {
            ViewData["CustomerId"] = id;
            return View(await _rentalService.GetRentalHistoryAsync(id));
        }

        public IActionResult Create()
        {
            LoadMemberships();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,Email,MembershipTypeId")] Customer c)
        {
            if (!ModelState.IsValid)
            {
                LoadMemberships();
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(c);
            }
            _db.Customers.Add(c);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private void LoadMemberships()
        {
            ViewBag.Memberships = _db.MembershipTypes
                .AsNoTracking()
                .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
                .ToList();
        }
    }
}

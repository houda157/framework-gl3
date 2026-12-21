using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using AspCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly IRentalService _rentals;
    private readonly ICustomerAccountService _customerAccounts;
    private readonly UserManager<ApplicationUser> _userManager;

    public RentalController(IRentalService rentals, ICustomerAccountService customerAccounts,
        UserManager<ApplicationUser> userManager)
    {
        _rentals = rentals;
        _customerAccounts = customerAccounts;
        _userManager = userManager;
    }

    [HttpPost("Rental/Louer/{movieId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var userId = _userManager.GetUserId(User);
        var user = userId == null ? null : await _userManager.FindByIdAsync(userId);
        if (user == null)
            return Challenge();

        var customerId = await _customerAccounts.EnsureCustomerAsync(user);
        var result = await _rentals.RentAsync(movieId, customerId);

        if (!result.Success)
        {
            TempData["RentError"] = result.Error;
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }

        TempData["RentSuccess"] = "Film loué avec succès.";
        return RedirectToAction(nameof(MesLocations));
    }

    public async Task<IActionResult> MesLocations()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.CustomerId is not int customerId)
            return View(new List<RentalHistoryItemVm>());

        return View(await _rentals.GetRentalHistoryAsync(customerId));
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.CustomerId is not int customerId)
            return NotFound();

        var rental = await _rentals.GetRentalDetailsAsync(id, customerId);
        if (rental == null)
            return NotFound();

        return View(rental);
    }
}

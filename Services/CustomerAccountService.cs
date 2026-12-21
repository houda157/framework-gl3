using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using Microsoft.AspNetCore.Identity;

namespace AspCoreFirstApp.Services;

public class CustomerAccountService : ICustomerAccountService
{
    private const int StandardMembershipId = 1;

    private readonly IGenericRepository<Customer> _customers;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomerAccountService(IGenericRepository<Customer> customers, IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager)
    {
        _customers = customers;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<int> EnsureCustomerAsync(ApplicationUser user)
    {
        if (user.CustomerId is int existingId && await _customers.GetByIdAsync(existingId) != null)
            return existingId;

        var name = user.Email ?? user.UserName ?? "Client";
        var customer = new Customer
        {
            Name = name.Length > 100 ? name[..100] : name,
            Email = user.Email,
            MembershipTypeId = StandardMembershipId
        };
        await _customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        user.CustomerId = customer.Id;
        await _userManager.UpdateAsync(user);
        return customer.Id;
    }
}

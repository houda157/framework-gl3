using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Services;

public interface ICustomerAccountService
{
    Task<int> EnsureCustomerAsync(ApplicationUser user);
}

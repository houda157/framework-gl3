using AspCoreFirstApp.Data;

namespace AspCoreFirstApp.Repositories;

// Registered as Scoped: it receives the SAME context instances as the
// repositories of the current HTTP request, so it saves what they changed.
public class UnitOfWork : IUnitOfWork
{
    private readonly CatalogDbContext _catalog;
    private readonly RentalDbContext _rental;

    public UnitOfWork(CatalogDbContext catalog, RentalDbContext rental)
    {
        _catalog = catalog;
        _rental = rental;
    }

    // Each context saves its changes in one transaction on its own database.
    // Two databases = two transactions: the whole is not atomic (see Q8).
    public async Task<int> SaveChangesAsync()
        => await _catalog.SaveChangesAsync() + await _rental.SaveChangesAsync();
}

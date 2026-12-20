namespace AspCoreFirstApp.Repositories;

// Q2: the only place where changes are written to the databases.
// Repositories only add / update / remove in memory; the service calls
// SaveChangesAsync() once, at the end of the business operation.
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}

namespace MyApp.WebAPI.Repositories.Interfaces;
public interface IUnitOfWork : IAsyncDisposable
{
    IUserRepository Users { get; }
    ICartRepository Carts { get; }

    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
    Task<int> SaveChangesAsync();
}
namespace MyApp.WebAPI.Repositories.Interfaces;
public interface IUnitOfWork : IAsyncDisposable
{
    IUserRepository Users { get; }
    ICartRepository Carts { get; }
    ICartItemRepository CartItems { get; }
    IPaymentMethodRepository PaymentMethods { get; }
    ICategoryRepository Categories { get; }
    IScheduleRepository Schedules { get; }

    IAdminRepository Admins { get; }

    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
    Task<int> SaveChangesAsync();
}
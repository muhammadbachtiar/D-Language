namespace MyApp.WebAPI.Repositories.Interfaces;
public interface IUnitOfWork : IAsyncDisposable
{
    IUserRepository Users { get; }
    ICourseRepository Courses { get; }
    ICartRepository Carts { get; }
    ICartItemRepository CartItems { get; }
    IPaymentMethodRepository PaymentMethods { get; }
    IInvoiceRepository Invoices { get; }
    IInvoiceItemRepository InvoiceItems { get; }
    IMyCourseRepository MyCourses { get; }

    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
    Task<int> SaveChangesAsync();
}
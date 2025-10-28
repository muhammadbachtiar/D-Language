namespace MyApp.Application.Interfaces.Repositories;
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
    ICategoryRepository Categories { get; }
    IScheduleRepository Schedules { get; }

    IAdminRepository Admins { get; }

    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
    Task<int> SaveChangesAsync();
}
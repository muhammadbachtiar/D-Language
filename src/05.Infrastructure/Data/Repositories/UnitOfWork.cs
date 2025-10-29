using Microsoft.EntityFrameworkCore.Storage;
using MyApp.Infrastructure.Data;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Infrastructure.Repositories;

public sealed class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly DlanguageDbContext _context;
    private IDbContextTransaction? _transaction;

    private IUserRepository? _users;
    private ICourseRepository? _courses;
    private ICartRepository? _carts;
    private ICartItemRepository? _cartItems;
    private IPaymentMethodRepository? _paymentMethods;
    private IInvoiceRepository? _invoices;
    private IInvoiceItemRepository? _invoiceItems;
    private IMyCourseRepository? _myCourses;


    private ICategoryRepository? _categories;

    private IScheduleRepository? _schedules;

    private IAdminRepository? _admins;

    public UnitOfWork(DlanguageDbContext context)
    {
        _context = context;
    }

    public IUserRepository Users => _users ??= new UserRepository(_context);
    public ICourseRepository Courses => _courses ??= new CourseRepository(_context);
    public ICartRepository Carts => _carts ??= new CartRepository(_context);
    public ICartItemRepository CartItems => _cartItems ??= new CartItemRepository(_context);
    public IPaymentMethodRepository PaymentMethods => _paymentMethods ??= new PaymentMethodRepository(_context);
    public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);

    public IScheduleRepository Schedules => _schedules ??= new ScheduleRepository(_context);

    public IAdminRepository Admins => _admins ??= new AdminRepository(_context);
    
    public IInvoiceRepository Invoices => _invoices ??= new InvoiceRepository(_context);
    public IInvoiceItemRepository InvoiceItems => _invoiceItems ??= new InvoiceItemRepository(_context);
    public IMyCourseRepository MyCourses => _myCourses ??= new MyCourseRepository(_context);

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
        
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
        }
        await _context.DisposeAsync();
        
        GC.SuppressFinalize(this);
    }
}
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Exceptions;

namespace MyApp.WebAPI.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly DlanguageDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<InvoiceService> _logger;

        public InvoiceService(DlanguageDbContext context, IMapper mapper, ILogger<InvoiceService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<InvoiceDto>> GetAllInvoicesAsync()
        {
            return await _context.Invoices
                .AsNoTracking()
                .Include(i => i.User)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Course)
                        .ThenInclude(c => c!.Category)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Schedule)
                .OrderByDescending(i => i.CreatedAt)
                .ProjectTo<InvoiceDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<InvoiceDto?> GetInvoiceByIdAsync(int id)
        {
            var item = await _context.Invoices
                .AsNoTracking()
                .Include(i => i.User)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Course)
                        .ThenInclude(c => c!.Category)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Schedule)
                .Where(i => i.Id == id)
                .ProjectTo<InvoiceDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (item == null) throw new NotFoundException($"Invoice dengan ID:{id} tidak ditemukan", new { id });

            return item;
        }

        public async Task<IEnumerable<InvoiceDto>> GetInvoicesByUserIdAsync(int userId)
        {
            var item = await _context.Invoices
                .AsNoTracking()
                .Include(i => i.User)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Course)
                        .ThenInclude(c => c!.Category)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Schedule)
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.CreatedAt)
                .ProjectTo<InvoiceDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            if (item.Count == 0) throw new NotFoundException($"Invoice dari UserId:{userId} tidak ditemukan", new { userId });

            return item;
        }

        public async Task<IEnumerable<InvoiceDto>> GetMyInvoicesAsync(int userId)
        {
            var invoices = await _context.Invoices
                .AsNoTracking()
                .Include(i => i.User)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Course)
                        .ThenInclude(c => c!.Category)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Schedule)
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("Retrieved {Count} invoices for User: {UserId}", invoices.Count, userId);

            return _mapper.Map<IEnumerable<InvoiceDto>>(invoices);
        }

        public async Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto createInvoiceDto)
        {
            var invoice = new Invoice
            {
                UserId = createInvoiceDto.UserId,
                PaymentMethodId = createInvoiceDto.PaymentMethodId,
                NumberInvoice = GenerateInvoiceNumber(),
                TotalAmount = createInvoiceDto.TotalAmount,
                PaidAt = DateTimeOffset.UtcNow,
                CreatedAt = DateTimeOffset.UtcNow
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            // Add invoice items
            foreach (var itemDto in createInvoiceDto.Items)
            {
                var invoiceItem = new InvoiceItem
                {
                    InvoiceId = invoice.Id,
                    CourseId = itemDto.CourseId,
                    ScheduleId = itemDto.ScheduleId
                };
                _context.InvoiceItems.Add(invoiceItem);
            }

            await _context.SaveChangesAsync();

            // Load related data
            await _context.Entry(invoice)
                .Reference(i => i.User)
                .LoadAsync();

            await _context.Entry(invoice)
                .Collection(i => i.Items)
                .LoadAsync();

            foreach (var item in invoice.Items)
            {
                await _context.Entry(item)
                    .Reference(ii => ii.Course)
                    .LoadAsync();

                if (item.Course != null)
                {
                    await _context.Entry(item.Course)
                        .Reference(c => c.Category)
                        .LoadAsync();
                }

                await _context.Entry(item)
                    .Reference(ii => ii.Schedule)
                    .LoadAsync();
            }

            _logger.LogInformation("Invoice created with Number: {InvoiceNumber} and ID: {InvoiceId}",
                invoice.NumberInvoice, invoice.Id);

            return _mapper.Map<InvoiceDto>(invoice);
        }

        public async Task<bool> DeleteInvoiceAsync(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Items)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null)
            {
                return false;
            }

            _context.InvoiceItems.RemoveRange(invoice.Items);
            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Invoice deleted with ID: {InvoiceId}", id);

            return true;
        }

        public async Task<bool> InvoiceExistsAsync(int id)
        {
            return await _context.Invoices.AnyAsync(i => i.Id == id);
        }

        private string GenerateInvoiceNumber()
        {
            var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            return $"DLA-{timestamp}-{random}";
        }
        public async Task<InvoiceDto> CheckoutAsync(int userId, int paymentMethodId, List<int> cartItemIds)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                _logger.LogInformation("Starting checkout for UserId: {UserId}, CartItemIds: {CartItemIds}", 
                    userId, string.Join(", ", cartItemIds));

                // 1. Ambil selected cart items
                var selectedCartItems = await _context.CartItems
                    .Include(ci => ci.Cart)
                    .Include(ci => ci.Course)
                        .ThenInclude(c => c!.Category)
                    .Include(ci => ci.Schedule)
                    .Where(ci => cartItemIds.Contains(ci.Id) && ci.Cart!.UserId == userId)
                    .ToListAsync();

                if (!selectedCartItems.Any())
                {
                    _logger.LogWarning("No valid cart items found for checkout. UserId: {UserId}", userId);
                    throw new InvalidOperationException("No items selected for checkout");
                }

                _logger.LogInformation("Found {Count} cart items to checkout", selectedCartItems.Count);

                // 2. Hitung total amount
                decimal totalAmount = selectedCartItems.Sum(ci => ci.Course?.Price ?? 0);
                _logger.LogInformation("Total amount: {TotalAmount}", totalAmount);

                // 3. Buat invoice
                var invoice = new Invoice
                {
                    UserId = userId,
                    PaymentMethodId = paymentMethodId,
                    NumberInvoice = GenerateInvoiceNumber(),
                    TotalAmount = totalAmount,
                    PaidAt = DateTimeOffset.UtcNow,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Invoice created: {InvoiceNumber} (ID: {InvoiceId})", 
                    invoice.NumberInvoice, invoice.Id);

                // 4. Buat invoice items
                foreach (var cartItem in selectedCartItems)
                {
                    var invoiceItem = new InvoiceItem
                    {
                        InvoiceId = invoice.Id,
                        CourseId = cartItem.CourseId,
                        ScheduleId = cartItem.ScheduleId,
                        Price = cartItem.Course?.Price ?? 0,
                        CreatedAt = DateTimeOffset.UtcNow,
                        UpdatedAt = DateTimeOffset.UtcNow
                    };
                    _context.InvoiceItems.Add(invoiceItem);
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("Created {Count} invoice items", selectedCartItems.Count);

                // 5. Salin ke MyCourse (unique constraint akan handle duplicate)
                foreach (var cartItem in selectedCartItems)
                {
                    try
                    {
                        var myCourse = new MyCourse
                        {
                            UserId = userId,
                            CourseId = cartItem.CourseId,
                            ScheduleId = cartItem.ScheduleId,
                            CreatedAt = DateTimeOffset.UtcNow,
                            UpdatedAt = DateTimeOffset.UtcNow
                        };
                        _context.MyCourses.Add(myCourse);

                        _logger.LogInformation("MyCourse added: User {UserId}, Course {CourseId}, Schedule {ScheduleId}", 
                            userId, cartItem.CourseId, cartItem.ScheduleId);
                    }
                    catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("IX_MyCourse_User_Course_Schedule") == true)
                    {
                        _logger.LogWarning("MyCourse already exists (skipped): User {UserId}, Course {CourseId}, Schedule {ScheduleId}", 
                            userId, cartItem.CourseId, cartItem.ScheduleId);
                    }
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("All MyCourses saved successfully");

                // 6. Hapus selected cart items
                _context.CartItems.RemoveRange(selectedCartItems);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Removed {Count} cart items", selectedCartItems.Count);

                // Commit transaction
                await transaction.CommitAsync();
                _logger.LogInformation("Transaction committed successfully");

                // Load relasi untuk response
                await _context.Entry(invoice)
                    .Reference(i => i.User)
                    .LoadAsync();

                await _context.Entry(invoice)
                    .Collection(i => i.Items)
                    .LoadAsync();

                foreach (var item in invoice.Items)
                {
                    await _context.Entry(item)
                        .Reference(ii => ii.Course)
                        .LoadAsync();

                    if (item.Course != null)
                    {
                        await _context.Entry(item.Course)
                            .Reference(c => c.Category)
                            .LoadAsync();
                    }

                    await _context.Entry(item)
                        .Reference(ii => ii.Schedule)
                        .LoadAsync();
                }

                _logger.LogInformation("Checkout completed successfully - Invoice: {InvoiceNumber}", invoice.NumberInvoice);

                return _mapper.Map<InvoiceDto>(invoice);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "CHECKOUT ERROR - UserId: {UserId}, Message: {Message}", userId, ex.Message);
                throw;
            }
        }
    }
}
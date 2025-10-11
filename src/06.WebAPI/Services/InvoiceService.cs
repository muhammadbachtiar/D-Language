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
        public async Task<InvoiceDto> CheckoutAsync(CheckoutDto checkoutDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                // 1. Ambil cart beserta items
                var cart = await _context.Carts
                    .Include(c => c.CartItems)
                        .ThenInclude(ci => ci.Course)
                            .ThenInclude(c => c!.Category)
                    .Include(c => c.CartItems)
                        .ThenInclude(ci => ci.Schedule)
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(c => c.UserId == checkoutDto.UserId);

                if (cart == null)
                {
                    _logger.LogWarning("Cart not found for UserId: {UserId}", checkoutDto.UserId);
                    throw new InvalidOperationException($"Cart not found for user {checkoutDto.UserId}");
                }

                if (!cart.CartItems.Any())
                {
                    _logger.LogWarning("Cart is empty for UserId: {UserId}", checkoutDto.UserId);
                    throw new InvalidOperationException("Cart is empty");
                }

                // 2. Hitung total amount dari cart items
                decimal totalAmount = cart.CartItems.Sum(ci => ci.Course?.Price ?? 0);

                // 3. Buat invoice baru
                var invoice = new Invoice
                {
                    UserId = checkoutDto.UserId,
                    PaymentMethodId = checkoutDto.PaymentMethodId,
                    NumberInvoice = GenerateInvoiceNumber(),
                    TotalAmount = totalAmount,
                    PaidAt = DateTimeOffset.UtcNow,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Invoice created: {InvoiceNumber} for User: {UserId}", 
                    invoice.NumberInvoice, checkoutDto.UserId);

                // 4. Ubah cart items jadi invoice items
                foreach (var cartItem in cart.CartItems)
                {
                    var invoiceItem = new InvoiceItem
                    {
                        InvoiceId = invoice.Id,
                        CourseId = cartItem.CourseId,
                        ScheduleId = cartItem.ScheduleId,
                        CreatedAt = DateTimeOffset.UtcNow,
                        UpdatedAt = DateTimeOffset.UtcNow
                    };
                    _context.InvoiceItems.Add(invoiceItem);

                    _logger.LogInformation("InvoiceItem created for Course: {CourseId}, Schedule: {ScheduleId}", 
                        cartItem.CourseId, cartItem.ScheduleId);
                }

                await _context.SaveChangesAsync();

                // 5. Salin course ke my course
                foreach (var cartItem in cart.CartItems)
                {
                    var myCourse = new MyCourse
                    {
                        UserId = checkoutDto.UserId,
                        CourseId = cartItem.CourseId,
                        ScheduleId = cartItem.ScheduleId,
                        CreatedAt = DateTimeOffset.UtcNow,
                        UpdatedAt = DateTimeOffset.UtcNow
                    };
                    _context.MyCourses.Add(myCourse);

                    _logger.LogInformation("MyCourse created for User: {UserId}, Course: {CourseId}", 
                        checkoutDto.UserId, cartItem.CourseId);
                }

                await _context.SaveChangesAsync();

                // 6. Kosongkan cart (hapus semua cart items)
                _context.CartItems.RemoveRange(cart.CartItems);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Cart cleared for User: {UserId}", checkoutDto.UserId);

                // Commit transaction
                await transaction.CommitAsync();

                // Load semua relasi untuk response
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

                _logger.LogInformation("Checkout completed successfully for User: {UserId}, Invoice: {InvoiceNumber}", 
                    checkoutDto.UserId, invoice.NumberInvoice);

                return _mapper.Map<InvoiceDto>(invoice);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error during checkout for User: {UserId}", checkoutDto.UserId);
                throw;
            }
        } 
    }
}
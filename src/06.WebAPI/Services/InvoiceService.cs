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
    }
}
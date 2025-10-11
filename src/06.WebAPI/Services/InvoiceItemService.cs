using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Exceptions;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Services
{
    public class InvoiceItemService : IInvoiceItemService
    {
        private readonly DlanguageDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<InvoiceItemService> _logger;

        public InvoiceItemService(DlanguageDbContext context, IMapper mapper, ILogger<InvoiceItemService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<InvoiceItemDto>> GetAllInvoiceItemsAsync()
        {
            return await _context.InvoiceItems
                .AsNoTracking()
                .Include(ii => ii.Course)
                    .ThenInclude(c => c!.Category)
                .Include(ii => ii.Schedule)
                .OrderBy(ii => ii.Id)
                .ProjectTo<InvoiceItemDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<InvoiceItemDto?> GetInvoiceItemByIdAsync(int id)
        {
            var item = await _context.InvoiceItems
                .AsNoTracking()
                .Include(ii => ii.Course)
                    .ThenInclude(c => c!.Category)
                .Include(ii => ii.Schedule)
                .Where(ii => ii.Id == id)
                .ProjectTo<InvoiceItemDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (item == null) throw new NotFoundException($"Invoice Item dengan ID:{id} tidak ditemukan", new { id });

            return item;
        }

        public async Task<IEnumerable<InvoiceItemDto>> GetInvoiceItemsByInvoiceIdAsync(int invoiceId)
        {
            var item = await _context.InvoiceItems
                .AsNoTracking()
                .Include(ii => ii.Course)
                    .ThenInclude(c => c!.Category)
                .Include(ii => ii.Schedule)
                .Where(ii => ii.InvoiceId == invoiceId)
                .OrderBy(ii => ii.Id)
                .ProjectTo<InvoiceItemDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
            if (item == null) throw new NotFoundException($"Invoice Item dengan InvoiceID:{invoiceId} tidak ditemukan", new { invoiceId });

            return item;
        }

        public async Task<InvoiceItemDto> CreateInvoiceItemAsync(int invoiceId, CreateInvoiceItemDto createInvoiceItemDto)
        {
            var invoiceItem = _mapper.Map<InvoiceItem>(createInvoiceItemDto);
            invoiceItem.InvoiceId = invoiceId;

            _context.InvoiceItems.Add(invoiceItem);
            await _context.SaveChangesAsync();

            // Load related data
            await _context.Entry(invoiceItem)
                .Reference(ii => ii.Course)
                .LoadAsync();

            if (invoiceItem.Course != null)
            {
                await _context.Entry(invoiceItem.Course)
                    .Reference(c => c.Category)
                    .LoadAsync();
            }

            await _context.Entry(invoiceItem)
                .Reference(ii => ii.Schedule)
                .LoadAsync();

            _logger.LogInformation("InvoiceItem created for Course: {CourseName} with ID: {InvoiceItemId}",
                invoiceItem.Course?.Title ?? "Unknown", invoiceItem.Id);

            return _mapper.Map<InvoiceItemDto>(invoiceItem);
        }

        public async Task<bool> DeleteInvoiceItemAsync(int id)
        {
            var invoiceItem = await _context.InvoiceItems.FindAsync(id);
            if (invoiceItem == null)
            {
                return false;
            }

            _context.InvoiceItems.Remove(invoiceItem);
            await _context.SaveChangesAsync();

            _logger.LogInformation("InvoiceItem deleted with ID: {InvoiceItemId}", id);

            return true;
        }

        public async Task<bool> InvoiceItemExistsAsync(int id)
        {
            return await _context.InvoiceItems.AnyAsync(ii => ii.Id == id);
        }
    }
}
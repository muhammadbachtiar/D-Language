using Microsoft.EntityFrameworkCore;
using MyApp.Infrastructure.Data;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Infrastructure.Repositories
{
    public class InvoiceItemRepository : IInvoiceItemRepository
    {
        private readonly DlanguageDbContext _context;

        public InvoiceItemRepository(DlanguageDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InvoiceItem>> GetAllAsync()
        {
            return await _context.InvoiceItems
                .Include(ii => ii.Course)
                    .ThenInclude(c => c!.Category)
                .Include(ii => ii.Schedule)
                .OrderBy(ii => ii.Id)
                .ToListAsync();
        }

        public async Task<InvoiceItem?> GetByIdAsync(int id)
        {
            return await _context.InvoiceItems.FindAsync(id);
        }

        public async Task<InvoiceItem?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.InvoiceItems
                .Include(ii => ii.Course)
                    .ThenInclude(c => c!.Category)
                .Include(ii => ii.Schedule)
                .FirstOrDefaultAsync(ii => ii.Id == id);
        }

        public async Task<IEnumerable<InvoiceItem>> GetByInvoiceIdAsync(int invoiceId)
        {
            return await _context.InvoiceItems
                .Include(ii => ii.Course)
                    .ThenInclude(c => c!.Category)
                .Include(ii => ii.Schedule)
                .Where(ii => ii.InvoiceId == invoiceId)
                .OrderBy(ii => ii.Id)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.InvoiceItems.AnyAsync(ii => ii.Id == id);
        }

        public async Task<bool> InvoiceExistsAsync(int invoiceId)
        {
            return await _context.Invoices.AnyAsync(i => i.Id == invoiceId);
        }

        public async Task<bool> CourseExistsAsync(int courseId)
        {
            return await _context.Courses.AnyAsync(c => c.Id == courseId);
        }

        public async Task<bool> ScheduleExistsAsync(int scheduleId)
        {
            return await _context.Schedules.AnyAsync(s => s.Id == scheduleId);
        }

        public Task<InvoiceItem> CreateAsync(InvoiceItem invoiceItem)
        {
            _context.InvoiceItems.Add(invoiceItem);
            return Task.FromResult(invoiceItem);
        }

        public Task DeleteAsync(InvoiceItem invoiceItem)
        {
            _context.InvoiceItems.Remove(invoiceItem);
            return Task.CompletedTask;
        }
    }
}
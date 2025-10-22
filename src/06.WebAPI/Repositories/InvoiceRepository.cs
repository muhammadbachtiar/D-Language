using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly DlanguageDbContext _context;

        public InvoiceRepository(DlanguageDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Invoice>> GetAllAsync()
        {
            return await _context.Invoices
                .Include(i => i.User)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Course)
                        .ThenInclude(c => c!.Category)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Schedule)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            return await _context.Invoices.FindAsync(id);
        }

        public async Task<Invoice?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Invoices
                .Include(i => i.User)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Course)
                        .ThenInclude(c => c!.Category)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Schedule)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<IEnumerable<Invoice>> GetByUserIdAsync(int userId)
        {
            return await _context.Invoices
                .Include(i => i.User)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Course)
                        .ThenInclude(c => c!.Category)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Schedule)
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Invoice>> GetMyInvoicesAsync(int userId)
        {
            return await _context.Invoices
                .Include(i => i.User)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Course)
                        .ThenInclude(c => c!.Category)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Schedule)
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Invoices.AnyAsync(i => i.Id == id);
        }

        public async Task<Invoice> CreateAsync(Invoice invoice)
        {
            _context.Invoices.Add(invoice);
            return invoice;
        }

        public async Task UpdateAsync(Invoice invoice)
        {
            _context.Invoices.Update(invoice);
        }

        public async Task DeleteAsync(Invoice invoice)
        {
            _context.Invoices.Remove(invoice);
        }
    }
}
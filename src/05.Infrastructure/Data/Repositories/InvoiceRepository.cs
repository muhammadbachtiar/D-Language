using Microsoft.EntityFrameworkCore;
using MyApp.Infrastructure.Data;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Base;

namespace MyApp.Infrastructure.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly DlanguageDbContext _context;

        public InvoiceRepository(DlanguageDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<Invoice> Invoices, int TotalCount)> GetAllAsync(
            PaginationParameters parameters, 
            string? searchTerm = null)
        {
            var query = _context.Invoices
                .Include(i => i.User)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Course)
                        .ThenInclude(c => c!.Category)
                .Include(i => i.PaymentMethod)
                .Include(i => i.Items)
                    .ThenInclude(ii => ii.Schedule)
                .AsQueryable();

            // Search by No. Invoice or User Email
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(i =>
                    (i.NumberInvoice != null && EF.Functions.Like(i.NumberInvoice, $"%{searchTerm}%")) ||
                    (i.User != null && i.User.Email != null && EF.Functions.Like(i.User.Email, $"%{searchTerm}%"))
                );
            }
            
            var totalCount = await query.CountAsync();
            
            var invoices = await query
                .OrderByDescending(i => i.CreatedAt)
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return (invoices, totalCount);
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

        public Task<Invoice> CreateAsync(Invoice invoice)
        {
            _context.Invoices.Add(invoice);
            return Task.FromResult(invoice);
        }

        public Task UpdateAsync(Invoice invoice)
        {
            _context.Invoices.Update(invoice);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Invoice invoice)
        {
            _context.Invoices.Remove(invoice);
            return Task.CompletedTask;
        }
    }
}
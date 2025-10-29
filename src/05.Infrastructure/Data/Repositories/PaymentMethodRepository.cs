using Microsoft.EntityFrameworkCore;
using MyApp.Infrastructure.Data;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Infrastructure.Repositories
{
    public class PaymentMethodRepository : IPaymentMethodRepository
    {
        private readonly DlanguageDbContext _context;

        public PaymentMethodRepository(DlanguageDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PaymentMethod>> GetAllAsync()
        {
            return await _context.PaymentMethods
                .OrderBy(pm => pm.Id)
                .ToListAsync();
        }

        public async Task<PaymentMethod?> GetByIdAsync(int id)
        {
            return await _context.PaymentMethods.FindAsync(id);
        }

        public async Task<PaymentMethod?> GetByTitleAsync(string title)
        {
            return await _context.PaymentMethods
                .FirstOrDefaultAsync(pm => pm.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.PaymentMethods.AnyAsync(pm => pm.Id == id);
        }

        public async Task<bool> ExistsWithTitleAsync(string title, int? excludeId = null)
        {
            return await _context.PaymentMethods
                .Where(pm => pm.Title.Equals(title, StringComparison.OrdinalIgnoreCase) 
                    && (excludeId == null || pm.Id != excludeId))
                .AnyAsync();
        }

        public Task<PaymentMethod> CreateAsync(PaymentMethod paymentMethod)
        {
            _context.PaymentMethods.Add(paymentMethod);
            return Task.FromResult(paymentMethod);
        }

        public Task UpdateAsync(PaymentMethod paymentMethod)
        {
            _context.PaymentMethods.Update(paymentMethod);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(PaymentMethod paymentMethod)
        {
            _context.PaymentMethods.Remove(paymentMethod);
            return Task.CompletedTask;
        }
    }
}
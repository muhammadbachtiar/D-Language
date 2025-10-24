using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Repositories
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
                .FirstOrDefaultAsync(pm => pm.Title.ToLower() == title.ToLower());
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.PaymentMethods.AnyAsync(pm => pm.Id == id);
        }

        public async Task<bool> ExistsWithTitleAsync(string title, int? excludeId = null)
        {
            return await _context.PaymentMethods
                .Where(pm => pm.Title.ToLower() == title.ToLower() 
                    && (excludeId == null || pm.Id != excludeId))
                .AnyAsync();
        }

        public async Task<PaymentMethod> CreateAsync(PaymentMethod paymentMethod)
        {
            _context.PaymentMethods.Add(paymentMethod);
            return paymentMethod;
        }

        public async Task UpdateAsync(PaymentMethod paymentMethod)
        {
            _context.PaymentMethods.Update(paymentMethod);
        }

        public async Task DeleteAsync(PaymentMethod paymentMethod)
        {
            _context.PaymentMethods.Remove(paymentMethod);
        }
    }
}
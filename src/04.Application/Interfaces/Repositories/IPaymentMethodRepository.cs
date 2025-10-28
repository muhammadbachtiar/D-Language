using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Repositories
{
    public interface IPaymentMethodRepository
    {
        // Query methods
        Task<IEnumerable<PaymentMethod>> GetAllAsync();
        Task<PaymentMethod?> GetByIdAsync(int id);
        Task<PaymentMethod?> GetByTitleAsync(string title);
        
        // Validation methods
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsWithTitleAsync(string title, int? excludeId = null);
        
        // Command methods
        Task<PaymentMethod> CreateAsync(PaymentMethod paymentMethod);
        Task UpdateAsync(PaymentMethod paymentMethod);
        Task DeleteAsync(PaymentMethod paymentMethod);
    }
}
using MyApp.WebAPI.DTOs;
namespace MyApp.WebAPI.Services
{
    public interface IPaymentMethodService
    {
        Task<IEnumerable<PaymentMethodDto>> GetAllPaymentMethodsAsync();
        Task<PaymentMethodDto?> GetPaymentMethodByIdAsync(int id);
        Task<PaymentMethodDto> CreatePaymentMethodAsync(CreatePaymentMethodDto dto);
        Task<PaymentMethodDto?> UpdatePaymentMethodAsync(int id, UpdatePaymentMethodDto dto);
        Task<bool> DeletePaymentMethodAsync(int id);
        Task<bool> PaymentMethodExistsAsync(int id);
    }
}
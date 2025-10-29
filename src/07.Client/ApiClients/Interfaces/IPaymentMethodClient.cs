using MyApp.Base;
using MyApp.Shared.DTOs;

namespace MyApp.Client.ApiClients.Interfaces;
public interface IPaymentMethodApiClient
{
    Task<ApiResponse<IEnumerable<PaymentMethodDto>>?> GetAllPaymentMethodsAsync();
    Task<ApiResponse<PaymentMethodDto>?> GetPaymentMethodByIdAsync(int id);
    Task<ApiResponse<PaymentMethodDto>?> CreatePaymentMethodAsync(CreatePaymentMethodDto createDto);
    Task<ApiResponse<PaymentMethodDto>?> UpdatePaymentMethodAsync(int id, UpdatePaymentMethodDto updateDto);
    Task<bool> DeletePaymentMethodAsync(int id);
}

using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

public interface IPaymentMethodApiClient
    {
        Task<ApiResponse<IEnumerable<PaymentMethodDto>>?> GetAllPaymentMethodsAsync();
        Task<ApiResponse<PaymentMethodDto>?> GetPaymentMethodByIdAsync(int id);
        Task<ApiResponse<PaymentMethodDto>?> CreatePaymentMethodAsync(CreatePaymentMethodDto createDto);
        Task<ApiResponse<PaymentMethodDto>?> UpdatePaymentMethodAsync(int id, UpdatePaymentMethodDto updateDto);
        Task<bool> DeletePaymentMethodAsync(int id);
    }

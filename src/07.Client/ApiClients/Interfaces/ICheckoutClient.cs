using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.Client.ApiClients.Interfaces;

public interface ICheckoutClient
{
    Task<ApiResponse<CartDto>?> GetMyCartAsync();
    Task<bool> DeleteCartItemAsync(int cartItemId);
    Task<ApiResponse<IEnumerable<PaymentMethodDto>>?> GetPaymentMethodsAsync();
    Task<ApiResponse<InvoiceDto>?> CheckoutAsync(int paymentMethodId, List<int> cartItemIds);
}
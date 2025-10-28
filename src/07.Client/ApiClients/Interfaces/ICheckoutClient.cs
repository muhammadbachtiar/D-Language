using MyApp.Base;
using MyApp.Shared.DTOs;

namespace MyApp.Client.ApiClients.Interfaces;

public interface ICheckoutClient
{
    Task<ApiResponse<CartDto>?> GetMyCartAsync();
    Task<bool> DeleteCartItemAsync(int cartItemId);
    Task<ApiResponse<IEnumerable<PaymentMethodDto>>?> GetPaymentMethodsAsync();
    Task<ApiResponse<InvoiceDto>?> CheckoutAsync(int paymentMethodId, List<int> cartItemIds);
}
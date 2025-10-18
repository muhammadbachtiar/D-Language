using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace MyApp.BlazorUI.Services
{
    public interface ICheckoutService
    {
        Task<ApiResponse<CartDto>?> GetMyCartAsync();
        Task<bool> DeleteCartItemAsync(int cartItemId);
        Task<ApiResponse<IEnumerable<PaymentMethodDto>>?> GetPaymentMethodsAsync();
        Task<ApiResponse<InvoiceDto>?> CheckoutAsync(int paymentMethodId,List<int> cartItemIds);
    }

    public class CheckoutService : ICheckoutService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CheckoutService> _logger;

        public CheckoutService(
            HttpClient httpClient,
            ILogger<CheckoutService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ApiResponse<CartDto>?> GetMyCartAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/cart/my-cart");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get cart: {StatusCode}", response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<CartDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching cart");
                return null;
            }
        }

        public async Task<bool> DeleteCartItemAsync(int cartItemId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/cartitems/{cartItemId}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to delete cart item {Id}: {StatusCode}", cartItemId, response.StatusCode);
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting cart item with ID: {Id}", cartItemId);
                return false;
            }
        }

        public async Task<ApiResponse<IEnumerable<PaymentMethodDto>>?> GetPaymentMethodsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/paymentmethods");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get payment methods: {StatusCode}", response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<PaymentMethodDto>>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payment methods");
                return null;
            }
        }

        public async Task<ApiResponse<InvoiceDto>?> CheckoutAsync(int paymentMethodId, List<int> cartItemIds)
        {
            try
            {
                var checkoutDto = new
                {
                    PaymentMethodId = paymentMethodId,
                    CartItemIds = cartItemIds
                };

                var response = await _httpClient.PostAsJsonAsync("api/invoices/checkout", checkoutDto);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Checkout failed: {StatusCode} - {Content}", 
                        response.StatusCode, errorContent);
                    return null;
                }

                var result = await response.Content.ReadFromJsonAsync<ApiResponse<InvoiceDto>>();
                
                _logger.LogInformation("Checkout successful. Invoice: {InvoiceNumber}", 
                    result?.Data?.NumberInvoice);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during checkout process");
                return null;
            }
        }
    }
}
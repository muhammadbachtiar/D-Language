using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace MyApp.BlazorUI.Services
{
    public interface IPaymentMethodApiService
    {
        Task<ApiResponse<IEnumerable<PaymentMethodDto>>?> GetAllPaymentMethodsAsync();
        Task<ApiResponse<PaymentMethodDto>?> GetPaymentMethodByIdAsync(int id);
        Task<ApiResponse<PaymentMethodDto>?> CreatePaymentMethodAsync(CreatePaymentMethodDto createDto);
        Task<ApiResponse<PaymentMethodDto>?> UpdatePaymentMethodAsync(int id, UpdatePaymentMethodDto updateDto);
        Task<bool> DeletePaymentMethodAsync(int id);
    }

    public class PaymentMethodApiService : IPaymentMethodApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PaymentMethodApiService> _logger;
        private readonly ProtectedLocalStorage _localStorage;

        public PaymentMethodApiService(
            HttpClient httpClient, 
            ILogger<PaymentMethodApiService> logger, 
            ProtectedLocalStorage localStorage)
        {
            _httpClient = httpClient;
            _logger = logger;
            _localStorage = localStorage;
        }

        private async Task SetAuthorizationHeaderAsync()
        {
            try
            {
                var tokenResult = await _localStorage.GetAsync<string>("authToken");
                
                if (tokenResult.Success && !string.IsNullOrEmpty(tokenResult.Value))
                {
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new AuthenticationHeaderValue("Bearer", tokenResult.Value);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting authorization header");
            }
        }

        public async Task<ApiResponse<IEnumerable<PaymentMethodDto>>?> GetAllPaymentMethodsAsync()
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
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

        public async Task<ApiResponse<PaymentMethodDto>?> GetPaymentMethodByIdAsync(int id)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.GetAsync($"api/paymentmethods/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get payment method {Id}: {StatusCode}", id, response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<PaymentMethodDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payment method with ID: {Id}", id);
                return null;
            }
        }

        public async Task<ApiResponse<PaymentMethodDto>?> CreatePaymentMethodAsync(CreatePaymentMethodDto createDto)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.PostAsJsonAsync("api/paymentmethods", createDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to create payment method: {StatusCode} - {Content}", 
                        response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<PaymentMethodDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment method");
                return null;
            }
        }

        public async Task<ApiResponse<PaymentMethodDto>?> UpdatePaymentMethodAsync(int id, UpdatePaymentMethodDto updateDto)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.PutAsJsonAsync($"api/paymentmethods/{id}", updateDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to update payment method {Id}: {StatusCode} - {Content}", 
                        id, response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<PaymentMethodDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment method with ID: {Id}", id);
                return null;
            }
        }

        public async Task<bool> DeletePaymentMethodAsync(int id)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.DeleteAsync($"api/paymentmethods/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to delete payment method {Id}: {StatusCode}", id, response.StatusCode);
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting payment method with ID: {Id}", id);
                return false;
            }
        }
    }
}
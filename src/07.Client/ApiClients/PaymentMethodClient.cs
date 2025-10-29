using MyApp.Shared.DTOs;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using MyApp.Base;
using MyApp.Client.ApiClients.Interfaces;

namespace MyApp.Client.ApiClients

{
    public class PaymentMethodApiClient : IPaymentMethodApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PaymentMethodApiClient> _logger;

        public PaymentMethodApiClient(
            HttpClient httpClient, 
            ILogger<PaymentMethodApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ApiResponse<IEnumerable<PaymentMethodDto>>?> GetAllPaymentMethodsAsync()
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

        public async Task<ApiResponse<PaymentMethodDto>?> GetPaymentMethodByIdAsync(int id)
        {
            try
            {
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
                var response = await _httpClient.PostAsJsonAsync("api/paymentmethods", createDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to create payment method: {StatusCode} - {Content}", 
                        response.StatusCode, errorContent);
                    return await response.Content.ReadFromJsonAsync<ApiResponse<PaymentMethodDto>>();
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
                var response = await _httpClient.PutAsJsonAsync($"api/paymentmethods/{id}", updateDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to update payment method {Id}: {StatusCode} - {Content}", 
                        id, response.StatusCode, errorContent);
                    return await response.Content.ReadFromJsonAsync<ApiResponse<PaymentMethodDto>>();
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
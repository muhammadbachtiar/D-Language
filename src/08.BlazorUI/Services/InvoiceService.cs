using MyApp.WebAPI.DTOs;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using MyApp.WebAPI.Models;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace MyApp.BlazorUI.Services
{
    public interface IInvoiceService
    {
        Task<ApiResponse<IEnumerable<InvoiceDto>>?> GetMyInvoicesAsync();
        Task<ApiResponse<InvoiceDto>?> GetInvoiceByIdAsync(int id);
    }

    public class InvoiceService : IInvoiceService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<InvoiceService> _logger;
        private readonly ProtectedLocalStorage _localStorage;

        public InvoiceService(
            HttpClient httpClient, 
            ILogger<InvoiceService> logger,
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

        public async Task<ApiResponse<IEnumerable<InvoiceDto>>?> GetMyInvoicesAsync()
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.GetAsync("api/Invoices/my-invoices");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get my invoices: {StatusCode}", response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<InvoiceDto>>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching my invoices");
                return null;
            }
        }

        public async Task<ApiResponse<InvoiceDto>?> GetInvoiceByIdAsync(int id)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.GetAsync($"api/Invoices/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get invoice: {StatusCode}", response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<InvoiceDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoice by id: {Id}", id);
                return null;
            }
        }
    }
}
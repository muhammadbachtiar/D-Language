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

        public InvoiceService(
            HttpClient httpClient, 
            ILogger<InvoiceService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ApiResponse<IEnumerable<InvoiceDto>>?> GetMyInvoicesAsync()
        {
            try
            {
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
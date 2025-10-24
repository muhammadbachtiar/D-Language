using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Web;

namespace MyApp.BlazorUI.Services
{
    public interface IInvoiceService
    {
        Task<PagedResponse<IEnumerable<InvoiceDto>>?> GetAllInvoicesAsync(
            int pageNumber, 
            int pageSize, 
            string? searchTerm);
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
        
        public async Task<PagedResponse<IEnumerable<InvoiceDto>>?> GetAllInvoicesAsync(
            int pageNumber, 
            int pageSize, 
            string? searchTerm)
        {
            try
            {
                var queryBuilder = HttpUtility.ParseQueryString(string.Empty);
                queryBuilder["pageNumber"] = pageNumber.ToString();
                queryBuilder["pageSize"] = pageSize.ToString();
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    queryBuilder["searchTerm"] = searchTerm;
                }
                
                var queryString = queryBuilder.ToString();
                var requestUri = $"api/invoices?{queryString}";

                var response = await _httpClient.GetAsync(requestUri);
                
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<PagedResponse<IEnumerable<InvoiceDto>>>();
                }

                _logger.LogWarning("Failed to fetch all invoices. Status: {StatusCode}", response.StatusCode);
                
                return new PagedResponse<IEnumerable<InvoiceDto>>
                {
                    Success = false,
                    Message = "Failed to fetch invoices",
                    Data = Enumerable.Empty<InvoiceDto>(),
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalRecords = 0
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all invoices");
                
                return new PagedResponse<IEnumerable<InvoiceDto>>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = Enumerable.Empty<InvoiceDto>(),
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalRecords = 0
                };
            }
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
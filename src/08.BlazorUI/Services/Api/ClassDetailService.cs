using MyApp.Shared.DTOs;
using MyApp.BlazorUI.Services.State;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using MyApp.Base;
using MyApp.BlazorUI.Constants;
using MyApp.Domain.Entities;

namespace MyApp.BlazorUI.Services.Api
{
    public interface IClassDetailService
    {
        CartDto? CurrentCart { get; }
        Task<CourseDto> GetCourseDetailsAsync(int courseId);
        Task<List<ScheduleDto>> GetSchedulesAsync(int courseId);
        Task<List<CourseDto>> GetCourseRecommendationsAsync(int currentCourseId);
        Task InitializeCartStateAsync();
        Task InitializeMyCoursesAsync();
        Task<int> AddToCartAsync(int courseId, int scheduleId, int cartId);
        Task BuyNowAsync(int courseId, int scheduleId, int cartId);
    }

    public class ClassDetailService : IClassDetailService
    {
        private readonly HttpClient _httpClient;
        private readonly ProtectedLocalStorage _protectedLocalStorage;
        private readonly CartState _cartState;
        private readonly NavigationManager _navigationManager;
        private readonly ISnackbar _snackbar;
        private readonly ILogger<ClassDetailService> _logger;
        
        private JsonSerializerOptions _jsonOptions = new() 
            { PropertyNameCaseInsensitive = true };

        public CartDto? CurrentCart { get; private set; }
        private List<MyCourseDto> _myPurchasedCourses = new();
        public ClassDetailService(
            HttpClient httpClient, 
            ProtectedLocalStorage protectedLocalStorage, 
            CartState cartState, 
            NavigationManager navigationManager, 
            ISnackbar snackbar,
            ILogger<ClassDetailService> logger)
        {
            _httpClient = httpClient;
            _protectedLocalStorage = protectedLocalStorage;
            _cartState = cartState;
            _navigationManager = navigationManager;
            _snackbar = snackbar;
            _logger = logger;
        }

        public async Task<CourseDto> GetCourseDetailsAsync(int courseId)
        {
            var url = $"api/courses/{courseId}";
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<CourseDto>>(url, _jsonOptions);
            return response?.Data ?? throw new ApplicationException("Failed to load course details.");
        }

        public async Task<List<ScheduleDto>> GetSchedulesAsync(int courseId)
        {
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<ScheduleDto>>>(
                "api/schedules", _jsonOptions);
            
            // Filtering schedules
            return response?.Data?
                .Where(s => s.CourseId == courseId && s.ScheduleAt >= DateTime.Today)
                .ToList() ?? new List<ScheduleDto>();
        }

        public async Task<List<CourseDto>> GetCourseRecommendationsAsync(int currentCourseId)
        {
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<IEnumerable<CourseDto>>>(
                "api/courses?isActive=true", _jsonOptions);

            if (response?.Success == true && response.Data != null)
            {
                var candidates = response.Data.Where(c => c.Id != currentCourseId).ToList();
                return TakeRandom(candidates, 3);
            }
            return new List<CourseDto>();
        }

        public async Task InitializeCartStateAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ApiResponse<CartDto>>(
                    "api/cart/my-cart", _jsonOptions);
                CurrentCart = response?.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize cart state.");
                CurrentCart = null;
            }
        }
        public async Task InitializeMyCoursesAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<MyCourseDto>>>(
                    "api/mycourses/my-courses", _jsonOptions); 
                
                _myPurchasedCourses = response?.Data ?? new List<MyCourseDto>();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to initialize purchased courses list.");
                _myPurchasedCourses = new List<MyCourseDto>();
            }
        }

        public async Task<int> AddToCartAsync(int courseId, int scheduleId, int cartId)
        {
            var token = await GetAuthTokenAsync();
            if (string.IsNullOrEmpty(token)) return 0;

            var dto = new CreateCartItemDto
            {
                CartId = cartId,
                CourseId = courseId,
                ScheduleId = scheduleId
            };

            var json = JsonSerializer.Serialize(dto);
            using var request = new HttpRequestMessage(HttpMethod.Post, "api/cartitems")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            
            if (response.IsSuccessStatusCode)
            {
                _snackbar.Add("Berhasil ditambahkan ke keranjang.", Severity.Success);
                
                await InitializeCartStateAsync(); 

                int newCount = CurrentCart?.CartItems?.Count ?? _cartState.Count + 1;
                _cartState.SetCount(newCount);

                if (CurrentCart?.CartItems != null)
                {
                    var matched = CurrentCart.CartItems
                        .Where(ci => ci.CourseId == courseId && ci.ScheduleId == scheduleId)
                        .FirstOrDefault();
                    if (matched != null) 
                        return matched.Id;
                }
                return 1;
            }
            else
            {
                var errorMessage = await GetErrorMessageAsync(response);

                if (errorMessage.Contains("already in your cart", StringComparison.OrdinalIgnoreCase))
                {
                    return -1;
                }

                _snackbar.Add($"Gagal: {errorMessage}", Severity.Error);
                return 0;
            }
        }
        
        public async Task BuyNowAsync(int courseId, int scheduleId, int cartId)
        {
            if (_myPurchasedCourses.Any(c => c.CourseId == courseId && c.ScheduleId == scheduleId))
            {
                _snackbar.Add("Anda sudah memiliki kelas dengan jadwal ini.", Severity.Error);
                return;
            }

            try
            {
                var createdId = await AddToCartAsync(courseId, scheduleId, cartId);

                if (createdId > 0)
                {
                    _navigationManager.NavigateTo($"/checkout?selectCartItemId={createdId}");
                }
                else if (createdId == -1)
                {
                    _snackbar.Add("Item sudah ada di keranjang. Mengarahkan ke checkout...", Severity.Info);

                    await InitializeCartStateAsync();
                    var existingItem = CurrentCart?.CartItems
                        .FirstOrDefault(ci => ci.CourseId == courseId && ci.ScheduleId == scheduleId);
                    
                    if (existingItem != null)
                    {
                        _navigationManager.NavigateTo($"/checkout?selectCartItemId={existingItem.Id}");
                    }
                    else
                    {
                        _navigationManager.NavigateTo(AppRoutes.Checkout);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during BuyNow process");
                _snackbar.Add("Terjadi kesalahan saat memproses Buy Now.", Severity.Error);
            }
        }

        // --- Helper Internal ---

        private async Task<string?> GetAuthTokenAsync()
        {
            try
            {
                var protectedResult = await _protectedLocalStorage.GetAsync<string>("authToken");
                if (!protectedResult.Success || string.IsNullOrWhiteSpace(protectedResult.Value))
                {
                    _snackbar.Add("Anda belum masuk. Silakan login terlebih dahulu.", Severity.Error);
                    return null;
                }
                var token = protectedResult.Value;
                return token.StartsWith("Bearer ") ? token.Substring(7) : token;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Failed to get auth token.");
                _snackbar.Add("Sesi tidak valid. Silakan login ulang.", Severity.Error);
                return null;
            }
        }

        private async Task<string> GetErrorMessageAsync(HttpResponseMessage response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return "Akses ditolak. Silakan login ulang.";
            }

            try
            {
                var body = await response.Content.ReadAsStringAsync();
                var errorResp = JsonSerializer.Deserialize<ErrorResponse>(body, _jsonOptions);
                var msg = !string.IsNullOrWhiteSpace(errorResp?.Message) 
                    ? errorResp.Message 
                    : $"Server returned {response.StatusCode}";
                return msg;
            }
            catch
            {
                return $"Gagal: Server returned {response.StatusCode}";
            }
        }

        private static List<CourseDto> TakeRandom(List<CourseDto> source, int count)
        {
            if (source == null || source.Count == 0) return new List<CourseDto>();
            if (count >= source.Count) return source.ToList();

            var rng = new Random();
            var result = new List<CourseDto>(count);
            var indices = Enumerable.Range(0, source.Count).ToArray();
            for (int i = 0; i < count; i++)
            {
                int j = rng.Next(i, source.Count);
                int idx = indices[j];
                indices[j] = indices[i];
                result.Add(source[idx]);
            }
            return result;
        }
    }
}
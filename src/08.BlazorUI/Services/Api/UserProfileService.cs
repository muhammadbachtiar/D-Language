using MyApp.BlazorUI.Models;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MyApp.BlazorUI.Services.Api
{
    public interface IUserProfileService
    {
        Task<UserProfileModel> GetProfileAsync();
    }

    public class UserProfileService : IUserProfileService
    {
        private readonly HttpClient _httpClient;
        private readonly ProtectedLocalStorage _protectedLocalStorage;
        private readonly ILogger<UserProfileService> _logger;

        public UserProfileService(HttpClient httpClient, 
                                  ProtectedLocalStorage protectedLocalStorage, 
                                  ILogger<UserProfileService> logger)
        {
            _httpClient = httpClient;
            _protectedLocalStorage = protectedLocalStorage;
            _logger = logger;
        }

        public async Task<UserProfileModel> GetProfileAsync()
        {
            try
            {
                var token = await GetAuthTokenAsync();

                using var request = new HttpRequestMessage(HttpMethod.Get, "api/auth/profile");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var body = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                
                var user = root.GetProperty("user");
                var profile = new UserProfileModel
                {
                    Name = user.GetProperty("name").GetString(),
                    Email = user.GetProperty("email").GetString()
                };

                _logger.LogInformation("Successfully loaded user profile.");
                return profile;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user profile");
                throw new ApplicationException("Error loading user profile.", ex);
            }
        }

        private async Task<string> GetAuthTokenAsync()
        {
            var storeResult = await _protectedLocalStorage.GetAsync<string>("authToken");
            if (!storeResult.Success || string.IsNullOrWhiteSpace(storeResult.Value))
            {
                throw new ApplicationException("Token tidak ditemukan. Silakan login terlebih dahulu.");
            }

            var token = storeResult.Value;
            if (token.StartsWith("Bearer "))
            {
                token = token.Substring(7);
            }
            return token;
        }
    }
}
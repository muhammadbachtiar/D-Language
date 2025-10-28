using MyApp.WebAPI.DTOs;


namespace MyApp.Client.ApiClients.Interfaces;

public interface IAuthApiClient
{
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto request);
    Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto request);
    Task<UserDto?> GetCurrentUserAsync();
    Task<AuthResponseDto?> ResendConfirmationEmailAsync(string email);
    Task<bool> CheckEmailConfirmedAsync(string email);
    Task LogoutAsync();
}

using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
        Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request);
        Task RequestPasswordResetAsync(RequestPasswordResetDto request);
        Task ResetPasswordAsync(ResetPasswordDto request);
        Task<bool> LogoutAsync(int userId);

        Task<AuthResponseDto> ConfirmEmailAsync(int userId, string token);
        Task<AuthResponseDto> ResendConfirmationEmailAsync(string email);
       
    }
}

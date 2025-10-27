using System.Security.Claims;
using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces
{
    public interface ITokenService
    {
        Task<string> GenerateAccessTokenAsync(User user);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
        Task<bool> IsTokenValidAsync(string token);
        DateTime GetAccessTokenExpiryTime();
        DateTime GetRefreshTokenExpiryTime();
    }
}
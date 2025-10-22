using MediatR;
using Microsoft.AspNetCore.Identity;
using MyApp.WebAPI.Configuration;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.Auth.Commands;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Repositories.Interfaces;
using MyApp.WebAPI.Services;

namespace MyApp.WebAPI.Features.Auth.Handlers
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<User> _userManager;
        private readonly ITokenService _tokenService;
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<RefreshTokenCommandHandler> _logger;

        public RefreshTokenCommandHandler(
            IUnitOfWork unitOfWork,
            UserManager<User> userManager,
            ITokenService tokenService,
            JwtSettings jwtSettings,
            ILogger<RefreshTokenCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _tokenService = tokenService;
            _jwtSettings = jwtSettings;
            _logger = logger;
        }

        public async Task<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Request.RefreshToken))
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Refresh token is required"
                    };
                }

                // Find user by refresh token directly
                var user = await _unitOfWork.Users.GetByRefreshTokenAsync(request.Request.RefreshToken);
                if (user == null)
                {
                    _logger.LogWarning("Refresh token failed: No user found with provided refresh token");
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Invalid refresh token"
                    };
                }

                // Validate refresh token expiry
                if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                {
                    _logger.LogWarning("Refresh token expired for user: {UserId}", user.Id);
                    
                    // Clear expired refresh token
                    user.RefreshToken = null;
                    user.RefreshTokenExpiryTime = DateTime.UtcNow;
                    await _userManager.UpdateAsync(user);
                    
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Refresh token has expired"
                    };
                }

                if (!user.IsActive)
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Account is not active"
                    };
                }

                await _unitOfWork.BeginTransactionAsync();

                // Generate new tokens
                var newAccessToken = await _tokenService.GenerateAccessTokenAsync(user);
                var newRefreshToken = _tokenService.GenerateRefreshToken();

                // Update refresh token
                user.RefreshToken = newRefreshToken;
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
                user.UpdatedAt = DateTimeOffset.UtcNow;

                await _userManager.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Token refreshed successfully for user: {UserId}", user.Id);

                return new AuthResponseDto
                {
                    Success = true,
                    Message = "Token refreshed successfully",
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    AccessTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                    User = MapToUserDto(user)
                };
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error during token refresh");
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "An error occurred during token refresh"
                };
            }
        }

        private static UserDto MapToUserDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email ?? string.Empty,
                Role = user.Role.ToString(),
                IsActive = user.IsActive,
                Claims = new List<ClaimDto>()
            };
        }
    }
}
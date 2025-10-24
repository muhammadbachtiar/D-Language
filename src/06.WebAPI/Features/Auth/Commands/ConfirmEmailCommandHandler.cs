using MediatR;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using MyApp.WebAPI.Configuration;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.Auth.Commands;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;

namespace MyApp.WebAPI.Features.Auth.Handlers
{
    public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, AuthResponseDto>
    {
        private readonly UserManager<User> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<ConfirmEmailCommandHandler> _logger;
        private readonly IMapper _mapper;

        public ConfirmEmailCommandHandler(
            UserManager<User> userManager,
            ITokenService tokenService,
            IEmailService emailService,
            JwtSettings jwtSettings,
            ILogger<ConfirmEmailCommandHandler> logger,
            IMapper mapper)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _emailService = emailService;
            _jwtSettings = jwtSettings;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());
            if (user == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            if (user.EmailConfirmed)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email already confirmed"
                };
            }

            var result = await _userManager.ConfirmEmailAsync(user, request.Token);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogWarning("Email confirmation failed for user {UserId}: {Errors}", request.UserId, errors);
                
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid or expired confirmation token"
                };
            }

            // SEND WELCOME EMAIL
            try
            {
                await _emailService.SendWelcomeEmailAsync(user.Email!, user.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send welcome email to: {Email}", user.Email);
            }

            _logger.LogInformation("Email confirmed for user: {UserId}", request.UserId);

            var accessToken = await _tokenService.GenerateAccessTokenAsync(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
            await _userManager.UpdateAsync(user);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Email confirmed successfully! You can now login.",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                User = _mapper.Map<UserDto>(user)
            };
        }
    }
}
using MediatR;
using AutoMapper;
using MyApp.Shared.DTOs;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces;
using MyApp.Application.Features.Auth.Commands;
using Microsoft.Extensions.Logging;

namespace MyApp.Application.Features.Auth.Handlers
{
    public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, AuthResponseDto>
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly ILogger<ConfirmEmailCommandHandler> _logger;
        private readonly IMapper _mapper;

        public ConfirmEmailCommandHandler(
            IIdentityService identityService,
            ITokenService tokenService,
            IEmailService emailService,
            ILogger<ConfirmEmailCommandHandler> logger,
            IMapper mapper)
        {
            _identityService = identityService;
            _tokenService = tokenService;
            _emailService = emailService;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _identityService.FindUserByIdAsync(request.UserId.ToString());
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

            var result = await _identityService.ConfirmEmailAsync(user, request.Token);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors);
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

            user.RefreshTokenExpiryTime = _tokenService.GetRefreshTokenExpiryTime(); 
            await _identityService.UpdateUserAsync(user);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Email confirmed successfully! You can now login.",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiry = _tokenService.GetAccessTokenExpiryTime(),
                User = _mapper.Map<UserDto>(user)
            };
        }
    }
}
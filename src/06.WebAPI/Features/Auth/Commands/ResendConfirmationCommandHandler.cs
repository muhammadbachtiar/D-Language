using MediatR;
using Microsoft.AspNetCore.Identity;
using MyApp.WebAPI.Configuration;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.Auth.Commands;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;

namespace MyApp.WebAPI.Features.Auth.Handlers
{
    public class ResendConfirmationEmailCommandHandler : IRequestHandler<ResendConfirmationEmailCommand, AuthResponseDto>
    {
        private readonly UserManager<User> _userManager;
        private readonly IEmailService _emailService;
        private readonly AppSettings _appSettings;
        private readonly ILogger<ResendConfirmationEmailCommandHandler> _logger;

        public ResendConfirmationEmailCommandHandler(
            UserManager<User> userManager,
            IEmailService emailService,
            AppSettings appSettings,
            ILogger<ResendConfirmationEmailCommandHandler> logger)
        {
            _userManager = userManager;
            _emailService = emailService;
            _appSettings = appSettings;
            _logger = logger;
        }

        public async Task<AuthResponseDto> Handle(ResendConfirmationEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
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

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = $"{_appSettings.ApplicationUrl}/api/auth/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(token)}";

            try
            {
                await _emailService.SendEmailConfirmationAsync(user.Email!, user.Name, confirmationLink);
                _logger.LogInformation("Confirmation email resent to: {Email}", user.Email);

                return new AuthResponseDto
                {
                    Success = true,
                    Message = "Confirmation email has been resent. Please check your inbox."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to resend confirmation email to: {Email}", user.Email);
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Failed to send confirmation email. Please try again later."
                };
            }
        }
    }
}
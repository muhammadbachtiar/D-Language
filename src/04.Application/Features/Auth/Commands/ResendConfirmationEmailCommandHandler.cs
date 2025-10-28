using MediatR;
using MyApp.Application.Interfaces;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Auth.Commands;
using Microsoft.Extensions.Logging;

namespace MyApp.Application.Features.Auth.Handlers
{
    public class ResendConfirmationEmailCommandHandler : IRequestHandler<ResendConfirmationEmailCommand, AuthResponseDto>
    {
        private readonly IIdentityService _identityService;
        private readonly IEmailService _emailService;
        private readonly ILogger<ResendConfirmationEmailCommandHandler> _logger;

        public ResendConfirmationEmailCommandHandler(
            IIdentityService identityService,
            IEmailService emailService,
            ILogger<ResendConfirmationEmailCommandHandler> logger)
        {
            _identityService = identityService;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<AuthResponseDto> Handle(ResendConfirmationEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _identityService.FindUserByEmailAsync(request.Email);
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

            var token = await _identityService.GenerateEmailConfirmationTokenAsync(user);

            try
            {
                await _emailService.SendEmailConfirmationAsync(user.Email!, user.Name, user.Id.ToString(), token);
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
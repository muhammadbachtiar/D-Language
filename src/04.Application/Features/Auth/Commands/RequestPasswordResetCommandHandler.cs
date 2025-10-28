using MediatR;
using MyApp.Application.Interfaces;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Auth.Commands;
using MyApp.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace MyApp.Application.Features.Auth.Handlers
{
    public class RequestPasswordResetCommandHandler : IRequestHandler<RequestPasswordResetCommand, AuthResponseDto>
    {
        private readonly IIdentityService _identityService;
        private readonly IEmailService _emailService;
        private readonly ILogger<RequestPasswordResetCommandHandler> _logger;

        public RequestPasswordResetCommandHandler(
            IIdentityService identityService,
            IEmailService emailService,
            ILogger<RequestPasswordResetCommandHandler> logger)
        {
            _identityService = identityService;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<AuthResponseDto> Handle(RequestPasswordResetCommand request, CancellationToken cancellationToken)
        {
            var user = await _identityService.FindUserByEmailAsync(request.Request.Email);

            if (user == null)
            {
                _logger.LogInformation("Password reset requested for non-existing email: {Email}", request.Request.Email);
                return new AuthResponseDto
                {
                    Success = true,
                    Message = "Reset password has been sent. Please check your inbox."
                };
            }

            var token = await _identityService.GeneratePasswordResetTokenAsync(user);

            await _emailService.SendPasswordResetAsync(user.Email!, user.Name, user.Email!, token);
            
            _logger.LogInformation("Password reset link email sent to {Email}", user.Email);
            
            return new AuthResponseDto
            {
                Success = true,
                Message = "Reset password has been sent. Please check your inbox."
            };
        }
    }
}
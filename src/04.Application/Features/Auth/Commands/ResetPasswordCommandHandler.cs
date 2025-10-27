using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Auth.Commands;
using MyApp.Domain.Entities;
using Microsoft.Extensions.Logging;
using MyApp.Application.Interfaces;

namespace MyApp.Application.Features.Auth.Handlers
{
    public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, AuthResponseDto>
    {
        private readonly IIdentityService _identityService;
        private readonly ILogger<ResetPasswordCommandHandler> _logger;

        public ResetPasswordCommandHandler(
            IIdentityService identityService,
            ILogger<ResetPasswordCommandHandler> logger)
        {
            _identityService = identityService;
            _logger = logger;
        }

        public async Task<AuthResponseDto> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            if (request.Request.Password != request.Request.ConfirmPassword)
            {
                _logger.LogWarning("Password and ConfirmPassword do not match");
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Password and Confirm Password do not match."
                };
            }

            var user = await _identityService.FindUserByEmailAsync(request.Request.Email);
            if (user == null)
            {
                _logger.LogInformation("Password reset attempted for non-existing email: {Email}", request.Request.Email);
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Make sure you access the right link." 
                };
            }

            var result = await _identityService.ResetPasswordAsync(user, request.Request.Token, request.Request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors);
                _logger.LogWarning("Failed to reset password for email: {Email}. Errors: {Errors}", request.Request.Email, errors);
                return new AuthResponseDto
                {
                    Success = false,
                    Message = $"{errors}"
                };
            }

            _logger.LogInformation("Password successfully reset for user: {Email}", user.Email);
            return new AuthResponseDto
            {
                Success = true,
                Message = "Password reset successful."
            };
        }
    }
}
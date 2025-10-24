using MediatR;
using Microsoft.AspNetCore.Identity;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.Auth.Commands;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Features.Auth.Handlers
{
    public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, AuthResponseDto>
    {
        private readonly UserManager<User> _userManager;
        private readonly DlanguageDbContext _context;
        private readonly ILogger<ResetPasswordCommandHandler> _logger;

        public ResetPasswordCommandHandler(
            UserManager<User> userManager,
            DlanguageDbContext context,
            ILogger<ResetPasswordCommandHandler> logger)
        {
            _userManager = userManager;
            _context = context;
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

            var user = await _userManager.FindByEmailAsync(request.Request.Email);
            if (user == null)
            {
                _logger.LogInformation("Password reset attempted for non-existing email: {Email}", request.Request.Email);
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Make sure you access the right link." 
                };
            }

            var result = await _userManager.ResetPasswordAsync(user, request.Request.Token, request.Request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogWarning("Failed to reset password for email: {Email}. Errors: {Errors}", request.Request.Email, errors);
                return new AuthResponseDto
                {
                    Success = false,
                    Message = $"{errors}"
                };
            }

            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Password successfully reset for user: {Email}", user.Email);
            return new AuthResponseDto
            {
                Success = true,
                Message = "Password reset successful."
            };
        }
    }
}
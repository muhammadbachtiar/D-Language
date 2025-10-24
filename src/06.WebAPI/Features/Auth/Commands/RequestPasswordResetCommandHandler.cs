using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Configuration;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.Auth.Commands;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;

namespace MyApp.WebAPI.Features.Auth.Handlers
{
    public class RequestPasswordResetCommandHandler : IRequestHandler<RequestPasswordResetCommand, AuthResponseDto>
    {
        private readonly UserManager<User> _userManager;
        private readonly IEmailService _emailService;
        private readonly AppSettings _appSettings;
        private readonly DlanguageDbContext _context;
        private readonly ILogger<RequestPasswordResetCommandHandler> _logger;

        public RequestPasswordResetCommandHandler(
            UserManager<User> userManager,
            IEmailService emailService,
            AppSettings appSettings,
            DlanguageDbContext context,
            ILogger<RequestPasswordResetCommandHandler> logger)
        {
            _userManager = userManager;
            _emailService = emailService;
            _appSettings = appSettings;
            _context = context;
            _logger = logger;
        }

        public async Task<AuthResponseDto> Handle(RequestPasswordResetCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Request.Email);

            if (user == null)
            {
                _logger.LogInformation("Password reset requested for non-existing email: {Email}", request.Request.Email);
                return new AuthResponseDto
                {
                    Success = true,
                    Message = "Reset password has been sent. Please check your inbox."
                };
            }

            var Token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(Token).Replace("+", "%2B");

            var resetLink = $"{_appSettings.ClientUrl}/create-password?email={user.Email}&token={encodedToken}";

            await _emailService.SendPasswordResetAsync(user.Email!, user.Name, resetLink);
            _logger.LogInformation("Password reset link generated for {Email}: {Link}", user.Email, resetLink);
            
            return new AuthResponseDto
            {
                Success = true,
                Message = "Reset password has been sent. Please check your inbox."
            };
        }
    }
}
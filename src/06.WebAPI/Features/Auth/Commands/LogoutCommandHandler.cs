using MediatR;
using Microsoft.AspNetCore.Identity;
using MyApp.WebAPI.Features.Auth.Commands;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Features.Auth.Handlers
{
    public class LogoutUserCommandHandler : IRequestHandler<LogoutCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<LogoutUserCommandHandler> _logger;

        public LogoutUserCommandHandler(
            IUnitOfWork unitOfWork,
            UserManager<User> userManager,
            ILogger<LogoutUserCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<bool> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(request.UserId);
                if (user == null)
                {
                    _logger.LogWarning("Logout failed: User not found with ID: {UserId}", request.UserId);
                    return false;
                }

                await _unitOfWork.BeginTransactionAsync();

                // Clear refresh token
                user.RefreshToken = null;
                user.RefreshTokenExpiryTime = DateTime.UtcNow;
                user.UpdatedAt = DateTimeOffset.UtcNow;

                await _userManager.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("User logged out successfully: {UserId}", request.UserId);
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error during logout for user: {UserId}", request.UserId);
                return false;
            }
        }
    }
}
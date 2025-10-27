using MediatR;
using MyApp.Application.Features.Auth.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Application.Interfaces;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Auth.Handlers
{
    public class LogoutUserCommandHandler : IRequestHandler<LogoutCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdentityService _identityService;
        private readonly ILogger<LogoutUserCommandHandler> _logger;

        public LogoutUserCommandHandler(
            IUnitOfWork unitOfWork,
            IIdentityService identityService,
            ILogger<LogoutUserCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _identityService = identityService;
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
                    throw new NotFoundException("User not found.", new { request.UserId });
                }

                await _unitOfWork.BeginTransactionAsync();

                // Clear refresh token
                user.RefreshToken = null;
                user.RefreshTokenExpiryTime = DateTime.UtcNow;
                user.UpdatedAt = DateTimeOffset.UtcNow;

                await _identityService.UpdateUserAsync(user);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("User logged out successfully: {UserId}", request.UserId);
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error during logout for user: {UserId}", request.UserId);
                throw new ExternalServiceException(
                    "An error occurred during logout.", 
                    ex, 
                    new { request.UserId }
                );
            }
        }
    }
}
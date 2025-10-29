using MediatR;
using Microsoft.AspNetCore.Identity;
using MyApp.Application.Features.Users.Commands;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Domain.Entities;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Users.Handlers
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<DeleteUserCommandHandler> _logger;

        public DeleteUserCommandHandler(
            IUnitOfWork unitOfWork,
            UserManager<User> userManager,
            ILogger<DeleteUserCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.Id.ToString());
            if (user == null)
            {
                _logger.LogWarning("User not found for deletion: ID {UserId}", request.Id);
                throw new NotFoundException("User not found.");
            }

            // Check for associated Invoices (on_delete: restrict)
            if (await _unitOfWork.Users.HasInvoicesAsync(request.Id))
            {
                _logger.LogWarning("Attempt to delete user with ID: {UserId} which has associated invoices", request.Id);
                return false;
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError("Failed to delete user {UserId}: {Errors}", request.Id, errors);
                    await _unitOfWork.RollbackTransactionAsync();
                    return false;
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("User deleted: {UserName} with ID: {UserId}", user.Name, user.Id);
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting user with ID: {UserId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while deleting the user.",
                    ex,
                    new { UserId = request.Id }
                );
            }
        }
    }
}
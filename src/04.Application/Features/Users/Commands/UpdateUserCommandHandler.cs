using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using MyApp.Shared.DTOs;
using MyApp.Domain.Entities;
using MyApp.Application.Features.Users.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Users.Handlers
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateUserCommandHandler> _logger;

        public UpdateUserCommandHandler(
            IUnitOfWork unitOfWork,
            UserManager<User> userManager,
            IMapper mapper,
            ILogger<UpdateUserCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UserDto?> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.Id.ToString());
            if (user == null)
            {
                _logger.LogWarning("User not found for update: ID {UserId}", request.Id);
                
                return null;
            }

            await ValidateEmailUniquenessAsync(request.UserDto.Email, request.Id);
            ValidateRole(request.UserDto.Role);

            await ValidateAdminDeactivationAsync(user, request);

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                _mapper.Map(request.UserDto, user);
                user.UpdatedAt = DateTimeOffset.UtcNow;
                await UpdateUserIdentityAsync(user);

                if (!string.IsNullOrEmpty(request.UserDto.Password))
                {
                    await UpdateUserPasswordAsync(user, request.UserDto.Password);
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("User updated: {UserName} with ID: {UserId}", user.Name, user.Id);
                return _mapper.Map<UserDto>(user);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating user with ID: {UserId}", request.Id);

                if (ex is BusinessLogicException || ex is ValidationException) throw;
                throw new ExternalServiceException(
                    "An error occurred while updating the user.",
                    ex,
                    new { request.Id }
                );
            }
        }
        
        private async Task ValidateEmailUniquenessAsync(string email, int excludeUserId)
        {
            if (await _unitOfWork.Users.ExistsWithEmailAsync(email, excludeUserId))
            {
                _logger.LogWarning("Attempt to update user with existing email: {Email}", email);

                throw new BusinessLogicException("Email is already in use by another user.");
            }
        }

        private void ValidateRole(string? role)
        {
            if (role != null && role != "User" && role != "Admin")
            {
                _logger.LogWarning("Invalid role specified for update: {Role}", role);

                var errors = new Dictionary<string, string[]> { ["Role"] = new[] { "Role must be 'User' or 'Admin'." } };
                throw new ValidationException(errors);
            }
        }

        private async Task ValidateAdminDeactivationAsync(User user, UpdateUserCommand request)
        {
            // Cek hanya jika user adalah Admin, sedang aktif, dan request mencoba menonaktifkannya
            if (user.Role == UserRole.Admin && user.IsActive && request.UserDto.IsActive == false)
            {
                // Admin mencoba menonaktifkan diri sendiri
                if (request.Id == request.ActorId)
                {
                    _logger.LogWarning("Admin user {UserId} (Actor) attempted to deactivate themselves.", request.ActorId);
 
                    throw new BusinessLogicException("Anda tidak dapat menonaktifkan akun Anda sendiri sebagai admin.");
                }
                // Admin mencoba menonaktifkan admin lain
                else
                {
                    var canDeactivate = await _unitOfWork.Users.CanDeactivateAdminAsync(request.Id);
                    if (!canDeactivate)
                    {
                        _logger.LogWarning("Attempt to deactivate the last active admin: {UserId}", request.Id);

                        throw new BusinessLogicException("Tidak dapat menonaktifkan admin terakhir yang aktif. Sistem harus memiliki minimal 1 admin aktif.");
                    }
                }
            }
        }

        private async Task UpdateUserIdentityAsync(User user)
        {
             var result = await _userManager.UpdateAsync(user);
             if (!result.Succeeded)
             {
                 var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to update user identity for User ID {UserId}: {Errors}", user.Id, errors);
                 
                 throw new BusinessLogicException($"Failed to update user: {errors}");
             }
        }

        private async Task UpdateUserPasswordAsync(User user, string newPassword)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var passwordResult = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!passwordResult.Succeeded)
            {
                var errors = string.Join(", ", passwordResult.Errors.Select(e => e.Description));
                _logger.LogError("Failed to update password for User ID {UserId}: {Errors}", user.Id, errors);

                throw new BusinessLogicException($"Failed to update password: {errors}");
            }
             _logger.LogInformation("Password updated successfully for User ID: {UserId}", user.Id);
        }
    }
}
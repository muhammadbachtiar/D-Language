using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using MyApp.Shared.DTOs;
using MyApp.Domain.Entities;
using MyApp.Application.Features.Users.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging; 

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

            if (await _unitOfWork.Users.ExistsWithEmailAsync(request.UserDto.Email, request.Id))
            {
                _logger.LogWarning("Attempt to update user with existing email: {Email}", request.UserDto.Email);
                throw new InvalidOperationException("Email is already in use by another user.");
            }

            if (request.UserDto.Role != null && request.UserDto.Role != "User" && request.UserDto.Role != "Admin")
            {
                _logger.LogWarning("Invalid role specified for update: {Role}", request.UserDto.Role);
                throw new InvalidOperationException("Role must be 'User' or 'Admin'.");
            }

            if (user.Role == UserRole.Admin && user.IsActive && request.UserDto.IsActive == false)
            {
                // Admin mencoba menonaktifkan diri sendiri
                if (request.Id == request.ActorId)
                {
                    _logger.LogWarning("Admin user {UserId} (Actor) attempted to deactivate themselves.", request.ActorId);
                    throw new InvalidOperationException("Anda tidak dapat menonaktifkan akun Anda sendiri sebagai admin.");
                }
                
                // Admin mencoba menonaktifkan admin lain
                else
                {
                    // periksa apakah target adalah admin terakhir
                    var canDeactivate = await _unitOfWork.Users.CanDeactivateAdminAsync(request.Id);
                    if (!canDeactivate)
                    {
                        _logger.LogWarning("Attempt to deactivate the last active admin: {UserId}", request.Id);
                        throw new InvalidOperationException("Tidak dapat menonaktifkan admin terakhir yang aktif. Sistem harus memiliki minimal 1 admin aktif.");
                    }
                }
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                _mapper.Map(request.UserDto, user);
                user.UpdatedAt = DateTimeOffset.UtcNow;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to update user: {errors}");
                }

                if (!string.IsNullOrEmpty(request.UserDto.Password))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResult = await _userManager.ResetPasswordAsync(user, token, request.UserDto.Password);
                    
                    if (!passwordResult.Succeeded)
                    {
                        var errors = string.Join(", ", passwordResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Failed to update password: {errors}");
                    }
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
                throw;
            }
        }
    }
}
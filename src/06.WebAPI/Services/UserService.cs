using AutoMapper;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyApp.WebAPI.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace MyApp.WebAPI.Services
{
    public class UserService : IUserService
    {
        private readonly DlanguageDbContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<UserService> _logger;

        public UserService(DlanguageDbContext context, UserManager<User> userManager, IMapper mapper, ILogger<UserService> logger)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .OrderBy(u => u.Id)
                .ToListAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users
                .Where(u => u.Id == id)
                .FirstOrDefaultAsync();

            if (user == null) throw new NotFoundException($"User dengan ID: {id} tidak ditemukan", new { id });

            return user != null ? _mapper.Map<UserDto>(user) : null;
        }

        public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
        {
            if (await EmailExistsAsync(createUserDto.Email))
            {
                _logger.LogWarning("Attempt to create user with existing email: {Email}", createUserDto.Email);
                throw new InvalidOperationException("Email is already in use.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var user = new User
                {
                    UserName = createUserDto.Email,
                    Email = createUserDto.Email,
                    Name = createUserDto.Name,
                    Role = UserRole.User,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                // Gunakan UserManager untuk create user dengan password
                var result = await _userManager.CreateAsync(user, createUserDto.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create user: {errors}");
                }

                // Create cart untuk user
                var cart = new Cart
                {
                    UserId = user.Id,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                _logger.LogInformation("User created: {UserName} with ID: {UserId}", user.Name, user.Id);

                return _mapper.Map<UserDto>(user);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error creating user and cart for email: {Email}", createUserDto.Email);
                throw;
            }
        }

        public async Task<UserDto> CreateUserAdminAsync(CreateUserAdminDto createUserAdminDto)
        {
            if (await EmailExistsAsync(createUserAdminDto.Email))
            {
                _logger.LogWarning("Attempt to create user with existing email: {Email}", createUserAdminDto.Email);
                throw new InvalidOperationException("Email is already in use.");
            }

            if (createUserAdminDto.Role != "User" && createUserAdminDto.Role != "Admin")
            {
                _logger.LogWarning("Invalid role specified: {Role}", createUserAdminDto.Role);
                throw new InvalidOperationException("Role must be 'User' or 'Admin'.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var userRole = Enum.Parse<UserRole>(createUserAdminDto.Role);
                
                var user = new User
                {
                    UserName = createUserAdminDto.Email,
                    Email = createUserAdminDto.Email,
                    Name = createUserAdminDto.Name,
                    Role = userRole,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                // Gunakan UserManager untuk create user dengan password
                var result = await _userManager.CreateAsync(user, createUserAdminDto.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create user: {errors}");
                }

                // Create cart hanya untuk role User
                if (user.Role == UserRole.User)
                {
                    var cart = new Cart
                    {
                        UserId = user.Id,
                        CreatedAt = DateTimeOffset.UtcNow,
                        UpdatedAt = DateTimeOffset.UtcNow
                    };
                    _context.Carts.Add(cart);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Cart created automatically for user {UserId}", user.Id);
                }

                await transaction.CommitAsync();

                _logger.LogInformation("User created by admin: {UserName} with ID: {UserId} and Role: {Role}",
                    user.Name, user.Id, user.Role);

                return _mapper.Map<UserDto>(user);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error creating user (admin-created) with email: {Email}", createUserAdminDto.Email);
                throw;
            }
        }

        public async Task<UserDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                _logger.LogWarning("User not found for update: ID {UserId}", id);
                return null;
            }

            if (await EmailExistsAsync(updateUserDto.Email, id))
            {
                _logger.LogWarning("Attempt to update user with existing email: {Email}", updateUserDto.Email);
                throw new InvalidOperationException("Email is already in use by another user.");
            }

            if (updateUserDto.Role != null && updateUserDto.Role != "User" && updateUserDto.Role != "Admin")
            {
                _logger.LogWarning("Invalid role specified for update: {Role}", updateUserDto.Role);
                throw new InvalidOperationException("Role must be 'User' or 'Admin'.");
            }

            // Update properties
            user.Name = updateUserDto.Name ?? user.Name;
            user.Email = updateUserDto.Email ?? user.Email;
            user.UserName = updateUserDto.Email ?? user.UserName;
            
            if (updateUserDto.Role != null)
            {
                user.Role = Enum.Parse<UserRole>(updateUserDto.Role);
            }

            user.UpdatedAt = DateTimeOffset.UtcNow;

            // Update user
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to update user: {errors}");
            }

            // Update password jika ada
            if (!string.IsNullOrEmpty(updateUserDto.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await _userManager.ResetPasswordAsync(user, token, updateUserDto.Password);
                
                if (!passwordResult.Succeeded)
                {
                    var errors = string.Join(", ", passwordResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to update password: {errors}");
                }
            }

            _logger.LogInformation("User updated: {UserName} with ID: {UserId}", user.Name, user.Id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                _logger.LogWarning("User not found for deletion: ID {UserId}", id);
                return false;
            }

            // Check for associated Invoices (on_delete: restrict)
            var hasInvoices = await _context.Invoices.AnyAsync(i => i.UserId == id);
            if (hasInvoices)
            {
                _logger.LogWarning("Attempt to delete user with ID: {UserId} which has associated invoices", id);
                return false;
            }

            // Delete user menggunakan UserManager
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to delete user {UserId}: {Errors}", id, errors);
                return false;
            }

            _logger.LogInformation("User deleted: {UserName} with ID: {UserId}", user.Name, user.Id);
            return true;
        }

        public async Task<bool> UserExistsAsync(int id)
        {
            return await _context.Users.AnyAsync(u => u.Id == id);
        }


        public async Task<bool> EmailExistsAsync(string email, int? excludeUserId = null)
        {
            return await _context.Users
                .Where(u => u.Email == email && (excludeUserId == null || u.Id != excludeUserId))
                .AnyAsync();
        }

        private string HashPassword(string password)
        {
            return password;
        }
    }
}
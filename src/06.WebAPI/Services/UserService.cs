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

        public async Task<PagedResponse<IEnumerable<UserDto>>> GetAllUsersAsync(PaginationParameters parameters, string? role = null, string? searchTerm = null)
        {
            var query = _context.Users.AsQueryable();
            
            // Filter by role if provided
            if (!string.IsNullOrEmpty(role))
            {
                if (Enum.TryParse<UserRole>(role, true, out var userRole))
                {
                    query = query.Where(u => u.Role == userRole);
                }
            }
            
            // Search by name or email
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(u => 
                    u.Name.Contains(searchTerm) || 
                    u.Email.Contains(searchTerm)
                );
            }
            
            var totalRecords = await query.CountAsync();
            
            var users = await query
                .OrderBy(u => u.Id)
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();
            
            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
            
            return PagedResponse<IEnumerable<UserDto>>.Create(
                userDtos, 
                parameters.PageNumber, 
                parameters.PageSize, 
                totalRecords
            );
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
            _logger.LogInformation("Admin creating user with email: {Email}", createUserAdminDto.Email);

            var existingUser = await _userManager.FindByEmailAsync(createUserAdminDto.Email);
            if (existingUser != null)
            {
                _logger.LogWarning("Attempt to create user with existing email: {Email}", createUserAdminDto.Email);
                throw new InvalidOperationException("Email is already in use.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var user = new User
                {
                    UserName = createUserAdminDto.Email,
                    Email = createUserAdminDto.Email,
                    Name = createUserAdminDto.Name,
                    Role = UserRole.Admin,
                    IsActive = createUserAdminDto.IsActive,
                    EmailConfirmed = true, 
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                var result = await _userManager.CreateAsync(user, createUserAdminDto.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogWarning("User creation by admin failed for {Email}: {Errors}", createUserAdminDto.Email, errors);

                    await transaction.RollbackAsync();

                    throw new InvalidOperationException($"Failed to create user: {errors}");
                }

                await transaction.CommitAsync();

                _logger.LogInformation("User created by admin: {UserName} with ID: {UserId}", user.Name, user.Id);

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

            // Validasi: Cek apakah ini admin terakhir yang aktif
            if (user.Role == UserRole.Admin && user.IsActive && updateUserDto.IsActive == false)
            {
                var canDeactivate = await CanDeactivateAdminAsync(id);
                if (!canDeactivate)
                {
                    _logger.LogWarning("Attempt to deactivate the last active admin: {UserId}", id);
                    throw new InvalidOperationException("Tidak dapat menonaktifkan admin terakhir yang aktif. Sistem harus memiliki minimal 1 admin aktif.");
                }
            }

            user.Name = updateUserDto.Name ?? user.Name;
            user.Email = updateUserDto.Email ?? user.Email;
            user.UserName = updateUserDto.Email ?? user.UserName;
            
            if (updateUserDto.Role != null)
            {
                user.Role = Enum.Parse<UserRole>(updateUserDto.Role);
            }

            if (updateUserDto.IsActive.HasValue)
            {
                user.IsActive = updateUserDto.IsActive.Value;
                _logger.LogInformation("Updating IsActive to {IsActive} for user {UserId}", updateUserDto.IsActive.Value, id);
            }

            user.UpdatedAt = DateTimeOffset.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to update user: {errors}");
            }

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
        public async Task<bool> CanDeactivateAdminAsync(int adminId)
        {
            // Hitung jumlah admin aktif selain admin yang akan dinonaktifkan
            var activeAdminCount = await _context.Users
                .Where(u => u.Role == UserRole.Admin && u.IsActive && u.Id != adminId)
                .CountAsync();
            
            // Minimal harus ada 1 admin aktif
            return activeAdminCount > 0;
        }

        private string HashPassword(string password)
        {
            return password;
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using System;
using Microsoft.Extensions.Logging;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Configuration;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all users");
            var users = await _userService.GetAllUsersAsync();
            return Ok(ApiResponse<IEnumerable<UserDto>>.SuccessResult(users));
        }

        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserById(int id)
        {
            _logger.LogInformation("Fetching user with ID: {UserId}", id);
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return NotFound(ApiResponse<object>.ErrorResult($"User with ID {id} not found"));
            }
            return Ok(ApiResponse<UserDto>.SuccessResult(user));
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateUser(CreateUserDto createUserDto)
        {
            try
            {
                _logger.LogInformation("Creating new user with email: {Email}", createUserDto.Email);
                var user = await _userService.CreateUserAsync(createUserDto);
                var response = ApiResponse<UserDto>.SuccessResult(user, "User created successfully");
                return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to create user: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }

        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPost("admin")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateUserAdmin(CreateUserAdminDto createUserAdminDto)
        {
            try
            {
                _logger.LogInformation("Creating new user by admin with email: {Email} and role: {Role}", 
                    createUserAdminDto.Email, createUserAdminDto.Role);
                var user = await _userService.CreateUserAdminAsync(createUserAdminDto);
                var response = ApiResponse<UserDto>.SuccessResult(user, "User created successfully by admin");
                return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to create user by admin: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto updateUserDto)
        {
            try
            {
                _logger.LogInformation("Updating user with ID: {UserId}", id);
                var user = await _userService.UpdateUserAsync(id, updateUserDto);
                if (user == null)
                {
                    _logger.LogWarning("User with ID {UserId} not found for update", id);
                    return NotFound(ApiResponse<object>.ErrorResult($"User with ID {id} not found"));
                }
                return Ok(ApiResponse<UserDto>.SuccessResult(user, "User updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to update user: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }
        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteUser(int id)
        {
            _logger.LogInformation("Deleting user with ID: {UserId}", id);
            var result = await _userService.DeleteUserAsync(id);
            if (!result)
            {
                _logger.LogWarning("User with ID {UserId} not found or cannot be deleted", id);
                return NotFound(ApiResponse<object>.ErrorResult($"User with ID {id} not found or has associated invoices"));
            }
            return NoContent();
        }
    }
}
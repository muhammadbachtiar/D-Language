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
        [ProducesResponseType(typeof(PagedResponse<IEnumerable<UserDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParameters parameters, [FromQuery] string? role = null, [FromQuery] string? searchTerm = null)
        {
            try
            {
                var result = await _userService.GetAllUsersAsync(parameters, role, searchTerm);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                return StatusCode(500, ApiResponse<string>.ErrorResult("An error occurred while retrieving users"));
            }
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

        [Authorize(Policy = AuthorizationPolicies.RequireAdminRole)]
        [HttpPost("create-admin")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateUserAdmin(CreateUserAdminDto createUserAdminDto)
        {
            try
            {
                _logger.LogInformation("Creating new user by admin with email: {Email} and role Admin", 
                    createUserAdminDto.Email);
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
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponse<string>.ErrorResult("Invalid input data", ModelState));
                }

                var result = await _userService.UpdateUserAsync(id, updateUserDto);
                
                if (result == null)
                {
                    return NotFound(ApiResponse<string>.ErrorResult($"User with ID {id} not found"));
                }

                return Ok(ApiResponse<UserDto>.SuccessResult(result, "User updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation while updating user {UserId}", id);
                return BadRequest(ApiResponse<string>.ErrorResult(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user with ID: {UserId}", id);
                return StatusCode(500, ApiResponse<string>.ErrorResult("An error occurred while updating the user"));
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
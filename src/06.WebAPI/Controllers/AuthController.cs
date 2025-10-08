using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Services;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("request-password-reset")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RequestPasswordReset([FromBody] RequestPasswordResetDto requestDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResult("Invalid request data."));

            try
            {
                _logger.LogInformation("Password reset requested for email: {Email}", requestDto.Email);
                await _authService.RequestPasswordResetAsync(requestDto);
                return Ok(ApiResponse<object>.SuccessResult(null, 
                    "A reset link has been sent. Check your email"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting password reset for email: {Email}", requestDto.Email);
                return BadRequest(ApiResponse<object>.ErrorResult("Failed to request password reset."));
            }
        }

        [HttpPost("reset-password")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResult("Invalid request data."));

            try
            {
                _logger.LogInformation("Attempting password reset using token: {Token}", resetDto.Token);
                await _authService.ResetPasswordAsync(resetDto);
                return Ok(ApiResponse<object>.SuccessResult(null, "Password reset successfully."));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Invalid operation during password reset: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password with token: {Token}", resetDto.Token);
                return BadRequest(ApiResponse<object>.ErrorResult("Failed to reset password."));
            }
        }
    }
}

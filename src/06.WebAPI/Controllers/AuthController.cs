using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Shared.DTOs;
using MyApp.Domain.Entities;
using System.Security.Claims;
using MyApp.Application.Features.Auth.Commands;
using MyApp.Application.Features.Auth.Queries;
using MyApp.Base;
using MyApp.Infrastructure.Configuration;

namespace MyApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly AppSettings _appSettings;

        public AuthController(IMediator mediator, AppSettings appSettings)
        {
            _mediator = mediator;
            _appSettings = appSettings;
        }

        /// <remarks>
        /// Register untuk user baru (tidak termasuk admin, admin **hanya bisa** ditambahkan oleh **admin lain**)
        /// </remarks>
        [HttpPost("Register")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterRequestDto request)
        {
            var command = new RegisterCommand(request);
            var result = await _mediator.Send(command);

            if (result.Success)
            {
                return Ok(new ApiResponse<AuthResponseDto>
                {
                    Success = true,
                    Data = result,
                    Message = "Registration successful"
                });
            }

            return BadRequest(new ApiResponse<AuthResponseDto>
            {
                Success = false,
                Data = result,
                Message = result.Message
            });
        }

        /// <summary>
        /// Confirm email address
        /// </summary>
        [AllowAnonymous]
        [HttpGet("confirm-email")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ConfirmEmail([FromQuery] int userId, [FromQuery] string token)
        {
            var command = new ConfirmEmailCommand(userId, token);
            var result = await _mediator.Send(command);

            if (result.Success)
            {
                return Redirect($"{_appSettings.ClientUrl}/email-confirmation-success");
            }
            else
            {
                if (result.Message.Contains("expired", StringComparison.OrdinalIgnoreCase) || 
                    result.Message.Contains("Invalid", StringComparison.OrdinalIgnoreCase)) 
                {
                    return Redirect($"{_appSettings.ClientUrl}/token-expired?type=email");
                }
                else if (result.Message.Contains("already confirmed", StringComparison.OrdinalIgnoreCase))
                {
                    return Redirect($"{_appSettings.ClientUrl}/login");
                }

                return Redirect($"{_appSettings.ClientUrl}/token-expired");
            }
        }

        /// <summary>
        /// Resend email confirmation link
        /// </summary>
        [AllowAnonymous]
        [HttpPost("resend-confirmation")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResendConfirmation([FromBody] ResendConfirmationDto request)
        {
            var command = new ResendConfirmationEmailCommand(request.Email);
            var result = await _mediator.Send(command);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        
        [AllowAnonymous]
        [HttpGet("check-email-confirmed")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CheckEmailConfirmed([FromQuery] string email)
        {
            var query = new CheckEmailConfirmedQuery(email);
            var result = await _mediator.Send(query);

            if (!result.Success && result.Message == "User not found")
            {
                return NotFound(result);
            }
            if (!result.Success)
            {
                 return BadRequest(result);
            }
            
            return Ok(result);
        }


        /// <remarks>
        /// Login untuk **user** atau **admin**
        /// </remarks>
        [HttpPost("Login")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginRequestDto request)
        {
            var command = new LoginCommand(request);
            var result = await _mediator.Send(command);

            if (result.Success)
            {
                return Ok(new ApiResponse<AuthResponseDto>
                {
                    Success = true,
                    Data = result,
                    Message = "Login successful"
                });
            }

            if (result.Message.Contains("confirm your email", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new ApiResponse<AuthResponseDto>
                {
                    Success = false,
                    Data = result,
                    Message = result.Message
                });
            }

            return Unauthorized(new ApiResponse<AuthResponseDto>
            {
                Success = false,
                Data = result,
                Message = result.Message
            });
        }

        /// <remarks>
        /// Refresh token untuk **user** atau **admin**
        /// </remarks>
        [HttpPost("Refresh-Token")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> RefreshToken([FromBody] RefreshTokenRequestDto request)
        {
            var command = new RefreshTokenCommand(request);
            var result = await _mediator.Send(command);

            if (result.Success)
            {
                return Ok(new ApiResponse<AuthResponseDto>
                {
                    Success = true,
                    Data = result,
                    Message = "Token refreshed successfully"
                });
            }

            return Unauthorized(new ApiResponse<AuthResponseDto>
            {
                Success = false,
                Data = result,
                Message = result.Message
            });
        }

        /// <remarks>
        /// Get profile untuk **user** atau **admin**
        /// </remarks>
        [HttpGet("Profile")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status404NotFound)]
        public ActionResult<AuthResponseDto> GetProfile()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var name = User.Identity?.Name;
            var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new AuthResponseDto
                {
                    Success = false,
                    Message = "Unauthorized"
                });
            }

            return Ok(new AuthResponseDto
            {
                Success = true,
                Message = "User info retrieved successfully",
                User = new UserDto
                {
                    Id = int.Parse(userId),
                    Name = name ?? "",
                    Email = email ?? "",
                    Role = role ?? "",
                    IsActive = true
                }
            });
        }
        /// <remarks>
        /// Logout untuk **user** atau **admin**
        /// </remarks>
        [HttpPost("Logout")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Logout()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return BadRequest(new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Invalid user ID"
                });
            }
            var command = new LogoutCommand(userId);
            var result = await _mediator.Send(command);

            return Ok(new ApiResponse<bool>
            {
                Success = result,
                Data = result,
                Message = result ? "Logout successful" : "Logout failed"
            });
        }

        [HttpPost("request-password-reset")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> RequestPasswordReset([FromBody] RequestPasswordResetDto requestDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<AuthResponseDto>
                {
                    Success = false,
                    Data = { },
                    Message = "Invalid request data."
                });

            try
            {
                var command = new RequestPasswordResetCommand(requestDto);
                var result = await _mediator.Send(command);

                if (result.Success)
                {
                    return Ok(ApiResponse<object>.SuccessResult(null,
                    "A reset link has been sent. Check your email"));
                }
                return BadRequest(result);
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<AuthResponseDto>
                {
                    Success = false,
                    Data = { },
                    Message = "Failed to request password reset."
                });
            }
        }

        [HttpPost("reset-password")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<AuthResponseDto>
                {
                    Success = false,
                    Data = null,
                    Message = "Invalid request data."
                });
            }

            try
            {
                var command = new ResetPasswordCommand(resetDto);
                var result = await _mediator.Send(command);

                if (result.Success)
                {
                    return Ok(new ApiResponse<AuthResponseDto>
                    {
                        Success = true,
                        Message = "Password reset successfully."
                    });
                }
                return BadRequest(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse<AuthResponseDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

    }
}

// using Microsoft.EntityFrameworkCore;
// using Microsoft.IdentityModel.Tokens;
// using MyApp.WebAPI.DTOs;
// using System.IdentityModel.Tokens.Jwt;
// using System.Security.Claims;
// using System.Security.Cryptography;
// using System.Text;
// using MyApp.WebAPI.Models;
// using MyApp.WebAPI.Data;
// using MyApp.WebAPI.Services;
// using MyApp.WebAPI.Configuration;
// using Microsoft.AspNetCore.Identity;

// namespace MyApp.WebAPI.Services
// {
//     public class AuthService : IAuthService
//     {
//         private readonly UserManager<User> _userManager;
//         private readonly SignInManager<User> _signInManager;
//         private readonly ITokenService _tokenService;
//         private readonly JwtSettings _jwtSettings;
//         private readonly ILogger<AuthService> _logger;
//         private readonly DlanguageDbContext _context;
//         private readonly IEmailService _emailService;
//         private readonly AppSettings _appSettings;

//         public AuthService(UserManager<User> userManager, SignInManager<User> signInManager, ITokenService tokenService, JwtSettings jwtSettings, ILogger<AuthService> logger, DlanguageDbContext context, IEmailService emailService, AppSettings appSettings)
//         {
//             _userManager = userManager;
//             _signInManager = signInManager;
//             _tokenService = tokenService;
//             _jwtSettings = jwtSettings;
//             _logger = logger;
//             _context = context;
//             _emailService = emailService;
//             _appSettings = appSettings;
//         }

//         public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
//         {
//             _logger.LogInformation("User registration attempt for email: {Email}", request.Email);

//             var existingUser = await _userManager.FindByEmailAsync(request.Email);
//             if (existingUser != null)
//             {
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "User with this email already exists"
//                 };
//             }

//             await using var transaction = await _context.Database.BeginTransactionAsync();
//             try
//             {
//                 var user = new User
//                 {
//                     UserName = request.Email,
//                     Email = request.Email,
//                     Name = request.Name,
//                     IsActive = true,
//                     Role = UserRole.User,
//                     EmailConfirmed = false,  // SET FALSE untuk email confirmation
//                     CreatedAt = DateTimeOffset.UtcNow,
//                     UpdatedAt = DateTimeOffset.UtcNow,
//                 };

//                 var result = await _userManager.CreateAsync(user, request.Password);
//                 if (!result.Succeeded)
//                 {
//                     var errors = string.Join(", ", result.Errors.Select(e => e.Description));
//                     _logger.LogWarning("User registration failed for {Email}: {Errors}", request.Email, errors);

//                     await transaction.RollbackAsync();

//                     return new AuthResponseDto
//                     {
//                         Success = false,
//                         Message = $"Registration failed: {errors}"
//                     };
//                 }

//                 //  CREATE CART untuk user baru
//                 var cart = new Cart
//                 {
//                     UserId = user.Id,
//                     CreatedAt = DateTimeOffset.UtcNow,
//                     UpdatedAt = DateTimeOffset.UtcNow
//                 };

//                 _context.Carts.Add(cart);
//                 await _context.SaveChangesAsync();

//                 _logger.LogInformation("Cart created for user: {UserId}", user.Id);

//                 //  GENERATE EMAIL CONFIRMATION TOKEN
//                 var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
//                 var confirmationLink = $"{_appSettings.ApplicationUrl}/api/auth/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(token)}";

//                 //  SEND EMAIL CONFIRMATION
//                 try
//                 {
//                     await _emailService.SendEmailConfirmationAsync(user.Email!, user.Name, confirmationLink);
//                     _logger.LogInformation("Email confirmation sent to: {Email}", user.Email);
//                 }
//                 catch (Exception emailEx)
//                 {
//                     _logger.LogError(emailEx, "Failed to send confirmation email to: {Email}", user.Email);
//                     // Continue registration even if email fails
//                 }

//                 await transaction.CommitAsync();

//                 _logger.LogInformation("User registration successful for email: {Email}", request.Email);

//                 return new AuthResponseDto
//                 {
//                     Success = true,
//                     Message = "Registration successful! Please check your email to confirm your account.",
//                     AccessToken = null,
//                     RefreshToken = null,
//                     User = null
//                 };
//             }
//             catch (Exception ex)
//             {
//                 await transaction.RollbackAsync();
//                 _logger.LogError(ex, "Error during user registration for email: {Email}", request.Email);

//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "An error occurred during registration. Please try again."
//                 };
//             }
//         }

//         public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
//         {
//             _logger.LogInformation("Login attempt for email: {Email}", request.Email);

//             // Cari user berdasarkan email
//             var user = await _userManager.FindByEmailAsync(request.Email);
//             if (user == null)
//             {
//                 _logger.LogWarning("Login failed: User not found for email: {Email}", request.Email);
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Invalid email or password"
//                 };
//             }

//             // Check if account is inactive
//             if (!user.IsActive)
//             {
//                 _logger.LogWarning("Login failed: Account inactive for email: {Email}", request.Email);
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Akun tidak aktif. Silahkan hubungi admin untuk mengaktifkan akun Anda."
//                 };
//             }
//             // Check if email is confirmed
//             if (!user.EmailConfirmed)
//             {
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Please confirm your email before logging in. Check your inbox for confirmation link."
//                 };
//             }
//             // Validasi password dengan lockout protection
//             var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
//             if (!result.Succeeded)
//             {
//                 _logger.LogWarning("Login failed for email: {Email}. Reason: {Reason}", request.Email, result.ToString());

//                 if (result.IsLockedOut)
//                 {
//                     return new AuthResponseDto
//                     {
//                         Success = false,
//                         Message = "Account is locked out. Please try again later."
//                     };
//                 }

//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Invalid email or password"
//                 };
//             }

//             // Generate JWT tokens
//             var accessToken = await _tokenService.GenerateAccessTokenAsync(user);
//             var refreshToken = _tokenService.GenerateRefreshToken();

//             // Save refresh token
//             user.RefreshToken = refreshToken;
//             user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
//             await _userManager.UpdateAsync(user);

//             _logger.LogInformation("Login successful for email: {Email}", request.Email);

//             return new AuthResponseDto
//             {
//                 Success = true,
//                 Message = "Login successful",
//                 AccessToken = accessToken,
//                 RefreshToken = refreshToken,
//                 AccessTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
//                 User = await MapToUserProfileDto(user)
//             };
//         }

//         public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
//         {
//             // Extract claims dari expired access token
//             var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
//             if (principal == null)
//             {
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Invalid access token"
//                 };
//             }

//             var userIdClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
//             if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
//             {
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Invalid token claims"
//                 };
//             }

//             // Validasi refresh token
//             var user = await _userManager.FindByIdAsync(userId.ToString());
//             if (user == null || !user.IsActive || user.RefreshToken != request.RefreshToken ||
//                 user.RefreshTokenExpiryTime <= DateTime.UtcNow)
//             {
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Invalid refresh token"
//                 };
//             }

//             // Generate tokens baru
//             var accessToken = await _tokenService.GenerateAccessTokenAsync(user);
//             var refreshToken = _tokenService.GenerateRefreshToken();

//             // Update refresh token
//             user.RefreshToken = refreshToken;
//             user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
//             await _userManager.UpdateAsync(user);

//             return new AuthResponseDto
//             {
//                 Success = true,
//                 Message = "Token refreshed successfully",
//                 AccessToken = accessToken,
//                 RefreshToken = refreshToken,
//                 AccessTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
//                 User = await MapToUserProfileDto(user)
//             };
//         }
//         public async Task<bool> LogoutAsync(int userId)
//         {
//             var user = await _userManager.FindByIdAsync(userId.ToString());
//             if (user != null)
//             {
//                 // Invalidate refresh token
//                 user.RefreshToken = null;
//                 user.RefreshTokenExpiryTime = DateTime.UtcNow;
//                 await _userManager.UpdateAsync(user);

//                 _logger.LogInformation("User logged out: {UserId}", userId);
//                 return true;
//             }

//             return false;
//         }


//         private async Task<UserDto> MapToUserProfileDto(User user)
//         {
//             return new UserDto
//             {
//                 Id = user.Id,
//                 Name = user.Name,
//                 Email = user.Email ?? string.Empty,
//                 Role = user.Role.ToString(),
//                 IsActive = user.IsActive,
//                 Claims = new List<ClaimDto>()
//             };
//         }
        
//         public async Task<AuthResponseDto> ConfirmEmailAsync(int userId, string token)
//         {
//             var user = await _userManager.FindByIdAsync(userId.ToString());
//             if (user == null)
//             {
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "User not found"
//                 };
//             }

//             if (user.EmailConfirmed)
//             {
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Email already confirmed"
//                 };
//             }

//             var result = await _userManager.ConfirmEmailAsync(user, token);
//             if (!result.Succeeded)
//             {
//                 var errors = string.Join(", ", result.Errors.Select(e => e.Description));
//                 _logger.LogWarning("Email confirmation failed for user {UserId}: {Errors}", userId, errors);
                
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Invalid or expired confirmation token"
//                 };
//             }

//             // SEND WELCOME EMAIL
//             try
//             {
//                 await _emailService.SendWelcomeEmailAsync(user.Email!, user.Name);
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to send welcome email to: {Email}", user.Email);
//             }

//             _logger.LogInformation("Email confirmed for user: {UserId}", userId);

//             var accessToken = await _tokenService.GenerateAccessTokenAsync(user);
//             var refreshToken = _tokenService.GenerateRefreshToken();

//             user.RefreshToken = refreshToken;
//             user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
//             await _userManager.UpdateAsync(user);

//             return new AuthResponseDto
//             {
//                 Success = true,
//                 Message = "Email confirmed successfully! You can now login.",
//                 AccessToken = accessToken,
//                 RefreshToken = refreshToken,
//                 AccessTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
//                 User = await MapToUserProfileDto(user)
//             };
//         }

//         public async Task<AuthResponseDto> ResendConfirmationEmailAsync(string email)
//         {
//             var user = await _userManager.FindByEmailAsync(email);
//             if (user == null)
//             {
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "User not found"
//                 };
//             }

//             if (user.EmailConfirmed)
//             {
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Email already confirmed"
//                 };
//             }

//             var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
//             var confirmationLink = $"{_appSettings.ApplicationUrl}/api/auth/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(token)}";

//             try
//             {
//                 await _emailService.SendEmailConfirmationAsync(user.Email!, user.Name, confirmationLink);
//                 _logger.LogInformation("Confirmation email resent to: {Email}", user.Email);

//                 return new AuthResponseDto
//                 {
//                     Success = true,
//                     Message = "Confirmation email has been resent. Please check your inbox."
//                 };
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to resend confirmation email to: {Email}", user.Email);
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Failed to send confirmation email. Please try again later."
//                 };
//             }
//         }

//          public async Task<AuthResponseDto> RequestPasswordResetAsync(RequestPasswordResetDto request)
//         {
//             var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

//             if (user == null)
//             {
//                 _logger.LogInformation("Password reset requested for non-existing email: {Email}", request.Email);
//                 return new AuthResponseDto
//                 {
//                     Success = true,
//                     Message = "Reset password has been sent. Please check your inbox."
//                 };
//             }

//             var Token = await _userManager.GeneratePasswordResetTokenAsync(user);
//             var encodedToken = Uri.EscapeDataString(Token).Replace("+", "%2B");

//             var resetLink = $"{_appSettings.ClientUrl}/create-password?email={user.Email}&token={encodedToken}";

//             await _emailService.SendPasswordResetAsync(user.Email!, user.Name, resetLink);
//             _logger.LogInformation("Password reset link generated for {Email}: {Link}", user.Email, resetLink);
//             return new AuthResponseDto
//             {
//                 Success = true,
//                 Message = "Reset password has been sent. Please check your inbox."
//             };
//         }

//         public async Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordDto resetDto)
//         {
//             if (resetDto.Password != resetDto.ConfirmPassword)
//             {
//                 _logger.LogWarning("Password and ConfirmPassword do not match");
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Password and Confirm Password do not match."
//                 };
//             }

//             var user = await _userManager.FindByEmailAsync(resetDto.Email);
//             if (user == null)
//             {
//                 _logger.LogInformation("Password reset attempted for non-existing email: {Email}", resetDto.Email);
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = "Make sure you access the right link." 
//                 };
//             }

//             var result = await _userManager.ResetPasswordAsync (user, resetDto.Token, resetDto.Password);
//             if (!result.Succeeded)
//             {
//                 var errors = string.Join(", ", result.Errors.Select(e => e.Description));
//                 _logger.LogWarning("Failed to reset password for email: {Email}. Errors: {Errors}", resetDto.Email, errors);
//                 return new AuthResponseDto
//                 {
//                     Success = false,
//                     Message = $"{errors}"
//                 };
//             }

//             user.UpdatedAt = DateTime.UtcNow;
//             await _context.SaveChangesAsync();

//             _logger.LogInformation("Password successfully reset for user: {Email}", user.Email);
//             return new AuthResponseDto
//             {
//                 Success = true,
//                 Message = "Password reset successful."
//             };
//         }
//     }
// }
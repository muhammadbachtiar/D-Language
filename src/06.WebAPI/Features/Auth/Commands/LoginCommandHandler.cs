using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using MyApp.WebAPI.Configuration;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.Auth.Commands;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Repositories.Interfaces;
using MyApp.WebAPI.Services;

namespace MyApp.WebAPI.Features.Auth.Handlers
{
    public class LoginUserCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<LoginUserCommandHandler> _logger;
        private readonly IMapper _mapper;

        public LoginUserCommandHandler(
            IUnitOfWork unitOfWork,
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            ITokenService tokenService,
            JwtSettings jwtSettings,
            ILogger<LoginUserCommandHandler> logger,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _jwtSettings = jwtSettings;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Login attempt for email: {Email}", request.Request.Email);

            var user = await _unitOfWork.Users.GetByEmailAsync(request.Request.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed: User not found for email: {Email}", request.Request.Email);
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password"
                };
            }

            if (!user.IsActive)
            {
                _logger.LogWarning("Login failed: Account inactive for email: {Email}", request.Request.Email);
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Akun tidak aktif. Silahkan hubungi admin untuk mengaktifkan akun Anda."
                };
            }

            if (!user.EmailConfirmed)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Please confirm your email before logging in. Check your inbox for confirmation link."
                };
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Request.Password, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                _logger.LogWarning("Login failed for email: {Email}. Reason: {Reason}", request.Request.Email, result.ToString());

                if (result.IsLockedOut)
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Account is locked out. Please try again later."
                    };
                }

                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password"
                };
            }

            var accessToken = await _tokenService.GenerateAccessTokenAsync(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Login successful for email: {Email}", request.Request.Email);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Login successful",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                User = _mapper.Map<UserDto>(user)
            };
        }
    }
}
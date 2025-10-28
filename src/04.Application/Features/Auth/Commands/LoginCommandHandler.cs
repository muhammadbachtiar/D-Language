using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Auth.Commands;
using MyApp.Domain.Entities;
using Microsoft.Extensions.Logging;
using MyApp.Application.Interfaces;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.Auth.Handlers
{
    public class LoginUserCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;
        private readonly ILogger<LoginUserCommandHandler> _logger;
        private readonly IMapper _mapper;

        public LoginUserCommandHandler(
            IUnitOfWork unitOfWork,
            IIdentityService identityService,
            ITokenService tokenService,
            ILogger<LoginUserCommandHandler> logger,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _identityService = identityService;
            _tokenService = tokenService;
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

            var result = await _identityService.CheckPasswordSignInAsync(user, request.Request.Password, lockoutOnFailure: true);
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
            user.RefreshTokenExpiryTime = _tokenService.GetRefreshTokenExpiryTime();
            await _identityService.UpdateUserAsync(user);

            _logger.LogInformation("Login successful for email: {Email}", request.Request.Email);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Login successful",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiry = _tokenService.GetAccessTokenExpiryTime(),
                User = _mapper.Map<UserDto>(user)
            };
        }
    }
}
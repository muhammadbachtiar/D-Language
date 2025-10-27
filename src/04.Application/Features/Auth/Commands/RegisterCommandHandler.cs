using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Auth.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace MyApp.Application.Features.Auth.Handlers
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdentityService _identityService;
        private readonly IEmailService _emailService;
        private readonly ILogger<RegisterUserCommandHandler> _logger;
        private readonly IMapper _mapper;

        public RegisterUserCommandHandler(
            IUnitOfWork unitOfWork,
            IIdentityService identityService,
            IEmailService emailService,
            ILogger<RegisterUserCommandHandler> logger,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _identityService = identityService;
            _emailService = emailService;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("User registration attempt for email: {Email}", request.Request.Email);

            var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Request.Email);
            if (existingUser != null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "User with this email already exists"
                };
            }

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var user = _mapper.Map<User>(request.Request);

                var result = await _identityService.CreateUserAsync(user, request.Request.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors);
                    _logger.LogWarning("User registration failed for {Email}: {Errors}", request.Request.Email, errors);

                    await _unitOfWork.RollbackTransactionAsync();
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = $"Registration failed: {errors}"
                    };
                }

                // Create cart for new user
                var cart = _mapper.Map<Cart>(user.Id);

                await _unitOfWork.Carts.CreateAsync(cart);
                await _unitOfWork.SaveChangesAsync();

                // Generate email confirmation token
                var token = await _identityService.GenerateEmailConfirmationTokenAsync(user);

                // Send email confirmation
                try
                {
                    await _emailService.SendEmailConfirmationAsync(user.Email!, user.Name, user.Id.ToString(), token);
                    _logger.LogInformation("Email confirmation sent to: {Email}", user.Email);
                }
                catch (Exception emailEx)
                {
                    _logger.LogError(emailEx, "Failed to send confirmation email to: {Email}", user.Email);
                }

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("User registration successful for email: {Email}", request.Request.Email);

                return new AuthResponseDto
                {
                    Success = true,
                    Message = "Registration successful! Please check your email to confirm your account.",
                    AccessToken = null!,
                    RefreshToken = null!,
                    User = null
                };
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error during user registration for email: {Email}", request.Request.Email);

                return new AuthResponseDto
                {
                    Success = false,
                    Message = "An error occurred during registration. Please try again."
                };
            }
        }
    }
}
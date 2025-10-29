using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using MyApp.Shared.DTOs;
using MyApp.Domain.Entities;
using MyApp.Application.Features.Users.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Users.Handlers
{
    public class CreateUserAdminCommandHandler : IRequestHandler<CreateUserAdminCommand, UserDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateUserAdminCommandHandler> _logger;

        public CreateUserAdminCommandHandler(
            IUnitOfWork unitOfWork,
            UserManager<User> userManager,
            IMapper mapper,
            ILogger<CreateUserAdminCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UserDto> Handle(CreateUserAdminCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Admin creating user with email: {Email}", request.UserDto.Email);

            var existingUser = await _userManager.FindByEmailAsync(request.UserDto.Email);
            if (existingUser != null)
            {
                _logger.LogWarning("Attempt to create user with existing email: {Email}", request.UserDto.Email);
                throw new BusinessLogicException("Email is already in use.");
            }

            await _unitOfWork.BeginTransactionAsync();
            
            try
            {
                var user = _mapper.Map<User>(request.UserDto);

                var result = await _userManager.CreateAsync(user, request.UserDto.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogWarning("User creation by admin failed for {Email}: {Errors}", request.UserDto.Email, errors);

                    await _unitOfWork.RollbackTransactionAsync();
                    throw new InvalidOperationException($"Failed to create user: {errors}");
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("User created by admin: {UserName} with ID: {UserId}", user.Name, user.Id);

                return _mapper.Map<UserDto>(user);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating user (admin-created) with email: {Email}", request.UserDto.Email);
                throw new ExternalServiceException(
                    "An error occurred while creating the user.",
                    ex,
                    new { request.UserDto.Email }
                );
            }
        }
    }
}
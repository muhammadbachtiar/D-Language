using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Users.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Users.Handlers
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateUserCommandHandler> _logger;

        public CreateUserCommandHandler(
            IUnitOfWork unitOfWork,
            UserManager<User> userManager,
            IMapper mapper,
            ILogger<CreateUserCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            if (await _unitOfWork.Users.ExistsWithEmailAsync(request.UserDto.Email))
            {
                _logger.LogWarning("Attempt to create user with existing email: {Email}", request.UserDto.Email);
                throw new NotFoundException("Email is already in use.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var user = _mapper.Map<User>(request.UserDto);

                var result = await _userManager.CreateAsync(user, request.UserDto.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new BusinessLogicException($"Failed to create user: {errors}");
                }

                // Create cart for user
                var cart = _mapper.Map<Cart>(user.Id);

                await _unitOfWork.Carts.CreateAsync(cart);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("User created: {UserName} with ID: {UserId}", user.Name, user.Id);

                return _mapper.Map<UserDto>(user);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating user and cart for email: {Email}", request.UserDto.Email);
                throw new ExternalServiceException(
                    "An error occurred while creating the user.",
                    ex,
                    new { request.UserDto.Email }
                );
            }
        }
    }
}
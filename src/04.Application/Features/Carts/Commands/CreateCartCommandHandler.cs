using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Carts.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Carts.Handlers
{
    public class CreateCartCommandHandler : IRequestHandler<CreateCartCommand, CartDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateCartCommandHandler> _logger;

        public CreateCartCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateCartCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CartDto> Handle(CreateCartCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var cart = _mapper.Map<Cart>(request.CartDto);
                cart.CreatedAt = DateTimeOffset.UtcNow;
                cart.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.Carts.CreateAsync(cart);
                await _unitOfWork.SaveChangesAsync();

                // Load user relationship
                var createdCart = await _unitOfWork.Carts.GetByIdWithDetailsAsync(cart.Id);

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Cart created with ID: {CartId}", cart.Id);

                return _mapper.Map<CartDto>(createdCart);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating cart for user: {UserId}", request.CartDto.UserId);
                throw new ExternalServiceException(
                    "An error occurred while creating the cart.", 
                    ex, 
                    new { request.CartDto.UserId }
                );
            }
        }
    }
}
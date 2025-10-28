using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.CartItems.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.CartItems.Handlers
{
    public class CreateCartItemCommandHandler : IRequestHandler<CreateCartItemCommand, CartItemDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateCartItemCommandHandler> _logger;

        public CreateCartItemCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateCartItemCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CartItemDto> Handle(CreateCartItemCommand request, CancellationToken cancellationToken)
        {
            // 1. Validate Cart exists
            var cart = await _unitOfWork.Carts.GetByIdAsync(request.CartItemDto.CartId);
            if (cart == null)
            {
                _logger.LogWarning("Cart not found: {CartId}", request.CartItemDto.CartId);
                throw new NotFoundException("Cart does not exist.", new { request.CartItemDto.CartId });
            }

            // 2. Validate Course exists
            if (!await _unitOfWork.CartItems.CourseExistsAsync(request.CartItemDto.CourseId))
            {
                _logger.LogWarning("Course not found: {CourseId}", request.CartItemDto.CourseId);
                throw new NotFoundException("Course does not exist.", new { request.CartItemDto.CourseId });
            }

            // 3. Validate Schedule exists
            if (!await _unitOfWork.CartItems.ScheduleExistsAsync(request.CartItemDto.ScheduleId))
            {
                _logger.LogWarning("Schedule not found: {ScheduleId}", request.CartItemDto.ScheduleId);
                throw new NotFoundException("Schedule does not exist.", new { request.CartItemDto.ScheduleId });
            }

            // 4. Check if already in cart
            if (await _unitOfWork.CartItems.ExistsInCartAsync(
                request.CartItemDto.CartId, 
                request.CartItemDto.CourseId, 
                request.CartItemDto.ScheduleId))
            {
                _logger.LogWarning("Course+Schedule already in cart: CartId {CartId}, CourseId {CourseId}, ScheduleId {ScheduleId}",
                    request.CartItemDto.CartId, request.CartItemDto.CourseId, request.CartItemDto.ScheduleId);
                throw new BusinessLogicException("This course with this schedule is already in your cart.");
            }

            // 5. Check if already purchased
            if (await _unitOfWork.CartItems.IsAlreadyPurchasedAsync(
                cart.UserId, 
                request.CartItemDto.CourseId, 
                request.CartItemDto.ScheduleId))
            {
                _logger.LogWarning("Course+Schedule already purchased: UserId {UserId}, CourseId {CourseId}, ScheduleId {ScheduleId}",
                    cart.UserId, request.CartItemDto.CourseId, request.CartItemDto.ScheduleId);
                throw new BusinessLogicException("You have already purchased this course with this schedule.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 6. Create CartItem
                var cartItem = _mapper.Map<CartItem>(request.CartItemDto);
                cartItem.CreatedAt = DateTimeOffset.UtcNow;
                cartItem.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.CartItems.CreateAsync(cartItem);
                await _unitOfWork.SaveChangesAsync();

                // 7. Load with details
                var createdCartItem = await _unitOfWork.CartItems.GetByIdWithDetailsAsync(cartItem.Id);

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Cart item created: Cart {CartId}, Course {CourseId}, Schedule {ScheduleId}, ID {CartItemId}",
                    cartItem.CartId, cartItem.CourseId, cartItem.ScheduleId, cartItem.Id);

                return _mapper.Map<CartItemDto>(createdCartItem);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("IX_CartItem_Cart_Course_Schedule") == true)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Duplicate cart item detected");
                throw new BusinessLogicException("This course with selected schedule is already in your cart.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating cart item");
                throw new ExternalServiceException(
                    "An unexpected error occurred while adding the item to your cart.", 
                    ex, 
                    new { request.CartItemDto.CartId, request.CartItemDto.CourseId }
                );
            }
        }
    }
}
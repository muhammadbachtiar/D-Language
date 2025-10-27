using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.CartItems.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.CartItems.Handlers
{
    public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, CartItemDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateCartItemCommandHandler> _logger;

        public UpdateCartItemCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UpdateCartItemCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CartItemDto?> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
        {
            var cartItem = await _unitOfWork.CartItems.GetByIdWithDetailsAsync(request.Id);
            if (cartItem == null)
            {
                _logger.LogWarning("Cart item not found for update: ID {CartItemId}", request.Id);
                return null;
            }

            // Validate Cart exists
            if (!await _unitOfWork.CartItems.CartExistsAsync(request.CartItemDto.CartId))
            {
                _logger.LogWarning("Attempt to update cart item with non-existent CartId: {CartId}", request.CartItemDto.CartId);
                throw new NotFoundException("Cart does not exist.");
            }

            // Validate Course exists
            if (!await _unitOfWork.CartItems.CourseExistsAsync(request.CartItemDto.CourseId))
            {
                _logger.LogWarning("Attempt to update cart item with non-existent CourseId: {CourseId}", request.CartItemDto.CourseId);
                throw new NotFoundException("Course does not exist.");
            }

            // Validate Schedule exists
            if (!await _unitOfWork.CartItems.ScheduleExistsAsync(request.CartItemDto.ScheduleId))
            {
                _logger.LogWarning("Attempt to update cart item with non-existent ScheduleId: {ScheduleId}", request.CartItemDto.ScheduleId);
                throw new NotFoundException("Schedule does not exist.");
            }

            // Check for duplicates (excluding current item)
            if (await _unitOfWork.CartItems.ExistsInCartAsync(
                request.CartItemDto.CartId,
                request.CartItemDto.CourseId,
                request.CartItemDto.ScheduleId,
                request.Id))
            {
                _logger.LogWarning("Attempt to update cart item to duplicate for CartId: {CartId}, CourseId: {CourseId}, ScheduleId: {ScheduleId}",
                    request.CartItemDto.CartId, request.CartItemDto.CourseId, request.CartItemDto.ScheduleId);
                throw new BusinessLogicException("Cart already contains this course and schedule.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                _mapper.Map(request.CartItemDto, cartItem);
                cartItem.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.CartItems.UpdateAsync(cartItem);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Cart item updated: ID {CartItemId}", request.Id);

                return _mapper.Map<CartItemDto>(cartItem);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating cart item with ID: {CartItemId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while updating the cart item.", 
                    ex, 
                    new { request.Id }
                );
            }
        }
    }
}
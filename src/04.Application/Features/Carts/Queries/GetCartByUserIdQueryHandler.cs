using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Carts.Queries;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace MyApp.Application.Features.Carts.Handlers
{
    public class GetCartByUserIdQueryHandler : IRequestHandler<GetCartByUserIdQuery, CartDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetCartByUserIdQueryHandler> _logger;

        public GetCartByUserIdQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetCartByUserIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CartDto?> Handle(GetCartByUserIdQuery request, CancellationToken cancellationToken)
        {
            var cart = await _unitOfWork.Carts.GetByUserIdWithDetailsAsync(request.UserId);

            if (cart == null)
            {
                _logger.LogWarning("Cart not found for user ID: {UserId}", request.UserId);
                return null;
            }

            var expiredItems = cart.CartItems
                .Where(ci => ci.Schedule != null && ci.Schedule.ScheduleAt < DateTimeOffset.UtcNow)
                .ToList();

            if (expiredItems.Count > 0)
            {
                _logger.LogInformation(
                    "Found {Count} expired cart items for User ID: {UserId}. Removing...", 
                    expiredItems.Count, request.UserId);

                await _unitOfWork.BeginTransactionAsync();
                try
                {
                    foreach (var item in expiredItems)
                    {
                        cart.CartItems.Remove(item); 
                        
                        await _unitOfWork.CartItems.DeleteAsync(item);
                    }
                    
                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();
                    
                    _logger.LogInformation(
                        "Successfully removed expired cart items for User ID: {UserId}", 
                        request.UserId);
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    _logger.LogError(
                        ex, "Error removing expired cart items for User ID: {UserId}", 
                        request.UserId);
                    
                    throw new Exception("An error occurred while cleaning expired cart items.", ex);
                }
            }

            return _mapper.Map<CartDto>(cart);
        }
    }
}
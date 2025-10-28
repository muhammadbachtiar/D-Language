using MediatR;
using MyApp.Application.Features.CartItems.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.CartItems.Handlers
{
    public class DeleteCartItemCommandHandler : IRequestHandler<DeleteCartItemCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteCartItemCommandHandler> _logger;

        public DeleteCartItemCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeleteCartItemCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteCartItemCommand request, CancellationToken cancellationToken)
        {
            var cartItem = await _unitOfWork.CartItems.GetByIdWithDetailsAsync(request.Id);
            if (cartItem == null)
            {
                _logger.LogWarning("Cart item not found for deletion: ID {CartItemId}", request.Id);
                throw new NotFoundException("Cart item not found.", new { request.Id });
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await _unitOfWork.CartItems.DeleteAsync(cartItem);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Cart item deleted: ID {CartItemId}", request.Id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting cart item with ID: {CartItemId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while deleting the cart item.", 
                    ex, 
                    new { request.Id }
                );
            }
        }
    }
}
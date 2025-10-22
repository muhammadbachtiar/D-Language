using MediatR;
using MyApp.WebAPI.Features.CartItems.Commands;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Features.CartItems.Handlers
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
                return false;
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
                throw;
            }
        }
    }
}
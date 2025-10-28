using MediatR;
using MyApp.Application.Features.Carts.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Carts.Handlers
{
    public class DeleteCartCommandHandler : IRequestHandler<DeleteCartCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteCartCommandHandler> _logger;

        public DeleteCartCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeleteCartCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteCartCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var cart = await _unitOfWork.Carts.GetByIdAsync(request.Id);
                if (cart == null)
                {
                    return false;
                }

                await _unitOfWork.Carts.DeleteAsync(cart);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Cart deleted with ID: {CartId}", request.Id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting cart with ID: {CartId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while deleting the cart.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}
using MediatR;
using MyApp.Application.Features.PaymentMethods.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.PaymentMethods.Handlers
{
    public class DeletePaymentMethodCommandHandler : IRequestHandler<DeletePaymentMethodCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeletePaymentMethodCommandHandler> _logger;

        public DeletePaymentMethodCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeletePaymentMethodCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeletePaymentMethodCommand request, CancellationToken cancellationToken)
        {
            var paymentMethod = await _unitOfWork.PaymentMethods.GetByIdAsync(request.Id);
            if (paymentMethod == null)
            {
                _logger.LogWarning("Payment method not found for deletion: ID {PaymentMethodId}", request.Id);
                throw new NotFoundException("Payment method does not exist.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await _unitOfWork.PaymentMethods.DeleteAsync(paymentMethod);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("PaymentMethod deleted: {PaymentMethodName} with ID: {PaymentMethodId}",
                    paymentMethod.Title, paymentMethod.Id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting payment method with ID: {PaymentMethodId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while deleting the payment method.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}
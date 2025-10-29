using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.PaymentMethods.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.PaymentMethods.Handlers
{
    public class UpdatePaymentMethodCommandHandler : IRequestHandler<UpdatePaymentMethodCommand, PaymentMethodDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdatePaymentMethodCommandHandler> _logger;

        public UpdatePaymentMethodCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UpdatePaymentMethodCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaymentMethodDto?> Handle(UpdatePaymentMethodCommand request, CancellationToken cancellationToken)
        {
            var paymentMethod = await _unitOfWork.PaymentMethods.GetByIdAsync(request.Id);
            if (paymentMethod == null)
            {
                _logger.LogWarning("Payment method not found for update: ID {PaymentMethodId}", request.Id);
                throw new NotFoundException("Payment method does not exist.");
            }

            // Validasi duplikasi nama (kecuali untuk record yang sama)
            if (await _unitOfWork.PaymentMethods.ExistsWithTitleAsync(request.PaymentMethodDto.Title, request.Id))
            {
                _logger.LogWarning("Attempt to update payment method with existing name: {Title}", request.PaymentMethodDto.Title);
                throw new BusinessLogicException($"Metode pembayaran dengan nama '{request.PaymentMethodDto.Title}' sudah ada.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                _mapper.Map(request.PaymentMethodDto, paymentMethod);
                paymentMethod.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.PaymentMethods.UpdateAsync(paymentMethod);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("PaymentMethod updated: {PaymentMethodName} with ID: {PaymentMethodId}",
                    paymentMethod.Title, paymentMethod.Id);

                return _mapper.Map<PaymentMethodDto>(paymentMethod);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating payment method with ID: {PaymentMethodId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while updating the payment method.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}
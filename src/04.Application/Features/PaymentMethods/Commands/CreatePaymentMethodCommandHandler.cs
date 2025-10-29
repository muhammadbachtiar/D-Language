using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.PaymentMethods.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.PaymentMethods.Handlers
{
    public class CreatePaymentMethodCommandHandler : IRequestHandler<CreatePaymentMethodCommand, PaymentMethodDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreatePaymentMethodCommandHandler> _logger;

        public CreatePaymentMethodCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreatePaymentMethodCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaymentMethodDto> Handle(CreatePaymentMethodCommand request, CancellationToken cancellationToken)
        {
            // Validasi duplikasi nama (case-insensitive)
            if (await _unitOfWork.PaymentMethods.ExistsWithTitleAsync(request.PaymentMethodDto.Title))
            {
                _logger.LogWarning("Attempt to create payment method with existing name: {Title}", request.PaymentMethodDto.Title);
                throw new BusinessLogicException($"Metode pembayaran dengan nama '{request.PaymentMethodDto.Title}' sudah ada.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var paymentMethod = _mapper.Map<PaymentMethod>(request.PaymentMethodDto);
                paymentMethod.CreatedAt = DateTimeOffset.UtcNow;
                paymentMethod.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.PaymentMethods.CreateAsync(paymentMethod);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("PaymentMethod created: {PaymentMethodName} with ID: {PaymentMethodId}",
                    paymentMethod.Title, paymentMethod.Id);

                return _mapper.Map<PaymentMethodDto>(paymentMethod);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating payment method: {PaymentMethodName}", request.PaymentMethodDto.Title);
                throw new ExternalServiceException(
                    "An error occurred while creating the payment method.",
                    ex,
                    new { request.PaymentMethodDto.Title }
                );
            }
        }
    }
}
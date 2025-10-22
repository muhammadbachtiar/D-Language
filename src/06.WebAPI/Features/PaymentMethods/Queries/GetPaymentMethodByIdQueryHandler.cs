using AutoMapper;
using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Exceptions;
using MyApp.WebAPI.Features.PaymentMethods.Queries;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Features.PaymentMethods.Handlers
{
    public class GetPaymentMethodByIdQueryHandler : IRequestHandler<GetPaymentMethodByIdQuery, PaymentMethodDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetPaymentMethodByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PaymentMethodDto?> Handle(GetPaymentMethodByIdQuery request, CancellationToken cancellationToken)
        {
            var paymentMethod = await _unitOfWork.PaymentMethods.GetByIdAsync(request.Id);

            if (paymentMethod == null)
            {
                throw new NotFoundException($"Payment Method dengan ID: {request.Id} tidak ditemukan", new { request.Id });
            }

            return _mapper.Map<PaymentMethodDto>(paymentMethod);
        }
    }
}
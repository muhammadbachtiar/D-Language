using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.PaymentMethods.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.PaymentMethods.Handlers
{
    public class GetAllPaymentMethodsQueryHandler : IRequestHandler<GetAllPaymentMethodsQuery, IEnumerable<PaymentMethodDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllPaymentMethodsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PaymentMethodDto>> Handle(GetAllPaymentMethodsQuery request, CancellationToken cancellationToken)
        {
            var paymentMethods = await _unitOfWork.PaymentMethods.GetAllAsync();
            return _mapper.Map<IEnumerable<PaymentMethodDto>>(paymentMethods);
        }
    }
}
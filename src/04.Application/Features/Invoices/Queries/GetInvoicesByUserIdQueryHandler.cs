using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.Invoices.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.Invoices.Handlers
{
    public class GetInvoicesByUserIdQueryHandler : IRequestHandler<GetInvoicesByUserIdQuery, IEnumerable<InvoiceDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetInvoicesByUserIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InvoiceDto>> Handle(GetInvoicesByUserIdQuery request, CancellationToken cancellationToken)
        {
            var invoices = await _unitOfWork.Invoices.GetByUserIdAsync(request.UserId);

            if (!invoices.Any())
            {
                throw new NotFoundException($"Invoice dari UserId:{request.UserId} tidak ditemukan", new { request.UserId });
            }

            return _mapper.Map<IEnumerable<InvoiceDto>>(invoices);
        }
    }
}
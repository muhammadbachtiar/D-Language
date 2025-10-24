using AutoMapper;
using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Exceptions;
using MyApp.WebAPI.Features.Invoices.Queries;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Features.Invoices.Handlers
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
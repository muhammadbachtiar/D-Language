using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.InvoiceItems.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.InvoiceItems.Handlers
{
    public class GetInvoiceItemsByInvoiceIdQueryHandler : IRequestHandler<GetInvoiceItemsByInvoiceIdQuery, IEnumerable<InvoiceItemDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetInvoiceItemsByInvoiceIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InvoiceItemDto>> Handle(GetInvoiceItemsByInvoiceIdQuery request, CancellationToken cancellationToken)
        {
            var invoiceItems = await _unitOfWork.InvoiceItems.GetByInvoiceIdAsync(request.InvoiceId);

            if (!invoiceItems.Any())
            {
                throw new NotFoundException($"Invoice Item dengan InvoiceID:{request.InvoiceId} tidak ditemukan", new { request.InvoiceId });
            }

            return _mapper.Map<IEnumerable<InvoiceItemDto>>(invoiceItems);
        }
    }
}
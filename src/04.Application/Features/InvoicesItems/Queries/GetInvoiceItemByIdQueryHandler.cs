using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.InvoiceItems.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.InvoiceItems.Handlers
{
    public class GetInvoiceItemByIdQueryHandler : IRequestHandler<GetInvoiceItemByIdQuery, InvoiceItemDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetInvoiceItemByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<InvoiceItemDto?> Handle(GetInvoiceItemByIdQuery request, CancellationToken cancellationToken)
        {
            var invoiceItem = await _unitOfWork.InvoiceItems.GetByIdWithDetailsAsync(request.Id);

            if (invoiceItem == null)
            {
                throw new NotFoundException($"Invoice Item dengan ID:{request.Id} tidak ditemukan", new { request.Id });
            }

            return _mapper.Map<InvoiceItemDto>(invoiceItem);
        }
    }
}